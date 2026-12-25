using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBasicCtx4FaBao : BattleActorCompBase, IBattleActorCompBasicCtx, IBattleActorComp, ICommonActorComp, IBattleActorBasicCtx, ICommonActorBasicCtx
{
	protected BattleActorSourceType m_sourceType;

	protected BattleActorType m_actorType;

	protected int m_actorId;

	protected BattleTeamBase m_battleTeam;

	protected Grid2D m_loaction;

	protected BattleDir m_battleDir;

	public BattleActorCompBasicCtx4FaBao(IBattleActorCompOwner p1, BattleActorSourceType p2, BattleActorType p3, int p4)
		: base(p1)
	{
		m_sourceType = p2;
		m_actorType = p3;
		m_actorId = p4;
	}

	public void _0024UgC(int p1 = 1)
	{
	}

	public BattleActorSourceType _0024vgC()
	{
		return m_sourceType;
	}

	public BattleActorType _0024VgC()
	{
		return m_actorType;
	}

	public int _0024wgC()
	{
		return m_actorId;
	}

	public void _0024AGC(BattleTeamBase p1)
	{
		m_battleTeam = p1;
	}

	public int _0024bGC()
	{
		return m_battleTeam._0024vHA();
	}

	public BattleTeamType _0024BGC()
	{
		return m_battleTeam._0024VHA();
	}

	public BattleTeamBase _0024cGC()
	{
		return m_battleTeam;
	}

	public bool _0024dGC()
	{
		if (m_battleTeam == null)
		{
			return false;
		}
		foreach (BattleActorBase item in m_battleTeam._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024gJC() && battleActorChar._0024dGC())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024DGC()
	{
		return false;
	}

	public bool _0024eGC()
	{
		return false;
	}

	public List<int> _0024EGC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024fGC(Grid2D p1, BattleDir p2)
	{
		_0024FGC(p1);
		_0024gGC(p2);
	}

	public void _0024FGC(Grid2D p1)
	{
		m_loaction = p1;
	}

	public void _0024gGC(BattleDir p1)
	{
		m_battleDir = p1;
	}

	public Grid2D _0024GGC()
	{
		return m_loaction;
	}

	public BattleDir _0024hGC()
	{
		return m_battleDir;
	}

	public BattleDir _0024HGC(Grid2D p1)
	{
		return m_battleDir;
	}

	public bool _0024iGC()
	{
		return false;
	}

	public bool _0024IGC()
	{
		return false;
	}

	public int _0024jGC()
	{
		return 0;
	}

	public void _0024JGC(int p1)
	{
	}

	public bool _0024kGC()
	{
		return false;
	}

	public void _0024KGC()
	{
	}

	public bool _0024MPC()
	{
		return false;
	}

	public bool _0024nPC()
	{
		return true;
	}

	public void _0024NPC()
	{
	}

	public void _0024oPC()
	{
	}

	public void _0024OPC(IEnumerable<int> p1)
	{
	}

	public void _0024pPC()
	{
	}

	public void _0024PPC(DamageInfo p1)
	{
	}

	public BattleActorBase _0024qPC()
	{
		return null;
	}

	public DamageSourceInfo _0024QPC()
	{
		return DamageSourceInfo.None;
	}

	public BattleActorBase _0024rPC()
	{
		return null;
	}

	public void _0024RPC()
	{
	}

	public void _0024sPC()
	{
	}

	public void _0024SPC()
	{
	}

	public void _0024tPC()
	{
	}

	public bool _0024TPC()
	{
		return false;
	}

	public void _0024uPC()
	{
	}
}
