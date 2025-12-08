//using System;
//using System.Windows.Forms;
//using CosmeticApp.Bootstrap;
//using CosmeticApp.Presenter;
//using CosmeticApp.Shared;

//namespace CosmeticApp.WinForms
//{
//    internal static class Program
//    {
//        [STAThread]
//        static void Main()
//        {
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);

//            string selectedRepository = ShowRepositorySelection();

//            var mainForm = new MainForm();

//            // Просто создаем презентер - он автоматически свяжется с формой
//            ApplicationRunner.CreatePresenter(mainForm, selectedRepository);

//            Application.Run(mainForm);
//        }

//        private static string ShowRepositorySelection()
//        {
//            using (var form = new RepositorySelectionForm())
//            {
//                return form.ShowDialog() == DialogResult.OK ? form.SelectedRepository : "EntityFramework";
//            }
//        }
//    }
//}