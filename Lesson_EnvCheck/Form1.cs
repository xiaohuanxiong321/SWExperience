using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// 引入 SolidWorks 互操作命名空间
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;


namespace Lesson01_EnvCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 检查 swconst.dll：读取零件文档类型枚举
            int partType = (int)swDocumentTypes_e.swDocPART;

            // 检查当前程序是否以 64 位进程运行
            string bitMode = System.Environment.Is64BitProcess
                ? "64 位（正常）"
                : "32 位（请检查 Prefer 32-bit 设置）";

            // 检查核心 Interop 类型是否能够被识别
            string coreTypeName = typeof(ISldWorks).FullName;

            string msg =
                $"环境自检通过！\n\n" +
                $"零件文档枚举值：{partType}\n" +
                $"当前进程位数：{bitMode}\n" +
                $"核心接口类型：{coreTypeName}";

            MessageBox.Show(
                msg,
                "SW 二开环境检查",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }
    }
}
