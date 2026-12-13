using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuildBattle : GamePlayerCompGuildBattleBase, IGamePlayerCompGuildBattle, IGamePlayerCompGuildBattleBase, IGamePlayerComp, IGamePlayerGuildBattleBase, IGamePlayerGuildBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompGuild _0024pBb;

	private IGamePlayerCompBag _0024PBb;

	private IGamePlayerBasicCtx _0024qBb;

	public GamePlayerCompGuildBattle(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pBb = _0024kPB()._0024ikD<IGamePlayerCompGuild>("Guild");
		_0024PBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024qBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public void _0024jSd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024ZvD(_1, _1);
	}

	public void _0024JSd(int _1, BattleRecord _1, bool _1)
	{
		_0024bxB();
	}

	public void _0024kSd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024AVD(_1, _1);
	}

	public void _0024KSd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		_1 = new GuildBattleAttackFormationFinishInterfaceInfo();
		_1.TeamIdx = _1;
		_1.IsWin = _1;
		_1.GainAchievements.AddRange(_1);
		_1.AddSweepStorageCount = _1;
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null && _1.m_battleState > 4)
		{
			_0024bVD(_1, _1, _1, _1);
			if (_1 != null && _1.Count > 0)
			{
				_0024PBb._0024LOd(_1);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024Kpd();
			BattleType battleType = m_compBattleBase._0024gfd();
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024aFd(battleType, _1, battleResultStatInfo._0024lEb());
			}
		}
		_0024bxB();
	}

	public void _0024lSd(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024CVD(_1, _1);
	}

	public void _0024LSd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.TeamIdx = _1;
		_1.IsWin = _1;
		_1.GainAchievements.AddRange(_1);
		_1.AddSweepStorageCount = _1;
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null && _1.m_battleState > 4)
		{
			int num = _0024gVD(_1.CurLevelGroupId);
			_0024dVD(_1, _1, num, _1);
			if (_1 != null && _1.Count > 0)
			{
				_0024PBb._0024LOd(_1);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024Kpd();
			BattleType battleType = m_compBattleBase._0024gfd();
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024aFd(battleType, _1, battleResultStatInfo._0024lEb());
			}
		}
		_0024BxB();
	}

	public void _0024mSd(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024PBb._0024LOd(_1);
		}
	}

	public int _0024MSd()
	{
		return m_dcBase._0024rTe();
	}

	public bool _0024nSd(int _1)
	{
		return m_dcBase._0024sTe(_1);
	}

	public HashSet<int> _0024NSd(int _1)
	{
		return new HashSet<int>(m_dcBase._0024STe(_1));
	}

	public void _0024oSd(int _1, List<BagItem> _1)
	{
		_0024PBb._0024LOd(_1);
		int num = _0024gVD(_1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(num);
		if (configDataGuildBattlePveLevelInfo != null)
		{
			m_dcBase._0024RTe(-configDataGuildBattlePveLevelInfo.SweepCoin);
		}
		_0024GVD();
	}

	public override void _0024OSd()
	{
		base._0024OSd();
		int num = _0024FVD();
		if (num != -1)
		{
			IGuild guild = _0024pBb._0024HSd();
			if (guild != null)
			{
				guild.UseExpeditionTeam(num, null, _0024qBb._0024PeD());
				_0024GVD();
			}
		}
		switch (m_compBattleBase._0024gfd())
		{
		case BattleType.BattleType_GuildBattleAttack:
			_0024bxB();
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			_0024BxB();
			break;
		}
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			int num = m_compBattleBase._0024Gfd(1);
			IGuild guild = _0024pBb._0024HSd();
			if (guild != null)
			{
				GuildExpeditionTeamInfo expeditionTeam = guild.GetExpeditionTeam(num);
				if (expeditionTeam != null)
				{
					_1.AddRange(expeditionTeam.CharIds);
				}
			}
			return true;
		}
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}
}
