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

	private int _0024To;

	public BattleFacilitieCompBasicCtx(IBattleActorCompOwner _1, BattleActorSourceType _1, int _1)
		: base(_1)
	{
		m_sourceType = _1;
		m_actorType = BattleActorType.Facilitie;
		m_actorId = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024zfC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024oOC()
	{
		return false;
	}

	public BattleActorSourceType _0024ZfC()
	{
		return m_sourceType;
	}

	public BattleActorType _0024aFC()
	{
		return m_actorType;
	}

	public int _0024AFC()
	{
		return m_actorId;
	}

	public int _0024FFC()
	{
		return m_battleTeam._0024GHA();
	}

	public BattleTeamBase _0024GFC()
	{
		return m_battleTeam;
	}

	public void _0024fFC(BattleTeamBase _1)
	{
		m_battleTeam = _1;
	}

	public void _0024zfC(int _1 = 1)
	{
	}

	public bool _0024OOC()
	{
		return true;
	}

	public bool _0024HFC()
	{
		return false;
	}

	public void _0024pOC()
	{
	}

	public void _0024POC()
	{
	}

	public bool _0024iFC()
	{
		return false;
	}

	public void _0024qOC(IEnumerable<int> _1)
	{
	}

	public void _0024QOC()
	{
	}

	public bool _0024IFC()
	{
		return false;
	}

	public List<int> _0024jFC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public BattleTeamType _0024gFC()
	{
		return m_battleTeam._0024hHA();
	}

	public void _0024JFC(Grid2D _1, BattleDir _1)
	{
		_0024kFC(_1);
		_0024KFC(_1);
	}

	public Grid2D _0024lFC()
	{
		return m_loaction;
	}

	public void _0024kFC(Grid2D _1)
	{
		m_loaction = _1;
	}

	public BattleDir _0024mcA()
	{
		return m_battleDir;
	}

	public BattleDir _0024mFC(Grid2D _1)
	{
		return m_battleDir;
	}

	public bool _0024MFC()
	{
		return m_isDead;
	}

	public bool _0024nFC()
	{
		return _0024MFC();
	}

	public int _0024NFC()
	{
		return _0024To;
	}

	public void _0024oFC(int _1)
	{
		_0024To = _1;
	}

	public bool _0024OFC()
	{
		return false;
	}

	public void _0024pFC()
	{
	}

	public void _0024KFC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public void _0024rOC(DamageInfo _1)
	{
		m_isDead = true;
	}

	public BattleActorBase _0024ROC()
	{
		return null;
	}

	public DamageSourceInfo _0024sOC()
	{
		return DamageSourceInfo.None;
	}

	public BattleActorBase _0024SOC()
	{
		return null;
	}

	public void _0024tOC()
	{
		m_isDead = false;
	}

	public void _0024TOC()
	{
	}

	public void _0024uOC()
	{
	}

	private BattleDir _0024ksC()
	{
		return m_battleDir;
	}

	BattleDir IBattleActorBasicCtx._0024LFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ksC
		return this._0024ksC();
	}

	public void _0024UOC()
	{
	}

	public bool _0024vOC()
	{
		return false;
	}

	public void _0024VOC()
	{
	}
}
