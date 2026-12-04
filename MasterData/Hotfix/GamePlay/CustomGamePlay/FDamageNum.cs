using CSnap.Math;
using CSnapCheat;

namespace CustomGamePlay;

public struct FDamageNum(ObscuredFloat baseDamage)
{
	public ObscuredFloat InitTotalDamageNum = baseDamage;

	public ObscuredFloat TotalDamageNum = baseDamage;

	public ObscuredFloat NormalDamageNum = baseDamage;

	public ObscuredFloat PenetrateArmorDamageNum = 0f;

	public ObscuredFloat WeaponDamageRate = 1f;

	public ObscuredFloat DamageCorrectCoe = 1f;

	public static implicit operator ObscuredFloat(FDamageNum c)
	{
		return c.InitTotalDamageNum;
	}

	public static implicit operator FDamageNum(ObscuredFloat damage)
	{
		return new FDamageNum
		{
			InitTotalDamageNum = damage,
			NormalDamageNum = damage,
			TotalDamageNum = damage
		};
	}

	public static implicit operator float(FDamageNum c)
	{
		return c.TotalDamageNum;
	}

	public static implicit operator FDamageNum(float damage)
	{
		return new FDamageNum
		{
			InitTotalDamageNum = damage,
			NormalDamageNum = damage,
			TotalDamageNum = damage,
			PenetrateArmorDamageNum = 0f,
			WeaponDamageRate = 1f,
			DamageCorrectCoe = 1f
		};
	}

	public static implicit operator FDamageNum(int damage)
	{
		return (float)damage;
	}

	public static FDamageNum operator *(FDamageNum damage, float multiplier)
	{
		FDamageNum result = damage;
		ref ObscuredFloat initTotalDamageNum = ref result.InitTotalDamageNum;
		initTotalDamageNum = (float)initTotalDamageNum * multiplier;
		ref ObscuredFloat normalDamageNum = ref result.NormalDamageNum;
		normalDamageNum = (float)normalDamageNum * multiplier;
		ref ObscuredFloat penetrateArmorDamageNum = ref result.PenetrateArmorDamageNum;
		penetrateArmorDamageNum = (float)penetrateArmorDamageNum * multiplier;
		result.TotalDamageNum = (float)result.NormalDamageNum + (float)result.PenetrateArmorDamageNum;
		return result;
	}

	public static FDamageNum operator *(float multiplier, FDamageNum damage)
	{
		return damage * multiplier;
	}

	public static FDamageNum operator *(FDamageNum damage, int multiplier)
	{
		return damage * (float)multiplier;
	}

	public static FDamageNum operator *(int multiplier, FDamageNum damage)
	{
		return damage * (float)multiplier;
	}

	public static bool operator >(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum > b;
	}

	public static bool operator <(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum < b;
	}

	public static bool operator >=(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum >= b;
	}

	public static bool operator <=(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum <= b;
	}

	public static bool operator >(float a, FDamageNum b)
	{
		return a > (float)b.TotalDamageNum;
	}

	public static bool operator <(float a, FDamageNum b)
	{
		return a < (float)b.TotalDamageNum;
	}

	public static bool operator >=(float a, FDamageNum b)
	{
		return a >= (float)b.TotalDamageNum;
	}

	public static bool operator <=(float a, FDamageNum b)
	{
		return a <= (float)b.TotalDamageNum;
	}

	public static bool operator ==(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum == b;
	}

	public static bool operator !=(FDamageNum a, float b)
	{
		return (float)a.TotalDamageNum != b;
	}

	public override bool Equals(object obj)
	{
		if (obj is FDamageNum fDamageNum)
		{
			return TotalDamageNum.Equals(fDamageNum.TotalDamageNum);
		}
		if (obj is float other)
		{
			return TotalDamageNum.Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return TotalDamageNum.GetHashCode();
	}

	public void ChangeDamageNum(float changeNum, EModifyType modifyType)
	{
		switch (modifyType)
		{
		case EModifyType.Add:
		{
			float num = (float)NormalDamageNum + (float)PenetrateArmorDamageNum;
			if (math.abs(num) < 0.001f)
			{
				NormalDamageNum = (float)NormalDamageNum + changeNum;
				break;
			}
			NormalDamageNum = (float)NormalDamageNum + changeNum * ((float)NormalDamageNum / num);
			PenetrateArmorDamageNum = (float)PenetrateArmorDamageNum + changeNum * ((float)PenetrateArmorDamageNum / num);
			break;
		}
		case EModifyType.Multiplication:
			NormalDamageNum = (float)NormalDamageNum * changeNum;
			PenetrateArmorDamageNum = (float)PenetrateArmorDamageNum * changeNum;
			DamageCorrectCoe = (float)DamageCorrectCoe * changeNum;
			break;
		}
		TotalDamageNum = (float)NormalDamageNum + (float)PenetrateArmorDamageNum;
	}

	public void OverrideDamageNum(float penetrateArmorDamageNum, float normalDamageNum)
	{
		PenetrateArmorDamageNum = penetrateArmorDamageNum;
		NormalDamageNum = normalDamageNum;
		TotalDamageNum = (float)NormalDamageNum + (float)PenetrateArmorDamageNum;
	}
}
