using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonsterRefiner : BattleActorChar
{
	private ConfigDataSouShenMonsterRefinerInfo _0024uP;

	private int _0024UP;

	protected int m_cd;

	protected BattleActorCompSkill4MonsterRefiner m_compSkill4MonsterRefiner;

	public BattleActorSouShenMonsterRefiner(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	public void _0024IHA(ConfigDataSouShenMonsterRefinerInfo p1)
	{
		if (_0024uP != null)
		{
			DebugUtility._0024WDb("SetMonsterRefinerInfoConfig, actor:{0} already has config set, old id:{1}, new id:{2}", _0024wgC(), _0024uP.ID, p1.ID);
		}
		else
		{
			_0024uP = p1;
			_0024jHA();
			_0024kHA();
		}
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Player, m_actorId);
	}

	protected override IBattleActorCompCmdExec _0024CJC()
	{
		return new BattleActorCompCmdExec4MonsterRefiner(this);
	}

	protected override IBattleActorCompTalent _0024MFC()
	{
		return new BattleActorCompTalent4MonsterRefiner(this);
	}

	protected override IBattleActorCompSkill _0024NFC()
	{
		return new BattleActorCompSkill4MonsterRefiner(this);
	}

	protected override IBattleActorCompAction _0024DJC()
	{
		return new BattleActorCompAction4SouShenMonsterRefiner(this);
	}

	protected override ICommonActorCompWeapon _0024QFC()
	{
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024rFC()
	{
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompInnerPower _0024tFC()
	{
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompFetterGroup _0024TFC()
	{
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024uFC()
	{
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024sFC()
	{
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompBasic _0024RFC(bool p1 = false)
	{
		if (p1)
		{
			return new CommonActorCompBasicPreset4SouShenMonsterRefiner(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic4SouShenMonsterRefiner(this, m_dc);
	}

	public override ActorSign _0024XgC()
	{
		return ActorSign.ActorSign_None;
	}

	public override CareerType _0024ZgC()
	{
		return CareerType.CareerType_Yulingshi;
	}

	public override long _0024CGC()
	{
		return 0L;
	}

	public override bool _0024BJC(BattleActorSourceType p1, IBattleActorCharacterDataContainer p2, IBattleActorEnv p3, Dictionary<PropertiesId, Fix64> p4 = null)
	{
		if (!base._0024BJC(p1, p2, p3, p4))
		{
			return false;
		}
		m_compSkill4MonsterRefiner = m_compSkill as BattleActorCompSkill4MonsterRefiner;
		return true;
	}

	public override void _0024dFC()
	{
		base._0024dFC();
		ControllerId p = _0024cGC()._0024CiA();
		m_actorEnv._0024EEd(p);
	}

	protected override void _0024bFC()
	{
		base._0024bFC();
		foreach (KeyValuePair<int, int> item in m_actorEnv._0024xfd())
		{
			if (_0024wgC() == item.Key)
			{
				_0024VGC(item.Value);
			}
		}
	}

	protected override BattleActorCompCharCtx _0024cJC()
	{
		return new BattleActorCompCharCtx4MonsterRefiner(this, m_confInfo);
	}

	public override bool _0024HJC()
	{
		return true;
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		p2 = 1110;
		return false;
	}

	protected override ICommonActorCompStarCrystal _0024UFC()
	{
		return new CommonActorCompStarCrystalFake(this);
	}

	public override bool _0024FFC()
	{
		return false;
	}

	private void _0024jHA()
	{
		_0024JHA(_0024uP.SpellEffects);
		if (_0024uP.TalentId != null && _0024uP.TalentId.Count > 0)
		{
			ControllerId p = _0024cGC()._0024CiA();
			m_actorEnv._0024DEd(p, _0024uP.TalentId);
		}
	}

	private void _0024JHA(IEnumerable<int> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo != null)
			{
				if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
				{
					m_compSkill4MonsterRefiner._0024WX(configDataSouShenEffectInfo.P1);
				}
				else if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_Discover)
				{
					m_compSkill4MonsterRefiner._0024XX(item);
				}
			}
		}
	}

	private void _0024kHA()
	{
		if (_0024uP.InherentBufIds != null && _0024uP.InherentBufIds.Count > 0)
		{
			m_compTalent._0024ORC(_0024uP.InherentBufIds);
		}
	}

	public bool _0024KHA(out int p1)
	{
		if (_0024uP.SpellEffects == null || _0024uP.SpellEffects.Count == 0)
		{
			p1 = 13871;
			return false;
		}
		ControllerId p2 = _0024cGC()._0024CiA();
		int num = m_actorEnv._0024IEd(p2);
		if (_0024nHA() > num)
		{
			p1 = 13854;
			return false;
		}
		if (_0024uP.SpellUseLimit > 0 && _0024UP >= _0024uP.SpellUseLimit)
		{
			p1 = 13872;
			return false;
		}
		if (_0024NHA())
		{
			p1 = 1027;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024lHA(Grid2D p1, Grid2D p2, out int p3)
	{
		if (!_0024KHA(out p3))
		{
			return false;
		}
		ControllerId p4 = _0024cGC()._0024CiA();
		if (!m_actorEnv._0024XZC(p4, p1, p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public IEnumerable<int> _0024LHA()
	{
		return _0024uP.SpellEffects;
	}

	public int _0024mHA()
	{
		return _0024uP.ID;
	}

	public ConfigDataSouShenMonsterRefinerInfo _0024MHA()
	{
		return _0024uP;
	}

	public int _0024nHA()
	{
		return _0024uP.MonsterRefinerSpellCost;
	}

	public bool _0024NHA()
	{
		return _0024oHA() > 0;
	}

	public int _0024oHA()
	{
		return m_cd;
	}

	public int _0024OHA()
	{
		return _0024UP;
	}

	public void _0024pHA(int p1 = 1)
	{
		m_cd -= p1;
		m_cd = Math.Max(0, m_cd);
		_0024RHA()?._0024ytC(p1);
	}

	public void _0024PHA()
	{
		ControllerId p = _0024cGC()._0024CiA();
		int num = _0024nHA();
		if (num > 0)
		{
			m_actorEnv._0024jEd(p, -num);
		}
		_0024UP++;
		_0024qHA();
	}

	private void _0024qHA()
	{
		if (_0024uP.SpellCoolDown > 0)
		{
			m_cd = _0024uP.SpellCoolDown;
		}
	}

	public void _0024QHA()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_PreActionExec);
		m_compEventPipe._0024NGC(p);
	}

	public void _0024rHA()
	{
		_0024ghC().ActionInitiator = this;
		m_compAction._0024AsC();
		LogicEvent p = new LogicEventActionExec(p1: true);
		m_compEventPipe._0024NGC(p);
		_0024pHA();
		p = new LogicEventPostActionExec(p1: true);
		m_compEventPipe._0024NGC(p);
		m_compPropertiesCalc._0024FqC(1);
		p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_compEventPipe._0024NGC(p);
		m_compBufContainer._0024jhC();
		foreach (ActorBufBase item in m_compBufContainer._0024LhC())
		{
			this._0024PAb(this, item);
		}
	}

	public ActorSkillBase _0024RHA()
	{
		return m_compSkill4MonsterRefiner._0024xX();
	}

	public bool _0024sHA()
	{
		return m_compSkill4MonsterRefiner._0024yX();
	}

	public int _0024SHA()
	{
		return m_compSkill4MonsterRefiner._0024YX();
	}

	public List<int> _0024tHA()
	{
		return m_compSkill4MonsterRefiner._0024ZX();
	}

	public void _0024THA()
	{
		m_compSkill4MonsterRefiner._0024zX();
	}
}
