using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorFaBao : BattleActorChar
{
	private ConfigDataFaBaoInfo _0024ig;

	protected IBattleActorFaBaoDataContainer m_fabaoDc;

	public BattleActorFaBao(ConfigDataFaBaoInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024ig = _1;
	}

	protected override ICommonActorCompSkill _0024raC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, m_fabaoDc);
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		return new BattleActorCompBasicCtx4FaBao(this, m_sourceType, BattleActorType.FaBao, m_actorId);
	}

	protected override IBattleActorCompPropertiesCalc _0024taC()
	{
		return m_compPropertiesCalc;
	}

	protected override IBattleActorCompSkill _0024WaC()
	{
		return new BattleActorCompSkill4FaBao(this);
	}

	protected override IBattleActorCompAction _0024meC()
	{
		return new BattleActorCompAction4FaBao(this);
	}

	protected override ICommonActorCompWeapon _0024ZaC()
	{
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024aAC()
	{
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompBasic _0024AAC(bool _1 = false)
	{
		return new CommonActorCompBasicFabao(this, _0024ig.CharacterID);
	}

	protected override ICommonActorCompBattlePower _0024BAC()
	{
		return new CommonActorCompBattlePower(this, m_fabaoDc);
	}

	protected override ICommonActorCompShield _0024eAC()
	{
		return new CommonActorCompShieldFake(this);
	}

	protected override ICommonActorCompFaBao _0024EAC()
	{
		return new CommonActorCompFaBao(this, m_fabaoDc);
	}

	public override bool _0024KfC()
	{
		return _0024UI();
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		switch (_1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			_1 = 1089;
			return false;
		case FightCmdType.CastFaBaoSkill:
			_1 = 0;
			return true;
		default:
			_1 = 1110;
			return false;
		}
	}

	public override bool _0024HFC()
	{
		return false;
	}

	public override bool _0024OaC()
	{
		return false;
	}

	public override bool _0024keC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		DebugUtility._0024Pdb("Use BattleActorFaBao.InitFaBao");
		return false;
	}

	public bool _0024Gj(BattleActorSourceType _1, IBattleActorFaBaoDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		m_fabaoDc = _1;
		m_actorId = _1._0024lNC();
		int num = m_fabaoDc._0024INC();
		int num2 = 0;
		int num3 = 10000;
		string text = m_fabaoDc._0024LNC();
		if (!_0024ZH(m_actorId, num, num2, num3, 0, text, _1, _1, _1))
		{
			return false;
		}
		m_compBattlePowerCommon._0024KFE();
		return true;
	}

	public FaBaoInstanceInfo _0024hj()
	{
		return m_fabaoDc._0024KNC();
	}

	public int _0024Hj()
	{
		return _0024ig.ID;
	}

	public int _0024ij()
	{
		return m_compFaBaoCommon._0024yjC();
	}

	public Fix64 _0024Ij()
	{
		return _0024ubC(PropertiesId.PropertiesId_FaBaoEnergyInit_F);
	}

	public Fix64 _0024jj()
	{
		return _0024ubC(PropertiesId.PropertiesId_FaBaoEnergyRestore_F);
	}

	public IEnumerable<int> _0024Jj()
	{
		List<int> list = null;
		foreach (FaBaoSoulSlotInfo value in m_fabaoDc._0024KNC().SoulSlotInfos.Values)
		{
			if (value.Unlock && m_compFaBaoCommon._0024aJC(value.SlotId, out var ))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				if (!list.Contains())
				{
					list.Add();
				}
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return list;
	}
}
