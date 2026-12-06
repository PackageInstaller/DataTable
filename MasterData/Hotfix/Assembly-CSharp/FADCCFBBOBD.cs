using System.IO;
using UnityEngine;

public static class FADCCFBBOBD
{
	public static string BELCOBHJFPH => Application.dataPath;

	public static string AGGMNHMNGEO
	{
		get
		{
			string text = Application.dataPath + "/Resources";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
	}

	public static string NNLBIPCGPIF => Application.persistentDataPath;
}
