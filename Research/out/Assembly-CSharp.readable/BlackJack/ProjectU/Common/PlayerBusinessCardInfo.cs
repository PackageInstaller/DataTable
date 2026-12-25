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
	private int _0024IgA;

	[CompilerGenerated]
	private int _0024jgA;

	[CompilerGenerated]
	private int _0024JgA;

	[CompilerGenerated]
	private int _0024kgA;

	public List<CharSimplestInfo> Characters = new List<CharSimplestInfo>();

	public Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo> DisplayCharacterDic = new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>();

	public BusinessCardInfoSet CardInfoSet = new BusinessCardInfoSet();

	public List<PeakArenaInfo> PeakArenaInfos = new List<PeakArenaInfo>();

	[CompilerGenerated]
	private int _0024KgA;

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024lgA;

	[CompilerGenerated]
	private int _0024LgA;

	public Dictionary<Rarity, int> UnlockTrophiesRarityAndCount = new Dictionary<Rarity, int>();

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024IgA;
		}
		[CompilerGenerated]
		set
		{
			_0024IgA = value;
		}
	}

	public int MissionAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024jgA;
		}
		[CompilerGenerated]
		set
		{
			_0024jgA = value;
		}
	}

	public int RiftStars
	{
		[CompilerGenerated]
		get
		{
			return _0024JgA;
		}
		[CompilerGenerated]
		set
		{
			_0024JgA = value;
		}
	}

	public int RiftAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024kgA;
		}
		[CompilerGenerated]
		set
		{
			_0024kgA = value;
		}
	}

	public int SelectedPeakArenaIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024KgA;
		}
		[CompilerGenerated]
		set
		{
			_0024KgA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024lgA;
		}
		[CompilerGenerated]
		set
		{
			_0024lgA = value;
		}
	}

	public int UnlockBadgeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024LgA;
		}
		[CompilerGenerated]
		set
		{
			_0024LgA = value;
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
