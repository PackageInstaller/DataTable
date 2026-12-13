using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonsterRefiner : BattleActorChar
{
	private ConfigDataSouShenMonsterRefinerInfo _0024PP;

	private int _0024qP;

	protected int m_cd;

	protected BattleActorCompSkill4MonsterRefiner m_compSkill4MonsterRefiner;

	public BattleActorSouShenMonsterRefiner(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	public void _0024xhA(ConfigDataSouShenMonsterRefinerInfo _1)
	{
		if (_0024PP != null)
		{
			DebugUtility._0024Pdb("SetMonsterRefinerInfoConfig, actor:{0} already has config set, old id:{1}, new id:{2}", _0024EbC(), _0024PP.ID, _1.ID);
		}
		else
		{
			_0024PP = _1;
			_0024XhA();
			_0024YhA();
		}
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Player, m_actorId);
	}

	protected override IBattleActorCompCmdExec _0024leC()
	{
		return new BattleActorCompCmdExec4MonsterRefiner(this);
	}

	protected override IBattleActorCompTalent _0024VaC()
	{
		return new BattleActorCompTalent4MonsterRefiner(this);
	}

	protected override IBattleActorCompSkill _0024WaC()
	{
		return new BattleActorCompSkill4MonsterRefiner(this);
	}

	protected override IBattleActorCompAction _0024meC()
	{
		return new BattleActorCompAction4SouShenMonsterRefiner(this);
	}

	protected override ICommonActorCompWeapon _0024ZaC()
	{
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024aAC()
	{
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompInnerPower _0024cAC()
	{
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompFetterGroup _0024CAC()
	{
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024dAC()
	{
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024bAC()
	{
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompBasic _0024AAC(bool _1 = false)
	{
		if (_1)
		{
			return new CommonActorCompBasicPreset4SouShenMonsterRefiner(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic4SouShenMonsterRefiner(this, m_dc);
	}

	public override ActorSign _0024gbC()
	{
		return ActorSign.ActorSign_None;
	}

	public override CareerType _0024ibC()
	{
		return CareerType.CareerType_Yulingshi;
	}

	public override long _0024lbC()
	{
		return 0L;
	}

	public override bool _0024keC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (!base._0024keC(_1, _1, _1, _1))
		{
			return false;
		}
		m_compSkill4MonsterRefiner = m_compSkill as BattleActorCompSkill4MonsterRefiner;
		return true;
	}

	public override void _0024maC()
	{
		base._0024maC();
		ControllerId controllerId = _0024KbC()._0024rHA();
		m_actorEnv._0024AzC(controllerId);
	}

	protected override void _0024kaC()
	{
		base._0024kaC();
		foreach (KeyValuePair<int, int> item in m_actorEnv._0024tZC())
		{
			if (_0024EbC() == item.Key)
			{
				_0024eBC(item.Value);
			}
		}
	}

	protected override BattleActorCompCharCtx _0024KeC()
	{
		return new BattleActorCompCharCtx4MonsterRefiner(this, m_confInfo);
	}

	public override bool _0024qeC()
	{
		return true;
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		_1 = 1110;
		return false;
	}

	protected override ICommonActorCompStarCrystal _0024DAC()
	{
		return new CommonActorCompStarCrystalFake(this);
	}

	public override bool _0024OaC()
	{
		return false;
	}

	private void _0024XhA()
	{
		_0024yhA(_0024PP.SpellEffects);
		if (_0024PP.TalentId != null && _0024PP.TalentId.Count > 0)
		{
			ControllerId controllerId = _0024KbC()._0024rHA();
			m_actorEnv._0024ZYC(controllerId, _0024PP.TalentId);
		}
	}

	private void _0024yhA(IEnumerable<int> _1)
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
					m_compSkill4MonsterRefiner._0024UX(configDataSouShenEffectInfo.P1);
				}
				else if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_Discover)
				{
					m_compSkill4MonsterRefiner._0024VX(item);
				}
			}
		}
	}

	private void _0024YhA()
	{
		if (_0024PP.InherentBufIds != null && _0024PP.InherentBufIds.Count > 0)
		{
			m_compTalent._0024TmC(_0024PP.InherentBufIds);
		}
	}

	public bool _0024zhA(out int _1)
	{
		if (_0024PP.SpellEffects == null || _0024PP.SpellEffects.Count == 0)
		{
			_1 = 13871;
			return false;
		}
		ControllerId controllerId = _0024KbC()._0024rHA();
		int num = m_actorEnv._0024EzC(controllerId);
		if (_0024BHA() > num)
		{
			_1 = 13854;
			return false;
		}
		if (_0024PP.SpellUseLimit > 0 && _0024qP >= _0024PP.SpellUseLimit)
		{
			_1 = 13872;
			return false;
		}
		if (_0024cHA())
		{
			_1 = 1027;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ZhA(Grid2D _1, Grid2D _1, out int _1)
	{
		if (!_0024zhA(out _1))
		{
			return false;
		}
		ControllerId controllerId = _0024KbC()._0024rHA();
		if (!m_actorEnv._0024UuC(controllerId, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024aHA()
	{
		return _0024PP.SpellEffects;
	}

	public int _0024AHA()
	{
		return _0024PP.ID;
	}

	public ConfigDataSouShenMonsterRefinerInfo _0024bHA()
	{
		return _0024PP;
	}

	public int _0024BHA()
	{
		return _0024PP.MonsterRefinerSpellCost;
	}

	public bool _0024cHA()
	{
		return _0024CHA() > 0;
	}

	public int _0024CHA()
	{
		return m_cd;
	}

	public int _0024dHA()
	{
		return _0024qP;
	}

	public void _0024DHA(int _1 = 1)
	{
		m_cd -= _1;
		m_cd = Math.Max(0, m_cd);
		_0024gHA()?._0024CoC(_1);
	}

	public void _0024eHA()
	{
		ControllerId controllerId = _0024KbC()._0024rHA();
		int num = _0024BHA();
		if (num > 0)
		{
			m_actorEnv._0024fzC(controllerId, -num);
		}
		_0024qP++;
		_0024EHA();
	}

	private void _0024EHA()
	{
		if (_0024PP.SpellCoolDown > 0)
		{
			m_cd = _0024PP.SpellCoolDown;
		}
	}

	public void _0024fHA()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	public void _0024FHA()
	{
		_0024OBC().ActionInitiator = this;
		m_compAction._0024FMC();
		LogicEvent logicEvent = new LogicEventActionExec(_1: true);
		m_compEventPipe._0024wbC(logicEvent);
		_0024DHA();
		logicEvent = new LogicEventPostActionExec(_1: true);
		m_compEventPipe._0024wbC(logicEvent);
		m_compPropertiesCalc._0024KKC(1);
		logicEvent = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_compEventPipe._0024wbC(logicEvent);
		m_compBufContainer._0024RBC();
		foreach (ActorBufBase item in m_compBufContainer._0024uBC())
		{
			this._0024Jab(this, item);
		}
	}

	public ActorSkillBase _0024gHA()
	{
		return m_compSkill4MonsterRefiner._0024vX();
	}

	public bool _0024GHA()
	{
		return m_compSkill4MonsterRefiner._0024wX();
	}

	public int _0024hHA()
	{
		return m_compSkill4MonsterRefiner._0024WX();
	}

	public List<int> _0024HHA()
	{
		return m_compSkill4MonsterRefiner._0024XX();
	}

	public void _0024iHA()
	{
		m_compSkill4MonsterRefiner._0024xX();
	}
}
