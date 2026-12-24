public class LogTrackSetting
{
	public string logTrackClass = "FSPDebuger";

	public string logTrackMacro = "KHDebug";

	public string[] excludeFiles = new string[1] { "Runtime/Utils/KHDebug.cs" };

	public string[] externalFiles = new string[0];

	public bool loaded { get; private set; }

	public string baseDir { get; private set; }

	public void Load(string baseDir, string filename)
	{
		if (!baseDir.EndsWith("/") && !baseDir.EndsWith("\\"))
		{
			baseDir += "/";
		}
		loaded = true;
		this.baseDir = baseDir;
		if (!File.Exists(baseDir + filename))
		{
			return;
		}
		string[] array = File.ReadAllLines(baseDir + filename);
		logTrackClass = array[0];
		logTrackMacro = array[1];
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = null;
		for (int i = 2; i < array.Length; i++)
		{
			string text = array[i];
			if (text == "ExcludeList:")
			{
				list3 = list;
			}
			else if (text == "ExternalList:")
			{
				list3 = list2;
			}
			else
			{
				list3?.Add(text);
			}
		}
		excludeFiles = list.ToArray();
		externalFiles = list2.ToArray();
	}
}
