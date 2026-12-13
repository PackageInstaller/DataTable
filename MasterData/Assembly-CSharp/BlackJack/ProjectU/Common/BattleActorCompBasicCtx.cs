using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBasicCtx : BattleActorCompBase, IBattleActorCompBasicCtx, IBattleActorComp, ICommonActorComp, IBattleActorBasicCtx, ICommonActorBasicCtx, ILogicEventListener
{
	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected BattleActorSourceType m_sourceType;

	protected BattleActorType m_actorType;

	protected int m_actorId;

	protected int m_charId;

	private int _0024tk;

	protected BattleTeamBase m_battleTeam;

	protected int m_actionChance;

	protected bool m_hasExtraActionChance;

	protected bool m_hasExtraMoveChance;

	protected List<int> m_extraSkillIds = new List<int>();

	private int _0024Tk;

	protected Grid2D m_loaction;

	protected BattleDir m_battleDir;

	protected bool m_isDead;

	protected int m_removeHoldOnRef;

	private BattleActorBase _0024uk;

	private DamageSourceInfo _0024Uk;

	private BattleActorBase _0024vk;

	protected IBattleActorCompSkill m_compSkill;

	protected new IBattleCompMap m_compMap;

	public BattleActorCompBasicCtx(IBattleActorCompOwner _1, BattleActorSourceType _1, BattleActorType _1, int _1)
		: base(_1)
	{
		m_sourceType = _1;
		m_actorType = _1;
		m_actorId = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compSkill = m_owner._0024XNC();
		_0024dbC();
		m_owner._0024TNC()._0024vbC(this);
		m_compMap = ((BattleBase)m_owner._0024tNC())._0024OyC();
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
		if (_0024NV())
		{
			return false;
		}
		if (m_actionChance > 0)
		{
			return false;
		}
		if (_0024mbC() || _0024MbC())
		{
			return true;
		}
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
		m_actionChance = _1;
	}

	public bool _0024skC()
	{
		if (m_actionChance <= 0)
		{
			return false;
		}
		m_actionChance--;
		return true;
	}

	public bool _0024LbC()
	{
		if (_0024NV())
		{
			return false;
		}
		if (m_actionChance <= 0 && !_0024mbC())
		{
			return _0024MbC();
		}
		return true;
	}

	public void _0024SkC()
	{
		m_hasExtraActionChance = true;
	}

	public void _0024tkC()
	{
		m_hasExtraActionChance = false;
	}

	public bool _0024mbC()
	{
		if (_0024NV())
		{
			return false;
		}
		return m_hasExtraActionChance;
	}

	public void _0024TkC(IEnumerable<int> _1)
	{
		m_hasExtraMoveChance = true;
		m_extraSkillIds.Clear();
		m_extraSkillIds.AddRange(_1);
		foreach (int item in _1)
		{
			if (item > 0 && m_compSkill._0024bDC(item) == null)
			{
				m_compSkill._0024BDC(item);
			}
		}
	}

	public void _0024ukC()
	{
		m_hasExtraMoveChance = false;
		m_extraSkillIds.Clear();
	}

	public bool _0024MbC()
	{
		if (_0024NV())
		{
			return false;
		}
		return m_hasExtraMoveChance;
	}

	public List<int> _0024nbC()
	{
		return m_extraSkillIds;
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

	public BattleDir _0024PbC()
	{
		return m_battleDir;
	}

	public BattleDir _0024qbC(Grid2D _1)
	{
		return m_loaction._0024Gfb(_1);
	}

	public bool _0024QbC()
	{
		return m_isDead;
	}

	public bool _0024rbC()
	{
		if (m_removeHoldOnRef != 0)
		{
			return _0024QbC();
		}
		return false;
	}

	public int _0024RbC()
	{
		return _0024tk;
	}

	public void _0024sbC(int _1)
	{
		_0024tk = _1;
	}

	public bool _0024SbC()
	{
		if (_0024NV())
		{
			return false;
		}
		if (m_actionChance > 0 || _0024mbC())
		{
			return false;
		}
		return _0024MbC();
	}

	public void _0024tbC()
	{
		_0024dbC(0);
		_0024tkC();
		_0024ukC();
	}

	public void _0024ObC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public void _0024UkC(DamageInfo _1)
	{
		_0024uk = _1.m_srcActor;
		_0024Uk = _1.m_sourceInfo;
		_0024vk = _1.m_directSrcActor;
		m_isDead = true;
	}

	public BattleActorBase _0024vkC()
	{
		return _0024uk;
	}

	public DamageSourceInfo _0024VkC()
	{
		return _0024Uk;
	}

	public BattleActorBase _0024wkC()
	{
		return _0024vk;
	}

	public void _0024WkC()
	{
		m_isDead = false;
	}

	public void _0024xkC()
	{
		m_removeHoldOnRef++;
	}

	public void _0024XkC()
	{
		m_removeHoldOnRef--;
	}

	public void _0024ykC()
	{
		_0024Tk++;
	}

	public bool _0024YkC()
	{
		return _0024Tk < m_compMap._0024RZc();
	}

	public void _0024zkC()
	{
		_0024Tk = 0;
	}

	public bool _0024NV()
	{
		bool flag = _0024Tk > m_compMap._0024RZc();
		if (flag)
		{
			DebugUtility._0024Pdb("ExtraActionTimesOfCurTurnIsLimited, curr={0} actorId={1}", _0024Tk, _0024EbC());
		}
		return flag;
	}

	public LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024zkC();
		}
	}
}
