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
	private string _0024InA;

	[CompilerGenerated]
	private string _0024jnA;

	[CompilerGenerated]
	private int _0024JnA;

	[CompilerGenerated]
	private int _0024knA;

	[CompilerGenerated]
	private long _0024KnA;

	[CompilerGenerated]
	private int _0024lnA;

	public long HeadIcon;

	public long HeadBattleShow;

	public List<int> UnlockedHeadIconIds = new List<int>();

	public BitArray PeakArenaFlag = new BitArray();

	public List<int> UnLockedHeadFrameIds = new List<int>();

	[CompilerGenerated]
	private int _0024LnA;

	public List<int> UnLockedPetIds = new List<int>();

	[CompilerGenerated]
	private int _0024mnA;

	[CompilerGenerated]
	private int _0024MnA;

	[CompilerGenerated]
	private int _0024nnA;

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
	private int _0024NnA;

	[CompilerGenerated]
	private string _0024onA;

	[CompilerGenerated]
	private string _0024OnA;

	public DateTime NextWeekFlushTime = DateTime.MinValue;

	[CompilerGenerated]
	private long _0024pnA;

	[CompilerGenerated]
	private int _0024PnA;

	public bool ArenaBattleInvitationFlag = true;

	[CompilerGenerated]
	private DateTime _0024qnA;

	public NoviceSpeedInfo NoviceSpeedInfo = new NoviceSpeedInfo();

	public List<int> UnlockedTitles = new List<int>();

	public HashSet<int> TimeoutTitles = new HashSet<int>();

	public Dictionary<int, DateTime> UnlockedBadgeAndTime = new Dictionary<int, DateTime>();

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024QnA;

	[CompilerGenerated]
	private Dictionary<Rarity, int> _0024rnA;

	[CompilerGenerated]
	private int _0024RnA;

	public PlayerLostRewardRetrievalInfo RetrievalInfo = new PlayerLostRewardRetrievalInfo();

	public Dictionary<CharacterShowSwitchType, bool> CharacterShowSwitchStates = new Dictionary<CharacterShowSwitchType, bool>();

	public DateTime BanNameChangeEndTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024snA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024InA;
		}
		[CompilerGenerated]
		set
		{
			_0024InA = value;
		}
	}

	public string PlayerName
	{
		[CompilerGenerated]
		get
		{
			return _0024jnA;
		}
		[CompilerGenerated]
		set
		{
			_0024jnA = value;
		}
	}

	public int Gender
	{
		[CompilerGenerated]
		get
		{
			return _0024JnA;
		}
		[CompilerGenerated]
		set
		{
			_0024JnA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024knA;
		}
		[CompilerGenerated]
		set
		{
			_0024knA = value;
		}
	}

	public long LevelUpOnlineTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KnA;
		}
		[CompilerGenerated]
		set
		{
			_0024KnA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024lnA;
		}
		[CompilerGenerated]
		set
		{
			_0024lnA = value;
		}
	}

	public int PetId
	{
		[CompilerGenerated]
		get
		{
			return _0024LnA;
		}
		[CompilerGenerated]
		set
		{
			_0024LnA = value;
		}
	}

	public int Energy
	{
		[CompilerGenerated]
		get
		{
			return _0024mnA;
		}
		[CompilerGenerated]
		set
		{
			_0024mnA = value;
		}
	}

	public int BoxEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024MnA;
		}
		[CompilerGenerated]
		set
		{
			_0024MnA = value;
		}
	}

	public int BuyEnergyTimesDaily
	{
		[CompilerGenerated]
		get
		{
			return _0024nnA;
		}
		[CompilerGenerated]
		set
		{
			_0024nnA = value;
		}
	}

	public int VipLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024NnA;
		}
		[CompilerGenerated]
		set
		{
			_0024NnA = value;
		}
	}

	public string PlatformId
	{
		[CompilerGenerated]
		get
		{
			return _0024onA;
		}
		[CompilerGenerated]
		set
		{
			_0024onA = value;
		}
	}

	public string ClientVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024OnA;
		}
		[CompilerGenerated]
		set
		{
			_0024OnA = value;
		}
	}

	public long RechargeRMBCount
	{
		[CompilerGenerated]
		get
		{
			return _0024pnA;
		}
		[CompilerGenerated]
		set
		{
			_0024pnA = value;
		}
	}

	public int AccumulateOnlinePeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024PnA;
		}
		[CompilerGenerated]
		set
		{
			_0024PnA = value;
		}
	}

	public DateTime ServerCreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024qnA;
		}
		[CompilerGenerated]
		set
		{
			_0024qnA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipedBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024QnA;
		}
		[CompilerGenerated]
		set
		{
			_0024QnA = value;
		}
	}

	public Dictionary<Rarity, int> UnlockedTrophiesRarityAndCount
	{
		[CompilerGenerated]
		get
		{
			return _0024rnA;
		}
		[CompilerGenerated]
		set
		{
			_0024rnA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024RnA;
		}
		[CompilerGenerated]
		set
		{
			_0024RnA = value;
		}
	}

	public int VoucherNum
	{
		[CompilerGenerated]
		get
		{
			return _0024snA;
		}
		[CompilerGenerated]
		set
		{
			_0024snA = value;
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
