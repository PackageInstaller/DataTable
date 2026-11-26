using System.Collections.Generic;
using System.IO;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.AssetLoadTest;

public class AssetsCollector
{
	private string m_PresetFilePath;

	private List<string> m_PathList = new List<string>();

	public AssetsCollector(string presetFileName)
	{
		m_PresetFilePath = FileHelper.GetRawFilePath("Program/GM/LoadTestPreset/" + presetFileName + ".bytes");
	}

	public void CollectPath()
	{
		m_PathList.Clear();
		if (string.IsNullOrEmpty(m_PresetFilePath))
		{
			return;
		}
		using StreamReader streamReader = new StreamReader(m_PresetFilePath);
		while (!streamReader.EndOfStream)
		{
			string text = streamReader.ReadLine();
			if (string.IsNullOrEmpty(text) || text.StartsWith("//"))
			{
				continue;
			}
			string[] array = text.Split(',');
			if (array.Length > 1)
			{
				LoadTestConst.AssetsType assetsType = ConvertName2AssetType(array[0]);
				if (assetsType != LoadTestConst.AssetsType.None)
				{
					string folder = array[1];
					LoadTestUtil.FindAssets(ref m_PathList, assetsType, folder, recursive: true);
				}
			}
			else
			{
				m_PathList.Add(array[0].Trim());
			}
		}
	}

	public List<string> GetAssetPathList()
	{
		return m_PathList;
	}

	public LoadTestConst.AssetsType ConvertName2AssetType(string typeName)
	{
		return typeName switch
		{
			"Prefab" => LoadTestConst.AssetsType.Prefab, 
			"ScriptObj" => LoadTestConst.AssetsType.ScriptObj, 
			"Timeline" => LoadTestConst.AssetsType.Timeline, 
			_ => LoadTestConst.AssetsType.None, 
		};
	}
}
