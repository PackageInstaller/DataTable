using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuildBattle : GamePlayerCompGuildBattleBase, IGamePlayerCompGuildBattle, IGamePlayerCompGuildBattleBase, IGamePlayerComp, IGamePlayerGuildBattleBase, IGamePlayerGuildBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompGuild _0024lDb;

	private IGamePlayerCompBag _0024LDb;

	private IGamePlayerBasicCtx _0024mDb;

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
		_0024lDb = _0024fQB()._0024ypD<IGamePlayerCompGuild>("Guild");
		_0024LDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024mDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public void _0024Nxd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024rAe(_1, _1);
	}

	public void _0024oxd(int _1, BattleRecord _1, bool _1)
	{
		_0024byB();
	}

	public void _0024Oxd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024sAe(_1, _1);
	}

	public void _0024pxd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1)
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
			_0024SAe(_1, _1, _1, _1);
			if (_1 != null && _1.Count > 0)
			{
				_0024LDb._0024Ptd(_1);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024OTd();
			BattleType battleType = m_compBattleBase._0024iJd();
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Ckd(battleType, _1, battleResultStatInfo._0024MEb());
			}
		}
		_0024byB();
	}

	public void _0024Pxd(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024uAe(_1, _1);
	}

	public void _0024qxd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1)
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
			int num = _0024XAe(_1.CurLevelGroupId);
			_0024UAe(_1, _1, num, _1);
			if (_1 != null && _1.Count > 0)
			{
				_0024LDb._0024Ptd(_1);
			}
			IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
			BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024OTd();
			BattleType battleType = m_compBattleBase._0024iJd();
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Ckd(battleType, _1, battleResultStatInfo._0024MEb());
			}
		}
		_0024ByB();
	}

	public void _0024Qxd(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024LDb._0024Ptd(_1);
		}
	}

	public int _0024rxd()
	{
		return m_dcBase._0024laE();
	}

	public bool _0024Rxd(int _1)
	{
		return m_dcBase._0024maE(_1);
	}

	public HashSet<int> _0024sxd(int _1)
	{
		return new HashSet<int>(m_dcBase._0024MaE(_1));
	}

	public void _0024Sxd(int _1, List<BagItem> _1)
	{
		_0024LDb._0024Ptd(_1);
		int num = _0024XAe(_1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(num);
		if (configDataGuildBattlePveLevelInfo != null)
		{
			m_dcBase._0024LaE(-configDataGuildBattlePveLevelInfo.SweepCoin);
		}
		_0024yAe();
	}

	public override void _0024txd()
	{
		base._0024txd();
		int num = _0024xAe();
		if (num != -1)
		{
			IGuild guild = _0024lDb._0024mxd();
			if (guild != null)
			{
				guild.UseExpeditionTeam(num, null, _0024mDb._0024ojD());
				_0024yAe();
			}
		}
		switch (m_compBattleBase._0024iJd())
		{
		case BattleType.BattleType_GuildBattleAttack:
			_0024byB();
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			_0024ByB();
			break;
		}
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			int num = m_compBattleBase._0024IJd(1);
			IGuild guild = _0024lDb._0024mxd();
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

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		return true;
	}
}
