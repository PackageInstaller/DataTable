namespace Patch
{
	[Serializable]
	public class AppConfig
	{
		public string AndroidSourceVersion { get; set; }

		public string iOSSourceVersion { get; set; }

		public string StandaloneSourceVersion { get; set; }

		public long UpdateSize { get; set; }

		public AppConfig()
		{
			StandaloneSourceVersion = (iOSSourceVersion = (AndroidSourceVersion = GetDefaultResVersion()));
			UpdateSize = 314572800L;
		}

		public string GetDefaultResVersion()
		{
			if (WrappersManagerImpl.IsPatched(893))
			{
				return WrappersManagerImpl.GetPatch(893).__Gen_Wrap_8(this);
			}
			try
			{
				string[] array = VersionManager.AppVersion.Split('.');
				string text = ((array.Length != 0) ? array[0] : "0");
				string text2 = ((array.Length > 1) ? array[1] : "0");
				int num = ((array.Length > 2 && int.TryParse(array[2], out var result)) ? result : 0);
				return string.Format("{0}.{1}.{2}.{3}", text, text2, num + 1, "0");
			}
			catch (Exception)
			{
				return "0.0.0.1";
			}
		}
	}
}
