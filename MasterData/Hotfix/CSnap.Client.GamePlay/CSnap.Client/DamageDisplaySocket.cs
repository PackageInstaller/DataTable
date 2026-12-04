using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class DamageDisplaySocket : EntityActorLogicSocket, IDamageInfoUI
{
	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
	}

	public void DisplayDamage(ApplyDamageInfo damageInfo, Vector3 position)
	{
		if (!ShouldSkipDamageDisplay(damageInfo))
		{
			DisplayDamageComponent(damageInfo.DamageNum.NormalDamageNum, isPenetrating: false, damageInfo, position);
			DisplayDamageComponent(damageInfo.DamageNum.PenetrateArmorDamageNum, isPenetrating: true, damageInfo, position + new Vector3(0f, 0.5f, 0f));
			if ((float)damageInfo.DamageNum.NormalDamageNum == 0f && (float)damageInfo.DamageNum.PenetrateArmorDamageNum == 0f)
			{
				DisplayDamageComponent((int)(float)damageInfo.DamageNum, isPenetrating: false, damageInfo, position);
			}
		}
	}

	private bool ShouldSkipDamageDisplay(ApplyDamageInfo damageInfo)
	{
		Entity entity = World.GetEntity(damageInfo.CasterEntityID);
		if (entity == null)
		{
			return false;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(World);
		if (entity2 != null && entity.HasTag(1001))
		{
			return damageInfo.CasterEntityID != entity2.ID;
		}
		return false;
	}

	private void DisplayDamageComponent(float damageAmount, bool isPenetrating, ApplyDamageInfo damageInfo, Vector3 position)
	{
		if (damageAmount != 0f)
		{
			FCreateDamageTextInfo arg = CreateDamageTextInfo(damageInfo, position);
			arg.DamageNum = (int)damageAmount;
			arg.bPenetrateArmor = isPenetrating;
			Signals.Get<CreateDamageTextSignal>().Dispatch(arg, damageInfo.DamageTags);
		}
	}

	public FCreateDamageTextInfo CreateDamageTextInfo(ApplyDamageInfo damageInfo, Vector3 position = default(Vector3))
	{
		FCreateDamageTextInfo result = new FCreateDamageTextInfo
		{
			worldPos = position,
			bIsCritical = false,
			damageType = 0,
			HitTypeMask = damageInfo.HitTypeMask,
			DamageCorrectCoe = damageInfo.DamageNum.DamageCorrectCoe
		};
		result.IsCritical = damageInfo.IsCritical;
		result.HasArmorPiercing = damageInfo.HasArmorPiercing;
		result.IsDamageCorrectCoeHigh = damageInfo.IsDamageCorrectCoeHigh;
		result.IsAlreadyPenetrated = damageInfo.IsAlreadyPenetrated;
		result.IsZeroDamage = damageInfo.IsZeroDamage;
		result.IsLargeDistanceAttenuation = damageInfo.IsLargeDistanceAttenuation;
		result.IsLowFinalDamageMultiplier = damageInfo.IsLowFinalDamageMultiplier;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			result.damageType = 1;
			result.worldPos = applyPointDamageInfo.HitPos.ToVector3();
		}
		else if (damageInfo is ApplyRadialDamageInfo)
		{
			result.damageType = 2;
		}
		return result;
	}
}
