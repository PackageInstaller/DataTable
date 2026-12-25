using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LocalUserSummary
{
	[CompilerGenerated]
	private string _0024oDA;

	[CompilerGenerated]
	private string _0024ODA;

	public int Level = 1;

	[CompilerGenerated]
	private int _0024pDA;

	public long HeadIcon;

	public long BattleShowIcon;

	public int PeakArenaPlayOffRank;

	public bool Online;

	public DateTime LogoutTime;

	public int ChampionCharId;

	public int AllCharBattlePower;

	public string GuildName;

	[CompilerGenerated]
	private int _0024PDA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024oDA;
		}
		[CompilerGenerated]
		set
		{
			_0024oDA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024ODA;
		}
		[CompilerGenerated]
		set
		{
			_0024ODA = value;
		}
	}

	public int CurrChannelId
	{
		[CompilerGenerated]
		get
		{
			return _0024pDA;
		}
		[CompilerGenerated]
		set
		{
			_0024pDA = value;
		}
	}

	public int SBSectPlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024PDA;
		}
		[CompilerGenerated]
		set
		{
			_0024PDA = value;
		}
	}

	public static LocalUserSummary _0024ohb(UserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new LocalUserSummary
		{
			UserId = p1.UserId,
			Name = p1.Name,
			Level = p1.Level,
			CurrChannelId = p1.CurrChannelId,
			HeadIcon = p1.HeadIcon,
			PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank,
			LogoutTime = p1.LogoutTime,
			ChampionCharId = p1.ChampionCharId,
			AllCharBattlePower = p1.AllCharBattlePower,
			GuildName = p1.GuildName,
			SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static UserSummary _0024Ohb(LocalUserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new UserSummary
		{
			UserId = p1.UserId,
			Name = p1.Name,
			Level = p1.Level,
			CurrChannelId = p1.CurrChannelId,
			HeadIcon = p1.HeadIcon,
			PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank,
			LogoutTime = p1.LogoutTime,
			ChampionCharId = p1.ChampionCharId,
			AllCharBattlePower = p1.AllCharBattlePower,
			GuildName = p1.GuildName,
			SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}
}
