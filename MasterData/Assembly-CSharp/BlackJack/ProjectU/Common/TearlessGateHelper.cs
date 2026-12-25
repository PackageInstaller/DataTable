using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class TearlessGateHelper
{
	private static List<Func<int, int, IEnumerable<int>>> _0024IuA = new List<Func<int, int, IEnumerable<int>>>
	{
		(int p1, int p2) => Enumerable.Range(0, p2),
		(int p1, int p2) => Enumerable.Range((p1 - 1) * p2, p2),
		(int p1, int p2) => from num in Enumerable.Range(0, p1)
			select num * p2,
		(int p1, int p2) => from num in Enumerable.Range(0, p1)
			select num * p2 + p2 - 1,
		(int p1, int p2) => _0024onb(p1, p2).Concat(_0024Onb(p1, p2)).Concat(_0024pnb(p1, p2)).Concat(_0024Pnb(p1, p2))
	};

	private static Dictionary<TearlessGateEventType, TearlessGateGridType> _0024juA = new Dictionary<TearlessGateEventType, TearlessGateGridType>
	{
		{
			TearlessGateEventType.TearlessGateEventType_Invalid,
			TearlessGateGridType.Empty
		},
		{
			TearlessGateEventType.TearlessGateEventType_StartPoint,
			TearlessGateGridType.StartPoint
		},
		{
			TearlessGateEventType.TearlessGateEventType_Destination,
			TearlessGateGridType.Destination
		},
		{
			TearlessGateEventType.TearlessGateEventType_Drop,
			TearlessGateGridType.Drop
		},
		{
			TearlessGateEventType.TearlessGateEventType_Dialog,
			TearlessGateGridType.Dialog
		},
		{
			TearlessGateEventType.TearlessGateEventType_Shop,
			TearlessGateGridType.Shop
		},
		{
			TearlessGateEventType.TearlessGateEventType_Choose,
			TearlessGateGridType.Choose
		},
		{
			TearlessGateEventType.TearlessGateEventType_Battle,
			TearlessGateGridType.Battle
		},
		{
			TearlessGateEventType.TearlessGateEventType_Chain,
			TearlessGateGridType.Empty
		},
		{
			TearlessGateEventType.TearlessGateEventType_Cost,
			TearlessGateGridType.Cost
		},
		{
			TearlessGateEventType.TearlessGateEventType_ReviveCharacter,
			TearlessGateGridType.ReviveCharacter
		},
		{
			TearlessGateEventType.TearlessGateEventType_ChangeFatigue,
			TearlessGateGridType.ChangeFatigue
		},
		{
			TearlessGateEventType.TearlessGateEventType_Placeholder,
			TearlessGateGridType.Empty
		},
		{
			TearlessGateEventType.TearlessGateEventType_KillMonster,
			TearlessGateGridType.KillMonster
		},
		{
			TearlessGateEventType.TearlessGateEventType_EnterHiddenLevel,
			TearlessGateGridType.EnterHiddenLevel
		},
		{
			TearlessGateEventType.TearlessGateEventType_ExitHiddenLevel,
			TearlessGateGridType.ExitHiddenLevel
		},
		{
			TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy,
			TearlessGateGridType.ChangeFabaoEnergy
		},
		{
			TearlessGateEventType.TearlessGateEventType_ChangeItemRarity,
			TearlessGateGridType.ChangeItemRarity
		},
		{
			TearlessGateEventType.TearlessGateEventType_AttachBuf,
			TearlessGateGridType.AttachBuf
		},
		{
			TearlessGateEventType.TearlessGateEventType_RevealGrid,
			TearlessGateGridType.RevealGrid
		},
		{
			TearlessGateEventType.TearlessGateEventType_PerfectExploration,
			TearlessGateGridType.Empty
		},
		{
			TearlessGateEventType.TearlessGateEventType_PlaceEvent,
			TearlessGateGridType.PlaceEvent
		},
		{
			TearlessGateEventType.TearlessGateEventType_Block,
			TearlessGateGridType.Block
		}
	};

	public static int _0024knb(int p1, int p2)
	{
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p1);
		if (configDataTearlessGateGameInfo == null || configDataTearlessGateGameInfo.EnergyCostList.Count == 0 || p2 < 0)
		{
			return 0;
		}
		p2 = Math.Min(configDataTearlessGateGameInfo.EnergyCostList.Count - 1, p2);
		return configDataTearlessGateGameInfo.EnergyCostList.get_Item(p2);
	}

	public static int _0024Knb(int p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1);
		if (configDataTearlessGateEventInfo == null)
		{
			return -1;
		}
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateEventInfo.NextEventId);
		if (configDataTearlessGateEventInfo2 == null || !configDataTearlessGateEventInfo2.IsAutoComplete)
		{
			return -1;
		}
		return configDataTearlessGateEventInfo2.ID;
	}

	public static int _0024lnb(int p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1);
		if (configDataTearlessGateEventInfo == null)
		{
			return -1;
		}
		do
		{
			configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateEventInfo.NextEventId);
		}
		while (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.IsAutoComplete);
		return configDataTearlessGateEventInfo?.ID ?? (-1);
	}

	public static bool _0024Lnb(TearlessGateGridType p1)
	{
		if (p1 != TearlessGateGridType.Invalid && p1 != TearlessGateGridType.Empty && p1 != TearlessGateGridType.Block && p1 != TearlessGateGridType.StartPoint && p1 != TearlessGateGridType.Shop && p1 != TearlessGateGridType.EnterHiddenLevel)
		{
			return p1 != TearlessGateGridType.ExitHiddenLevel;
		}
		return false;
	}

	public static Grid2D _0024mnb(int p1, int p2)
	{
		return new Grid2D(p1 / p2, p1 % p2);
	}

	public static int _0024Mnb(Grid2D p1, int p2)
	{
		return p1.X * p2 + p1.Y;
	}

	public static TearlessGateGridInfo _0024nnb(Grid2D p1)
	{
		return new TearlessGateGridInfo
		{
			Pos = p1,
			EventId = -1,
			GridType = TearlessGateGridType.Empty
		};
	}

	public static Func<int, int, IEnumerable<int>> _0024Nnb(int p1)
	{
		return _0024IuA.get_Item(p1 - 1);
	}

	private static IEnumerable<int> _0024onb(int p1, int p2)
	{
		return Enumerable.Range(0, p2);
	}

	private static IEnumerable<int> _0024Onb(int p1, int p2)
	{
		return Enumerable.Range((p1 - 1) * p2, p2);
	}

	private static IEnumerable<int> _0024pnb(int p1, int p2)
	{
		return from num in Enumerable.Range(0, p1)
			select num * p2;
	}

	private static IEnumerable<int> _0024Pnb(int p1, int p2)
	{
		return from num in Enumerable.Range(0, p1)
			select num * p2 + p2 - 1;
	}

	private static IEnumerable<int> _0024qnb(int p1, int p2)
	{
		return _0024onb(p1, p2).Concat(_0024Onb(p1, p2)).Concat(_0024pnb(p1, p2)).Concat(_0024Pnb(p1, p2));
	}

	public static TearlessGateGridType _0024Qnb(TearlessGateEventType p1)
	{
		if (!_0024juA.TryGetValue(p1, out var value))
		{
			DebugUtility._0024WDb("TearlessGateConst.GetGridType invalid eventType={0}", p1);
			return TearlessGateGridType.Empty;
		}
		return value;
	}

	public static bool _0024rnb(int p1, TearlessGateDamageResultFlag p2)
	{
		return ((uint)p1 & (uint)p2) != 0;
	}

	public static TearlessGateDamageViewInfo _0024Rnb(TearlessGateDamageInfo p1, TearlessGateBattleGridInfo p2)
	{
		return new TearlessGateDamageViewInfo
		{
			Damage = p1,
			CurrHp = p2.Hp,
			MaxHp = p2.MaxHp
		};
	}

	public static TearlessGateHealViewInfo _0024snb(TearlessGateHealInfo p1, TearlessGateBattleGridInfo p2)
	{
		return new TearlessGateHealViewInfo
		{
			HealInfo = p1,
			Hp = p2.Hp,
			MaxHp = p2.MaxHp
		};
	}

	public static Dictionary<int, int> _0024Snb(int p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataTearlessGateEventGroupInfo configDataTearlessGateEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventGroupInfo(p1);
		if (configDataTearlessGateEventGroupInfo == null)
		{
			return dictionary;
		}
		foreach (EventRandomInfo eventRandomInfo in configDataTearlessGateEventGroupInfo.EventRandomInfoList)
		{
			if (eventRandomInfo.RandType == TearlessGateEventRandomType.TearlessGateEventRandomType_Single)
			{
				if (!dictionary.ContainsKey(eventRandomInfo.Id))
				{
					dictionary.set_Item(eventRandomInfo.Id, 1);
				}
				else
				{
					dictionary.get_Item(eventRandomInfo.Id)++;
				}
			}
			else
			{
				if (eventRandomInfo.RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Group)
				{
					continue;
				}
				ConfigDataTearlessGateEventGroupInfo configDataTearlessGateEventGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventGroupInfo(eventRandomInfo.Id);
				if (configDataTearlessGateEventGroupInfo2 == null)
				{
					continue;
				}
				foreach (EventRandomInfo eventRandomInfo2 in configDataTearlessGateEventGroupInfo2.EventRandomInfoList)
				{
					if (!dictionary.ContainsKey(eventRandomInfo2.Id))
					{
						dictionary.set_Item(eventRandomInfo2.Id, 1);
					}
					else
					{
						dictionary.get_Item(eventRandomInfo2.Id)++;
					}
				}
			}
		}
		return dictionary;
	}
}
