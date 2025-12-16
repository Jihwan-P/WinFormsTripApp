namespace WinFormsTripApp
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
            Application.Run(new TripMain());
        }
    }
}

// 해당 코드는 C# Windows Forms 애플리케이션의 진입점 역할을 하는 Program.cs 파일입니다.
// TripMain 폼을 실행하기 위한 코드로 수정하지 않고 유지되어야 합니다.