using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameInfo
{
	[CompilerGenerated]
	private int _0024PwA;

	[CompilerGenerated]
	private int _0024qwA;

	[CompilerGenerated]
	private int _0024QwA;

	[CompilerGenerated]
	private int _0024rwA;

	[CompilerGenerated]
	private bool _0024RwA;

	[CompilerGenerated]
	private int _0024swA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024SwA;

	[CompilerGenerated]
	private XiyouWayPointInfo _0024twA;

	[CompilerGenerated]
	private XiyouMapInfo _0024TwA;

	public List<int> SelectedWayPointIdxList = new List<int>();

	public List<int> CompletedWayPointIdList = new List<int>();

	public XiyouCardShopInfo CardShopInfo = new XiyouCardShopInfo();

	public List<XiyouRelicInfo> RelicInfos = new List<XiyouRelicInfo>();

	public List<int> FacultyIds = new List<int>();

	[CompilerGenerated]
	private bool _0024uwA;

	[CompilerGenerated]
	private int _0024UwA;

	[CompilerGenerated]
	private int _0024vwA;

	[CompilerGenerated]
	private int _0024VwA;

	public HashSet<int> CompleteEventIds = new HashSet<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024PwA;
		}
		[CompilerGenerated]
		set
		{
			_0024PwA = value;
		}
	}

	public int DifficultyConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024qwA;
		}
		[CompilerGenerated]
		set
		{
			_0024qwA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024QwA;
		}
		[CompilerGenerated]
		set
		{
			_0024QwA = value;
		}
	}

	public int Gold
	{
		[CompilerGenerated]
		get
		{
			return _0024rwA;
		}
		[CompilerGenerated]
		set
		{
			_0024rwA = value;
		}
	}

	public bool IsFinish
	{
		[CompilerGenerated]
		get
		{
			return _0024RwA;
		}
		[CompilerGenerated]
		set
		{
			_0024RwA = value;
		}
	}

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024swA;
		}
		[CompilerGenerated]
		set
		{
			_0024swA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024SwA;
		}
		[CompilerGenerated]
		set
		{
			_0024SwA = value;
		}
	}

	public XiyouWayPointInfo CurWayPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024twA;
		}
		[CompilerGenerated]
		set
		{
			_0024twA = value;
		}
	}

	public XiyouMapInfo MapInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TwA;
		}
		[CompilerGenerated]
		set
		{
			_0024TwA = value;
		}
	}

	public bool GameRecordSaved
	{
		[CompilerGenerated]
		get
		{
			return _0024uwA;
		}
		[CompilerGenerated]
		set
		{
			_0024uwA = value;
		}
	}

	public int RandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024UwA;
		}
		[CompilerGenerated]
		set
		{
			_0024UwA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024vwA;
		}
		[CompilerGenerated]
		set
		{
			_0024vwA = value;
		}
	}

	public int MosterRefinerHpMax
	{
		[CompilerGenerated]
		get
		{
			return _0024VwA;
		}
		[CompilerGenerated]
		set
		{
			_0024VwA = value;
		}
	}

	public XiyouGameRecordInfo _0024Mnb()
	{
		XiyouGameRecordInfo xiyouGameRecordInfo = new XiyouGameRecordInfo(CardGroupInfo._0024hLb());
		xiyouGameRecordInfo.GameConfId = GameConfId;
		xiyouGameRecordInfo.DifficultyConfId = DifficultyConfId;
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			xiyouGameRecordInfo.RelicInfos.Add(relicInfo._0024rnb());
		}
		return xiyouGameRecordInfo;
	}

	public static bool _0024nnb(XiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (_1._0024snb())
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

	public List<XiyouRelicInfo> _0024Nnb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (!_0024nnb(relicInfo))
			{
				continue;
			}
			if (relicInfo._0024snb() == XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				if (Gold < relicInfo._0024Rnb().P1)
				{
					list.Add(relicInfo);
				}
			}
			else if (relicInfo._0024snb() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp)
			{
				if ((long)MosterRefinerCurHp * 10000L / MosterRefinerHpMax < relicInfo._0024Rnb().P1)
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
