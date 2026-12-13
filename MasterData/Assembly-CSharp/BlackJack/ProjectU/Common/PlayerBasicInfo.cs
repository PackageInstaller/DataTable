using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class PlayerBasicInfo
{
	[CompilerGenerated]
	private string _0024tNA;

	[CompilerGenerated]
	private string _0024TNA;

	[CompilerGenerated]
	private int _0024uNA;

	[CompilerGenerated]
	private int _0024UNA;

	[CompilerGenerated]
	private long _0024vNA;

	[CompilerGenerated]
	private int _0024VNA;

	public long HeadIcon;

	public long HeadBattleShow;

	public List<int> UnlockedHeadIconIds = new List<int>();

	public BitArray PeakArenaFlag = new BitArray();

	public List<int> UnLockedHeadFrameIds = new List<int>();

	[CompilerGenerated]
	private int _0024wNA;

	public List<int> UnLockedPetIds = new List<int>();

	[CompilerGenerated]
	private int _0024WNA;

	[CompilerGenerated]
	private int _0024xNA;

	[CompilerGenerated]
	private int _0024XNA;

	public Dictionary<CurrencyType, long> Currencies = new Dictionary<CurrencyType, long>();

	public Dictionary<CurrencyType, long> DailyGotLimitCurrencies = new Dictionary<CurrencyType, long>();

	public Dictionary<CurrencyType, long> WeeklyGotLimitCurrencies = new Dictionary<CurrencyType, long>();

	public BitArray GuideCompleteFlag = new BitArray();

	public BitArray FuncOpenFlag = new BitArray();

	public DateTime EnergyFlushTime = DateTime.MinValue;

	public bool BoxEnergyFlush;

	public bool BoxEnergyInit;

	public DateTime NextFlushPlayerActionTime = DateTime.MinValue;

	public DateTime CreateTime = DateTime.MinValue;

	public DateTime CreateTimeUtc = DateTime.MinValue;

	public DateTime LogoutTime = DateTime.MinValue;

	public DateTime LoginTime = DateTime.MinValue;

	public DateTime BackFlowTime = DateTime.MinValue;

	public bool HasGuideChangeName;

	[CompilerGenerated]
	private int _0024yNA;

	[CompilerGenerated]
	private string _0024YNA;

	[CompilerGenerated]
	private string _0024zNA;

	public DateTime NextWeekFlushTime = DateTime.MinValue;

	[CompilerGenerated]
	private long _0024ZNA;

	[CompilerGenerated]
	private int _0024aoA;

	public bool ArenaBattleInvitationFlag = true;

	[CompilerGenerated]
	private DateTime _0024AoA;

	public NoviceSpeedInfo NoviceSpeedInfo = new NoviceSpeedInfo();

	public List<int> UnlockedTitles = new List<int>();

	public HashSet<int> TimeoutTitles = new HashSet<int>();

	public Dictionary<int, DateTime> UnlockedBadgeAndTime = new Dictionary<int, DateTime>();

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024boA;

	[CompilerGenerated]
	private Dictionary<Rarity, int> _0024BoA;

	[CompilerGenerated]
	private int _0024coA;

	public PlayerLostRewardRetrievalInfo RetrievalInfo = new PlayerLostRewardRetrievalInfo();

	public Dictionary<CharacterShowSwitchType, bool> CharacterShowSwitchStates = new Dictionary<CharacterShowSwitchType, bool>();

	public DateTime BanNameChangeEndTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024CoA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024tNA;
		}
		[CompilerGenerated]
		set
		{
			_0024tNA = value;
		}
	}

	public string PlayerName
	{
		[CompilerGenerated]
		get
		{
			return _0024TNA;
		}
		[CompilerGenerated]
		set
		{
			_0024TNA = value;
		}
	}

	public int Gender
	{
		[CompilerGenerated]
		get
		{
			return _0024uNA;
		}
		[CompilerGenerated]
		set
		{
			_0024uNA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024UNA;
		}
		[CompilerGenerated]
		set
		{
			_0024UNA = value;
		}
	}

	public long LevelUpOnlineTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vNA;
		}
		[CompilerGenerated]
		set
		{
			_0024vNA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024VNA;
		}
		[CompilerGenerated]
		set
		{
			_0024VNA = value;
		}
	}

	public int PetId
	{
		[CompilerGenerated]
		get
		{
			return _0024wNA;
		}
		[CompilerGenerated]
		set
		{
			_0024wNA = value;
		}
	}

	public int Energy
	{
		[CompilerGenerated]
		get
		{
			return _0024WNA;
		}
		[CompilerGenerated]
		set
		{
			_0024WNA = value;
		}
	}

	public int BoxEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024xNA;
		}
		[CompilerGenerated]
		set
		{
			_0024xNA = value;
		}
	}

	public int BuyEnergyTimesDaily
	{
		[CompilerGenerated]
		get
		{
			return _0024XNA;
		}
		[CompilerGenerated]
		set
		{
			_0024XNA = value;
		}
	}

	public int VipLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024yNA;
		}
		[CompilerGenerated]
		set
		{
			_0024yNA = value;
		}
	}

	public string PlatformId
	{
		[CompilerGenerated]
		get
		{
			return _0024YNA;
		}
		[CompilerGenerated]
		set
		{
			_0024YNA = value;
		}
	}

	public string ClientVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024zNA;
		}
		[CompilerGenerated]
		set
		{
			_0024zNA = value;
		}
	}

	public long RechargeRMBCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ZNA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZNA = value;
		}
	}

	public int AccumulateOnlinePeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024aoA;
		}
		[CompilerGenerated]
		set
		{
			_0024aoA = value;
		}
	}

	public DateTime ServerCreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024AoA;
		}
		[CompilerGenerated]
		set
		{
			_0024AoA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipedBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024boA;
		}
		[CompilerGenerated]
		set
		{
			_0024boA = value;
		}
	}

	public Dictionary<Rarity, int> UnlockedTrophiesRarityAndCount
	{
		[CompilerGenerated]
		get
		{
			return _0024BoA;
		}
		[CompilerGenerated]
		set
		{
			_0024BoA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024coA;
		}
		[CompilerGenerated]
		set
		{
			_0024coA = value;
		}
	}

	public int VoucherNum
	{
		[CompilerGenerated]
		get
		{
			return _0024CoA;
		}
		[CompilerGenerated]
		set
		{
			_0024CoA = value;
		}
	}

	public PlayerBasicInfo()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BadgeEquipLimit);
		EquipedBadges = new List<KeyValuePair<int, DateTime>>(Enumerable.Repeat<KeyValuePair<int, DateTime>>(default, configDataConfigableConstInt));
		UnlockedTrophiesRarityAndCount = new Dictionary<Rarity, int>();
		UnlockedTrophiesRarityAndCount.Add(Rarity.Rarity_N, 0);
		UnlockedTrophiesRarityAndCount.Add(Rarity.Rarity_R, 0);
		UnlockedTrophiesRarityAndCount.Add(Rarity.Rarity_SR, 0);
		UnlockedTrophiesRarityAndCount.Add(Rarity.Rarity_SSR, 0);
	}
}
