using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryGameInfo
{
	public List<int> OriginIds = new List<int>();

	public Dictionary<int, int> OriginProps = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024nBA;

	[CompilerGenerated]
	private int _0024NBA;

	[CompilerGenerated]
	private int _0024oBA;

	[CompilerGenerated]
	private int _0024OBA;

	[CompilerGenerated]
	private int _0024pBA;

	[CompilerGenerated]
	private bool _0024PBA;

	public List<CelebrityStoryEventInfo> EventHisInfos = new List<CelebrityStoryEventInfo>();

	public Dictionary<int, int> CelebrityProps = new Dictionary<int, int>();

	public Dictionary<int, int> EventRates = new Dictionary<int, int>();

	public Dictionary<int, int> EventGroupRates = new Dictionary<int, int>();

	public Dictionary<int, int> AgeForceEvents = new Dictionary<int, int>();

	public int BackgroupPic
	{
		[CompilerGenerated]
		get
		{
			return _0024nBA;
		}
		[CompilerGenerated]
		set
		{
			_0024nBA = value;
		}
	}

	public int SpineId
	{
		[CompilerGenerated]
		get
		{
			return _0024NBA;
		}
		[CompilerGenerated]
		set
		{
			_0024NBA = value;
		}
	}

	public int SpineGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024oBA;
		}
		[CompilerGenerated]
		set
		{
			_0024oBA = value;
		}
	}

	public int CurAge
	{
		[CompilerGenerated]
		get
		{
			return _0024OBA;
		}
		[CompilerGenerated]
		set
		{
			_0024OBA = value;
		}
	}

	public int LastEndId
	{
		[CompilerGenerated]
		get
		{
			return _0024pBA;
		}
		[CompilerGenerated]
		set
		{
			_0024pBA = value;
		}
	}

	public bool IsGameOver
	{
		[CompilerGenerated]
		get
		{
			return _0024PBA;
		}
		[CompilerGenerated]
		set
		{
			_0024PBA = value;
		}
	}

	public CelebrityStoryBattleCompletedInfo _0024fFb(int _1, CelebrifyStoryOriginPropType _1)
	{
		return new CelebrityStoryBattleCompletedInfo
		{
			EntryId = _1,
			SubRank = (int)_1,
			BackgroupPic = BackgroupPic,
			CurAge = CurAge,
			SpineId = SpineId,
			CelebrityProps = 
			{
				[(int)_1] = _0024gFb(_1),
				[6] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin),
				[7] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi),
				[8] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu),
				[9] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe),
				[10] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu),
				[11] = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua)
			}
		};
	}

	public CelebrityStoryGameInfo()
	{
		IsGameOver = false;
	}

	public bool _0024FFb(CelebrifyStoryOriginPropType _1)
	{
		if (_1 == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi || _1 == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu || _1 == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe || _1 == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu || _1 == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua)
		{
			return false;
		}
		return true;
	}

	public int _0024gFb(CelebrifyStoryOriginPropType _1)
	{
		int value = 0;
		if (_0024FFb(_1))
		{
			CelebrityProps.TryGetValue((int)_1, out value);
		}
		else
		{
			int value2 = 0;
			CelebrityProps.TryGetValue((int)_1, out value2);
			value = _0024HFb(_1) + value2;
			if (value < 0)
			{
				value = 0;
			}
		}
		return value;
	}

	public int _0024GFb(CelebrifyStoryOriginPropType _1)
	{
		if (_0024FFb(_1))
		{
			return 0;
		}
		int value = 0;
		CelebrityProps.TryGetValue((int)_1, out value);
		return value;
	}

	public int _0024hFb(int _1, Random _1)
	{
		int num = _0024gFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi);
		double num2 = Math.Min(0.7 + 0.004 * (double)num, 1.0);
		double num3 = Math.Max(1.0 + 0.005 * (double)num, 1.0);
		return _1 * _1.Next((int)(num2 * 10000.0), (int)(num3 * 10000.0)) / 10000;
	}

	public int _0024HFb(CelebrifyStoryOriginPropType _1)
	{
		int result = 0;
		switch (_1)
		{
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin:
		{
			int value16 = 0;
			CelebrityProps.TryGetValue(6, out value16);
			result = value16;
			break;
		}
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi:
		{
			int value13 = 0;
			CelebrityProps.TryGetValue(2, out value13);
			int value14 = 0;
			CelebrityProps.TryGetValue(1, out value14);
			int value15 = 0;
			CelebrityProps.TryGetValue(4, out value15);
			result = 2 * value13 + (int)(0.5 * (double)value14) + (int)(0.5 * (double)value15);
			break;
		}
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu:
		{
			int value10 = 0;
			CelebrityProps.TryGetValue(4, out value10);
			int value11 = 0;
			CelebrityProps.TryGetValue(2, out value11);
			int value12 = 0;
			CelebrityProps.TryGetValue(3, out value12);
			result = 2 * value10 + (int)(0.5 * (double)value11) + (int)(0.5 * (double)value12);
			break;
		}
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe:
		{
			int value7 = 0;
			CelebrityProps.TryGetValue(5, out value7);
			int value8 = 0;
			CelebrityProps.TryGetValue(4, out value8);
			int value9 = 0;
			CelebrityProps.TryGetValue(1, out value9);
			result = 2 * value7 + (int)(0.5 * (double)value8) + (int)(0.5 * (double)value9);
			break;
		}
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu:
		{
			int value4 = 0;
			CelebrityProps.TryGetValue(1, out value4);
			int value5 = 0;
			CelebrityProps.TryGetValue(3, out value5);
			int value6 = 0;
			CelebrityProps.TryGetValue(5, out value6);
			result = value4 + value5 + value6;
			break;
		}
		case CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua:
		{
			int value = 0;
			CelebrityProps.TryGetValue(3, out value);
			int value2 = 0;
			CelebrityProps.TryGetValue(5, out value2);
			int value3 = 0;
			CelebrityProps.TryGetValue(2, out value3);
			result = 2 * value + (int)(0.5 * (double)value2) + (int)(0.5 * (double)value3);
			break;
		}
		}
		return result;
	}

	public bool _0024iFb(int _1)
	{
		return EventHisInfos.FindLast((CelebrityStoryEventInfo celebrityStoryEventInfo) => celebrityStoryEventInfo.EventId == _1) != null;
	}

	public CelebrityStoryEventInfo _0024IFb()
	{
		if (EventHisInfos.Count == 0)
		{
			return null;
		}
		return EventHisInfos.get_Item(EventHisInfos.Count - 1);
	}

	public int _0024jFb(int _1, List<int> _1)
	{
		int value = 0;
		EventRates.TryGetValue(_1, out value);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				int value2 = 0;
				if (EventGroupRates.TryGetValue(item, out value2))
				{
					value += value2;
				}
			}
		}
		return value;
	}
}
