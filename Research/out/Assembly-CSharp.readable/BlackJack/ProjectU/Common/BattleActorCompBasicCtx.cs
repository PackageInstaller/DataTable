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

	private int _0024Tk;

	protected BattleTeamBase m_battleTeam;

	protected int m_actionChance;

	protected bool m_hasExtraActionChance;

	protected bool m_hasExtraMoveChance;

	protected List<int> m_extraSkillIds = new List<int>();

	private int _0024uk;

	protected Grid2D m_loaction;

	protected BattleDir m_battleDir;

	protected bool m_isDead;

	protected int m_removeHoldOnRef;

	private BattleActorBase _0024Uk;

	private DamageSourceInfo _0024vk;

	private BattleActorBase _0024Vk;

	protected IBattleActorCompSkill m_compSkill;

	protected new IBattleCompMap m_compMap;

	public BattleActorCompBasicCtx(IBattleActorCompOwner p1, BattleActorSourceType p2, BattleActorType p3, int p4)
		: base(p1)
	{
		m_sourceType = p2;
		m_actorType = p3;
		m_actorId = p4;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compSkill = m_owner._0024ttC();
		_0024UgC();
		m_owner._0024ptC()._0024MGC(this);
		m_compMap = ((BattleBase)m_owner._0024OtC())._0024SDd();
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
		if (_0024OV())
		{
			return false;
		}
		if (m_actionChance > 0)
		{
			return false;
		}
		if (_0024DGC() || _0024eGC())
		{
			return true;
		}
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
		m_actionChance = p1;
	}

	public bool _0024nPC()
	{
		if (m_actionChance <= 0)
		{
			return false;
		}
		m_actionChance--;
		return true;
	}

	public bool _0024dGC()
	{
		if (_0024OV())
		{
			return false;
		}
		if (m_actionChance <= 0 && !_0024DGC())
		{
			return _0024eGC();
		}
		return true;
	}

	public void _0024NPC()
	{
		m_hasExtraActionChance = true;
	}

	public void _0024oPC()
	{
		m_hasExtraActionChance = false;
	}

	public bool _0024DGC()
	{
		if (_0024OV())
		{
			return false;
		}
		return m_hasExtraActionChance;
	}

	public void _0024OPC(IEnumerable<int> p1)
	{
		m_hasExtraMoveChance = true;
		m_extraSkillIds.Clear();
		m_extraSkillIds.AddRange(p1);
		foreach (int item in p1)
		{
			if (item > 0 && m_compSkill._0024SIC(item) == null)
			{
				m_compSkill._0024tIC(item);
			}
		}
	}

	public void _0024pPC()
	{
		m_hasExtraMoveChance = false;
		m_extraSkillIds.Clear();
	}

	public bool _0024eGC()
	{
		if (_0024OV())
		{
			return false;
		}
		return m_hasExtraMoveChance;
	}

	public List<int> _0024EGC()
	{
		return m_extraSkillIds;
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

	public BattleDir _0024hGC()
	{
		return m_battleDir;
	}

	public BattleDir _0024HGC(Grid2D p1)
	{
		return m_loaction._0024oFb(p1);
	}

	public bool _0024iGC()
	{
		return m_isDead;
	}

	public bool _0024IGC()
	{
		if (m_removeHoldOnRef != 0)
		{
			return _0024iGC();
		}
		return false;
	}

	public int _0024jGC()
	{
		return _0024Tk;
	}

	public void _0024JGC(int p1)
	{
		_0024Tk = p1;
	}

	public bool _0024kGC()
	{
		if (_0024OV())
		{
			return false;
		}
		if (m_actionChance > 0 || _0024DGC())
		{
			return false;
		}
		return _0024eGC();
	}

	public void _0024KGC()
	{
		_0024UgC(0);
		_0024oPC();
		_0024pPC();
	}

	public void _0024gGC(BattleDir p1)
	{
		m_battleDir = p1;
	}

	public void _0024PPC(DamageInfo p1)
	{
		_0024Uk = p1.m_srcActor;
		_0024vk = p1.m_sourceInfo;
		_0024Vk = p1.m_directSrcActor;
		m_isDead = true;
	}

	public BattleActorBase _0024qPC()
	{
		return _0024Uk;
	}

	public DamageSourceInfo _0024QPC()
	{
		return _0024vk;
	}

	public BattleActorBase _0024rPC()
	{
		return _0024Vk;
	}

	public void _0024RPC()
	{
		m_isDead = false;
	}

	public void _0024sPC()
	{
		m_removeHoldOnRef++;
	}

	public void _0024SPC()
	{
		m_removeHoldOnRef--;
	}

	public void _0024tPC()
	{
		_0024uk++;
	}

	public bool _0024TPC()
	{
		return _0024uk < m_compMap._0024IfC();
	}

	public void _0024uPC()
	{
		_0024uk = 0;
	}

	public bool _0024OV()
	{
		bool flag = _0024uk > m_compMap._0024IfC();
		if (flag)
		{
			DebugUtility._0024WDb("ExtraActionTimesOfCurTurnIsLimited, curr={0} actorId={1}", _0024uk, _0024wgC());
		}
		return flag;
	}

	public LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024uPC();
		}
	}
}
