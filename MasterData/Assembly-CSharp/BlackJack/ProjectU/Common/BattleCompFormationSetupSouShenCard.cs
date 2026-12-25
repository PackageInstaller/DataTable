using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupSouShenCard(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3) : BattleCompFormationSetup4MultiPlayer(p1, p2, p3), IBattleCompFormationSetupSouShenCard, IBattleFormationSetupBase
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected Dictionary<ControllerId, bool> m_cardFormationConfirmInfos = new Dictionary<ControllerId, bool>();

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_confirmTimeout = (uint)(ConfigDataSouShenCardGameRuleInfo.Instance.PrepareTimeout * 1000);
		m_compCardGroup = m_owner._0024Ded();
		return true;
	}

	public override void _0024xeC()
	{
		base._0024xeC();
		m_compCardGroup._0024LWC();
	}

	public override bool _0024OyC(ControllerId p1, out int p2)
	{
		p2 = 1070;
		return false;
	}

	public override bool _0024TYC(ControllerId p1, out int p2)
	{
		if (!base._0024TYC(p1, out p2))
		{
			return false;
		}
		if (m_cardFormationConfirmInfos.TryGetValue(p1, out var value) && value)
		{
			p2 = 0;
			return true;
		}
		p2 = 13859;
		return false;
	}

	public override bool _0024eYC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		if (!_0024uNA(p1, out p4))
		{
			return false;
		}
		if (!m_compCardGroup._0024pWC(p1, p2, out p4))
		{
			return false;
		}
		m_compCardGroup._0024OWC(p1, p2);
		if (!_0024UNA(p1, out p4))
		{
			DebugUtility._0024WDb("ManualActionCtxExchangeHandCard, FormationConfirm err, controllerId:{0}, errCode:{1}", p1, p4);
			return false;
		}
		p4 = 0;
		return true;
	}

	private bool _0024uNA(ControllerId p1, out int p2)
	{
		if (!base._0024TYC(p1, out p2))
		{
			return false;
		}
		if (_0024FYC())
		{
			p2 = 1046;
			return false;
		}
		if (_0024GYC(p1))
		{
			p2 = 13873;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024UNA(ControllerId p1, out int p2)
	{
		m_cardFormationConfirmInfos.set_Item(p1, true);
		return _0024tYC(p1, out p2);
	}

	public int _0024jzC()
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

	public override bool _0024pyC(BattleTeamPlayer p1)
	{
		return true;
	}

	public override bool _0024PyC(BattleTeamPlayer p1)
	{
		return true;
	}

	public override bool _0024JYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		p4 = 13850;
		return false;
	}

	public override bool _0024NYC(ControllerId p1, int p2, out int p3)
	{
		p3 = 13850;
		return false;
	}

	protected override bool _0024UYC(PlayerTeamBattleFormationInfo p1, BattleTeamPlayer p2)
	{
		m_compCardGroup._0024lWC(p1.m_controllerId, p1.m_cardGroupInfo);
		_0024vNA(p2, p1.m_cardGroupInfo);
		p2._0024diA(p1.m_controllerId);
		return true;
	}

	protected override List<BattleTeamPlayer> _0024qyC()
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

	protected override void _0024ryC(BattleTeamPlayer p1)
	{
		base._0024ryC(p1);
		if (p1._0024VHA()._0024CYA())
		{
			m_compCardGroup._0024OWC(p1._0024CiA(), EnumerableEmptyRefs.EmptyListInts);
			_0024UNA(p1._0024CiA(), out var _);
			if (true)
			{
				p1._0024ZIA();
			}
		}
	}

	protected override bool _0024QyC(BattleTeamPlayer p1)
	{
		return true;
	}

	private void _0024vNA(BattleTeamPlayer p1, SouShenCardGroupInfo p2)
	{
		if (p2 == null)
		{
			return;
		}
		int num = p2._0024Wmb();
		List<ConfActorPose> list = _0024rMA(p1._0024ciA());
		if (list != null && list.Count != 0)
		{
			ConfActorPose confActorPose = list.get_Item(0);
			Grid2D p3 = new Grid2D(confActorPose.X, confActorPose.Y);
			if (m_compActorContainer._0024eVC(num, p2.MonsterRefinerSkinId, p1, p3) == null)
			{
				DebugUtility._0024WDb("InitMonsterRefiner failed, controllerId:{0}, monsterRefinerId:{1}", p1._0024CiA(), num);
			}
		}
	}

	public List<Grid2D> _0024VNA(BattleTeamBase p1)
	{
		List<Grid2D> list = new List<Grid2D>();
		BattleCamp p2 = p1._0024ciA();
		List<ConfActorPose> list2 = _0024rMA(p2);
		Grid2D grid2D = new Grid2D(list2.get_Item(0).X, list2.get_Item(0).Y);
		foreach (ConfActorPose item in list2)
		{
			list.Add(new Grid2D(item.X, item.Y));
		}
		Grid2D grid2D2 = _0024wNA(p1);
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
		List<BattleActorBase> list3 = p1._0024yHA();
		BattleActorBase battleActorBase = null;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1._0024CiA());
		foreach (BattleActorBase item2 in list3)
		{
			if (item2 != battleActorSouShenMonsterRefiner)
			{
				if (battleActorBase == null)
				{
					battleActorBase = item2;
				}
				else if ((flag2 && battleActorBase._0024GGC().X > item2._0024GGC().X) || (flag4 && battleActorBase._0024GGC().X < item2._0024GGC().X) || (flag3 && battleActorBase._0024GGC().Y > item2._0024GGC().Y) || (flag5 && battleActorBase._0024GGC().Y < item2._0024GGC().Y))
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
			int x = battleActorBase._0024GGC().X;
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
			int x2 = battleActorBase._0024GGC().X;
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
			int y = battleActorBase._0024GGC().Y;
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
			int y2 = battleActorBase._0024GGC().Y;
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

	private Grid2D _0024wNA(BattleTeamBase p1)
	{
		BattleCamp p2 = ((p1._0024ciA() == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		List<ConfActorPose> list = _0024rMA(p2);
		if (list != null && list.Count > 0)
		{
			return new Grid2D(list.get_Item(0).X, list.get_Item(0).Y);
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in m_compBasicCtx._0024yeC().CharActorSetups)
		{
			if (!BattleTeamTypeRelationship._0024BYA((BattleTeamType)charActorSetup.TeamType, p1._0024VHA()))
			{
				return new Grid2D(charActorSetup.X, charActorSetup.Y);
			}
		}
		return Grid2D.Zero;
	}
}
