using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonsterRefiner : BattleActorChar
{
	private ConfigDataSouShenMonsterRefinerInfo _0024kP;

	private int _0024KP;

	protected int m_cd;

	protected BattleActorCompSkill4MonsterRefiner m_compSkill4MonsterRefiner;

	public BattleActorSouShenMonsterRefiner(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	public void _0024uhA(ConfigDataSouShenMonsterRefinerInfo _1)
	{
		if (_0024kP != null)
		{
			DebugUtility._0024rdb("SetMonsterRefinerInfoConfig, actor:{0} already has config set, old id:{1}, new id:{2}", _0024AFC(), _0024kP.ID, _1.ID);
		}
		else
		{
			_0024kP = _1;
			_0024UhA();
			_0024VhA();
		}
	}

	protected override IBattleActorCompBasicCtx _0024oEC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Player, m_actorId);
	}

	protected override IBattleActorCompCmdExec _0024GIC()
	{
		return new BattleActorCompCmdExec4MonsterRefiner(this);
	}

	protected override IBattleActorCompTalent _0024rEC()
	{
		return new BattleActorCompTalent4MonsterRefiner(this);
	}

	protected override IBattleActorCompSkill _0024sEC()
	{
		return new BattleActorCompSkill4MonsterRefiner(this);
	}

	protected override IBattleActorCompAction _0024HIC()
	{
		return new BattleActorCompAction4SouShenMonsterRefiner(this);
	}

	protected override ICommonActorCompWeapon _0024vEC()
	{
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024VEC()
	{
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompInnerPower _0024XEC()
	{
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompFetterGroup _0024yEC()
	{
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024YEC()
	{
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024WEC()
	{
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompBasic _0024wEC(bool _1 = false)
	{
		if (_1)
		{
			return new CommonActorCompBasicPreset4SouShenMonsterRefiner(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic4SouShenMonsterRefiner(this, m_dc);
	}

	public override ActorSign _0024cFC()
	{
		return ActorSign.ActorSign_None;
	}

	public override CareerType _0024eFC()
	{
		return CareerType.CareerType_Yulingshi;
	}

	public override long _0024hFC()
	{
		return 0L;
	}

	public override bool _0024FIC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (!base._0024FIC(_1, _1, _1, _1))
		{
			return false;
		}
		m_compSkill4MonsterRefiner = m_compSkill as BattleActorCompSkill4MonsterRefiner;
		return true;
	}

	public override void _0024HEC()
	{
		base._0024HEC();
		ControllerId controllerId = _0024GFC()._0024oHA();
		m_actorEnv._0024CDd(controllerId);
	}

	protected override void _0024FEC()
	{
		base._0024FEC();
		foreach (KeyValuePair<int, int> item in m_actorEnv._0024ved())
		{
			if (_0024AFC() == item.Key)
			{
				_0024agC(item.Value);
			}
		}
	}

	protected override BattleActorCompCharCtx _0024gIC()
	{
		return new BattleActorCompCharCtx4MonsterRefiner(this, m_confInfo);
	}

	public override bool _0024LIC()
	{
		return true;
	}

	public override bool _0024DkC(FightCmdType _1, out int _1)
	{
		_1 = 1110;
		return false;
	}

	protected override ICommonActorCompStarCrystal _0024zEC()
	{
		return new CommonActorCompStarCrystalFake(this);
	}

	public override bool _0024kEC()
	{
		return false;
	}

	private void _0024UhA()
	{
		_0024vhA(_0024kP.SpellEffects);
		if (_0024kP.TalentId != null && _0024kP.TalentId.Count > 0)
		{
			ControllerId controllerId = _0024GFC()._0024oHA();
			m_actorEnv._0024BDd(controllerId, _0024kP.TalentId);
		}
	}

	private void _0024vhA(IEnumerable<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo != null)
			{
				if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
				{
					m_compSkill4MonsterRefiner._0024uX(configDataSouShenEffectInfo.P1);
				}
				else if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_Discover)
				{
					m_compSkill4MonsterRefiner._0024vX(item);
				}
			}
		}
	}

	private void _0024VhA()
	{
		if (_0024kP.InherentBufIds != null && _0024kP.InherentBufIds.Count > 0)
		{
			m_compTalent._0024qQC(_0024kP.InherentBufIds);
		}
	}

	public bool _0024whA(out int _1)
	{
		if (_0024kP.SpellEffects == null || _0024kP.SpellEffects.Count == 0)
		{
			_1 = 13871;
			return false;
		}
		ControllerId controllerId = _0024GFC()._0024oHA();
		int num = m_actorEnv._0024GDd(controllerId);
		if (_0024YhA() > num)
		{
			_1 = 13854;
			return false;
		}
		if (_0024kP.SpellUseLimit > 0 && _0024KP >= _0024kP.SpellUseLimit)
		{
			_1 = 13872;
			return false;
		}
		if (_0024zhA())
		{
			_1 = 1027;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024WhA(Grid2D _1, Grid2D _1, out int _1)
	{
		if (!_0024whA(out _1))
		{
			return false;
		}
		ControllerId controllerId = _0024GFC()._0024oHA();
		if (!m_actorEnv._0024WYC(controllerId, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024xhA()
	{
		return _0024kP.SpellEffects;
	}

	public int _0024XhA()
	{
		return _0024kP.ID;
	}

	public ConfigDataSouShenMonsterRefinerInfo _0024yhA()
	{
		return _0024kP;
	}

	public int _0024YhA()
	{
		return _0024kP.MonsterRefinerSpellCost;
	}

	public bool _0024zhA()
	{
		return _0024ZhA() > 0;
	}

	public int _0024ZhA()
	{
		return m_cd;
	}

	public int _0024aHA()
	{
		return _0024KP;
	}

	public void _0024AHA(int _1 = 1)
	{
		m_cd -= _1;
		m_cd = Math.Max(0, m_cd);
		_0024dHA()?._0024ZsC(_1);
	}

	public void _0024bHA()
	{
		ControllerId controllerId = _0024GFC()._0024oHA();
		int num = _0024YhA();
		if (num > 0)
		{
			m_actorEnv._0024hDd(controllerId, -num);
		}
		_0024KP++;
		_0024BHA();
	}

	private void _0024BHA()
	{
		if (_0024kP.SpellCoolDown > 0)
		{
			m_cd = _0024kP.SpellCoolDown;
		}
	}

	public void _0024cHA()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	public void _0024CHA()
	{
		_0024kgC().ActionInitiator = this;
		m_compAction._0024crC();
		LogicEvent logicEvent = new LogicEventActionExec(_1: true);
		m_compEventPipe._0024sFC(logicEvent);
		_0024AHA();
		logicEvent = new LogicEventPostActionExec(_1: true);
		m_compEventPipe._0024sFC(logicEvent);
		m_compPropertiesCalc._0024hpC(1);
		logicEvent = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_compEventPipe._0024sFC(logicEvent);
		m_compBufContainer._0024ngC();
		foreach (ActorBufBase item in m_compBufContainer._0024PgC())
		{
			this._0024lab(this, item);
		}
	}

	public ActorSkillBase _0024dHA()
	{
		return m_compSkill4MonsterRefiner._0024UX();
	}

	public bool _0024DHA()
	{
		return m_compSkill4MonsterRefiner._0024VX();
	}

	public int _0024eHA()
	{
		return m_compSkill4MonsterRefiner._0024wX();
	}

	public List<int> _0024EHA()
	{
		return m_compSkill4MonsterRefiner._0024xX();
	}

	public void _0024fHA()
	{
		m_compSkill4MonsterRefiner._0024WX();
	}
}
