using System;
using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class CharacterAttribute
{
	public static readonly float POWER_FACTOR_HP = 0.125f;

	public static readonly float POWER_FACTOR_ATTACK = 1f;

	public static readonly float POWER_FACTOR_DEFENCE = 1.35f;

	private int[] _attributes = new int[60];

	private static CharacterAttribute defaultAttribute;

	public void Reset()
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			_attributes[i] = 0;
		}
	}

	public CharacterAttribute Clone()
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		for (int i = 0; i < _attributes.Length; i++)
		{
			characterAttribute._attributes[i] = _attributes[i];
		}
		return characterAttribute;
	}

	public static CharacterAttribute Sum(params CharacterAttribute[] parts)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		for (int i = 0; i < parts.Length; i++)
		{
			for (int j = 0; j < characterAttribute._attributes.Length; j++)
			{
				characterAttribute._attributes[j] += parts[i]._attributes[j];
			}
		}
		return characterAttribute;
	}

	public static CharacterAttribute Minus(CharacterAttribute m1, CharacterAttribute m2)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		if (m1 != null && m2 != null)
		{
			for (int i = 0; i < characterAttribute._attributes.Length; i++)
			{
				characterAttribute._attributes[i] = m1._attributes[i] - m2._attributes[i];
			}
		}
		return characterAttribute;
	}

	public static CharacterAttribute operator *(CharacterAttribute ca, int pertt)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		for (int i = 0; i < ca._attributes.Length; i++)
		{
			characterAttribute._attributes[i] = ca._attributes[i] * pertt / 10000;
		}
		return characterAttribute;
	}

	public static bool Equal(CharacterAttribute ca1, CharacterAttribute ca2)
	{
		if (ca1 == null || ca2 == null)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i < 60; i++)
		{
			if (i >= ca1._attributes.Length || i >= ca2._attributes.Length || ca1._attributes[i] != ca2._attributes[i])
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public int Get(CharacterAttribKey key)
	{
		if (key >= CharacterAttribKey.Max)
		{
			return 0;
		}
		return _attributes[(int)key];
	}

	public int GetCombatValue(CharacterAttribKey key)
	{
		int num = Get(key);
		if (DCombatDefine.AttrRanges.ContainsKey(key))
		{
			(int, int) tuple = DCombatDefine.AttrRanges.get_Item(key);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			num = num.Between(item, item2);
		}
		return num;
	}

	public void Set(CharacterAttribKey key, int value)
	{
		if (key < CharacterAttribKey.Max)
		{
			_attributes[(int)key] = value;
		}
	}

	public CharacterAttribute Sum(CharacterAttribute ca)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			if (ca._attributes[i] > 0)
			{
				_attributes[i] += ca._attributes[i];
			}
		}
		return this;
	}

	public CharacterAttribute Sum(int key, int value)
	{
		if (value > 0 && key >= 0 && key < 60)
		{
			_attributes[key] += value;
		}
		return this;
	}

	public void Refresh(CharacterAttribute ca)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			_attributes[i] = ca._attributes[i];
		}
	}

	public void Refresh(GameData_Character characterData)
	{
		if (characterData != null)
		{
			GameData_MonsterAttribute monsterAttribute = GLMisc.GetMonsterAttribute(characterData);
			_attributes[0] = monsterAttribute?.hp ?? characterData.hp;
			_attributes[3] = characterData.rp;
			_attributes[1] = monsterAttribute?.attack ?? characterData.attack;
			_attributes[2] = monsterAttribute?.defence ?? characterData.defence;
			_attributes[4] = characterData.critical;
			_attributes[8] = characterData.criticalEffect;
			_attributes[9] = characterData.damageBonus;
			_attributes[10] = characterData.normalSkillDamageBonus;
			_attributes[11] = characterData.holdSkillDamageBonus;
			_attributes[12] = characterData.teamSkillDamageBonus;
			_attributes[13] = characterData.ougiSkillDamageBonus;
			_attributes[14] = characterData.switchSkillDamageBonus;
			_attributes[15] = characterData.physicDamageBonus;
			_attributes[16] = characterData.fireDamageBonus;
			_attributes[17] = characterData.thunderDamageBonus;
			_attributes[18] = characterData.iceDamageBonus;
			_attributes[19] = characterData.windDamageBonus;
			_attributes[22] = characterData.physicResist;
			_attributes[24] = characterData.recoverBonus;
			_attributes[25] = characterData.healBonus;
			_attributes[30] = characterData.rpBonus;
			_attributes[31] = characterData.slpBonus;
			_attributes[23] = characterData.shieldBreak;
			_attributes[32] = monsterAttribute?.shieldPoint ?? characterData.shieldPoint;
			_attributes[27] = characterData.fireResist;
			_attributes[28] = characterData.thunderResist;
			_attributes[29] = characterData.iceResist;
			_attributes[39] = characterData.windResist;
			_attributes[26] = characterData.defenceIgnore;
			_attributes[35] = characterData.slpBase;
			_attributes[36] = characterData.slpMax;
			_attributes[37] = 10000;
			_attributes[20] = characterData.elementMaster;
			_attributes[21] = characterData.elementReactionBonus;
			_attributes[40] = characterData.damageResist;
			_attributes[41] = characterData.buffFireDamageBonus;
			_attributes[42] = characterData.buffThunderDamageBonus;
			_attributes[43] = characterData.buffWindDamageBonus;
			_attributes[46] = characterData.switchCD;
			_attributes[49] = characterData.fireIgnore;
			_attributes[50] = characterData.thunderIgnore;
			_attributes[51] = characterData.iceIgnore;
			_attributes[52] = characterData.windIgnore;
			_attributes[53] = characterData.burningResist;
			_attributes[54] = characterData.shockingResist;
			_attributes[55] = characterData.freezingResist;
			_attributes[56] = characterData.blowingResist;
			_attributes[57] = characterData.fixingResist;
			_attributes[58] = characterData.staminaBonus;
		}
	}

	public void Refresh(GameData_CharacterLevel characterLevelData)
	{
		if (characterLevelData != null)
		{
			_attributes[0] = characterLevelData.hp;
			_attributes[3] = characterLevelData.rp;
			_attributes[1] = characterLevelData.attack;
			_attributes[2] = characterLevelData.defence;
			_attributes[4] = characterLevelData.critical;
		}
	}

	public void Refresh(GameData_CharacterAwaken characterAwakenData)
	{
		if (characterAwakenData != null)
		{
			for (int i = 0; i < 60; i++)
			{
				_attributes[i] = characterAwakenData.GetAttribute(i);
			}
		}
	}

	public void Refresh(GameData_CharacterLevelBreak characterLevelBreakData)
	{
		if (characterLevelBreakData != null)
		{
			_attributes[0] = characterLevelBreakData.hp;
			_attributes[3] = characterLevelBreakData.rp;
			_attributes[1] = characterLevelBreakData.attack;
			_attributes[2] = characterLevelBreakData.defence;
			_attributes[4] = characterLevelBreakData.critical;
		}
	}

	public void Refresh(GameData_EquipLevel equipLevelData)
	{
		if (equipLevelData != null)
		{
			_attributes[0] = equipLevelData.hp;
			_attributes[1] = equipLevelData.attack;
			_attributes[4] = equipLevelData.critical;
			_attributes[2] = equipLevelData.defence;
			_attributes[5] = equipLevelData.hpBonus;
			_attributes[6] = equipLevelData.attackBonus;
			_attributes[7] = equipLevelData.defenceBonus;
			_attributes[23] = equipLevelData.shieldBreak;
			_attributes[24] = equipLevelData.recoverBonus;
			_attributes[25] = equipLevelData.healBonus;
			_attributes[26] = equipLevelData.defenceIgnore;
		}
	}

	public void Refresh(GameData_EquipAwake equipAwakeData)
	{
		if (equipAwakeData != null)
		{
			_attributes[0] = equipAwakeData.hp;
			_attributes[1] = equipAwakeData.attack;
			_attributes[5] = equipAwakeData.hpBonus;
			_attributes[6] = equipAwakeData.attackBonus;
			_attributes[7] = equipAwakeData.defenceBonus;
			_attributes[23] = equipAwakeData.shieldBreak;
			_attributes[24] = equipAwakeData.recoverBonus;
			_attributes[25] = equipAwakeData.healBonus;
			_attributes[26] = equipAwakeData.defenceIgnore;
			_attributes[27] = equipAwakeData.fireResist;
			_attributes[28] = equipAwakeData.thunderResist;
			_attributes[29] = equipAwakeData.iceResist;
			_attributes[39] = equipAwakeData.windResist;
			_attributes[30] = equipAwakeData.rpBonus;
			_attributes[31] = equipAwakeData.slpBonus;
			_attributes[2] = equipAwakeData.defence;
			_attributes[4] = equipAwakeData.critical;
			_attributes[8] = equipAwakeData.criticalEffect;
			_attributes[9] = equipAwakeData.damageBonus;
			_attributes[10] = equipAwakeData.normalSkillDamageBonus;
			_attributes[11] = equipAwakeData.holdSkillDamageBonus;
			_attributes[12] = equipAwakeData.teamSkillDamageBonus;
			_attributes[13] = equipAwakeData.ougiSkillDamageBonus;
			_attributes[14] = equipAwakeData.switchSkillDamageBonus;
			_attributes[15] = equipAwakeData.physicDamageBonus;
			_attributes[16] = equipAwakeData.fireDamageBonus;
			_attributes[17] = equipAwakeData.thunderDamageBonus;
			_attributes[18] = equipAwakeData.iceDamageBonus;
			_attributes[19] = equipAwakeData.windDamageBonus;
			_attributes[20] = equipAwakeData.elementMaster;
			_attributes[21] = equipAwakeData.elementReactionBonus;
			_attributes[40] = equipAwakeData.damageResist;
			_attributes[41] = equipAwakeData.buffFireDamageBonus;
			_attributes[42] = equipAwakeData.buffThunderDamageBonus;
			_attributes[43] = equipAwakeData.buffWindDamageBonus;
		}
	}

	public void Refresh(GameData_EquipLevelBreak equipLevelBreakData)
	{
		if (equipLevelBreakData != null)
		{
			_attributes[0] = equipLevelBreakData.hp;
			_attributes[1] = equipLevelBreakData.attack;
			_attributes[2] = equipLevelBreakData.defence;
			_attributes[4] = equipLevelBreakData.critical;
			_attributes[8] = equipLevelBreakData.criticalEffect;
			_attributes[9] = equipLevelBreakData.damageBonus;
			_attributes[10] = equipLevelBreakData.normalSkillDamageBonus;
			_attributes[11] = equipLevelBreakData.holdSkillDamageBonus;
			_attributes[12] = equipLevelBreakData.teamSkillDamageBonus;
			_attributes[13] = equipLevelBreakData.ougiSkillDamageBonus;
			_attributes[14] = equipLevelBreakData.switchSkillDamageBonus;
			_attributes[24] = equipLevelBreakData.recoverBonus;
			_attributes[25] = equipLevelBreakData.healBonus;
			_attributes[23] = equipLevelBreakData.shieldBreak;
			_attributes[26] = equipLevelBreakData.defenceIgnore;
		}
	}

	public List<VecStr2> ToString(bool ignoreZero = false)
	{
		List<VecStr2> list = new List<VecStr2>();
		for (int i = 0; i < GlobalConfig.PanelAttribKey.Count; i++)
		{
			try
			{
				int num = (int)GlobalConfig.PanelAttribKey.get_Item(i);
				if (ignoreZero)
				{
					if (_attributes[num] > 0)
					{
						goto IL_0034;
					}
				}
				else if (_attributes[num] >= 0)
				{
					goto IL_0034;
				}
				continue;
				IL_0034:
				VecStr2 item = new VecStr2(GLMisc.GetAttributeTitle(num), GLMisc.GetAttributeValueText(num, _attributes[num]));
				list.Add(item);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		return list;
	}

	public List<VecInt2> ToValue(bool ignoreZero = true)
	{
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < _attributes.Length; i++)
		{
			if (!((_attributes[i] == 0) & ignoreZero))
			{
				list.Add(new VecInt2(i, _attributes[i]));
			}
		}
		return list;
	}

	public int ToPower(int charId)
	{
		float num = charId;
		for (int i = 0; i < _attributes.Length; i++)
		{
			switch (i)
			{
			case 0:
				num += (float)_attributes[i] * POWER_FACTOR_HP;
				break;
			case 1:
				num += (float)_attributes[i] * POWER_FACTOR_ATTACK;
				break;
			case 2:
				num += (float)_attributes[i] * POWER_FACTOR_DEFENCE;
				break;
			}
		}
		return (int)Mathf.Ceil(num);
	}
}
