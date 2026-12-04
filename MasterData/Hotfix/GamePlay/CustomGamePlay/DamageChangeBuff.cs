using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.DamageChange)]
public class DamageChangeBuff : BuffBase
{
	private List<DamageModifier> damageModifiers;

	public override void OnCreate()
	{
		damageModifiers = CollectionPool<List<DamageModifier>, DamageModifier>.Get();
		damageModifiers.Capacity = 2;
	}

	protected override void OnExecute()
	{
		if (AttchWorld != null && (AttchWorld.IsRunningDedicatedServer() || AttchWorld.IsStandalone))
		{
			EModifyType modifyType = ((buffModel.buffCfg.LogicParamB.Count > 0) ? ((EModifyType)buffModel.buffCfg.LogicParamB[0]) : EModifyType.Add);
			float modifyNum = ((buffModel.buffCfg.EffectParamA.Count > 0) ? ((float)buffModel.buffCfg.EffectParamA[0] / 1000f) : 0f);
			int applyType = ((buffModel.buffCfg.LogicParamD.Count > 0) ? buffModel.buffCfg.LogicParamD[0] : 0);
			EGamePlayTagMatchType matchType = ((buffModel.buffCfg.LogicParamC.Count > 0) ? ((EGamePlayTagMatchType)buffModel.buffCfg.LogicParamC[0]) : EGamePlayTagMatchType.HasAny);
			DamageModifier item = new DamageModifier
			{
				modifyNum = modifyNum,
				modifyType = modifyType,
				matchType = matchType,
				applyType = applyType
			};
			item.SetDamageTags(AttchWorld, buffModel.buffCfg.LogicParamA);
			damageModifiers.Add(item);
		}
	}

	public float ApplyModifier(World world, GamePlayTagContainerCfg damageTag, float value, int damageType = 0)
	{
		float num = value;
		for (int i = 0; i < damageModifiers.Count; i++)
		{
			num = damageModifiers[i].ApplyPropertyModifier(world, damageTag, num, stack, damageType);
		}
		return num;
	}

	public override void Reset()
	{
		base.Reset();
		foreach (DamageModifier damageModifier in damageModifiers)
		{
			damageModifier.Reset();
		}
		damageModifiers.Clear();
		CollectionPool<List<DamageModifier>, DamageModifier>.Release(damageModifiers);
	}
}
