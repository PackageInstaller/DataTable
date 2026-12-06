using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class DCombatCalculator : CharacterAttribute
{
	private static readonly float _HARM_RANDOM_MIN = 0.95f;

	private static readonly float _HARM_RANDOM_MAX = 1.05f;

	private static readonly string _BULLET_MECH_TOKEN0 = "[#0]";

	private static readonly string _BULLET_MECH_TOKEN1 = "[#1]";

	public static int Kd;

	public static float Ks;

	public static int Kc;

	public static int K1;

	public static int K2;

	private DCombatDefine.CombatContext _attacker;

	private DCombatDefine.CombatContext _defender;

	private List<GameData_BulletMech> _listAttackerBulletMech;

	private int _bulletHitCounter;

	private float _bulletFlyTime;

	private string _bulletAlias = string.Empty;

	private static List<DCombatBuff> _tempHarmPart_buffThunder = new List<DCombatBuff>();

	private List<DCombater> _tmp = new List<DCombater>();

	public static HarmValue CalcBuffHarm_element(int in_damageType, DCombatDefine.CombatContext in_defender, DCombatDefine.CombatContext in_attacker, float in_buffParam, int calcType = 0)
	{
		if (in_defender == null || in_attacker == null || in_defender.combater == null || in_attacker.combater == null || in_attacker.combater.BindChar == null || in_attacker.combater.BindChar.Data == null)
		{
			return HarmValue.Default;
		}
		float num = in_damageType switch
		{
			1 => in_defender.combater.GetAttributeValue(CharacterAttribKey.FireResist).ToFloat10000(), 
			2 => in_defender.combater.GetAttributeValue(CharacterAttribKey.ThunderResist).ToFloat10000(), 
			3 => in_defender.combater.GetAttributeValue(CharacterAttribKey.IceResist).ToFloat10000(), 
			4 => in_defender.combater.GetAttributeValue(CharacterAttribKey.WindResist).ToFloat10000(), 
			_ => in_defender.combater.GetAttributeValue(CharacterAttribKey.PhysicResist).ToFloat10000(), 
		};
		float num2 = in_damageType switch
		{
			1 => in_attacker.combater.GetAttributeValue(CharacterAttribKey.FireDamageBonus).ToFloat10000(), 
			2 => in_attacker.combater.GetAttributeValue(CharacterAttribKey.ThunderDamageBonus).ToFloat10000(), 
			3 => in_attacker.combater.GetAttributeValue(CharacterAttribKey.IceDamageBonus).ToFloat10000(), 
			4 => in_attacker.combater.GetAttributeValue(CharacterAttribKey.WindDamageBonus).ToFloat10000(), 
			_ => in_attacker.combater.GetAttributeValue(CharacterAttribKey.PhysicDamageBonus).ToFloat10000(), 
		};
		int num3 = 0;
		if (calcType == 2)
		{
			num3 = Mathf.FloorToInt(in_buffParam);
		}
		else
		{
			int num4 = 1;
			if (calcType == 1)
			{
				num4 = in_attacker.combater.GetAttributeValue(CharacterAttribKey.Attack);
			}
			float num5 = 1f + in_attacker.combater.GetAttributeValue(CharacterAttribKey.WeakDamageBonus).ToFloat10000();
			num3 = Mathf.FloorToInt(in_buffParam * (float)num4 * (1f + num2) * num5 * (1f - num));
		}
		return in_damageType switch
		{
			1 => new HarmValue(-1, in_attacker.combater.BindChar.Data.attackType, 0, num3, 0, 0, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0), 
			2 => new HarmValue(-1, in_attacker.combater.BindChar.Data.attackType, 0, 0, num3, 0, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0), 
			3 => new HarmValue(-1, in_attacker.combater.BindChar.Data.attackType, 0, 0, 0, num3, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0), 
			4 => new HarmValue(-1, in_attacker.combater.BindChar.Data.attackType, 0, 0, 0, 0, num3, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0), 
			_ => new HarmValue(-1, in_attacker.combater.BindChar.Data.attackType, num3, 0, 0, 0, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0), 
		};
	}

	public int CalcSameReactionBuffDamage(int in_bulletType, float in_bonus)
	{
		if (_attacker == null || _defender == null)
		{
			return 0;
		}
		float num = harmPart_base(in_bulletType switch
		{
			1 => GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_ELEMENTSTATE_DAMAGEFACTOR_BURNING), 
			2 => GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_ELEMENTSTATE_DAMAGEFACTOR_SHOCKING), 
			4 => GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_ELEMENTSTATE_DAMAGEFACTOR_BLOWING), 
			_ => 0f, 
		} * (float)getAttribute_attacker(CharacterAttribKey.Attack));
		float num2 = harmPart_extraB(in_bulletType, needCalc: true);
		float num3 = in_bulletType switch
		{
			1 => 1f + _attacker.combater.GetAttributeValue(CharacterAttribKey.BuffFireDamageBonus).ToFloat10000(), 
			2 => 1f + _attacker.combater.GetAttributeValue(CharacterAttribKey.BuffThunderDamageBonus).ToFloat10000(), 
			4 => 1f + _attacker.combater.GetAttributeValue(CharacterAttribKey.BuffWindDamageBonus).ToFloat10000(), 
			_ => 1f, 
		};
		float num4 = Mathf.Max(0f, in_bulletType switch
		{
			1 => 1f - _defender.combater.GetTempAttribute(4).ToFloat10000(), 
			2 => 1f - _defender.combater.GetTempAttribute(5).ToFloat10000(), 
			4 => 1f - _defender.combater.GetTempAttribute(6).ToFloat10000(), 
			_ => 1f, 
		});
		float num5 = harmPart_weak();
		float num6 = 1f;
		return Mathf.FloorToInt(Mathf.Max(1f, num * num2 * num3 * num4 * num5 * in_bonus * num6));
	}

	public DCombatCalculator(DCombatDefine.CombatContext in_defender, DCombatDefine.CombatContext in_attacker)
	{
		_defender = in_defender;
		_attacker = in_attacker;
	}

	public void SetAttackerBulletMech(List<GameData_BulletMech> in_listAttackerBulletMech, int in_bulletHitCounter, float in_bulletFlyTime)
	{
		_listAttackerBulletMech = in_listAttackerBulletMech;
		_bulletHitCounter = in_bulletHitCounter;
		_bulletFlyTime = in_bulletFlyTime;
	}

	public int CalcElementEndure(GameData_Bullet bulletData, string alias)
	{
		int in_int = 0;
		if (_attacker != null && _attacker.combater != null)
		{
			in_int = getAttribute_attacker(CharacterAttribKey.ElementMaster) + 10000;
		}
		return (int)((float)GLMisc.GetBulletParamAfterCombaterBuffEffect(_attacker?.combater, BulletParam.elementEndureValue, bulletData.elementEndureValue, alias) * in_int.ToFloat10000());
	}

	public HarmValue CalcReaction(int reactionDamage, GameData_Bullet bulletData)
	{
		int num = bulletData.RealDamageType(_attacker?.combater);
		float num2 = harmPart_reaction(reactionDamage);
		float num3 = harmPart_extraB(bulletData.type);
		float num4 = harmPart_damageResist();
		float num5 = harmPart_elementDefence(num);
		float num6 = harmPart_weak();
		float num7 = harmPart_randomFactor();
		float num8 = 1f;
		if (_defender?.combater?.Core != null)
		{
			num8 = (float)_defender.combater.Core.ElementEndure.GetMaxEndure(num) / 100f;
		}
		if (num8 == 0f)
		{
			num8 = 1f;
		}
		int num9 = Mathf.FloorToInt(Mathf.Max(1f, num2 * num3 * num4 * num5 * num6 * num8 * num7));
		int in_fire = 0;
		int in_thunder = 0;
		int in_ice = 0;
		int in_wind = 0;
		switch (num)
		{
		case 1:
			in_fire = num9;
			break;
		case 2:
			in_thunder = num9;
			break;
		case 3:
			in_ice = num9;
			break;
		case 4:
			in_wind = num9;
			break;
		}
		return new HarmValue(bulletData.type, 0, 0, in_fire, in_thunder, in_ice, in_wind, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 0);
	}

	private float harmPart_reaction(float reactionDamage)
	{
		if (_attacker == null)
		{
			return 0f;
		}
		float num = calc_defence();
		return reactionDamage * (float)(_attacker.level * K1 + K2) / ((float)(_attacker.level * K1 + K2) + num);
	}

	public HarmValue CalcHarm(string in_bulletAlias, int in_attackerAttckType, GameData_Bullet in_bulletData, int in_skillLogicType, float in_skillBonus, float in_factor)
	{
		if (in_bulletData == null)
		{
			return HarmValue.Default;
		}
		_bulletAlias = in_bulletAlias;
		return CalcHarm(in_bulletData.type, in_attackerAttckType, in_factor, in_bulletData.RealDamageType(_attacker?.combater), in_bulletData.shieldBreakRatio.ToFloat10000(), in_skillLogicType, in_skillBonus);
	}

	public HarmValue CalcHarm(int in_bulletType, int in_attackerAttckType, float in_factor, int in_damageType, float in_shieldBreakRatio, int in_skillLogicType, float in_skillBonus)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool out_critical = false;
		bool out_critical2 = false;
		bool out_critical3 = false;
		bool out_critical4 = false;
		bool out_critical5 = false;
		bool isWeak = false;
		switch (in_damageType)
		{
		case 0:
			num = harmPart_compose(in_bulletType, DamageElement.Physic, in_factor, in_skillLogicType, in_skillBonus, out out_critical, out isWeak);
			break;
		case 1:
			num2 = harmPart_compose(in_bulletType, DamageElement.Fire, in_factor, in_skillLogicType, in_skillBonus, out out_critical2, out isWeak);
			break;
		case 2:
			num3 = harmPart_compose(in_bulletType, DamageElement.Thunder, in_factor, in_skillLogicType, in_skillBonus, out out_critical3, out isWeak);
			break;
		case 3:
			num4 = harmPart_compose(in_bulletType, DamageElement.Ice, in_factor, in_skillLogicType, in_skillBonus, out out_critical4, out isWeak);
			break;
		case 4:
			num5 = harmPart_compose(in_bulletType, DamageElement.Wind, in_factor, in_skillLogicType, in_skillBonus, out out_critical5, out isWeak);
			break;
		}
		int in_shieldHarm = harmPart_shield(num + num2 + num3 + num4 + num5, in_shieldBreakRatio);
		int in_buffThunder = harmPart_buffThunder();
		HarmValue result = new HarmValue(in_bulletType, in_attackerAttckType, num, num2, num3, num4, num5, out_critical && num > 0, out_critical2 && num2 > 0, out_critical3 && num3 > 0, out_critical4 && num4 > 0, out_critical5 && num5 > 0, in_shieldHarm, in_buffThunder, 0);
		result.IsWeak = isWeak;
		if (result.Critical)
		{
			if (_defender != null && _defender.combater != null)
			{
				_defender.combater.CheckSkillAux(11, _attacker?.combater, _defender?.combater);
			}
			if (_attacker != null && _attacker.combater != null)
			{
				_attacker.combater.CheckSkillAux(12, _attacker?.combater, _defender?.combater);
			}
		}
		return result;
	}

	private int harmPart_shield(int in_totalDamage, float in_bulletShieldBreakRatio)
	{
		float a = (float)getAttribute_defender(CharacterAttribKey.ShieldPoint) * Ks;
		float b = (float)in_totalDamage * in_bulletShieldBreakRatio * (1f + getAttribute_attacker(CharacterAttribKey.ShieldBreak).ToFloat10000());
		return Mathf.FloorToInt(Mathf.Min(a, b));
	}

	private int harmPart_buffThunder()
	{
		if (_defender == null || _defender.combater == null)
		{
			return 0;
		}
		_tempHarmPart_buffThunder.Clear();
		_defender.combater.GetBuffOfType(13, _tempHarmPart_buffThunder);
		if (_tempHarmPart_buffThunder.Count > 0)
		{
			int num = 0;
			foreach (DCombatBuff item in _tempHarmPart_buffThunder)
			{
				num += new DCombatCalculator(_defender, item.Instigator).CalcSameReactionBuffDamage(2, item.GetCountBonus);
			}
			_tempHarmPart_buffThunder.Clear();
			return num;
		}
		_tempHarmPart_buffThunder.Clear();
		return 0;
	}

	private int harmPart_compose(int in_bulletType, DamageElement in_damageElement, float in_elementAttackFactor, int in_skillLogicType, float in_skillBonus, out bool out_critical, out bool isWeak)
	{
		float num = harmPart_base(in_elementAttackFactor);
		float num2 = harmPart_critical(out out_critical);
		float num3 = harmPart_bonusA(in_skillLogicType, in_damageElement);
		float num4 = harmPart_extraB(in_bulletType);
		float num5 = harmPart_damageResist();
		float num6 = harmPart_elementDefence((int)in_damageElement);
		float num7 = harmPart_weak();
		float num8 = harmPart_randomFactor();
		float num9 = GetBulletMechDamage();
		float num10 = 1f;
		if (_defender?.combater != null)
		{
			num10 += _defender.combater.GetWeakElementBonus((int)in_damageElement).ToFloat10000();
		}
		isWeak = num10 > 1f;
		float b = num * num2 * num3 * num4 * num5 * num6 * num7 * in_skillBonus * num10 * num8 + num9;
		_ = 0f;
		return Mathf.FloorToInt(Mathf.Max((in_elementAttackFactor == 0f) ? 0f : 1f, b));
	}

	private float harmPart_base(float in_elementAttackFactor)
	{
		if (_attacker == null)
		{
			return 0f;
		}
		float num = calc_defence();
		float num2 = (float)(_attacker.level * K1 + K2) / ((float)(_attacker.level * K1 + K2) + num);
		return in_elementAttackFactor * num2;
	}

	private float calc_defence()
	{
		return (float)getAttribute_defender(CharacterAttribKey.Defence) - (float)_defender.baseAttributes.Get(CharacterAttribKey.Defence) * getAttribute_attacker(CharacterAttribKey.DefenceIgnore).ToFloat10000();
	}

	private float harmPart_critical(out bool out_critical)
	{
		out_critical = criticalCheck();
		if (out_critical)
		{
			return getAttribute_attacker(CharacterAttribKey.CriticalEffect).ToFloat10000();
		}
		return 1f;
	}

	private float harmPart_bonusA(int in_skillLogicType, DamageElement in_damageElement)
	{
		float num = 1f;
		num += getAttribute_attacker(CharacterAttribKey.DamageBonus).ToFloat10000();
		switch (in_skillLogicType)
		{
		case 1:
			num += getAttribute_attacker(CharacterAttribKey.NormalSkillDamageBonus).ToFloat10000();
			break;
		case 10:
			num += getAttribute_attacker(CharacterAttribKey.HoldSkillDamageBonus).ToFloat10000();
			break;
		case 0:
			num += getAttribute_attacker(CharacterAttribKey.TeamSkillDamageBonus).ToFloat10000();
			break;
		case 5:
			num += getAttribute_attacker(CharacterAttribKey.OugiSkillDamageBonus).ToFloat10000();
			break;
		case 4:
			num += getAttribute_attacker(CharacterAttribKey.SwitchSkillDamageBonus).ToFloat10000();
			break;
		}
		switch (in_damageElement)
		{
		case DamageElement.Physic:
			num += getAttribute_attacker(CharacterAttribKey.PhysicDamageBonus).ToFloat10000();
			break;
		case DamageElement.Fire:
			num += getAttribute_attacker(CharacterAttribKey.FireDamageBonus).ToFloat10000();
			break;
		case DamageElement.Thunder:
			num += getAttribute_attacker(CharacterAttribKey.ThunderDamageBonus).ToFloat10000();
			break;
		case DamageElement.Ice:
			num += getAttribute_attacker(CharacterAttribKey.IceDamageBonus).ToFloat10000();
			break;
		case DamageElement.Wind:
			num += getAttribute_attacker(CharacterAttribKey.WindDamageBonus).ToFloat10000();
			break;
		}
		return num;
	}

	private float harmPart_extraB(int in_bulletType, bool needCalc = false)
	{
		float num = 1f;
		if (needCalc || in_bulletType > 4)
		{
			num += getAttribute_attacker(CharacterAttribKey.ElementReactionBonus).ToFloat10000();
			if (_attacker?.combater != null)
			{
				num += _attacker.combater.GetReactionDamageBonus(in_bulletType).ToFloat10000();
			}
		}
		return num;
	}

	private float harmPart_elementDefence(int elemType)
	{
		return Mathf.Clamp(1f - elemType switch
		{
			0 => getAttribute_defender(CharacterAttribKey.PhysicResist).ToFloat10000() - (float)getAttribute_attacker(CharacterAttribKey.PhysicIgnore), 
			1 => getAttribute_defender(CharacterAttribKey.FireResist).ToFloat10000() - (float)getAttribute_attacker(CharacterAttribKey.FireIgnore), 
			2 => getAttribute_defender(CharacterAttribKey.ThunderResist).ToFloat10000() - (float)getAttribute_attacker(CharacterAttribKey.ThunderIgnore), 
			3 => getAttribute_defender(CharacterAttribKey.IceResist).ToFloat10000() - (float)getAttribute_attacker(CharacterAttribKey.IceIgnore), 
			4 => getAttribute_defender(CharacterAttribKey.WindResist).ToFloat10000() - (float)getAttribute_attacker(CharacterAttribKey.WindIgnore), 
			_ => 0f, 
		}, 0f, 2f);
	}

	private float harmPart_damageResist()
	{
		if (_defender != null)
		{
			float b = 1f - getAttribute_defender(CharacterAttribKey.DamageResist).ToFloat10000();
			return Mathf.Max(0f, b);
		}
		return 1f;
	}

	private float harmPart_weak()
	{
		if (_attacker != null)
		{
			return 1f + getAttribute_attacker(CharacterAttribKey.WeakDamageBonus).ToFloat10000();
		}
		return 1f;
	}

	private float harmPart_randomFactor()
	{
		return Random.Range(_HARM_RANDOM_MIN, _HARM_RANDOM_MAX);
	}

	private bool criticalCheck()
	{
		int attribute_attacker = getAttribute_attacker(CharacterAttribKey.Critical);
		return GLMisc.GetUnityRandom(1, Kc) <= attribute_attacker;
	}

	private int getAttribute_attacker(CharacterAttribKey type)
	{
		return getAttribute(type, _attacker);
	}

	private int getAttribute_defender(CharacterAttribKey type)
	{
		return getAttribute(type, _defender);
	}

	private int getAttribute(CharacterAttribKey type, DCombatDefine.CombatContext context)
	{
		int result = 0;
		if (context == null)
		{
			return result;
		}
		result = context.attributes.GetValue(type);
		if (context.combater != null)
		{
			result = context.combater.CalcValueAfterBuff(result, type);
		}
		if (_listAttackerBulletMech != null && _listAttackerBulletMech.Count > 0)
		{
			result = getBulletMechResult(type, result, (context != _attacker) ? 1 : 0);
		}
		if (DCombatDefine.AttrRanges.ContainsKey(type))
		{
			(int, int) tuple = DCombatDefine.AttrRanges.get_Item(type);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			result = result.Between(item, item2);
		}
		return result;
	}

	public bool IsBulletMechEffected(GameData_BulletMech in_mechData)
	{
		if (in_mechData == null)
		{
			return false;
		}
		DCombater in_dc = ((_attacker == null) ? null : _attacker.combater);
		string unlockString = GLMisc.GetUnlockString(in_mechData.UnlockParam);
		if (!GLMisc.IsUnlockParamFullFill(in_dc, unlockString))
		{
			return false;
		}
		if (in_mechData.effectType != 1)
		{
			return false;
		}
		bool flag = false;
		List<List<string>> list;
		if (in_mechData.condition.Contains('$'))
		{
			list = in_mechData.condition.ParseCommonMultiStrFromStr_cache('$', ';');
			flag = true;
		}
		else
		{
			list = in_mechData.condition.ParseCommonMultiStrFromStr_cache();
		}
		for (int i = 0; i < list.Count; i++)
		{
			List<string> list2 = list.get_Item(i);
			if (list2.Count == 0)
			{
				return false;
			}
			switch (list2.get_Item(0).ToInt())
			{
			case 1:
			{
				if (list2.Count != 3 || _defender == null || _defender.combater == null)
				{
					return false;
				}
				string op = list2.get_Item(1);
				long hp = _defender.combater.Hp;
				long in_v3 = (long)((float)_defender.combater.MaxHp * list2.get_Item(2).ToInt().ToFloat10000());
				bool flag5 = Misc.LongCompare(op, hp, in_v3);
				if (flag & flag5)
				{
					return true;
				}
				if (!flag && !flag5)
				{
					return false;
				}
				break;
			}
			case 8:
			{
				if (list2.Count != 3 || _attacker == null || _attacker.combater == null)
				{
					return false;
				}
				string op3 = list2.get_Item(1);
				long hp2 = _attacker.combater.Hp;
				long in_v6 = (long)((float)_attacker.combater.MaxHp * list2.get_Item(2).ToInt().ToFloat10000());
				bool flag11 = Misc.LongCompare(op3, hp2, in_v6);
				if (flag & flag11)
				{
					return true;
				}
				if (!flag && !flag11)
				{
					return false;
				}
				break;
			}
			case 2:
				if (flag)
				{
					return true;
				}
				break;
			case 3:
				if (flag)
				{
					return true;
				}
				break;
			case 4:
				if (_defender == null || _defender.combater == null)
				{
					return false;
				}
				if (list2.Count == 2)
				{
					string in_alias2 = list2.get_Item(1);
					bool flag9 = _defender.combater.HasBuffOfAlias(in_alias2);
					if (flag & flag9)
					{
						return true;
					}
					if (!flag && !flag9)
					{
						return false;
					}
					break;
				}
				if (list2.Count == 4)
				{
					string in_buffAlias2 = list2.get_Item(1);
					DCombatBuff oneBuffOfAlias3 = _defender.combater.GetOneBuffOfAlias(in_buffAlias2);
					int in_v5 = 0;
					if (oneBuffOfAlias3 != null)
					{
						in_v5 = oneBuffOfAlias3.Count;
					}
					int result2 = 0;
					int.TryParse(list2.get_Item(3), out result2);
					bool flag10 = Misc.IntCompare(list2.get_Item(2), in_v5, result2);
					if (flag & flag10)
					{
						return true;
					}
					if (!flag && !flag10)
					{
						return false;
					}
					break;
				}
				return false;
			case 5:
			{
				if ((list2.Count != 4 && list2.Count != 5) || _attacker == null || _attacker.combater == null || _attacker.combater.BindChar == null)
				{
					return false;
				}
				_tmp.Clear();
				Singleton<DCombatManager>.Get().GetValidHostileCombaters(_attacker.combater.BindChar, withNeutral: false, ref _tmp);
				float num = list2.get_Item(2).ToInt();
				int num2 = 0;
				string text = null;
				if (list2.Count == 5)
				{
					text = list2.get_Item(4);
				}
				for (int j = 0; j < _tmp.Count; j++)
				{
					if (_tmp.get_Item(j) != null && _tmp.get_Item(j).BindChar != null && GLMisc.GetGroundDistance(_tmp.get_Item(j).BindChar.Position, _attacker.combater.BindChar.Position) < num)
					{
						if (text == null)
						{
							num2++;
						}
						else if (_tmp.get_Item(j).HasBuffOfAlias(text))
						{
							num2++;
						}
					}
				}
				int in_v7 = list2.get_Item(3).ToInt();
				bool flag12 = Misc.IntCompare(list2.get_Item(1), num2, in_v7);
				if (flag & flag12)
				{
					return true;
				}
				if (!flag && !flag12)
				{
					return false;
				}
				break;
			}
			case 6:
				if (_attacker == null || _attacker.combater == null)
				{
					return false;
				}
				if (list2.Count == 2)
				{
					string in_alias = list2.get_Item(1);
					bool flag3 = _attacker.combater.HasBuffOfAlias(in_alias);
					if (flag & flag3)
					{
						return true;
					}
					if (!flag && !flag3)
					{
						return false;
					}
					break;
				}
				if (list2.Count == 4)
				{
					string in_buffAlias = list2.get_Item(1);
					DCombatBuff oneBuffOfAlias = _attacker.combater.GetOneBuffOfAlias(in_buffAlias);
					int in_v2 = 0;
					if (oneBuffOfAlias != null)
					{
						in_v2 = oneBuffOfAlias.Count;
					}
					int result = 0;
					int.TryParse(list2.get_Item(3), out result);
					bool flag4 = Misc.IntCompare(list2.get_Item(2), in_v2, result);
					if (flag & flag4)
					{
						return true;
					}
					if (!flag && !flag4)
					{
						return false;
					}
					break;
				}
				return false;
			case 7:
			{
				if (list2.Count != 3 || _attacker == null || _attacker.combater == null || _attacker.combater.BindChar == null || _defender == null || _defender.combater == null || _defender.combater.BindChar == null)
				{
					return false;
				}
				string op2 = list2.get_Item(1);
				float groundDistance = GLMisc.GetGroundDistance(_attacker.combater.BindChar.Position, _defender.combater.BindChar.Position);
				float in_v4 = list2.get_Item(2).ToFloat();
				bool flag7 = Misc.FloatCompare(op2, groundDistance, in_v4);
				if (flag & flag7)
				{
					return true;
				}
				if (!flag && !flag7)
				{
					return false;
				}
				break;
			}
			case 9:
			{
				if (list2.Count != 2 || _defender == null || _defender.combater == null || _defender.combater.BindChar == null)
				{
					return false;
				}
				string in_key = list2.get_Item(1);
				bool flag8 = _defender.combater.BindChar.Data.alias.LineSpliteContain_and(in_key);
				if (flag & flag8)
				{
					return true;
				}
				if (!flag && !flag8)
				{
					return false;
				}
				break;
			}
			case 10:
			{
				if (list2.Count < 4 || _defender == null || _defender.combater == null || _defender.combater.BindChar == null)
				{
					return false;
				}
				list2.get_Item(1);
				DCombatBuff oneBuffOfAlias2 = _defender.combater.GetOneBuffOfAlias(list2.get_Item(1));
				if (oneBuffOfAlias2 == null)
				{
					return false;
				}
				DCombatBuffRecord dCombatBuffRecord = oneBuffOfAlias2 as DCombatBuffRecord;
				bool flag6 = Misc.FloatCompare(list2.get_Item(2), dCombatBuffRecord.time, list2.get_Item(3).ToFloat());
				if (flag & flag6)
				{
					return true;
				}
				if (!flag && !flag6)
				{
					return false;
				}
				break;
			}
			case 12:
			{
				if ((list2.Count != 4 && list2.Count != 5) || _attacker == null || _attacker.combater == null || _attacker.combater.BindChar == null)
				{
					return false;
				}
				_tmp.Clear();
				Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_attacker.combater.BindChar, ref _tmp);
				float num3 = list2.get_Item(2).ToInt();
				int num4 = 0;
				string text2 = null;
				if (list2.Count == 5)
				{
					text2 = list2.get_Item(4);
				}
				for (int k = 0; k < _tmp.Count; k++)
				{
					if (_tmp.get_Item(k) != null && _tmp.get_Item(k).BindChar != null && GLMisc.GetGroundDistance(_tmp.get_Item(k).BindChar.Position, _attacker.combater.BindChar.Position) < num3)
					{
						if (text2 == null)
						{
							num4++;
						}
						else if (_tmp.get_Item(k).HasBuffOfAlias(text2))
						{
							num4++;
						}
					}
				}
				int in_v8 = list2.get_Item(3).ToInt();
				bool flag13 = Misc.IntCompare(list2.get_Item(1), num4, in_v8);
				if (flag & flag13)
				{
					return true;
				}
				if (!flag && !flag13)
				{
					return false;
				}
				break;
			}
			case 13:
				if (_defender == null || _defender.combater == null)
				{
					return false;
				}
				if (list2.Count == 4)
				{
					int show = list2.get_Item(1).ToInt();
					List<DCombatBuff> buffOfShow = _defender.combater.GetBuffOfShow(show);
					bool flag2 = false;
					if (buffOfShow != null)
					{
						int in_v = list2.get_Item(3).ToInt();
						flag2 = Misc.IntCompare(list2.get_Item(2), buffOfShow.Count, in_v);
						if (flag & flag2)
						{
							return true;
						}
						if (!flag && !flag2)
						{
							return false;
						}
					}
					break;
				}
				return false;
			}
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	private int getBulletMechResult(CharacterAttribKey type, int oriValue, int target)
	{
		int num = oriValue;
		if (_listAttackerBulletMech != null && _listAttackerBulletMech.Count > 0)
		{
			for (int i = 0; i < _listAttackerBulletMech.Count; i++)
			{
				GameData_BulletMech gameData_BulletMech = _listAttackerBulletMech.get_Item(i);
				if (gameData_BulletMech == null || gameData_BulletMech.effectAttribute != (int)type || gameData_BulletMech.effectMath.IsNullOrEmpty() || gameData_BulletMech.effectTarget != target)
				{
					continue;
				}
				string text = gameData_BulletMech.effectMath;
				if (text.Contains(_BULLET_MECH_TOKEN1))
				{
					text = text.Replace(_BULLET_MECH_TOKEN1, oriValue.ToString());
				}
				if (text.Contains(_BULLET_MECH_TOKEN0))
				{
					float num2 = 0f;
					List<List<string>> list = gameData_BulletMech.condition.ParseCommonMultiStrFromStr_cache();
					if (list.Count > 0)
					{
						List<string> list2 = list.get_Item(0);
						if (list2.Count > 0)
						{
							switch (list2.get_Item(0).ToInt())
							{
							case 1:
								if (_defender != null && _defender.combater != null)
								{
									num2 = _defender.combater.HpRatio10000;
								}
								break;
							case 2:
								num2 = _bulletHitCounter;
								break;
							case 3:
								num2 = _bulletFlyTime;
								break;
							case 4:
								if (_defender != null && _defender.combater != null && list2.Count >= 2)
								{
									string in_buffAlias3 = list2.get_Item(1);
									DCombatBuff oneBuffOfAlias3 = _defender.combater.GetOneBuffOfAlias(in_buffAlias3);
									num2 = ((oneBuffOfAlias3 == null) ? 0f : ((float)oneBuffOfAlias3.Count));
								}
								break;
							case 5:
							{
								if (_attacker == null || _attacker.combater == null || !(_attacker.combater.BindChar != null) || (list2.Count != 4 && list2.Count != 5))
								{
									break;
								}
								float num4 = list2.get_Item(2).ToInt();
								_tmp.Clear();
								Singleton<DCombatManager>.Get().GetValidHostileCombaters(_attacker.combater.BindChar, withNeutral: false, ref _tmp);
								string text3 = null;
								if (list2.Count == 5)
								{
									text3 = list2.get_Item(4);
								}
								for (int k = 0; k < _tmp.Count; k++)
								{
									if (_tmp.get_Item(k) != null && _tmp.get_Item(k).BindChar != null && GLMisc.GetGroundDistance(_tmp.get_Item(k).BindChar.Position, _attacker.combater.BindChar.Position) < num4)
									{
										if (text3 == null)
										{
											num2++;
										}
										else if (_tmp.get_Item(k).HasBuffOfAlias(text3))
										{
											num2++;
										}
									}
								}
								break;
							}
							case 6:
								if (_attacker != null && _attacker.combater != null && list2.Count >= 2)
								{
									string in_buffAlias2 = list2.get_Item(1);
									DCombatBuff oneBuffOfAlias2 = _attacker.combater.GetOneBuffOfAlias(in_buffAlias2);
									num2 = ((oneBuffOfAlias2 == null) ? 0f : ((float)oneBuffOfAlias2.Count));
								}
								break;
							case 7:
								if (_attacker != null && _attacker.combater != null && _attacker.combater.BindChar != null && _defender != null && _defender.combater != null && _defender.combater.BindChar != null && list2.Count == 3)
								{
									num2 = GLMisc.GetGroundDistance(_attacker.combater.BindChar.Position, _defender.combater.BindChar.Position);
								}
								break;
							case 8:
								if (_attacker != null && _attacker.combater != null)
								{
									num2 = _attacker.combater.HpRatio10000;
								}
								break;
							case 10:
								if (list2.Count >= 4 && _defender != null && _defender.combater != null && _defender.combater.BindChar != null)
								{
									string in_buffAlias = list2.get_Item(1);
									DCombatBuff oneBuffOfAlias = _defender.combater.GetOneBuffOfAlias(in_buffAlias);
									if (oneBuffOfAlias != null)
									{
										num2 = (oneBuffOfAlias as DCombatBuffRecord).time;
									}
								}
								break;
							case 11:
								if (list2.Count >= 2 && _attacker?.combater != null)
								{
									num2 = ((!(list2.get_Item(1) != "0") || list2.get_Item(1).ToInt() != 0) ? ((float)_attacker.combater.GetAttributeValue((CharacterAttribKey)list2.get_Item(1).ToInt())) : ((float)_attacker.combater.GetSpecialValue(list2.get_Item(1))));
								}
								break;
							case 12:
							{
								if (_attacker == null || _attacker.combater == null || !(_attacker.combater.BindChar != null) || (list2.Count != 4 && list2.Count != 5))
								{
									break;
								}
								float num3 = list2.get_Item(2).ToInt();
								_tmp.Clear();
								Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_attacker.combater.BindChar, ref _tmp);
								string text2 = null;
								if (list2.Count == 5)
								{
									text2 = list2.get_Item(4);
								}
								for (int j = 0; j < _tmp.Count; j++)
								{
									if (_tmp.get_Item(j) != null && _tmp.get_Item(j).BindChar != null && GLMisc.GetGroundDistance(_tmp.get_Item(j).BindChar.Position, _attacker.combater.BindChar.Position) < num3)
									{
										if (text2 == null)
										{
											num2++;
										}
										else if (_tmp.get_Item(j).HasBuffOfAlias(text2))
										{
											num2++;
										}
									}
								}
								break;
							}
							case 13:
								if (_defender != null && _defender.combater != null && list2.Count >= 2)
								{
									int show = list2.get_Item(1).ToInt();
									List<DCombatBuff> buffOfShow = _defender.combater.GetBuffOfShow(show);
									if (buffOfShow != null)
									{
										num2 = buffOfShow.Count;
									}
								}
								break;
							}
						}
					}
					string conditionValueMath = gameData_BulletMech.conditionValueMath;
					if (!conditionValueMath.IsNullOrEmpty() && conditionValueMath.Contains(_BULLET_MECH_TOKEN0))
					{
						conditionValueMath = conditionValueMath.Replace(_BULLET_MECH_TOKEN0, num2.ToString());
						num2 = CalcMechValue(conditionValueMath);
					}
					text = text.Replace(_BULLET_MECH_TOKEN0, num2.ToString());
				}
				num += CalcMechValue(text);
			}
		}
		return num;
	}

	private int CalcMechValue(string str)
	{
		if (str.IsNullOrEmpty())
		{
			return 0;
		}
		if (!str.Contains('|'))
		{
			return str.ToInt();
		}
		string[] array = str.Split('|');
		if (array.Length < 2)
		{
			return 0;
		}
		string[] array2 = array[1].Split(';');
		switch (array[0].ToInt())
		{
		case 0:
			return array[1].ToInt();
		case 1:
			if (array2.Length >= 3)
			{
				float in_v = array2[0].ToFloat();
				string op = array2[1];
				float in_v2 = array2[2].ToFloat();
				float num5 = Misc.FloatCalc(op, in_v, in_v2);
				if (array2.Length >= 4)
				{
					num5 = Mathf.Min(array2[3].ToFloat(), num5);
				}
				return (int)num5;
			}
			break;
		case 2:
			if (array2.Length >= 3)
			{
				float num = array2[0].ToFloat();
				float num2 = array2[1].ToFloat();
				float num3 = array2[2].ToFloat();
				float num4 = Mathf.Floor(num / num2) * num3;
				if (array2.Length >= 4)
				{
					num4 = Mathf.Min(array2[3].ToFloat(), num4);
				}
				return (int)num4;
			}
			break;
		}
		return 0;
	}

	private int GetBulletMechDamage()
	{
		int num = 0;
		if (_listAttackerBulletMech != null && _listAttackerBulletMech.Count > 0)
		{
			for (int i = 0; i < _listAttackerBulletMech.Count; i++)
			{
				GameData_BulletMech gameData_BulletMech = _listAttackerBulletMech.get_Item(i);
				if (gameData_BulletMech == null || gameData_BulletMech.elseMath.IsNullOrEmpty())
				{
					continue;
				}
				string[] array = gameData_BulletMech.elseMath.Split(';');
				if (array.Length != 3)
				{
					continue;
				}
				int num2 = array[0].ToInt();
				string s = array[1];
				float mul = array[2].ToInt().ToFloat10000();
				if (!int.TryParse(s, out var result))
				{
					result = -1;
				}
				if (result > -1)
				{
					DCombater dCombater = ((num2 != 0) ? _attacker?.combater : _defender?.combater);
					if (dCombater != null)
					{
						int attributeValue = dCombater.GetAttributeValue((CharacterAttribKey)result);
						num += attributeValue.Multi(mul);
					}
				}
			}
		}
		return num;
	}
}
