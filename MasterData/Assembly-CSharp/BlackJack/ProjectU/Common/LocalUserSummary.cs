using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LocalUserSummary
{
	[CompilerGenerated]
	private string _0024tdA;

	[CompilerGenerated]
	private string _0024TdA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024udA;

	public long HeadIcon;

	public long BattleShowIcon;

	public int PeakArenaPlayOffRank;

	public bool Online;

	public DateTime LogoutTime;

	public int ChampionCharId;

	public int AllCharBattlePower;

	public string GuildName;

	[CompilerGenerated]
	private int _0024UdA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024tdA;
		}
		[CompilerGenerated]
		set
		{
			_0024tdA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024TdA;
		}
		[CompilerGenerated]
		set
		{
			_0024TdA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024udA;
		}
		[CompilerGenerated]
		set
		{
			_0024udA = value;
		}
	}

	public int SBSectPlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024UdA;
		}
		[CompilerGenerated]
		set
		{
			_0024UdA = value;
		}
	}

	public static LocalUserSummary _0024FGb(UserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new LocalUserSummary
		{
			UserId = _1.UserId,
			Name = _1.Name,
			Level = _1.Level,
			CurrChannelId = _1.CurrChannelId,
			HeadIcon = _1.HeadIcon,
			PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank,
			LogoutTime = _1.LogoutTime,
			ChampionCharId = _1.ChampionCharId,
			AllCharBattlePower = _1.AllCharBattlePower,
			GuildName = _1.GuildName,
			SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static UserSummary _0024gGb(LocalUserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new UserSummary
		{
			UserId = _1.UserId,
			Name = _1.Name,
			Level = _1.Level,
			CurrChannelId = _1.CurrChannelId,
			HeadIcon = _1.HeadIcon,
			PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank,
			LogoutTime = _1.LogoutTime,
			ChampionCharId = _1.ChampionCharId,
			AllCharBattlePower = _1.AllCharBattlePower,
			GuildName = _1.GuildName,
			SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}
}
