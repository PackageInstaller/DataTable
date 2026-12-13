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
	private int _0024IFA;

	[CompilerGenerated]
	private string _0024jFA;

	[CompilerGenerated]
	private string _0024JFA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024kFA;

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
	private int _0024KFA;

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024IFA;
		}
		[CompilerGenerated]
		set
		{
			_0024IFA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024jFA;
		}
		[CompilerGenerated]
		set
		{
			_0024jFA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024JFA;
		}
		[CompilerGenerated]
		set
		{
			_0024JFA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024kFA;
		}
		[CompilerGenerated]
		set
		{
			_0024kFA = value;
		}
	}

	public int SBSectPlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024KFA;
		}
		[CompilerGenerated]
		set
		{
			_0024KFA = value;
		}
	}

	public PlayerSimpleInfo _0024Pib()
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

	public bool _0024qib()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.PeakArenaSeasonId > 0;
		}
		return false;
	}

	public int _0024Qib()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		return ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame).PeakArenaSeasonId;
	}

	public bool _0024rib(PeakArenaFlag _1)
	{
		return PeakArenaFlag.IsBitSet((int)_1);
	}
}
