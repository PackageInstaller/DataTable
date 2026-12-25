using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuildBattle : GamePlayerCompGuildBattleBase, IGamePlayerCompGuildBattle, IGamePlayerCompGuildBattleBase, IGamePlayerComp, IGamePlayerGuildBattleBase, IGamePlayerGuildBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompGuild _0024Ieb;

	private IGamePlayerCompBag _0024jeb;

	private IGamePlayerBasicCtx _0024Jeb;

	public GamePlayerCompGuildBattle(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ieb = _0024NrB()._0024aQD<IGamePlayerCompGuild>("Guild");
		_0024jeb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024Jeb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public void _0024Pyd(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024tBe(p1, p2);
	}

	public void _0024qyd(int p1, BattleRecord p2, bool p3)
	{
		_0024MYB();
	}

	public void _0024Qyd(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024uBe(p1, p2);
	}

	public void _0024ryd(ulong p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, int p7, out GuildBattleAttackFormationFinishInterfaceInfo p8)
	{
		p8 = new GuildBattleAttackFormationFinishInterfaceInfo();
		p8.TeamIdx = p2;
		p8.IsWin = p4;
		p8.GainAchievements.AddRange(p5);
		p8.AddSweepStorageCount = p7;
		if (p6 != null)
		{
			p8.CompletedRewards.AddRange(p6);
		}
		if (p3 != null && p3.m_battleState > 4)
		{
			_0024UBe(p1, p4, p5, p7);
			if (p6 != null && p6.Count > 0)
			{
				_0024jeb._0024Rud(p6);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024QUd();
			BattleType p9 = m_compBattleBase._0024kKd();
			if (p4 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Eld(p9, p3, battleResultStatInfo._0024Sfb());
			}
		}
		_0024MYB();
	}

	public void _0024Ryd(int p1, GuildBattlePVEBattleInfo p2)
	{
		_0024wBe(p1, p2);
	}

	public void _0024syd(int p1, BattleRecord p2, bool p3, List<int> p4, List<BagItem> p5, int p6, GuildBattlePVEFinishInterfaceInfo p7)
	{
		if (p7 == null)
		{
			return;
		}
		p7.TeamIdx = p1;
		p7.IsWin = p3;
		p7.GainAchievements.AddRange(p4);
		p7.AddSweepStorageCount = p6;
		if (p5 != null)
		{
			p7.CompletedRewards.AddRange(p5);
		}
		if (p2 != null && p2.m_battleState > 4)
		{
			int p8 = _0024ZBe(p7.CurLevelGroupId);
			_0024WBe(p3, p6, p8, p4);
			if (p5 != null && p5.Count > 0)
			{
				_0024jeb._0024Rud(p5);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024QUd();
			BattleType p9 = m_compBattleBase._0024kKd();
			if (p3 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Eld(p9, p2, battleResultStatInfo._0024Sfb());
			}
		}
		_0024nYB();
	}

	public void _0024Syd(List<BagItem> p1)
	{
		if (p1 != null && p1.Count > 0)
		{
			_0024jeb._0024Rud(p1);
		}
	}

	public int _0024tyd()
	{
		return m_dcBase._0024aBE();
	}

	public bool _0024Tyd(int p1)
	{
		return m_dcBase._0024bBE(p1);
	}

	public HashSet<int> _0024uyd(int p1)
	{
		return new HashSet<int>(m_dcBase._0024BBE(p1));
	}

	public void _0024Uyd(int p1, List<BagItem> p2)
	{
		_0024jeb._0024Rud(p2);
		int p3 = _0024ZBe(p1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p3);
		if (configDataGuildBattlePveLevelInfo != null)
		{
			m_dcBase._0024ABE(-configDataGuildBattlePveLevelInfo.SweepCoin);
		}
		_0024ace();
	}

	public override void _0024vyd()
	{
		base._0024vyd();
		int num = _0024zBe();
		if (num != -1)
		{
			IGuild guild = _0024Ieb._0024oyd();
			if (guild != null)
			{
				guild.UseExpeditionTeam(num, null, _0024Jeb._0024qkD());
				_0024ace();
			}
		}
		switch (m_compBattleBase._0024kKd())
		{
		case BattleType.BattleType_GuildBattleAttack:
			_0024MYB();
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			_0024nYB();
			break;
		}
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		if (p1 == BattleType.BattleType_GuildBattleAttack || p1 == BattleType.BattleType_GuildBattlePveHero || p1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			int p3 = m_compBattleBase._0024KKd(1);
			IGuild guild = _0024Ieb._0024oyd();
			if (guild != null)
			{
				GuildExpeditionTeamInfo expeditionTeam = guild.GetExpeditionTeam(p3);
				if (expeditionTeam != null)
				{
					p2.AddRange(expeditionTeam.CharIds);
				}
			}
			return true;
		}
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}
}
