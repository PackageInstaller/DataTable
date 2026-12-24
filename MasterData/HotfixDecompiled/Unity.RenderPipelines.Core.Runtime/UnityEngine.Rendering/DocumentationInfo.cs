namespace UnityEngine.Rendering
{
	public class DocumentationInfo
	{
		private const string fallbackVersion = "13.1";

		private const string url = "https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}";

		public static string version
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(887))
				{
					return WrappersManagerImpl.GetPatch(887).__Gen_Wrap_222();
				}
				return "13.1";
			}
		}

		[IDTag(0)]
		public static string GetPageLink(string packageName, string pageName)
		{
			if (WrappersManagerImpl.IsPatched(888))
			{
				return WrappersManagerImpl.GetPatch(888).__Gen_Wrap_158(packageName, pageName);
			}
			return string.Format("https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}", packageName, version, pageName, "");
		}

		[IDTag(1)]
		public static string GetPageLink(string packageName, string pageName, string pageHash)
		{
			if (WrappersManagerImpl.IsPatched(889))
			{
				return WrappersManagerImpl.GetPatch(889).__Gen_Wrap_296(packageName, pageName, pageHash);
			}
			return $"https://docs.unity3d.com/Packages/{packageName}@{version}/manual/{pageName}.html{pageHash}";
		}
	}
}
