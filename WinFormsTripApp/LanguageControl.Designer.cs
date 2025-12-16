using System;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsTripApp
{
    partial class LanguageControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            btn_kor = new Button();
            btn_eng = new Button();
            SuspendLayout();
            // 
            // btn_kor
            // 
            btn_kor.Location = new Point(103, 316);
            btn_kor.Name = "btn_kor";
            btn_kor.Size = new Size(134, 84);
            btn_kor.TabIndex = 0;
            btn_kor.Text = "한국어";
            btn_kor.UseVisualStyleBackColor = true;
            btn_kor.Click += btn_kor_Click;
            // 
            // btn_eng
            // 
            btn_eng.Location = new Point(294, 316);
            btn_eng.Name = "btn_eng";
            btn_eng.Size = new Size(134, 84);
            btn_eng.TabIndex = 0;
            btn_eng.Text = "English";
            btn_eng.UseVisualStyleBackColor = true;
            btn_eng.Click += btn_eng_Click;
            // 
            // LanguageControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_eng);
            Controls.Add(btn_kor);
            Name = "LanguageControl";
            Size = new Size(540, 960);
            ResumeLayout(false);
        }

        #endregion

        private Button btn_kor;
        private Button btn_eng;
    }
}
