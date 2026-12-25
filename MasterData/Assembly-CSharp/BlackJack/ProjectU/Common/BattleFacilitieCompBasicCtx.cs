using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieCompBasicCtx : BattleActorCompBase, IBattleActorCompBasicCtx, IBattleActorComp, ICommonActorComp, IBattleActorBasicCtx, ICommonActorBasicCtx
{
	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected BattleActorSourceType m_sourceType;

	protected BattleActorType m_actorType;

	protected int m_actorId;

	protected int m_charId;

	protected BattleTeamBase m_battleTeam;

	protected Grid2D m_loaction;

	protected BattleDir m_battleDir;

	protected bool m_isDead;

	private int _0024bO;

	public BattleFacilitieCompBasicCtx(IBattleActorCompOwner p1, BattleActorSourceType p2, int p3)
		: base(p1)
	{
		m_sourceType = p2;
		m_actorType = BattleActorType.Facilitie;
		m_actorId = p3;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024UgC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024MPC()
	{
		return false;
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

	public int _0024bGC()
	{
		return m_battleTeam._0024vHA();
	}

	public BattleTeamBase _0024cGC()
	{
		return m_battleTeam;
	}

	public void _0024AGC(BattleTeamBase p1)
	{
		m_battleTeam = p1;
	}

	public void _0024UgC(int p1 = 1)
	{
	}

	public bool _0024nPC()
	{
		return true;
	}

	public bool _0024dGC()
	{
		return false;
	}

	public void _0024NPC()
	{
	}

	public void _0024oPC()
	{
	}

	public bool _0024DGC()
	{
		return false;
	}

	public void _0024OPC(IEnumerable<int> p1)
	{
	}

	public void _0024pPC()
	{
	}

	public bool _0024eGC()
	{
		return false;
	}

	public List<int> _0024EGC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public BattleTeamType _0024BGC()
	{
		return m_battleTeam._0024VHA();
	}

	public void _0024fGC(Grid2D p1, BattleDir p2)
	{
		_0024FGC(p1);
		_0024gGC(p2);
	}

	public Grid2D _0024GGC()
	{
		return m_loaction;
	}

	public void _0024FGC(Grid2D p1)
	{
		m_loaction = p1;
	}

	public BattleDir _0024rcA()
	{
		return m_battleDir;
	}

	public BattleDir _0024HGC(Grid2D p1)
	{
		return m_battleDir;
	}

	public bool _0024iGC()
	{
		return m_isDead;
	}

	public bool _0024IGC()
	{
		return _0024iGC();
	}

	public int _0024jGC()
	{
		return _0024bO;
	}

	public void _0024JGC(int p1)
	{
		_0024bO = p1;
	}

	public bool _0024kGC()
	{
		return false;
	}

	public void _0024KGC()
	{
	}

	public void _0024gGC(BattleDir p1)
	{
		m_battleDir = p1;
	}

	public void _0024PPC(DamageInfo p1)
	{
		m_isDead = true;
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
		m_isDead = false;
	}

	public void _0024sPC()
	{
	}

	public void _0024SPC()
	{
	}

	private BattleDir _0024ItC()
	{
		return m_battleDir;
	}

	BattleDir IBattleActorBasicCtx._0024hGC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ItC
		return this._0024ItC();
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
