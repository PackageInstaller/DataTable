using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Scenario;

public class TravelEventSnapshot
{
	public int Stamina;

	public int MoodLevel;

	public int Currency;

	public int Debt;

	public readonly Dictionary<int, int> Attrs = new Dictionary<int, int>();

	public readonly List<int> BuffList = new List<int>();

	public readonly Dictionary<int, AssistSnapshot> Assists = new Dictionary<int, AssistSnapshot>();

	public float CaptureTime;

	public bool HasAttrChangeAfter;

	public void CaptureFrom(RuntimeData data)
	{
		Stamina = data.Stamina;
		MoodLevel = data.MoodLevel;
		Currency = data.Currency;
		Debt = data.GetTotalLiability();
		Attrs.Clear();
		foreach (KeyValuePair<int, int> item in data.attributeValue)
		{
			Attrs.set_Item(item.Key, item.Value);
		}
		BuffList.Clear();
		for (int i = 0; i < data.statusBuffList.Count; i++)
		{
			BuffList.Add(data.statusBuffList.get_Item(i));
		}
		Assists.Clear();
		foreach (KeyValuePair<int, CulAssistCharData> assistCharDatum in data.assistCharData)
		{
			Assists.set_Item(assistCharDatum.Key, new AssistSnapshot
			{
				id = assistCharDatum.Value.id,
				level = assistCharDatum.Value.level,
				value = assistCharDatum.Value.value
			});
		}
		CaptureTime = Time.realtimeSinceStartup;
		HasAttrChangeAfter = false;
	}

	public void Clear()
	{
		Stamina = 0;
		MoodLevel = 0;
		Currency = 0;
		Debt = 0;
		Attrs.Clear();
		BuffList.Clear();
		Assists.Clear();
		CaptureTime = 0f;
		HasAttrChangeAfter = false;
	}
}
