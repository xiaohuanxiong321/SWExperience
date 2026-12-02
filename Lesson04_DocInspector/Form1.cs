using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;


namespace Lesson04_DocInspector
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 找“总公司”：连接正在运行的 SolidWorks
            ISldWorks swApp;
            try
            {
                swApp = Marshal.GetActiveObject("SldWorks.Application") as ISldWorks;
            }
            catch (COMException)
            {
                MessageBox.Show("请先打开 SolidWorks！", "提示");
                return;
            }
            // 2. 找“分公司总经理”：获取当前激活文档并判空
            IModelDoc2 swModel = swApp.ActiveDoc as IModelDoc2;
            if (swModel == null)
            {
                MessageBox.Show("当前没有打开任何文档。", "提示");
                return;
            }
            // 读取总公司与通用文档信息
            var sb = new StringBuilder();
            sb.AppendLine($"【总公司全局】SW 内部版本：{swApp.RevisionNumber()} | 已打开文档数：{swApp.GetDocumentCount()}");
            sb.AppendLine($"【当前文档】名称：{swModel.GetTitle()}");
            string path = swModel.GetPathName();
            sb.AppendLine($"【保存路径】{(string.IsNullOrEmpty(path) ? "（尚未保存）" : path)}");
            sb.AppendLine("----------------------------------------");
            // 3. 按文档类型切换到对应的“专业事业部”
            swDocumentTypes_e docType = (swDocumentTypes_e)swModel.GetType();
            switch (docType)
            {
                case swDocumentTypes_e.swDocPART:
                    IPartDoc swPart = swModel as IPartDoc;
                    if (swPart != null)
                    {
                        // 注意：空零件返回 null，需安全判空转数组
                        int solidCount = (swPart.GetBodies2((int)swBodyType_e.swSolidBody, true) as object[])?.Length ?? 0;
                        int sheetCount = (swPart.GetBodies2((int)swBodyType_e.swSheetBody, true) as object[])?.Length ?? 0;
                        string mat = swPart.GetMaterialPropertyName2("", out _);
                        sb.AppendLine("【部门身份】零件事业部 (IPartDoc)");
                        sb.AppendLine($"• 实体数量：{solidCount} 个 | 曲面数量：{sheetCount} 个");
                        sb.AppendLine($"• 指派材质：{(string.IsNullOrEmpty(mat) ? "未指定" : mat)}");
                    }
                    break;
                case swDocumentTypes_e.swDocASSEMBLY:
                    IAssemblyDoc swAssy = swModel as IAssemblyDoc;
                    if (swAssy != null)
                    {
                        int topCount = swAssy.GetComponentCount(true);   // true = 仅顶级零件
                        int allCount = swAssy.GetComponentCount(false);  // false = 含子装配全部零件
                        string cfgName = swModel.ConfigurationManager?.ActiveConfiguration?.Name ?? "默认";
                        sb.AppendLine("【部门身份】装配事业部 (IAssemblyDoc)");
                        sb.AppendLine($"• 顶级零部件：{topCount} 个 | 全部零部件：{allCount} 个");
                        sb.AppendLine($"• 当前活动配置：{cfgName}");
                    }
                    break;
                case swDocumentTypes_e.swDocDRAWING:
                    IDrawingDoc swDraw = swModel as IDrawingDoc;
                    if (swDraw != null)
                    {
                        int sheetCount = swDraw.GetSheetCount();
                        string curSheet = (swDraw.GetCurrentSheet() as ISheet)?.GetName() ?? "未知";
                        string[] allSheets = swDraw.GetSheetNames() as string[];
                        sb.AppendLine("【部门身份】工程图事业部 (IDrawingDoc)");
                        sb.AppendLine($"• 图纸总页数：{sheetCount} 页 | 当前激活页：{curSheet}");
                        if (allSheets != null)
                            sb.AppendLine($"• 图纸清单：{string.Join("、", allSheets)}");
                    }
                    break;
                default:
                    sb.AppendLine("【部门身份】其他未知文档类型");
                    break;
            }
            MessageBox.Show(sb.ToString(), "文档身份识别器", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
