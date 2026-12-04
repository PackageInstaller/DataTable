using System.Collections.Generic;
using System.Text;

namespace CustomGamePlay;

public struct DamageSettlementContext
{
	public static StringBuilder sb;

	public bool IsDebugLogOpen;

	public uint CasterEntityId;

	public uint TargetEntityId;

	public float InitDamage;

	public float InitDamageWeapon;

	public float FinalCalculateDamage;

	public float FinalDamage;

	public float FinalDamageArmor;

	public float FinalDamageHealth;

	public int isKill;

	public int damageType;

	public int isRealDamage;

	public int isPartDamage;

	public int partEnum;

	public float partFix;

	public int isImmume;

	public int isHealthImmume;

	public float penetrateArmorDamagePercent;

	public float monsterAttributeAttackRate;

	public float weaponDistanceAttenuationCoeff;

	public float multiWeaponCharge;

	public float multiWeaponOverheat;

	public float multiWeaponEnergy;

	public float casterDamageRate;

	public float hurtDamageRate;

	public float fireColliderHurtRate;

	public float weaponDamageRate;

	public float weaponArmorDamageRate;

	public float healthDamageRate;

	public float armorDamageRate;

	public float weaknessDamageRate;

	public float toMonsterDamageRate;

	public float dealMonsterDamageRate;

	public float roleHurtDamageRate;

	public float denfenseRate;

	public float multiplyCauseDamageRate;

	public float armorDamageReductionRate;

	public float healthDamageReductionRate;

	public bool shouldApplySettlementRates;

	public string GetDebugLog(Dictionary<uint, float> BDRaiseValue, List<int>? tags)
	{
		if (!IsDebugLogOpen)
		{
			return string.Empty;
		}
		if (sb == null)
		{
			sb = new StringBuilder();
		}
		sb.Clear();
		sb.Append("[DamageLog]");
		sb.Append(CasterEntityId).Append('|').Append(TargetEntityId)
			.Append('|')
			.Append(InitDamage.ToString("0.###"))
			.Append('|')
			.Append(InitDamageWeapon.ToString("0.###"))
			.Append('|')
			.Append(FinalCalculateDamage.ToString("0.###"))
			.Append('|')
			.Append(FinalDamage.ToString("0.###"))
			.Append('|')
			.Append(FinalDamageArmor.ToString("0.###"))
			.Append('|')
			.Append(FinalDamageHealth.ToString("0.###"))
			.Append('|')
			.Append(isKill.ToString())
			.Append('|')
			.Append(damageType.ToString())
			.Append('|')
			.Append(isRealDamage.ToString())
			.Append('|')
			.Append(isPartDamage.ToString())
			.Append('|')
			.Append(partEnum.ToString())
			.Append('|')
			.Append(partFix.ToString("0.###"))
			.Append('|')
			.Append(isImmume.ToString())
			.Append('|')
			.Append(isHealthImmume.ToString())
			.Append('|')
			.Append(penetrateArmorDamagePercent.ToString("0.###"))
			.Append('|')
			.Append(monsterAttributeAttackRate.ToString("0.###"))
			.Append('|')
			.Append(weaponDistanceAttenuationCoeff.ToString("0.###"))
			.Append('|')
			.Append(multiWeaponCharge.ToString("0.###"))
			.Append('|')
			.Append(multiWeaponOverheat.ToString("0.###"))
			.Append('|')
			.Append(multiWeaponEnergy.ToString("0.###"))
			.Append('|')
			.Append(casterDamageRate.ToString("0.###"))
			.Append('|')
			.Append(hurtDamageRate.ToString("0.###"))
			.Append('|')
			.Append(fireColliderHurtRate.ToString("0.###"))
			.Append('|')
			.Append(weaponDamageRate.ToString("0.###"))
			.Append('|')
			.Append(weaponArmorDamageRate.ToString("0.###"))
			.Append('|')
			.Append(healthDamageRate.ToString("0.###"))
			.Append('|')
			.Append(armorDamageRate.ToString("0.###"))
			.Append('|')
			.Append(weaknessDamageRate.ToString("0.###"))
			.Append('|')
			.Append(toMonsterDamageRate.ToString("0.###"))
			.Append('|')
			.Append(dealMonsterDamageRate.ToString("0.###"))
			.Append('|')
			.Append(roleHurtDamageRate.ToString("0.###"))
			.Append('|')
			.Append(denfenseRate.ToString("0.###"))
			.Append('|')
			.Append(multiplyCauseDamageRate.ToString("0.###"))
			.Append('|')
			.Append(armorDamageReductionRate.ToString("0.###"))
			.Append('|')
			.Append(healthDamageReductionRate.ToString("0.###"));
		sb.Append('|');
		if (tags != null && tags.Count > 0)
		{
			int count = tags.Count;
			int num = 0;
			foreach (int tag in tags)
			{
				sb.Append(tag);
				if (num < count - 1)
				{
					sb.Append(":");
				}
				num++;
			}
		}
		sb.Append('|');
		sb.Append("[BdRaise]");
		if (BDRaiseValue != null)
		{
			int count2 = BDRaiseValue.Count;
			int num2 = 0;
			foreach (var (num5, num6) in BDRaiseValue)
			{
				sb.Append($"{num5}:{num6:0.###}");
				if (++num2 < count2)
				{
					sb.Append("|");
				}
			}
		}
		string result = sb.ToString();
		sb.Clear();
		return result;
	}
}
