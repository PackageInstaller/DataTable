using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupSouShenCard(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetup4MultiPlayer(_1, _1, _1), IBattleCompFormationSetupSouShenCard, IBattleFormationSetupBase
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected Dictionary<ControllerId, bool> m_cardFormationConfirmInfos = new Dictionary<ControllerId, bool>();

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_confirmTimeout = (uint)(ConfigDataSouShenCardGameRuleInfo.Instance.PrepareTimeout * 1000);
		m_compCardGroup = m_owner._0024ZyC();
		return true;
	}

	public override void _0024gzc()
	{
		base._0024gzc();
		m_compCardGroup._0024IrC();
	}

	public override bool _0024LSC(ControllerId _1, out int _1)
	{
		_1 = 1070;
		return false;
	}

	public override bool _0024QtC(ControllerId _1, out int _1)
	{
		if (!base._0024QtC(_1, out _1))
		{
			return false;
		}
		if (m_cardFormationConfirmInfos.TryGetValue(_1, out var value) && value)
		{
			_1 = 0;
			return true;
		}
		_1 = 13859;
		return false;
	}

	public override bool _0024btC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (!_0024ZnA(_1, out _1))
		{
			return false;
		}
		if (!m_compCardGroup._0024mrC(_1, _1, out _1))
		{
			return false;
		}
		m_compCardGroup._0024LrC(_1, _1);
		if (!_0024aNA(_1, out _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxExchangeHandCard, FormationConfirm err, controllerId:{0}, errCode:{1}", _1, _1);
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024ZnA(ControllerId _1, out int _1)
	{
		if (!base._0024QtC(_1, out _1))
		{
			return false;
		}
		if (_0024CtC())
		{
			_1 = 1046;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 13873;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024aNA(ControllerId _1, out int _1)
	{
		m_cardFormationConfirmInfos.set_Item(_1, true);
		return _0024qtC(_1, out _1);
	}

	public int _0024gTC()
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_souShenNPCMonsterRefinerId != 0)
			{
				return playerInitFormation.m_souShenNPCMonsterRefinerId;
			}
		}
		return 0;
	}

	public override bool _0024mSC(BattleTeamPlayer _1)
	{
		return true;
	}

	public override bool _0024MSC(BattleTeamPlayer _1)
	{
		return true;
	}

	public override bool _0024GtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		_1 = 13850;
		return false;
	}

	public override bool _0024KtC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13850;
		return false;
	}

	protected override bool _0024RtC(PlayerTeamBattleFormationInfo _1, BattleTeamPlayer _1)
	{
		m_compCardGroup._0024irC(_1.m_controllerId, _1.m_cardGroupInfo);
		_0024ANA(_1, _1.m_cardGroupInfo);
		_1._0024RHA(_1.m_controllerId);
		return true;
	}

	protected override List<BattleTeamPlayer> _0024nSC()
	{
		List<BattleTeamPlayer> list = null;
		if (m_curWorkingTeamList.Count == 0)
		{
			if (m_attackPlayerTeamList.Count > 0)
			{
				list = new List<BattleTeamPlayer> { m_attackPlayerTeamList.get_Item(0) };
			}
			if (m_defendPlayerTeamList.Count > 0)
			{
				if (list == null)
				{
					list = new List<BattleTeamPlayer> { m_defendPlayerTeamList.get_Item(0) };
				}
				else
				{
					list.Add(m_defendPlayerTeamList.get_Item(0));
				}
			}
		}
		return list;
	}

	protected override void _0024oSC(BattleTeamPlayer _1)
	{
		base._0024oSC(_1);
		if (_1._0024kHA()._0024hyA())
		{
			m_compCardGroup._0024LrC(_1._0024rHA(), EnumerableEmptyRefs.EmptyListInts);
			_0024aNA(_1._0024rHA(), out var _);
			if (true)
			{
				_1._0024oIA();
			}
		}
	}

	protected override bool _0024NSC(BattleTeamPlayer _1)
	{
		return true;
	}

	private void _0024ANA(BattleTeamPlayer _1, SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024nLb();
		List<ConfActorPose> list = _0024WmA(_1._0024QHA());
		if (list != null && list.Count != 0)
		{
			ConfActorPose confActorPose = list.get_Item(0);
			Grid2D grid2D = new Grid2D(confActorPose.X, confActorPose.Y);
			if (m_compActorContainer._0024bqC(num, _1.MonsterRefinerSkinId, _1, grid2D) == null)
			{
				DebugUtility._0024Pdb("InitMonsterRefiner failed, controllerId:{0}, monsterRefinerId:{1}", _1._0024rHA(), num);
			}
		}
	}

	public List<Grid2D> _0024bNA(BattleTeamBase _1)
	{
		List<Grid2D> list = new List<Grid2D>();
		BattleCamp battleCamp = _1._0024QHA();
		List<ConfActorPose> list2 = _0024WmA(battleCamp);
		Grid2D grid2D = new Grid2D(list2.get_Item(0).X, list2.get_Item(0).Y);
		foreach (ConfActorPose item in list2)
		{
			list.Add(new Grid2D(item.X, item.Y));
		}
		Grid2D grid2D2 = _0024BNA(_1);
		int num = Math.Abs(grid2D.X - grid2D2.X);
		int num2 = Math.Abs(grid2D.Y - grid2D2.Y);
		bool flag = num >= num2;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		if (flag)
		{
			flag2 = grid2D.X >= grid2D2.X;
			flag4 = !flag2;
		}
		else
		{
			flag3 = grid2D.Y >= grid2D2.Y;
			flag5 = !flag3;
		}
		List<BattleActorBase> list3 = _1._0024MHA();
		BattleActorBase battleActorBase = null;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1._0024rHA());
		foreach (BattleActorBase item2 in list3)
		{
			if (item2 != battleActorSouShenMonsterRefiner)
			{
				if (battleActorBase == null)
				{
					battleActorBase = item2;
				}
				else if ((flag2 && battleActorBase._0024pbC().X > item2._0024pbC().X) || (flag4 && battleActorBase._0024pbC().X < item2._0024pbC().X) || (flag3 && battleActorBase._0024pbC().Y > item2._0024pbC().Y) || (flag5 && battleActorBase._0024pbC().Y < item2._0024pbC().Y))
				{
					battleActorBase = item2;
				}
			}
		}
		if (battleActorBase == null)
		{
			return list;
		}
		int maxX = m_compMap.m_maxX;
		int maxY = m_compMap.m_maxY;
		if (flag2)
		{
			int x = battleActorBase._0024pbC().X;
			for (int i = x; i < maxX; i++)
			{
				int j;
				for (j = 0; j < maxY; j++)
				{
					if (list.FindIndex((Grid2D grid2D3) => grid2D3.X == i && grid2D3.Y == j) < 0)
					{
						list.Add(new Grid2D(i, j));
					}
				}
			}
		}
		if (flag4)
		{
			int x2 = battleActorBase._0024pbC().X;
			for (int i2 = 0; i2 <= x2; i2++)
			{
				int j2;
				for (j2 = 0; j2 < maxY; j2++)
				{
					if (list.FindIndex((Grid2D grid2D3) => grid2D3.X == i2 && grid2D3.Y == j2) < 0)
					{
						list.Add(new Grid2D(i2, j2));
					}
				}
			}
		}
		if (flag3)
		{
			int y = battleActorBase._0024pbC().Y;
			for (int i3 = 0; i3 < maxX; i3++)
			{
				int j3;
				for (j3 = y; j3 < maxY; j3++)
				{
					if (list.FindIndex((Grid2D grid2D3) => grid2D3.X == i3 && grid2D3.Y == j3) < 0)
					{
						list.Add(new Grid2D(i3, j3));
					}
				}
			}
		}
		if (flag5)
		{
			int y2 = battleActorBase._0024pbC().Y;
			for (int i4 = 0; i4 < maxX; i4++)
			{
				int j4;
				for (j4 = 0; j4 <= y2; j4++)
				{
					if (list.FindIndex((Grid2D grid2D3) => grid2D3.X == i4 && grid2D3.Y == j4) < 0)
					{
						list.Add(new Grid2D(i4, j4));
					}
				}
			}
		}
		return list;
	}

	private Grid2D _0024BNA(BattleTeamBase _1)
	{
		BattleCamp battleCamp = ((_1._0024QHA() == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		List<ConfActorPose> list = _0024WmA(battleCamp);
		if (list != null && list.Count > 0)
		{
			return new Grid2D(list.get_Item(0).X, list.get_Item(0).Y);
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in m_compBasicCtx._0024hzc().CharActorSetups)
		{
			if (!BattleTeamTypeRelationship._0024gyA((BattleTeamType)charActorSetup.TeamType, _1._0024kHA()))
			{
				return new Grid2D(charActorSetup.X, charActorSetup.Y);
			}
		}
		return Grid2D.Zero;
	}
}
