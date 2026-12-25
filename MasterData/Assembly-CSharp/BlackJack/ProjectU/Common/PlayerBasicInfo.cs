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
	private string _0024moA;

	[CompilerGenerated]
	private string _0024MoA;

	[CompilerGenerated]
	private int _0024noA;

	[CompilerGenerated]
	private int _0024NoA;

	[CompilerGenerated]
	private long _0024ooA;

	[CompilerGenerated]
	private int _0024OoA;

	public long HeadIcon;

	public long HeadBattleShow;

	public List<int> UnlockedHeadIconIds = new List<int>();

	public BitArray PeakArenaFlag = new BitArray();

	public List<int> UnLockedHeadFrameIds = new List<int>();

	[CompilerGenerated]
	private int _0024poA;

	public List<int> UnLockedPetIds = new List<int>();

	[CompilerGenerated]
	private int _0024PoA;

	[CompilerGenerated]
	private int _0024qoA;

	[CompilerGenerated]
	private int _0024QoA;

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
	private int _0024roA;

	[CompilerGenerated]
	private string _0024RoA;

	[CompilerGenerated]
	private string _0024soA;

	public DateTime NextWeekFlushTime = DateTime.MinValue;

	[CompilerGenerated]
	private long _0024SoA;

	[CompilerGenerated]
	private int _0024toA;

	public bool ArenaBattleInvitationFlag = true;

	[CompilerGenerated]
	private DateTime _0024ToA;

	public NoviceSpeedInfo NoviceSpeedInfo = new NoviceSpeedInfo();

	public List<int> UnlockedTitles = new List<int>();

	public HashSet<int> TimeoutTitles = new HashSet<int>();

	public Dictionary<int, DateTime> UnlockedBadgeAndTime = new Dictionary<int, DateTime>();

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024uoA;

	[CompilerGenerated]
	private Dictionary<Rarity, int> _0024UoA;

	[CompilerGenerated]
	private int _0024voA;

	public PlayerLostRewardRetrievalInfo RetrievalInfo = new PlayerLostRewardRetrievalInfo();

	public Dictionary<CharacterShowSwitchType, bool> CharacterShowSwitchStates = new Dictionary<CharacterShowSwitchType, bool>();

	public DateTime BanNameChangeEndTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024VoA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024moA;
		}
		[CompilerGenerated]
		set
		{
			_0024moA = value;
		}
	}

	public string PlayerName
	{
		[CompilerGenerated]
		get
		{
			return _0024MoA;
		}
		[CompilerGenerated]
		set
		{
			_0024MoA = value;
		}
	}

	public int Gender
	{
		[CompilerGenerated]
		get
		{
			return _0024noA;
		}
		[CompilerGenerated]
		set
		{
			_0024noA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024NoA;
		}
		[CompilerGenerated]
		set
		{
			_0024NoA = value;
		}
	}

	public long LevelUpOnlineTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ooA;
		}
		[CompilerGenerated]
		set
		{
			_0024ooA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024OoA;
		}
		[CompilerGenerated]
		set
		{
			_0024OoA = value;
		}
	}

	public int PetId
	{
		[CompilerGenerated]
		get
		{
			return _0024poA;
		}
		[CompilerGenerated]
		set
		{
			_0024poA = value;
		}
	}

	public int Energy
	{
		[CompilerGenerated]
		get
		{
			return _0024PoA;
		}
		[CompilerGenerated]
		set
		{
			_0024PoA = value;
		}
	}

	public int BoxEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024qoA;
		}
		[CompilerGenerated]
		set
		{
			_0024qoA = value;
		}
	}

	public int BuyEnergyTimesDaily
	{
		[CompilerGenerated]
		get
		{
			return _0024QoA;
		}
		[CompilerGenerated]
		set
		{
			_0024QoA = value;
		}
	}

	public int VipLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024roA;
		}
		[CompilerGenerated]
		set
		{
			_0024roA = value;
		}
	}

	public string PlatformId
	{
		[CompilerGenerated]
		get
		{
			return _0024RoA;
		}
		[CompilerGenerated]
		set
		{
			_0024RoA = value;
		}
	}

	public string ClientVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024soA;
		}
		[CompilerGenerated]
		set
		{
			_0024soA = value;
		}
	}

	public long RechargeRMBCount
	{
		[CompilerGenerated]
		get
		{
			return _0024SoA;
		}
		[CompilerGenerated]
		set
		{
			_0024SoA = value;
		}
	}

	public int AccumulateOnlinePeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024toA;
		}
		[CompilerGenerated]
		set
		{
			_0024toA = value;
		}
	}

	public DateTime ServerCreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ToA;
		}
		[CompilerGenerated]
		set
		{
			_0024ToA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipedBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024uoA;
		}
		[CompilerGenerated]
		set
		{
			_0024uoA = value;
		}
	}

	public Dictionary<Rarity, int> UnlockedTrophiesRarityAndCount
	{
		[CompilerGenerated]
		get
		{
			return _0024UoA;
		}
		[CompilerGenerated]
		set
		{
			_0024UoA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024voA;
		}
		[CompilerGenerated]
		set
		{
			_0024voA = value;
		}
	}

	public int VoucherNum
	{
		[CompilerGenerated]
		get
		{
			return _0024VoA;
		}
		[CompilerGenerated]
		set
		{
			_0024VoA = value;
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
