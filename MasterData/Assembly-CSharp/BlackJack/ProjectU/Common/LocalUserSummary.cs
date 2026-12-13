using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LocalUserSummary
{
	[CompilerGenerated]
	private string _0024wdA;

	[CompilerGenerated]
	private string _0024WdA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024xdA;

	public long HeadIcon;

	public long BattleShowIcon;

	public int PeakArenaPlayOffRank;

	public bool Online;

	public DateTime LogoutTime;

	public int ChampionCharId;

	public int AllCharBattlePower;

	public string GuildName;

	[CompilerGenerated]
	private int _0024XdA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024wdA;
		}
		[CompilerGenerated]
		set
		{
			_0024wdA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024WdA;
		}
		[CompilerGenerated]
		set
		{
			_0024WdA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024xdA;
		}
		[CompilerGenerated]
		set
		{
			_0024xdA = value;
		}
	}

	public int SBSectPlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024XdA;
		}
		[CompilerGenerated]
		set
		{
			_0024XdA = value;
		}
	}

	public static LocalUserSummary _0024iGb(UserSummary _1)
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

	public static UserSummary _0024IGb(LocalUserSummary _1)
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
