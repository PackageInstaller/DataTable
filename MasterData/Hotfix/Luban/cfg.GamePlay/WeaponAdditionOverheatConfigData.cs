using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponAdditionOverheatConfigData : AdditionFireLogicConfigData
{
	public readonly int Key;

	public readonly float OverheatPointsTotalAmount;

	public readonly float OneShotAccumulateAmount;

	public readonly float StartDecreaseTimeUncomplete;

	public readonly float StartDecreaseTimeComplete;

	public readonly float StartDecreaseSpeedUncomplete;

	public readonly float StartDecreaseSpeedComplete;

	public readonly float FiringRateMultipleComplete;

	public readonly float DamageAddPerPointUncomplete;

	public readonly float FiringRateAddPerPointUncomplete;

	public readonly float MaxFiringRateAddUncomplete;

	public readonly List<float> DamageAddPointRange;

	public readonly List<float> DamageCoeff;

	public const int __ID__ = 893443056;

	public WeaponAdditionOverheatConfigData(ByteBuf _buf)
		: base(_buf)
	{
		Key = _buf.ReadInt();
		OverheatPointsTotalAmount = _buf.ReadFloat();
		OneShotAccumulateAmount = _buf.ReadFloat();
		StartDecreaseTimeUncomplete = _buf.ReadFloat();
		StartDecreaseTimeComplete = _buf.ReadFloat();
		StartDecreaseSpeedUncomplete = _buf.ReadFloat();
		StartDecreaseSpeedComplete = _buf.ReadFloat();
		FiringRateMultipleComplete = _buf.ReadFloat();
		DamageAddPerPointUncomplete = _buf.ReadFloat();
		FiringRateAddPerPointUncomplete = _buf.ReadFloat();
		MaxFiringRateAddUncomplete = _buf.ReadFloat();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DamageAddPointRange = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			DamageAddPointRange.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DamageCoeff = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			DamageCoeff.Add(item2);
		}
	}

	public static WeaponAdditionOverheatConfigData DeserializeWeaponAdditionOverheatConfigData(ByteBuf _buf)
	{
		return new WeaponAdditionOverheatConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return 893443056;
	}

	public override void ResolveRef(Tables tables)
	{
		base.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",OverheatPointsTotalAmount:" + OverheatPointsTotalAmount + ",OneShotAccumulateAmount:" + OneShotAccumulateAmount + ",StartDecreaseTimeUncomplete:" + StartDecreaseTimeUncomplete + ",StartDecreaseTimeComplete:" + StartDecreaseTimeComplete + ",StartDecreaseSpeedUncomplete:" + StartDecreaseSpeedUncomplete + ",StartDecreaseSpeedComplete:" + StartDecreaseSpeedComplete + ",FiringRateMultipleComplete:" + FiringRateMultipleComplete + ",DamageAddPerPointUncomplete:" + DamageAddPerPointUncomplete + ",FiringRateAddPerPointUncomplete:" + FiringRateAddPerPointUncomplete + ",MaxFiringRateAddUncomplete:" + MaxFiringRateAddUncomplete + ",DamageAddPointRange:" + StringUtil.CollectionToString(DamageAddPointRange) + ",DamageCoeff:" + StringUtil.CollectionToString(DamageCoeff) + ",}";
	}
}
