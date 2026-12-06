using System;
using System.Collections.Generic;
using UnityEngine;

public static class UnitHelper
{
	private enum DamageConstType
	{
		ConstAlpha,
		ConstBeta,
		ConstGamma,
		Random1,
		Random2,
		ArmorDmgPercent,
		CritFactor,
		CritDmgPercent,
		DamageChangeLimit
	}

	public const int MinDamage = 10;

	private static Dictionary<DamageConstType, float> _constParamDic = new Dictionary<DamageConstType, float>();

	public static bool IsFriend(BaseUnitModel unit1, BaseUnitModel unit2, bool includeSelf)
	{
		if (!includeSelf && unit1.dynamicId == unit2.dynamicId)
		{
			return false;
		}
		return UnitForcesManager.Inst.IsFriend(unit1.unitForce, unit2.unitForce);
	}

	public static bool IsEnemy(BaseUnitModel unit1, BaseUnitModel unit2)
	{
		return UnitForcesManager.Inst.IsEnemy(unit1.unitForce, unit2.unitForce);
	}

	public static bool IsNotSelf(BaseUnitModel unit1, BaseUnitModel unit2)
	{
		return unit1.dynamicId != unit2.dynamicId;
	}

	public static int GetFinalDamage(PreviewUnit previewTarget, int targetDefense, int targetMotor, bool targetHadArmor, int damageChangePercent, int damageChangeValue, bool useMainWeapon, BaseUnitCtrl target, GridVector hitPos)
	{
		bool flag = false;
		if (target.model.isSupBigUnit)
		{
			flag = target.model.IsWeaknessPoint(hitPos);
		}
		float damageConstParam = GetDamageConstParam(DamageConstType.ConstAlpha);
		float num = GetDamageConstParam(DamageConstType.ConstBeta);
		float damageConstParam2 = GetDamageConstParam(DamageConstType.ConstGamma);
		int num2 = Convert.ToInt32(GetDamageConstParam(DamageConstType.Random1) * 100f);
		int num3 = Convert.ToInt32(GetDamageConstParam(DamageConstType.Random2) * 100f);
		int num4 = Convert.ToInt32(GetDamageConstParam(DamageConstType.ArmorDmgPercent));
		int b = Convert.ToInt32(GetDamageConstParam(DamageConstType.DamageChangeLimit));
		AttributeType key = ((!useMainWeapon) ? AttributeType.SecondWeaponForce : AttributeType.WeaponForce);
		AttributeType key2 = ((!useMainWeapon) ? AttributeType.SecondDestroy : AttributeType.Destroy);
		AttributeType key3 = ((!useMainWeapon) ? AttributeType.SecondFireCtrl : AttributeType.FireCtrl);
		int weaponForce = (int)previewTarget.AttributeDic.get_Item(key);
		int num5 = (int)previewTarget.AttributeDic.get_Item(AttributeType.ForcePercent);
		int num6 = CardFormulaManager.Calc_BaseDamage(weaponForce, num5);
		float num7 = (float)targetDefense - previewTarget.AttributeDic.get_Item(key2);
		if (num7 >= 0f)
		{
			num = 1f;
		}
		float num8 = Mathf.Abs((float)targetDefense - previewTarget.AttributeDic.get_Item(key2));
		if (!previewTarget.IsTraverse)
		{
			if (num7 < 0f)
			{
				num8 = 0f;
			}
			num = 1f;
		}
		float num9 = num * num8 / (num8 + damageConstParam);
		float num10 = (previewTarget.AttributeDic.get_Item(key3) + damageConstParam2) / ((float)targetMotor + damageConstParam2);
		bool flag2 = damageChangePercent > 0;
		if (targetHadArmor)
		{
			damageChangePercent -= num4;
		}
		damageChangePercent = Mathf.Max(damageChangePercent, b);
		float num11 = 1f + (float)damageChangePercent / 100f;
		float num12 = (float)num6 * (1f - num9) * num10 * num11 + (float)damageChangeValue;
		if (flag)
		{
			num12 *= target.model.weaknessDamageRate;
		}
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("baseDamage:" + num6 + ",damageSubRate:" + num9 + ",hitModRate:" + num10 + ",changePercent:" + num11 + ",damageChangeValue:" + damageChangeValue + ",damage:" + num12);
		}
		if (num12 < 10f && num5 > 0)
		{
			num12 = 10f;
		}
		return Mathf.FloorToInt(num12);
	}

	public static int GetArmorSub()
	{
		return Convert.ToInt32(GetDamageConstParam(DamageConstType.ArmorDmgPercent));
	}

	private static float GetDamageConstParam(DamageConstType key)
	{
		if (_constParamDic.Count == 0)
		{
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicDamageFormulaParam = LogicCache.DicDamageFormulaParam;
			float value = float.Parse(dicDamageFormulaParam.get_Item("const_alpha").get_Item("value"));
			_constParamDic.Add(DamageConstType.ConstAlpha, value);
			float value2 = float.Parse(dicDamageFormulaParam.get_Item("const_beta").get_Item("value"));
			_constParamDic.Add(DamageConstType.ConstBeta, value2);
			float value3 = float.Parse(dicDamageFormulaParam.get_Item("const_gamma").get_Item("value"));
			_constParamDic.Add(DamageConstType.ConstGamma, value3);
			float value4 = float.Parse(dicDamageFormulaParam.get_Item("random1").get_Item("value"));
			_constParamDic.Add(DamageConstType.Random1, value4);
			float value5 = float.Parse(dicDamageFormulaParam.get_Item("random2").get_Item("value"));
			_constParamDic.Add(DamageConstType.Random2, value5);
			float value6 = float.Parse(dicDamageFormulaParam.get_Item("armor_dmg_percent").get_Item("value"));
			_constParamDic.Add(DamageConstType.ArmorDmgPercent, value6);
			float value7 = float.Parse(dicDamageFormulaParam.get_Item("crit_dmg_percent").get_Item("value"));
			_constParamDic.Add(DamageConstType.CritDmgPercent, value7);
			float value8 = float.Parse(dicDamageFormulaParam.get_Item("crit_factor").get_Item("value"));
			_constParamDic.Add(DamageConstType.CritFactor, value8);
			float value9 = float.Parse(dicDamageFormulaParam.get_Item("damage_change_limit").get_Item("value"));
			_constParamDic.Add(DamageConstType.DamageChangeLimit, value9);
		}
		return _constParamDic.get_Item(key);
	}

	public static BaseUnitCtrl CreateSelfByCardId(int cardId, GridVector pos)
	{
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		CardBaseModel card = new CardBaseModel().InitStaticModel(cardId, 0, 1);
		UnitInfo unitInfo = UnitInfo.CreateFromCard(card, pos, unitDynamicId);
		unitInfo.InitSkillFromConfig();
		return GameCtrl.inst.CreateSelfCharacter(unitInfo, addToUnitManager: false);
	}

	public static BaseUnitCtrl CreateEnemyByCardId(int cardId, GridVector pos)
	{
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		MonsterStaticModel card = new MonsterStaticModel(cardId, 0, 1);
		UnitInfo unitInfo = UnitInfo.CreateFromMonster(card, pos, unitDynamicId);
		unitInfo.InitSkillFromConfig();
		return GameCtrl.inst.CreateMonsterUnit(unitInfo, addToUnitManager: false);
	}

	public static void IntoBattlefield(BaseUnitCtrl unit, GridVector pos, CallbackVoid doInFormation = null)
	{
		UnitManager.Inst.AddUnitModel(unit.model);
		UnitManager.Inst.AddUnitCtrl(unit);
		unit.model.UpdatePosition(pos);
		unit.model.UpdateOriginPosition();
		unit.transform.position = MapCtrl.ToWorldPosWithHeight(pos);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		FaceTo faceTo = byPos.data.faceTo;
		unit.ChangeFaceTo(faceTo);
		unit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
		GameAudioManger.Inst.PlayVoice(unit.model.cardId, "28", null, unit.model.skinId);
		doInFormation?.Invoke();
		unit.view.ShowBirthEffect();
		unit.view.InitBloodBar(hide: false);
		unit.InitStatusTip();
		unit.model.OnEnterBattle();
		if (!GameCtrl.inst.isInFighting)
		{
		}
	}

	public static void RefreshEnemiesDangerSign(BaseUnitCtrl selfUnit)
	{
		GridVector pos = selfUnit.model.pos;
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveEnemy.get_Item(i);
			if (!WeaponSelectAndAttackHelper.IsCanAttackEnemy(baseUnitCtrl.model, selfUnit.model, attackBack: false) || !MapCtrl.inst.IsGridVisible(baseUnitCtrl.model))
			{
				continue;
			}
			if (baseUnitCtrl.UnitAI is ISPGMode iSPGMode)
			{
				if (iSPGMode.GetSPGMode() != SelfPropelledArtilleryMode.Move)
				{
					bool dangerousSign = pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= baseUnitCtrl.model.attackRangeWithoutMove;
					baseUnitCtrl.view.bottomBar?.SetDangerousSign(dangerousSign);
				}
			}
			else
			{
				bool dangerousSign2 = pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= baseUnitCtrl.model.attackRangeWithMove;
				baseUnitCtrl.view.bottomBar?.SetDangerousSign(dangerousSign2);
			}
		}
	}

	public static void HideEnemiesDangerSign()
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			allAliveEnemy.get_Item(i).view.bottomBar?.SetDangerousSign(show: false);
		}
	}

	public static IndicatorDir GetSpecialDir(int cardId)
	{
		if (cardId == 90009 || cardId == 90013)
		{
			return IndicatorDir.Bottom;
		}
		return IndicatorDir.None;
	}
}
