using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Runtime;

public class RuntimeFsmUtility
{
	public static void SaveRecordData(List<NewFsmRecordData> list, string folderPath)
	{
		string text = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
		string text2 = "FsmRecord_" + text;
		string path = (string.IsNullOrEmpty(folderPath) ? Path.Combine(Application.dataPath, "../" + text2 + ".json") : (folderPath + "/" + text2 + ".json"));
		FsmRecordFile obj = new FsmRecordFile
		{
			records = list
		};
		File.WriteAllText(path, JsonUtility.ToJson(obj, prettyPrint: true));
	}
}
