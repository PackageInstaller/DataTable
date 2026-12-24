namespace FrameSync.Utils
{
	public class UrlUtils
	{
		public const string TAG = "UrlUtils";

		public static readonly string[] UrlHeadDefine = new string[2] { "http://", "https://" };

		public static void SplitUrl(string url, out string head, out string host, out string port, out string path)
		{
			int num = url.IndexOf("://");
			if (num >= 0)
			{
				head = url.Substring(0, num + 3);
				url = url.Substring(num + 3);
			}
			else
			{
				head = "";
			}
			num = url.IndexOf("/");
			if (num >= 0)
			{
				host = url.Substring(0, num);
				path = url.Substring(num);
			}
			else
			{
				host = url;
				path = "";
			}
			num = host.LastIndexOf(":");
			if (num >= 0)
			{
				port = host.Substring(num + 1);
				host = host.Substring(0, num);
			}
			else
			{
				port = "";
			}
			Debuger.Log("URLUtils", "SplitUrl() head=" + head + ", host=" + host + ", port=" + port + ", path=" + path);
		}
	}
}
