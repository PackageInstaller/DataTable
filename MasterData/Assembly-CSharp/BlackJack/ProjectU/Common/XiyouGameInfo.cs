using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameInfo
{
	[CompilerGenerated]
	private int _0024lWA;

	[CompilerGenerated]
	private int _0024LWA;

	[CompilerGenerated]
	private int _0024mWA;

	[CompilerGenerated]
	private int _0024MWA;

	[CompilerGenerated]
	private bool _0024nWA;

	[CompilerGenerated]
	private int _0024NWA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024oWA;

	[CompilerGenerated]
	private XiyouWayPointInfo _0024OWA;

	[CompilerGenerated]
	private XiyouMapInfo _0024pWA;

	public List<int> SelectedWayPointIdxList = new List<int>();

	public List<int> CompletedWayPointIdList = new List<int>();

	public XiyouCardShopInfo CardShopInfo = new XiyouCardShopInfo();

	public List<XiyouRelicInfo> RelicInfos = new List<XiyouRelicInfo>();

	public List<int> FacultyIds = new List<int>();

	[CompilerGenerated]
	private bool _0024PWA;

	[CompilerGenerated]
	private int _0024qWA;

	[CompilerGenerated]
	private int _0024QWA;

	[CompilerGenerated]
	private int _0024rWA;

	public HashSet<int> CompleteEventIds = new HashSet<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024lWA;
		}
		[CompilerGenerated]
		set
		{
			_0024lWA = value;
		}
	}

	public int DifficultyConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024LWA;
		}
		[CompilerGenerated]
		set
		{
			_0024LWA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024mWA;
		}
		[CompilerGenerated]
		set
		{
			_0024mWA = value;
		}
	}

	public int Gold
	{
		[CompilerGenerated]
		get
		{
			return _0024MWA;
		}
		[CompilerGenerated]
		set
		{
			_0024MWA = value;
		}
	}

	public bool IsFinish
	{
		[CompilerGenerated]
		get
		{
			return _0024nWA;
		}
		[CompilerGenerated]
		set
		{
			_0024nWA = value;
		}
	}

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024NWA;
		}
		[CompilerGenerated]
		set
		{
			_0024NWA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024oWA;
		}
		[CompilerGenerated]
		set
		{
			_0024oWA = value;
		}
	}

	public XiyouWayPointInfo CurWayPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024OWA;
		}
		[CompilerGenerated]
		set
		{
			_0024OWA = value;
		}
	}

	public XiyouMapInfo MapInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024pWA;
		}
		[CompilerGenerated]
		set
		{
			_0024pWA = value;
		}
	}

	public bool GameRecordSaved
	{
		[CompilerGenerated]
		get
		{
			return _0024PWA;
		}
		[CompilerGenerated]
		set
		{
			_0024PWA = value;
		}
	}

	public int RandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024qWA;
		}
		[CompilerGenerated]
		set
		{
			_0024qWA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024QWA;
		}
		[CompilerGenerated]
		set
		{
			_0024QWA = value;
		}
	}

	public int MosterRefinerHpMax
	{
		[CompilerGenerated]
		get
		{
			return _0024rWA;
		}
		[CompilerGenerated]
		set
		{
			_0024rWA = value;
		}
	}

	public XiyouGameRecordInfo _0024SNb()
	{
		XiyouGameRecordInfo xiyouGameRecordInfo = new XiyouGameRecordInfo(CardGroupInfo._0024nmb());
		xiyouGameRecordInfo.GameConfId = GameConfId;
		xiyouGameRecordInfo.DifficultyConfId = DifficultyConfId;
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			xiyouGameRecordInfo.RelicInfos.Add(relicInfo._0024xNb());
		}
		return xiyouGameRecordInfo;
	}

	public static bool _0024tNb(XiyouRelicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		switch (p1._0024yNb())
		{
		case XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_ShopItemPriceFix:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_MonsterRefinerRecoverFix:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenProbabilityFix:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_GoldGetFix:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPoint:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnOpenCardPack:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithGoldLimit:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithCardPackCoinLimit:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_CardPackCoinReplaceGold:
		case XiyouRelicsFuncType.XiyouRelicsFuncType_GetSameCardPackProbabilityWhenOpen:
			return false;
		default:
			return true;
		}
	}

	public List<XiyouRelicInfo> _0024TNb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (!_0024tNb(relicInfo))
			{
				continue;
			}
			if (relicInfo._0024yNb() == XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				if (Gold < relicInfo._0024XNb().P1)
				{
					list.Add(relicInfo);
				}
			}
			else if (relicInfo._0024yNb() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp)
			{
				if ((long)MosterRefinerCurHp * 10000L / MosterRefinerHpMax < relicInfo._0024XNb().P1)
				{
					list.Add(relicInfo);
				}
			}
			else
			{
				list.Add(relicInfo);
			}
		}
		return list;
	}
}
