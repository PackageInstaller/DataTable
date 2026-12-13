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
	private int _0024QFA;

	[CompilerGenerated]
	private int _0024rFA;

	[CompilerGenerated]
	private int _0024RFA;

	[CompilerGenerated]
	private int _0024sFA;

	public List<CharSimplestInfo> Characters = new List<CharSimplestInfo>();

	public Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo> DisplayCharacterDic = new Dictionary<BusinessCardDisPlayCharacterSite, CharSimplestInfo>();

	public BusinessCardInfoSet CardInfoSet = new BusinessCardInfoSet();

	public List<PeakArenaInfo> PeakArenaInfos = new List<PeakArenaInfo>();

	[CompilerGenerated]
	private int _0024SFA;

	[CompilerGenerated]
	private List<KeyValuePair<int, DateTime>> _0024tFA;

	[CompilerGenerated]
	private int _0024TFA;

	public Dictionary<Rarity, int> UnlockTrophiesRarityAndCount = new Dictionary<Rarity, int>();

	public int BattlePower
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

	public int MissionAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024rFA;
		}
		[CompilerGenerated]
		set
		{
			_0024rFA = value;
		}
	}

	public int RiftStars
	{
		[CompilerGenerated]
		get
		{
			return _0024RFA;
		}
		[CompilerGenerated]
		set
		{
			_0024RFA = value;
		}
	}

	public int RiftAchievementCount
	{
		[CompilerGenerated]
		get
		{
			return _0024sFA;
		}
		[CompilerGenerated]
		set
		{
			_0024sFA = value;
		}
	}

	public int SelectedPeakArenaIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024SFA;
		}
		[CompilerGenerated]
		set
		{
			_0024SFA = value;
		}
	}

	public List<KeyValuePair<int, DateTime>> EquipBadges
	{
		[CompilerGenerated]
		get
		{
			return _0024tFA;
		}
		[CompilerGenerated]
		set
		{
			_0024tFA = value;
		}
	}

	public int UnlockBadgeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024TFA;
		}
		[CompilerGenerated]
		set
		{
			_0024TFA = value;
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
