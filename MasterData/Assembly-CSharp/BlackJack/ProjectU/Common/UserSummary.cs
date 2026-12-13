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
	private int _0024LFA;

	[CompilerGenerated]
	private string _0024mFA;

	[CompilerGenerated]
	private string _0024MFA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024nFA;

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
	private int _0024NFA;

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024LFA;
		}
		[CompilerGenerated]
		set
		{
			_0024LFA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024mFA;
		}
		[CompilerGenerated]
		set
		{
			_0024mFA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024MFA;
		}
		[CompilerGenerated]
		set
		{
			_0024MFA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024nFA;
		}
		[CompilerGenerated]
		set
		{
			_0024nFA = value;
		}
	}

	public int SBSectPlaqueStyleId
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

	public PlayerSimpleInfo _0024sib()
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

	public bool _0024Sib()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.PeakArenaSeasonId > 0;
		}
		return false;
	}

	public int _0024tib()
	{
		int headFrame = HeadIconTools.GetHeadFrame(HeadIcon);
		return ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(headFrame).PeakArenaSeasonId;
	}

	public bool _0024Tib(PeakArenaFlag _1)
	{
		return PeakArenaFlag.IsBitSet((int)_1);
	}
}
