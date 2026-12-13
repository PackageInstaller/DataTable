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

	private int _0024aO;

	public BattleFacilitieCompBasicCtx(IBattleActorCompOwner _1, BattleActorSourceType _1, int _1)
		: base(_1)
	{
		m_sourceType = _1;
		m_actorType = BattleActorType.Facilitie;
		m_actorId = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024dbC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024RkC()
	{
		return false;
	}

	public BattleActorSourceType _0024DbC()
	{
		return m_sourceType;
	}

	public BattleActorType _0024ebC()
	{
		return m_actorType;
	}

	public int _0024EbC()
	{
		return m_actorId;
	}

	public int _0024JbC()
	{
		return m_battleTeam._0024JHA();
	}

	public BattleTeamBase _0024KbC()
	{
		return m_battleTeam;
	}

	public void _0024jbC(BattleTeamBase _1)
	{
		m_battleTeam = _1;
	}

	public void _0024dbC(int _1 = 1)
	{
	}

	public bool _0024skC()
	{
		return true;
	}

	public bool _0024LbC()
	{
		return false;
	}

	public void _0024SkC()
	{
	}

	public void _0024tkC()
	{
	}

	public bool _0024mbC()
	{
		return false;
	}

	public void _0024TkC(IEnumerable<int> _1)
	{
	}

	public void _0024ukC()
	{
	}

	public bool _0024MbC()
	{
		return false;
	}

	public List<int> _0024nbC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public BattleTeamType _0024kbC()
	{
		return m_battleTeam._0024kHA();
	}

	public void _0024NbC(Grid2D _1, BattleDir _1)
	{
		_0024obC(_1);
		_0024ObC(_1);
	}

	public Grid2D _0024pbC()
	{
		return m_loaction;
	}

	public void _0024obC(Grid2D _1)
	{
		m_loaction = _1;
	}

	public BattleDir _0024OcA()
	{
		return m_battleDir;
	}

	public BattleDir _0024qbC(Grid2D _1)
	{
		return m_battleDir;
	}

	public bool _0024QbC()
	{
		return m_isDead;
	}

	public bool _0024rbC()
	{
		return _0024QbC();
	}

	public int _0024RbC()
	{
		return _0024aO;
	}

	public void _0024sbC(int _1)
	{
		_0024aO = _1;
	}

	public bool _0024SbC()
	{
		return false;
	}

	public void _0024tbC()
	{
	}

	public void _0024ObC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public void _0024UkC(DamageInfo _1)
	{
		m_isDead = true;
	}

	public BattleActorBase _0024vkC()
	{
		return null;
	}

	public DamageSourceInfo _0024VkC()
	{
		return DamageSourceInfo.None;
	}

	public BattleActorBase _0024wkC()
	{
		return null;
	}

	public void _0024WkC()
	{
		m_isDead = false;
	}

	public void _0024xkC()
	{
	}

	public void _0024XkC()
	{
	}

	private BattleDir _0024nNC()
	{
		return m_battleDir;
	}

	BattleDir IBattleActorBasicCtx._0024PbC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nNC
		return this._0024nNC();
	}

	public void _0024ykC()
	{
	}

	public bool _0024YkC()
	{
		return false;
	}

	public void _0024zkC()
	{
	}
}
