namespace FrameSync.Utils
{
	public class PathUtils
	{
		public static string streamingAssetsPath = "";

		public static string dataPath = "";

		public static string platformName = "";

		public static readonly string[] PathHeadDefine = new string[5] { "jar://", "jar:file:///", "file:///", "http://", "https://" };

		public static bool IsSureDir(string path)
		{
			int num = path.LastIndexOf("/");
			if (num >= 0)
			{
				return true;
			}
			num = path.LastIndexOf("\\");
			if (num >= 0)
			{
				return true;
			}
			return false;
		}

		public static bool IsFullPath(string path)
		{
			int num = path.IndexOf(":/");
			if (num >= 0)
			{
				return true;
			}
			num = path.IndexOf(":\\");
			if (num >= 0)
			{
				return true;
			}
			return false;
		}

		public static string GetFileName(string path)
		{
			string parent = "";
			string child = "";
			SplitPath(path, ref parent, ref child, bSplitExt: true);
			return child;
		}

		public static string GetParentDir(string path)
		{
			string parent = "";
			string child = "";
			SplitPath(path, ref parent, ref child, bSplitExt: true);
			return parent;
		}

		public static string SplitPath(string path, ref string parent, ref string child, bool bSplitExt = false)
		{
			string ext = "";
			string result = SplitPath(path, ref parent, ref child, ref ext);
			if (bSplitExt)
			{
				return result;
			}
			if (!string.IsNullOrEmpty(ext))
			{
				child = child + "." + ext;
			}
			return result;
		}

		public static string SplitPath(string path, ref string parent, ref string child, ref string ext)
		{
			string pathHead = GetPathHead(path);
			int val = path.LastIndexOf("/");
			int val2 = path.LastIndexOf("\\");
			val = Math.Max(val, val2);
			if (val == pathHead.Length - 1)
			{
				parent = "";
				child = path;
			}
			else
			{
				parent = path.Substring(0, val);
				child = path.Substring(val + 1);
			}
			val = child.LastIndexOf(".");
			if (val >= 0)
			{
				ext = child.Substring(val + 1);
				child = child.Substring(0, val);
			}
			return pathHead;
		}

		public static string GetPathHead(string path)
		{
			for (int i = 0; i < PathHeadDefine.Length; i++)
			{
				if (path.StartsWith(PathHeadDefine[i]))
				{
					return PathHeadDefine[i];
				}
			}
			return "";
		}
	}
}
