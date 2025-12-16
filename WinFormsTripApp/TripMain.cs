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

            // 시작 위치 설정 - 화면 중앙
            this.StartPosition = FormStartPosition.CenterScreen;

            // 앱 크기 설정 - system.drawing을 사용해 Size 구조체로 지정, 세로형 키오스크 형태로 지정
            this.Size = new Size(540, 960);

            // 폼 테두리 스타일 설정 - FormBorderStyle 열거형 사용, 테두리 없음으로 설정
            this.FormBorderStyle = FormBorderStyle.None;

            // 배경색 설정 - Color 구조체 사용, rgb값을 사용
            this.BackColor = Color.FromArgb(200, 240, 200);
        }


        // 크기 조절이 불가한 테두리를 만들기 위한 오버라이드 메서드
        // OnPaint를 오버라이드해 사용해야 화면이 갱신될 때마다 테두리가 그려짐
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 테두리 색상
            Color borderColor = Color.DarkGreen;
            
            // 테두리 두께
            int borderThickness = 2;

            // 테두리를 그리기 위한 펜 생성
            using (Pen borderPen = new Pen(borderColor, borderThickness))
            {
                // 잘림 방지를 위해 펜의 위치를 안쪽으로 조정
                borderPen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                // 화면 전체 크기에 맞는 사각형 테두리 그리기
                e.Graphics.DrawRectangle(borderPen, this.ClientRectangle);
            }
        }
    }
}
