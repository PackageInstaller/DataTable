using System.Collections.Generic;
using System.Globalization;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldUnitWorldPointListComponent : AzurUnitComponent
{
	private readonly Dictionary<string, List<Vector3>> m_PointListDict = new Dictionary<string, List<Vector3>>();

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_PointListDict.Clear();
	}

	public void ParseAndAdd(string rawValue)
	{
		string[] array = rawValue.Split(":", 2);
		if (array.Length != 2 || string.IsNullOrEmpty(array[0]))
		{
			MJLog.LogError("WorldUnitWorldPointListComponent | ParseAndAdd | 无效参数: {0}", rawValue, ELogModule.WorldItem);
			return;
		}
		string key = array[0];
		List<Vector3> list = new List<Vector3>();
		if (!string.IsNullOrEmpty(array[1]))
		{
			string[] array2 = array[1].Split(";");
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(",");
				if (array3.Length != 3 || !TryParseFloat(array3[0], out var result) || !TryParseFloat(array3[1], out var result2) || !TryParseFloat(array3[2], out var result3))
				{
					MJLog.LogError("WorldUnitWorldPointListComponent | ParseAndAdd | 无效坐标: {0}", array2[i], ELogModule.WorldItem);
				}
				else
				{
					list.Add(new Vector3(result, result2, result3));
				}
			}
		}
		m_PointListDict.set_Item(key, list);
	}

	public List<Vector3> GetPointList(string listName)
	{
		if (m_PointListDict.TryGetValue(listName, out var value))
		{
			return value;
		}
		return null;
	}

	public Vector3? GetPoint(string listName, int index)
	{
		if (!m_PointListDict.TryGetValue(listName, out var value))
		{
			return null;
		}
		if (index < 0 || index >= value.Count)
		{
			return null;
		}
		return value.get_Item(index);
	}

	private static bool TryParseFloat(string value, out float result)
	{
		if (!float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
		{
			return float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out result);
		}
		return true;
	}
}
