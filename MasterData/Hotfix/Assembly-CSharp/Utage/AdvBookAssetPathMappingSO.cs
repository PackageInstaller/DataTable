using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

namespace Utage;

public class AdvBookAssetPathMappingSO : ScriptableObject
{
	[Serializable]
	public class SerializableDictionary : Dictionary<string, string>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<string> keys = new List<string>();

		[SerializeField]
		private List<string> values = new List<string>();

		public void OnBeforeSerialize()
		{
			keys.Clear();
			values.Clear();
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				keys.Add(current.Key);
				values.Add(current.Value);
			}
		}

		public void OnAfterDeserialize()
		{
			Clear();
			for (int i = 0; i < keys.Count; i++)
			{
				base.set_Item(keys.get_Item(i), values.get_Item(i));
			}
		}
	}

	[JDIMOFDFJIA]
	public List<string> Path = new List<string>();

	[SerializeField]
	private SerializableDictionary m_PlotId2PathIndexDict = new SerializableDictionary();

	public void AddMapping(string plotId, int pathIndex)
	{
		((Dictionary<string, string>)m_PlotId2PathIndexDict).set_Item(plotId, pathIndex.ToString());
	}

	public string GetPlotPath(string plotId)
	{
		if (m_PlotId2PathIndexDict.TryGetValue(plotId, out var value) && int.TryParse(value, out var result) && result < Path.Count)
		{
			string text = Path.get_Item(result);
			return "Assets/Utage/BuildResources/" + text + "/" + plotId + ".book.asset";
		}
		LoggerHelper.Error("PlotId " + plotId + " not found in mapping file");
		return string.Empty;
	}
}
