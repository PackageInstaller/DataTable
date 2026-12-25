using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorFaBao : BattleActorChar
{
	private ConfigDataFaBaoInfo _0024ig;

	protected IBattleActorFaBaoDataContainer m_fabaoDc;

	public BattleActorFaBao(ConfigDataFaBaoInfo p1, ConfigDataCharacterInfo p2)
		: base(p2)
	{
		_0024ig = p1;
	}

	protected override ICommonActorCompSkill _0024iFC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, m_fabaoDc);
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		return new BattleActorCompBasicCtx4FaBao(this, m_sourceType, BattleActorType.FaBao, m_actorId);
	}

	protected override IBattleActorCompPropertiesCalc _0024kFC()
	{
		return m_compPropertiesCalc;
	}

	protected override IBattleActorCompSkill _0024NFC()
	{
		return new BattleActorCompSkill4FaBao(this);
	}

	protected override IBattleActorCompAction _0024DJC()
	{
		return new BattleActorCompAction4FaBao(this);
	}

	protected override ICommonActorCompWeapon _0024QFC()
	{
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024rFC()
	{
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompBasic _0024RFC(bool p1 = false)
	{
		return new CommonActorCompBasicFabao(this, _0024ig.CharacterID);
	}

	protected override ICommonActorCompBattlePower _0024SFC()
	{
		return new CommonActorCompBattlePower(this, m_fabaoDc);
	}

	protected override ICommonActorCompShield _0024vFC()
	{
		return new CommonActorCompShieldFake(this);
	}

	protected override ICommonActorCompFaBao _0024VFC()
	{
		return new CommonActorCompFaBao(this, m_fabaoDc);
	}

	public override bool _0024EKC()
	{
		return _0024UI();
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		switch (p1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			p2 = 1089;
			return false;
		case FightCmdType.CastFaBaoSkill:
			p2 = 0;
			return true;
		default:
			p2 = 1110;
			return false;
		}
	}

	public override bool _0024BlC()
	{
		return false;
	}

	public override bool _0024FFC()
	{
		return false;
	}

	public override bool _0024BJC(BattleActorSourceType p1, IBattleActorCharacterDataContainer p2, IBattleActorEnv p3, Dictionary<PropertiesId, Fix64> p4 = null)
	{
		DebugUtility._0024WDb("Use BattleActorFaBao.InitFaBao");
		return false;
	}

	public bool _0024Gj(BattleActorSourceType p1, IBattleActorFaBaoDataContainer p2, IBattleActorEnv p3, Dictionary<PropertiesId, Fix64> p4 = null)
	{
		m_fabaoDc = p2;
		m_actorId = p2._0024GtC();
		int p5 = m_fabaoDc._0024etC();
		int p6 = 0;
		int p7 = 10000;
		string p8 = m_fabaoDc._0024htC();
		if (!_0024ai(m_actorId, p5, p6, p7, 0, p8, p1, p3, p4))
		{
			return false;
		}
		m_compBattlePowerCommon._0024SoE();
		return true;
	}

	public FaBaoInstanceInfo _0024hj()
	{
		return m_fabaoDc._0024gtC();
	}

	public int _0024Hj()
	{
		return _0024ig.ID;
	}

	public int _0024ij()
	{
		return m_compFaBaoCommon._0024tOC();
	}

	public Fix64 _0024Ij()
	{
		return _0024LGC(PropertiesId.PropertiesId_FaBaoEnergyInit_F);
	}

	public Fix64 _0024jj()
	{
		return _0024LGC(PropertiesId.PropertiesId_FaBaoEnergyRestore_F);
	}

	public IEnumerable<int> _0024Jj()
	{
		List<int> list = null;
		foreach (FaBaoSoulSlotInfo value in m_fabaoDc._0024gtC().SoulSlotInfos.Values)
		{
			if (value.Unlock && m_compFaBaoCommon._0024vOC(value.SlotId, out var p))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				if (!list.Contains(p))
				{
					list.Add(p);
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
