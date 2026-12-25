using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleDisplayInfo
{
	public List<BotGameBattleDisplayCharInfo> CharInfos = new List<BotGameBattleDisplayCharInfo>();

	[CompilerGenerated]
	private int _0024fbA;

	[CompilerGenerated]
	private int _0024FbA;

	[CompilerGenerated]
	private int _0024gbA;

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024fbA;
		}
		[CompilerGenerated]
		set
		{
			_0024fbA = value;
		}
	}

	public int TotalBeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024FbA;
		}
		[CompilerGenerated]
		set
		{
			_0024FbA = value;
		}
	}

	public int TotalHeal
	{
		[CompilerGenerated]
		get
		{
			return _0024gbA;
		}
		[CompilerGenerated]
		set
		{
			_0024gbA = value;
		}
	}

	public static BotGameBattleDisplayInfo _0024WFb(BattleResultStatInfo p1, string p2)
	{
		if (p1 == null || string.IsNullOrEmpty(p2))
		{
			return null;
		}
		if (!p1.m_userId2FormationCharIds.TryGetValue(p2, out var value) || value == null || value.Count == 0)
		{
			return null;
		}
		Dictionary<int, BotGameBattleDisplayCharInfo> dictionary = new Dictionary<int, BotGameBattleDisplayCharInfo>();
		foreach (int item in value)
		{
			if (item <= 0 || dictionary.ContainsKey(item))
			{
				return null;
			}
			dictionary.Add(item, new BotGameBattleDisplayCharInfo
			{
				CharId = item
			});
		}
		if (p1.m_userId2BattleStatistics.TryGetValue(p2, out var value2) && value2 != null && value2.ChacterBattleStatisticsInfos != null)
		{
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value2.ChacterBattleStatisticsInfos)
			{
				if (chacterBattleStatisticsInfo != null)
				{
					int key = ((chacterBattleStatisticsInfo.MasterCharId > 0) ? chacterBattleStatisticsInfo.MasterCharId : chacterBattleStatisticsInfo.CharId);
					if (dictionary.TryGetValue(key, out var value3))
					{
						value3.Damage += chacterBattleStatisticsInfo.BossDamgage;
						value3.BeDamaged += chacterBattleStatisticsInfo.BeDamaged;
						value3.Heal += chacterBattleStatisticsInfo.Heal;
					}
				}
			}
		}
		BotGameBattleDisplayInfo botGameBattleDisplayInfo = new BotGameBattleDisplayInfo();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		foreach (int item2 in value)
		{
			BotGameBattleDisplayCharInfo botGameBattleDisplayCharInfo = dictionary.get_Item(item2);
			botGameBattleDisplayInfo.CharInfos.Add(botGameBattleDisplayCharInfo);
			num += botGameBattleDisplayCharInfo.Damage;
			num2 += botGameBattleDisplayCharInfo.BeDamaged;
			num3 += botGameBattleDisplayCharInfo.Heal;
		}
		if (num > int.MaxValue || num2 > int.MaxValue || num3 > int.MaxValue)
		{
			return null;
		}
		botGameBattleDisplayInfo.TotalDamage = (int)num;
		botGameBattleDisplayInfo.TotalBeDamaged = (int)num2;
		botGameBattleDisplayInfo.TotalHeal = (int)num3;
		return botGameBattleDisplayInfo;
	}

	public bool _0024xFb()
	{
		if (CharInfos == null || CharInfos.Count == 0)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		foreach (BotGameBattleDisplayCharInfo charInfo in CharInfos)
		{
			if (charInfo == null || charInfo.CharId <= 0 || !hashSet.Add(charInfo.CharId) || charInfo.Damage < 0 || charInfo.BeDamaged < 0 || charInfo.Heal < 0)
			{
				return false;
			}
			num += charInfo.Damage;
			num2 += charInfo.BeDamaged;
			num3 += charInfo.Heal;
		}
		if (TotalDamage == num && TotalBeDamaged == num2)
		{
			return TotalHeal == num3;
		}
		return false;
	}

	public BotGameBattleDisplayInfo _0024XFb()
	{
		BotGameBattleDisplayInfo botGameBattleDisplayInfo = new BotGameBattleDisplayInfo
		{
			TotalDamage = TotalDamage,
			TotalBeDamaged = TotalBeDamaged,
			TotalHeal = TotalHeal
		};
		if (CharInfos != null)
		{
			foreach (BotGameBattleDisplayCharInfo charInfo in CharInfos)
			{
				if (charInfo != null)
				{
					botGameBattleDisplayInfo.CharInfos.Add(charInfo._0024wFb());
				}
			}
		}
		return botGameBattleDisplayInfo;
	}
}
