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



namespace Lesson02_ModelCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 获取电脑中已经运行的 SolidWorks 实例
            ISldWorks swApp;

            try
            {
                swApp = Marshal.GetActiveObject("SldWorks.Application") as ISldWorks;
            }
            catch (COMException)
            {
                MessageBox.Show(
                    "没有检测到正在运行的 SolidWorks，请先打开软件！",
                    "提示");
                return;
            }

            // 2. 获取当前激活的文档
            IModelDoc2 swModel = swApp.ActiveDoc as IModelDoc2;

            // SolidWorks 已启动，但可能还没有打开任何模型
            if (swModel == null)
            {
                MessageBox.Show(
                    "SolidWorks 已经打开，但当前没有打开任何模型。",
                    "提示");
                return;
            }

            // 3. 判断当前文档类型
            swDocumentTypes_e docType =
                (swDocumentTypes_e)swModel.GetType();

            // 本工具暂不处理工程图
            if (docType == swDocumentTypes_e.swDocDRAWING)
            {
                MessageBox.Show(
                    "当前打开的是工程图，请切换到零件或装配体后再进行体检。",
                    "提示");
                return;
            }

            // 4. 获取模型名称和文件路径
            string title = swModel.GetTitle();
            string path = swModel.GetPathName();

            // 新建但尚未保存的模型没有文件路径
            if (string.IsNullOrEmpty(path))
            {
                path = "（尚未保存的新建文件）";
            }

            // 5. 读取材料名称
            string material = "装配体（包含多个子零件）";

            if (swModel is IPartDoc swPart)
            {
                // 第一个参数传入空字符串，表示当前激活配置
                material = swPart.GetMaterialPropertyName2("", out _);

                if (string.IsNullOrEmpty(material))
                {
                    material = "未指定材质";
                }
            }

            // 6. 获取质量属性
            IMassProperty swMass =
                swModel.Extension.CreateMassProperty() as IMassProperty;

            double massKg = swMass != null ? swMass.Mass : 0;

            // API 返回的体积单位为 m³，换算为 cm³
            double volumeCm3 =
                swMass != null ? swMass.Volume * 1_000_000 : 0;

            // 7. 整理体检报告
            string report =
                $"【模型体检报告】\n\n" +
                $"• 模型名称：{title}\n" +
                $"• 文档类型：{(docType == swDocumentTypes_e.swDocPART ? "零件" : "装配体")}\n" +
                $"• 材料名称：{material}\n" +
                $"• 模型质量：{massKg:F3} kg\n" +
                $"• 模型体积：{volumeCm3:F2} cm³\n" +
                $"• 文件路径：{path}";

            MessageBox.Show(
                report,
                "模型体检小工具",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }
    }
}
