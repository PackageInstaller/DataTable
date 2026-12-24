namespace GCloudSDKEditor.XCodeEditor
{
	public class XClass : IDisposable
	{
		private string filePath;

		public XClass(string fPath)
		{
			filePath = fPath;
			if (!File.Exists(filePath))
			{
				UnityEngine.Debug.LogError(filePath + "路径下文件不存在");
			}
		}

		public void WriteBelow(string below, string text)
		{
			StreamReader streamReader = new StreamReader(filePath);
			string text2 = streamReader.ReadToEnd();
			streamReader.Close();
			int num = text2.IndexOf(below);
			if (num == -1)
			{
				UnityEngine.Debug.LogError(filePath + "中没有找到标记" + below);
				return;
			}
			int num2 = text2.LastIndexOf("\n", num + below.Length);
			if (!text2.Substring(num2, text.Length + 2).Contains(text))
			{
				text2 = text2.Substring(0, num2) + "\n" + text + "\n" + text2.Substring(num2);
			}
			StreamWriter streamWriter = new StreamWriter(filePath);
			streamWriter.Write(text2);
			streamWriter.Close();
		}

		public void Replace(string below, string newText)
		{
			StreamReader streamReader = new StreamReader(filePath);
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			if (text.IndexOf(below) == -1)
			{
				UnityEngine.Debug.LogError(filePath + "中没有找到标记" + below);
				return;
			}
			text = text.Replace(below, newText);
			StreamWriter streamWriter = new StreamWriter(filePath);
			streamWriter.Write(text);
			streamWriter.Close();
		}

		public bool isExist(string targetText)
		{
			StreamReader streamReader = new StreamReader(filePath);
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			if (text.IndexOf(targetText) == -1)
			{
				UnityEngine.Debug.Log(filePath + "中没有找到标记" + targetText);
				return false;
			}
			UnityEngine.Debug.Log(filePath + "中找到标记" + targetText);
			return true;
		}

		public void Dispose()
		{
		}
	}
}
