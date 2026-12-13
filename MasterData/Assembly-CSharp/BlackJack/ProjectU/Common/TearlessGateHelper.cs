using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class TearlessGateHelper
{
	private static List<Func<int, int, IEnumerable<int>>> _0024PTA = new List<Func<int, int, IEnumerable<int>>>
	{
		(int num, int count) => Enumerable.Range(0, count),
		(int num, int num2) => Enumerable.Range((num - 1) * num2, num2),
		(int count, int num) => from num2 in Enumerable.Range(0, count)
			select num2 * num,
		(int count, int num) => from num2 in Enumerable.Range(0, count)
			select num2 * num + num - 1,
		(int num, int num2) => _0024iMb(num, num2).Concat(_0024IMb(num, num2)).Concat(_0024jMb(num, num2)).Concat(_0024JMb(num, num2))
	};

	private static Dictionary<TearlessGateEventType, TearlessGateGridType> _0024qTA = new Dictionary<TearlessGateEventType, TearlessGateGridType>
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

	public static int _0024eMb(int _1, int _1)
	{
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(_1);
		if (configDataTearlessGateGameInfo == null || configDataTearlessGateGameInfo.EnergyCostList.Count == 0 || _1 < 0)
		{
			return 0;
		}
		_1 = Math.Min(configDataTearlessGateGameInfo.EnergyCostList.Count - 1, _1);
		return configDataTearlessGateGameInfo.EnergyCostList.get_Item(_1);
	}

	public static int _0024EMb(int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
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

	public static int _0024fMb(int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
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

	public static bool _0024FMb(TearlessGateGridType _1)
	{
		if (_1 != TearlessGateGridType.Invalid && _1 != TearlessGateGridType.Empty && _1 != TearlessGateGridType.Block && _1 != TearlessGateGridType.StartPoint && _1 != TearlessGateGridType.Shop && _1 != TearlessGateGridType.EnterHiddenLevel)
		{
			return _1 != TearlessGateGridType.ExitHiddenLevel;
		}
		return false;
	}

	public static Grid2D _0024gMb(int _1, int _1)
	{
		return new Grid2D(_1 / _1, _1 % _1);
	}

	public static int _0024GMb(Grid2D _1, int _1)
	{
		return _1.X * _1 + _1.Y;
	}

	public static TearlessGateGridInfo _0024hMb(Grid2D _1)
	{
		return new TearlessGateGridInfo
		{
			Pos = _1,
			EventId = -1,
			GridType = TearlessGateGridType.Empty
		};
	}

	public static Func<int, int, IEnumerable<int>> _0024HMb(int _1)
	{
		return _0024PTA.get_Item(_1 - 1);
	}

	private static IEnumerable<int> _0024iMb(int _1, int _1)
	{
		return Enumerable.Range(0, _1);
	}

	private static IEnumerable<int> _0024IMb(int _1, int _1)
	{
		return Enumerable.Range((_1 - 1) * _1, _1);
	}

	private static IEnumerable<int> _0024jMb(int _1, int _1)
	{
		return from num in Enumerable.Range(0, _1)
			select num * _1;
	}

	private static IEnumerable<int> _0024JMb(int _1, int _1)
	{
		return from num in Enumerable.Range(0, _1)
			select num * _1 + _1 - 1;
	}

	private static IEnumerable<int> _0024kMb(int _1, int _1)
	{
		return _0024iMb(_1, _1).Concat(_0024IMb(_1, _1)).Concat(_0024jMb(_1, _1)).Concat(_0024JMb(_1, _1));
	}

	public static TearlessGateGridType _0024KMb(TearlessGateEventType _1)
	{
		if (!_0024qTA.TryGetValue(_1, out var value))
		{
			DebugUtility._0024rdb("TearlessGateConst.GetGridType invalid eventType={0}", _1);
			return TearlessGateGridType.Empty;
		}
		return value;
	}

	public static bool _0024lMb(int _1, TearlessGateDamageResultFlag _1)
	{
		return ((uint)_1 & (uint)_1) != 0;
	}

	public static TearlessGateDamageViewInfo _0024LMb(TearlessGateDamageInfo _1, TearlessGateBattleGridInfo _1)
	{
		return new TearlessGateDamageViewInfo
		{
			Damage = _1,
			CurrHp = _1.Hp,
			MaxHp = _1.MaxHp
		};
	}

	public static TearlessGateHealViewInfo _0024mMb(TearlessGateHealInfo _1, TearlessGateBattleGridInfo _1)
	{
		return new TearlessGateHealViewInfo
		{
			HealInfo = _1,
			Hp = _1.Hp,
			MaxHp = _1.MaxHp
		};
	}

	public static Dictionary<int, int> _0024MMb(int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataTearlessGateEventGroupInfo configDataTearlessGateEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventGroupInfo(_1);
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
