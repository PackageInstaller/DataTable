using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public int effectiveType;

	public ISerializeCustomPOD pod;

	public uint MaxStore => 5u;

	public void OnReset()
	{
		effectiveType = 0;
		pod = null;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(effectiveType);
		SerializeCustomPODUtil.SerializeObject(_buf, pod);
	}

	void ISerializeCustomPOD.DeSerialize(SInputStream _buf)
	{
		effectiveType = _buf.Read_int();
		DeSerialize(_buf);
	}

	private void DeSerialize(SInputStream _buf)
	{
		switch ((ESkillEffectiveType)effectiveType)
		{
		case ESkillEffectiveType.Damage:
		case ESkillEffectiveType.ExtraDamage:
		case ESkillEffectiveType.RemoveHp:
		case ESkillEffectiveType.DamageRedirection:
		{
			DamageResponse rObject8 = ClassPool.Get<DamageResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject8))
			{
				rObject8.Free();
				rObject8 = null;
			}
			pod = rObject8;
			break;
		}
		case ESkillEffectiveType.Summon:
		{
			SummonResponse rObject2 = ClassPool.Get<SummonResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject2))
			{
				rObject2.Free();
				rObject2 = null;
			}
			pod = rObject2;
			break;
		}
		case ESkillEffectiveType.Cure:
		case ESkillEffectiveType.CureToShield:
		case ESkillEffectiveType.Relive:
		{
			CureResponse rObject9 = ClassPool.Get<CureResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject9))
			{
				rObject9.Free();
				rObject9 = null;
			}
			pod = rObject9;
			break;
		}
		case ESkillEffectiveType.Package:
		case ESkillEffectiveType.Prefab:
		case ESkillEffectiveType.PackageActionCondition:
		{
			SkillEffectivePackageResponse rObject6 = ClassPool.Get<SkillEffectivePackageResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject6))
			{
				rObject6.Free();
				rObject6 = null;
			}
			pod = rObject6;
			break;
		}
		case ESkillEffectiveType.Buff:
		case ESkillEffectiveType.HpToShield:
		{
			BuffData rObject5 = ClassPool.Get<BuffData>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject5))
			{
				rObject5.Free();
				rObject5 = null;
			}
			pod = rObject5;
			break;
		}
		case ESkillEffectiveType.Impact:
		{
			ImpactResponse rObject3 = ClassPool.Get<ImpactResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject3))
			{
				rObject3.Free();
				rObject3 = null;
			}
			pod = rObject3;
			break;
		}
		case ESkillEffectiveType.Totem:
		{
			TotemResponse rObject7 = ClassPool.Get<TotemResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject7))
			{
				rObject7.Free();
				rObject7 = null;
			}
			pod = rObject7;
			break;
		}
		case ESkillEffectiveType.Catapult:
		{
			CatapultResponse rObject4 = ClassPool.Get<CatapultResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject4))
			{
				rObject4.Free();
				rObject4 = null;
			}
			pod = rObject4;
			break;
		}
		case ESkillEffectiveType.ExtraSkillCd:
		{
			SkillCdResponse rObject = ClassPool.Get<SkillCdResponse>();
			if (!SerializeCustomPODUtil.DeSerializeObject(_buf, ref rObject))
			{
				rObject.Free();
				rObject = null;
			}
			pod = rObject;
			break;
		}
		default:
			LogicLog.LogError($"unkown effectiveType = {effectiveType}");
			break;
		}
	}
}
