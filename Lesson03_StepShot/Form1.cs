using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;


namespace Lesson03_StepShot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 连接正在运行的 SolidWorks
            ISldWorks swApp;
            try
            {
                swApp = Marshal.GetActiveObject("SldWorks.Application") as ISldWorks;
            }
            catch (COMException)
            {
                MessageBox.Show("没有检测到正在运行的 SolidWorks，请先打开软件！", "提示");
                return;
            }

            // 2. 获取当前激活模型，并检查文档类型
            IModelDoc2 swModel = swApp.ActiveDoc as IModelDoc2;
            if (swModel == null)
            {
                MessageBox.Show("请先打开一个零件或装配体！", "提示");
                return;
            }

            if ((swDocumentTypes_e)swModel.GetType() == swDocumentTypes_e.swDocDRAWING)
            {
                MessageBox.Show("当前是工程图，请切换到三维零件或装配体！", "提示");
                return;
            }

            // 3. 确定输出目录和文件名
            // 已保存模型输出到原目录；未保存模型输出到桌面
            string modelPath = swModel.GetPathName();

            string outputDir = string.IsNullOrEmpty(modelPath)
                ? System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop)
                : Path.GetDirectoryName(modelPath);

            string baseName = string.IsNullOrEmpty(modelPath)
                ? Path.GetFileNameWithoutExtension(swModel.GetTitle())
                : Path.GetFileNameWithoutExtension(modelPath);

            string stepFile = Path.Combine(outputDir, baseName + ".STEP");
            string pngFile = Path.Combine(outputDir, baseName + ".png");

            // 4. 调整视图，让模型适合当前窗口
            swModel.ViewZoomtofit2();

            // 5. 使用六参数 SaveAs 方法导出
            int errors = 0, warnings = 0;
            int saveOptions = (int)(
                swSaveAsOptions_e.swSaveAsOptions_Silent |
                swSaveAsOptions_e.swSaveAsOptions_Copy);

            bool stepOk = swModel.Extension.SaveAs(
                stepFile,
                (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                saveOptions, null, ref errors, ref warnings);

            bool pngOk = swModel.Extension.SaveAs(
                pngFile,
                (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                saveOptions, null, ref errors, ref warnings);

            // 6. 显示结果，并打开输出文件夹
            if (stepOk && pngOk)
            {
                MessageBox.Show(
                    $"导出成功！\nSTEP：{stepFile}\n截图：{pngFile}",
                    "完成");

                Process.Start("explorer.exe", outputDir);
            }
            else
            {
                MessageBox.Show(
                    $"导出未完全成功（STEP:{stepOk}，PNG:{pngOk}），错误码：{errors}",
                    "提示");
            }
        }
    }
}

