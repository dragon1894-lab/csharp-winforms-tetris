namespace tetris
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // 프로그램을 실행하면 게임 화면이 아니라 시작 화면을 먼저 보여준다.
            Application.Run(new Form1());
        }
    }
}
