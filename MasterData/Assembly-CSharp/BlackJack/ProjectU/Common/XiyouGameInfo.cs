using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouGameInfo
{
	[CompilerGenerated]
	private int _0024YuA;

	[CompilerGenerated]
	private int _0024zuA;

	[CompilerGenerated]
	private int _0024ZuA;

	[CompilerGenerated]
	private int _0024aUA;

	[CompilerGenerated]
	private bool _0024AUA;

	[CompilerGenerated]
	private int _0024bUA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024BUA;

	[CompilerGenerated]
	private XiyouWayPointInfo _0024cUA;

	[CompilerGenerated]
	private XiyouMapInfo _0024CUA;

	public List<int> SelectedWayPointIdxList = new List<int>();

	public List<int> CompletedWayPointIdList = new List<int>();

	public XiyouCardShopInfo CardShopInfo = new XiyouCardShopInfo();

	public List<XiyouRelicInfo> RelicInfos = new List<XiyouRelicInfo>();

	public List<int> FacultyIds = new List<int>();

	[CompilerGenerated]
	private bool _0024dUA;

	[CompilerGenerated]
	private int _0024DUA;

	[CompilerGenerated]
	private int _0024eUA;

	[CompilerGenerated]
	private int _0024EUA;

	public HashSet<int> CompleteEventIds = new HashSet<int>();

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024YuA;
		}
		[CompilerGenerated]
		set
		{
			_0024YuA = value;
		}
	}

	public int DifficultyConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024zuA;
		}
		[CompilerGenerated]
		set
		{
			_0024zuA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024ZuA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZuA = value;
		}
	}

	public int Gold
	{
		[CompilerGenerated]
		get
		{
			return _0024aUA;
		}
		[CompilerGenerated]
		set
		{
			_0024aUA = value;
		}
	}

	public bool IsFinish
	{
		[CompilerGenerated]
		get
		{
			return _0024AUA;
		}
		[CompilerGenerated]
		set
		{
			_0024AUA = value;
		}
	}

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024bUA;
		}
		[CompilerGenerated]
		set
		{
			_0024bUA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BUA;
		}
		[CompilerGenerated]
		set
		{
			_0024BUA = value;
		}
	}

	public XiyouWayPointInfo CurWayPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024cUA;
		}
		[CompilerGenerated]
		set
		{
			_0024cUA = value;
		}
	}

	public XiyouMapInfo MapInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CUA;
		}
		[CompilerGenerated]
		set
		{
			_0024CUA = value;
		}
	}

	public bool GameRecordSaved
	{
		[CompilerGenerated]
		get
		{
			return _0024dUA;
		}
		[CompilerGenerated]
		set
		{
			_0024dUA = value;
		}
	}

	public int RandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024DUA;
		}
		[CompilerGenerated]
		set
		{
			_0024DUA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024eUA;
		}
		[CompilerGenerated]
		set
		{
			_0024eUA = value;
		}
	}

	public int MosterRefinerHpMax
	{
		[CompilerGenerated]
		get
		{
			return _0024EUA;
		}
		[CompilerGenerated]
		set
		{
			_0024EUA = value;
		}
	}

	public XiyouGameRecordInfo _0024jnb()
	{
		XiyouGameRecordInfo xiyouGameRecordInfo = new XiyouGameRecordInfo(CardGroupInfo._0024DLb());
		xiyouGameRecordInfo.GameConfId = GameConfId;
		xiyouGameRecordInfo.DifficultyConfId = DifficultyConfId;
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			xiyouGameRecordInfo.RelicInfos.Add(relicInfo._0024Nnb());
		}
		return xiyouGameRecordInfo;
	}

	public static bool _0024Jnb(XiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (_1._0024Onb())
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

	public List<XiyouRelicInfo> _0024knb()
	{
		List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
		foreach (XiyouRelicInfo relicInfo in RelicInfos)
		{
			if (!_0024Jnb(relicInfo))
			{
				continue;
			}
			if (relicInfo._0024Onb() == XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin)
			{
				if (Gold < relicInfo._0024onb().P1)
				{
					list.Add(relicInfo);
				}
			}
			else if (relicInfo._0024Onb() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp)
			{
				if ((long)MosterRefinerCurHp * 10000L / MosterRefinerHpMax < relicInfo._0024onb().P1)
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
