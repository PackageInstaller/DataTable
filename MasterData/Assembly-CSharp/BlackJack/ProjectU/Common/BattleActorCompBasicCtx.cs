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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compSkill = m_owner._0024UsC();
		_0024zfC();
		m_owner._0024QsC()._0024rFC(this);
		m_compMap = ((BattleBase)m_owner._0024qsC())._0024QCd();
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
		if (_0024nV())
		{
			return false;
		}
		if (m_actionChance > 0)
		{
			return false;
		}
		if (_0024iFC() || _0024IFC())
		{
			return true;
		}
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
		m_actionChance = _1;
	}

	public bool _0024OOC()
	{
		if (m_actionChance <= 0)
		{
			return false;
		}
		m_actionChance--;
		return true;
	}

	public bool _0024HFC()
	{
		if (_0024nV())
		{
			return false;
		}
		if (m_actionChance <= 0 && !_0024iFC())
		{
			return _0024IFC();
		}
		return true;
	}

	public void _0024pOC()
	{
		m_hasExtraActionChance = true;
	}

	public void _0024POC()
	{
		m_hasExtraActionChance = false;
	}

	public bool _0024iFC()
	{
		if (_0024nV())
		{
			return false;
		}
		return m_hasExtraActionChance;
	}

	public void _0024qOC(IEnumerable<int> _1)
	{
		m_hasExtraMoveChance = true;
		m_extraSkillIds.Clear();
		m_extraSkillIds.AddRange(_1);
		foreach (int item in _1)
		{
			if (item > 0 && m_compSkill._0024WHC(item) == null)
			{
				m_compSkill._0024xHC(item);
			}
		}
	}

	public void _0024QOC()
	{
		m_hasExtraMoveChance = false;
		m_extraSkillIds.Clear();
	}

	public bool _0024IFC()
	{
		if (_0024nV())
		{
			return false;
		}
		return m_hasExtraMoveChance;
	}

	public List<int> _0024jFC()
	{
		return m_extraSkillIds;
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

	public BattleDir _0024LFC()
	{
		return m_battleDir;
	}

	public BattleDir _0024mFC(Grid2D _1)
	{
		return m_loaction._0024ifb(_1);
	}

	public bool _0024MFC()
	{
		return m_isDead;
	}

	public bool _0024nFC()
	{
		if (m_removeHoldOnRef != 0)
		{
			return _0024MFC();
		}
		return false;
	}

	public int _0024NFC()
	{
		return _0024tk;
	}

	public void _0024oFC(int _1)
	{
		_0024tk = _1;
	}

	public bool _0024OFC()
	{
		if (_0024nV())
		{
			return false;
		}
		if (m_actionChance > 0 || _0024iFC())
		{
			return false;
		}
		return _0024IFC();
	}

	public void _0024pFC()
	{
		_0024zfC(0);
		_0024POC();
		_0024QOC();
	}

	public void _0024KFC(BattleDir _1)
	{
		m_battleDir = _1;
	}

	public void _0024rOC(DamageInfo _1)
	{
		_0024uk = _1.m_srcActor;
		_0024Uk = _1.m_sourceInfo;
		_0024vk = _1.m_directSrcActor;
		m_isDead = true;
	}

	public BattleActorBase _0024ROC()
	{
		return _0024uk;
	}

	public DamageSourceInfo _0024sOC()
	{
		return _0024Uk;
	}

	public BattleActorBase _0024SOC()
	{
		return _0024vk;
	}

	public void _0024tOC()
	{
		m_isDead = false;
	}

	public void _0024TOC()
	{
		m_removeHoldOnRef++;
	}

	public void _0024uOC()
	{
		m_removeHoldOnRef--;
	}

	public void _0024UOC()
	{
		_0024Tk++;
	}

	public bool _0024vOC()
	{
		return _0024Tk < m_compMap._0024neC();
	}

	public void _0024VOC()
	{
		_0024Tk = 0;
	}

	public bool _0024nV()
	{
		bool flag = _0024Tk > m_compMap._0024neC();
		if (flag)
		{
			DebugUtility._0024rdb("ExtraActionTimesOfCurTurnIsLimited, curr={0} actorId={1}", _0024Tk, _0024AFC());
		}
		return flag;
	}

	public LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024VOC();
		}
	}
}
