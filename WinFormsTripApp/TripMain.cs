using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsTripApp
{
    public partial class TripMain : Form
    {
        public TripMain()
        {
            // 폼 구성 요소 초기화
            InitializeComponent();


            //================================================================================//
            //=============================== 프로그램 창 설정 ===============================//

            // 시작 위치 설정 - 화면 중앙
            this.StartPosition = FormStartPosition.CenterScreen;

            // 앱 크기 설정 - system.drawing을 사용해 Size 구조체로 지정, 세로형 키오스크 형태로 지정
            this.Size = new Size(540, 960);

            // 폼 테두리 스타일 설정 - FormBorderStyle 열거형 사용
            this.FormBorderStyle = FormBorderStyle.None;

            // 배경색 설정 - Color 구조체 사용, rgb값을 사용
            this.BackColor = Color.FromArgb(200, 240, 200);
        }
    }
}
