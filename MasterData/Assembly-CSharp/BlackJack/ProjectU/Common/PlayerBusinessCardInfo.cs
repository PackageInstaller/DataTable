using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class PlayerBusinessCardInfo
{
	[CompilerGenerated]
	private int _0024NFA;

	[CompilerGenerated]
	private int _0024oFA;

	[CompilerGenerated]
	private int _0024OFA;

	[CompilerGenerated]
	private int _0024pFA;

	public List<CharSimplestInfo> Characters = new List<CharSimplestInfo>();

	public Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo> DisplayCharacterDic = new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>();

	public BusinessCardInfoSet CardInfoSet = new BusinessCardInfoSet();

	public List<PeakArenaInfo> PeakArenaInfos = new List<PeakArenaInfo>();

	[CompilerGenerated]
	private int _0024PFA;

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024qFA;

	[CompilerGenerated]
	private int _0024QFA;

	public Dictionary<Rarity, int> UnlockTrophiesRarityAndCount = new Dictionary<Rarity, int>();

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024NFA;
		}
		[CompilerGenerated]
		set
		{
			_0024NFA = value;
		}
	}

	public int MissionAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024oFA;
		}
		[CompilerGenerated]
		set
		{
			_0024oFA = value;
		}
	}

	public int RiftStars
	{
		[CompilerGenerated]
		get
		{
			return _0024OFA;
		}
		[CompilerGenerated]
		set
		{
			_0024OFA = value;
		}
	}

	public int RiftAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024pFA;
		}
		[CompilerGenerated]
		set
		{
			_0024pFA = value;
		}
	}

	public int SelectedPeakArenaIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024PFA;
		}
		[CompilerGenerated]
		set
		{
			_0024PFA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024qFA;
		}
		[CompilerGenerated]
		set
		{
			_0024qFA = value;
		}
	}

	public int UnlockBadgeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024QFA;
		}
		[CompilerGenerated]
		set
		{
			_0024QFA = value;
		}
	}

	public PlayerBusinessCardInfo()
	{
		UnlockTrophiesRarityAndCount = new Dictionary<Rarity, int>();
		UnlockTrophiesRarityAndCount.Add(Rarity.Rarity_N, 0);
		UnlockTrophiesRarityAndCount.Add(Rarity.Rarity_R, 0);
		UnlockTrophiesRarityAndCount.Add(Rarity.Rarity_SR, 0);
		UnlockTrophiesRarityAndCount.Add(Rarity.Rarity_SSR, 0);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BadgeEquipLimit);
		EquipBadges = new List<KeyValuePair<int, DateTime>>(Enumerable.Repeat(new KeyValuePair<int, DateTime>(0, DateTime.MinValue), configDataConfigableConstInt));
	}
}
