Imports WMPLib

Public Class Form1
    Private Sub 退出EToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 退出EToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub 打开OToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 打开OToolStripMenuItem.Click
        OpenFileDialog1.Filter = "媒体文件(*.mp3;*.wma;*.wav;*.mp4;*.avi;*.wmv;.asf;*.mov;*.mpeg;*.mpg;*.aac;*.m4a;*.mid;*.midi)|
                                  *.mp3;*.wma;*.wav;*.mp4;*.avi;*.wmv;.asf;*.mov;*.mpeg;*.mpg;*.aac;*.m4a;*.mid;*.midi|全部文件(*.*)|*.*"
        OpenFileDialog1.Title = "选择媒体文件"

        ' 显示对话框并检查用户是否选择了文件
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            ' 获取选择的文件路径
            Dim filePath As String = OpenFileDialog1.FileName
            ' 使用Windows媒体播放器播放文件
            AxWindowsMediaPlayer1.URL = filePath
        End If
    End Sub

    Private Sub ToolStripTextBox1_Click(sender As Object, e As EventArgs) Handles ToolStripTextBox1.Click
        AxWindowsMediaPlayer1.URL = ToolStripTextBox1.Text
    End Sub

    Private Sub 关于此程序AToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 关于此程序AToolStripMenuItem.Click
        Dim aboutText As String =
        $"应用程序名称: {Application.ProductName}" & vbCrLf &
        $"版本: {Application.ProductVersion}" & vbCrLf &
        $"版权所有 © {DateTime.Now.Year} 制作者:Wang Songlin Studio"

        MessageBox.Show(aboutText, "关于", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
