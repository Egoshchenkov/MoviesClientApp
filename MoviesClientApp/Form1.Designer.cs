namespace MoviesClientApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            moviesGrid = new DataGridView();
            btnLoad = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnPut = new Button();
            label1 = new Label();
            textId = new TextBox();
            textTitle = new TextBox();
            label2 = new Label();
            textDirector = new TextBox();
            label3 = new Label();
            textReleaseYear = new TextBox();
            label4 = new Label();
            textGenre = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)moviesGrid).BeginInit();
            SuspendLayout();
            // 
            // moviesGrid
            // 
            moviesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            moviesGrid.Location = new Point(36, 21);
            moviesGrid.Name = "moviesGrid";
            moviesGrid.RowHeadersWidth = 51;
            moviesGrid.Size = new Size(933, 188);
            moviesGrid.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(264, 246);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(388, 246);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(509, 246);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnPut
            // 
            btnPut.Location = new Point(631, 246);
            btnPut.Name = "btnPut";
            btnPut.Size = new Size(94, 29);
            btnPut.TabIndex = 4;
            btnPut.Text = "Put";
            btnPut.UseVisualStyleBackColor = true;
            btnPut.Click += btnPut_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1067, 50);
            label1.Name = "label1";
            label1.Size = new Size(22, 20);
            label1.TabIndex = 5;
            label1.Text = "Id";
            // 
            // textId
            // 
            textId.Location = new Point(1172, 43);
            textId.Name = "textId";
            textId.Size = new Size(125, 27);
            textId.TabIndex = 6;
            // 
            // textTitle
            // 
            textTitle.Location = new Point(1172, 91);
            textTitle.Name = "textTitle";
            textTitle.Size = new Size(125, 27);
            textTitle.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1067, 98);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 7;
            label2.Text = "TItle";
            // 
            // textDirector
            // 
            textDirector.Location = new Point(1172, 143);
            textDirector.Name = "textDirector";
            textDirector.Size = new Size(125, 27);
            textDirector.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1067, 150);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 9;
            label3.Text = "Director";
            // 
            // textReleaseYear
            // 
            textReleaseYear.Location = new Point(1172, 198);
            textReleaseYear.Name = "textReleaseYear";
            textReleaseYear.Size = new Size(125, 27);
            textReleaseYear.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1067, 205);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 11;
            label4.Text = "ReleaseYear";
            // 
            // textGenre
            // 
            textGenre.Location = new Point(1172, 248);
            textGenre.Name = "textGenre";
            textGenre.Size = new Size(125, 27);
            textGenre.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1067, 255);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 13;
            label5.Text = "Genre";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1437, 450);
            Controls.Add(textGenre);
            Controls.Add(label5);
            Controls.Add(textReleaseYear);
            Controls.Add(label4);
            Controls.Add(textDirector);
            Controls.Add(label3);
            Controls.Add(textTitle);
            Controls.Add(label2);
            Controls.Add(textId);
            Controls.Add(label1);
            Controls.Add(btnPut);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(moviesGrid);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)moviesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView moviesGrid;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnPut;
        private Label label1;
        private TextBox textId;
        private TextBox textTitle;
        private Label label2;
        private TextBox textDirector;
        private Label label3;
        private TextBox textReleaseYear;
        private Label label4;
        private TextBox textGenre;
        private Label label5;
    }
}
