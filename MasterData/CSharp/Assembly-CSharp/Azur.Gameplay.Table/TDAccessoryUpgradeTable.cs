using System.Collections.Generic;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDAccessoryUpgradeTable : TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>
{
	private Dictionary<int, Dictionary<int, int>> m_starUpMaterialRequirements;

	private Dictionary<int, int> m_maxStarUpGrades;

	private static uint s_starUpRequirementsVersion;

	internal static uint StarUpRequirementsVersion
	{
		get
		{
			TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().EnsureDataParsed();
			return s_starUpRequirementsVersion;
		}
	}

	protected override string tableName => "accessory_upgrade";

	protected override string fingerprint => "7cf0e8d867a4023c5ff945612760dd62";

	protected override void Parse(IDataStreamReader dataR)
	{
		base.Parse(dataR);
		m_starUpMaterialRequirements = null;
		m_maxStarUpGrades = null;
		s_starUpRequirementsVersion++;
	}

	private void EnsureStarUpMaterialRequirements()
	{
		EnsureDataParsed();
		if (m_starUpMaterialRequirements != null)
		{
			return;
		}
		m_starUpMaterialRequirements = new Dictionary<int, Dictionary<int, int>>(4);
		m_maxStarUpGrades = new Dictionary<int, int>(4);
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDAccessoryUpgrade value = tableEnumerator.Current.Value;
			int rarity = value.rarity;
			int grade = value.grade;
			if (!m_starUpMaterialRequirements.TryGetValue(rarity, out var value2))
			{
				value2 = new Dictionary<int, int>(4);
				m_starUpMaterialRequirements.Add(rarity, value2);
			}
			if (!value2.ContainsKey(grade))
			{
				value2.Add(grade, (value.id != 0) ? value.count : 0);
			}
			m_maxStarUpGrades.set_Item(rarity, grade);
		}
	}

	public static bool TryGetStarUpMaterialRequirement(int rarity, int nextGrade, out int count)
	{
		TDAccessoryUpgradeTable instance = TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance();
		instance.EnsureStarUpMaterialRequirements();
		count = 0;
		if (instance.m_maxStarUpGrades.TryGetValue(rarity, out var value) && nextGrade - 1 < value && instance.m_starUpMaterialRequirements.TryGetValue(rarity, out var value2) && value2.TryGetValue(nextGrade, out count))
		{
			return count > 0;
		}
		return false;
	}

	public static List<TDAccessoryUpgrade> GetTplsByRarity(int rarity)
	{
		List<TDAccessoryUpgrade> list = new List<TDAccessoryUpgrade>();
		foreach (KeyValuePair<int, TDAccessoryUpgrade> item in TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance())
		{
			TDAccessoryUpgrade value = item.Value;
			if (value.rarity == rarity)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected override TDAccessoryUpgrade OnGenData(TDAccessoryUpgrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "Id", 0 },
			{ "rarity", 1 },
			{ "grade", 2 },
			{ "count", 3 },
			{ "cost", 4 }
		};
	}
}
