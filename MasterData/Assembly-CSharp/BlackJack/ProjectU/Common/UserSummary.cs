using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class UserSummary
{
	[CompilerGenerated]
	private int _0024DgA;

	[CompilerGenerated]
	private string _0024egA;

	[CompilerGenerated]
	private string _0024EgA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024fgA;

	public long HeadIcon;

	public long BattleShowIcon;

	public int PeakArenaPlayOffRank;

	public BitArray PeakArenaFlag = new BitArray();

	public bool Online;

	public DateTime LogoutTime;

	public int ChampionCharId;

	public int AllCharBattlePower;

	public string GuildName;

	public Dictionary<int, int> FriendAidCharInfos = new Dictionary<int, int>();

	public Dictionary<CharacterShowSwitchType, bool> CharacterShowSwitchState = new Dictionary<CharacterShowSwitchType, bool>();

	[CompilerGenerated]
	private int _0024FgA;

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024DgA;
		}
		[CompilerGenerated]
		set
		{
			_0024DgA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024egA;
		}
		[CompilerGenerated]
		set
		{
			_0024egA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024EgA;
		}
		[CompilerGenerated]
		set
		{
			_0024EgA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024fgA;
		}
		[CompilerGenerated]
		set
		{
			_0024fgA = value;
		}
	}

	public int SBSectPlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024FgA;
		}
		[CompilerGenerated]
		set
		{
			_0024FgA = value;
		}
	}

	public PlayerSimpleInfo _0024yIb()
	{
		return new PlayerSimpleInfo
		{
			UserId = UserId,
			Name = Name,
			Level = Level,
			HeadIcon = HeadIcon,
			BattleShowIcon = BattleShowIcon,
			EquipTitle = EquipTitleId
		};
	}

	public bool _0024YIb()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.PeakArenaSeasonId > 0;
		}
		return false;
	}

	public int _0024zIb()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		return ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame).PeakArenaSeasonId;
	}

	public bool _0024ZIb(PeakArenaFlag p1)
	{
		return PeakArenaFlag.IsBitSet((int)p1);
	}
}
