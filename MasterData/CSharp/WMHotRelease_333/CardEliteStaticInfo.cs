using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CardEliteStaticInfo
{
	private IReadOnlyDictionary<string, string> _staticEliteDic;

	public string NumberBasic { get; protected set; }

	public int MoveValue { get; protected set; }

	public int BaseHp { get; private set; }

	public int HpAdd { get; protected set; }

	public WeaponModel MainWeapon { get; protected set; }

	public WeaponModel SecondWeapon { get; protected set; }

	public int BaseWeaponForce { get; protected set; }

	public int SecondBaseWeaponForce { get; protected set; }

	public int WeaponForceAdd { get; protected set; }

	public int SecondWeaponForceAdd { get; protected set; }

	public int MainWeaponForcePercent { get; protected set; }

	public int SecondWeaponForcePercent { get; protected set; }

	public int BaseCausalAmend { get; private set; }

	public int CausalAdd { get; protected set; }

	public int BaseFireCtrl { get; private set; }

	public int SecondBaseFireCtrl { get; private set; }

	public int FireCtrlAdd { get; protected set; }

	public int SecondFireCtrlAdd { get; protected set; }

	public int LvBase { get; protected set; }

	public int LvMax { get; protected set; }

	public int BaseDestroy { get; private set; }

	public int SecondBaseDestroy { get; private set; }

	public int DestroyAdd { get; protected set; }

	public int SecondDestroyAdd { get; protected set; }

	public float Crit { get; protected set; }

	public int BaseArmor { get; protected set; }

	public int ArmorAdd { get; protected set; }

	public int BaseDefense { get; protected set; }

	public int DefenseAdd { get; protected set; }

	public int BaseMotorValue { get; protected set; }

	public int MotorValueAdd { get; protected set; }

	public AttackWeaponType attackToAirType { get; protected set; }

	public AttackWeaponType attackBackToAirType { get; protected set; }

	public AttackWeaponType attackToLandType { get; protected set; }

	public AttackWeaponType attackBackToLandType { get; protected set; }

	public AttackWeaponType attackToSeaType { get; protected set; }

	public AttackWeaponType attackBackToSeaType { get; protected set; }

	public string attackToAirTimeline { get; protected set; }

	public string attackBackToAirTimeline { get; protected set; }

	public string attackToLandTimeline { get; protected set; }

	public string attackBackToLandTimeline { get; protected set; }

	public int weapon1TargetCount { get; protected set; }

	public int weapon2TargetCount { get; protected set; }

	public IReadOnlyDictionary<string, string> staticEliteDic
	{
		[CompilerGenerated]
		get
		{
			return _staticEliteDic;
		}
	}

	public CardEliteStaticInfo(string cardIdStr, string eliteStr)
	{
		int num = int.Parse(cardIdStr);
		int num2 = int.Parse(eliteStr);
		IReadOnlyDictionary<string, string> readOnlyDictionary;
		if (Define.CardIdIsMonster(num))
		{
			try
			{
				readOnlyDictionary = LogicCache.DicMonsterEliteConfig.get_Item(num).get_Item(num2);
			}
			catch
			{
				Debug.LogWarning("没有找到怪物卡对应的强化阶段配置, cardId:" + num + "  强化阶段:" + num2);
				readOnlyDictionary = LogicCache.DicMonsterEliteConfig.get_Item(num).get_Item(0);
			}
		}
		else if (LogicCache.DicCardEliteConfig.get_Item(num).ContainsKey(num2))
		{
			readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(num).get_Item(num2);
		}
		else
		{
			Debug.LogWarning("卡牌没有找到对应的精锐阶段,临时用0阶代替. cardId:" + num + " 概念强化:" + num2);
			readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(num).get_Item(0);
		}
		_staticEliteDic = readOnlyDictionary;
		InitStaticValue(readOnlyDictionary);
	}

	private void InitStaticValue(IReadOnlyDictionary<string, string> staticEliteDic)
	{
		NumberBasic = staticEliteDic.get_Item("number_basic");
		MoveValue = int.Parse(staticEliteDic.get_Item("move_value"));
		BaseHp = int.Parse(staticEliteDic.get_Item("base_hp"));
		HpAdd = int.Parse(staticEliteDic.get_Item("hp_add"));
		LvBase = int.Parse(staticEliteDic.get_Item("base_lv"));
		LvMax = int.Parse(staticEliteDic.get_Item("max_lv"));
		BaseDestroy = int.Parse(staticEliteDic.get_Item("base_destroy"));
		SecondBaseDestroy = int.Parse(staticEliteDic.get_Item("base_second_destroy"));
		DestroyAdd = int.Parse(staticEliteDic.get_Item("destroy_add"));
		SecondDestroyAdd = int.Parse(staticEliteDic.get_Item("second_destroy_add"));
		BaseArmor = int.Parse(staticEliteDic.get_Item("base_armor"));
		ArmorAdd = int.Parse(staticEliteDic.get_Item("armor_add"));
		BaseCausalAmend = int.Parse(staticEliteDic.get_Item("base_causal"));
		CausalAdd = int.Parse(staticEliteDic.get_Item("causal_add"));
		BaseFireCtrl = int.Parse(staticEliteDic.get_Item("base_fire_ctrl"));
		SecondBaseFireCtrl = int.Parse(staticEliteDic.get_Item("base_fire_ctrl2"));
		FireCtrlAdd = int.Parse(staticEliteDic.get_Item("fire_ctrl_add"));
		SecondFireCtrlAdd = int.Parse(staticEliteDic.get_Item("fire_ctrl2_add"));
		Crit = float.Parse(staticEliteDic.get_Item("crit"));
		BaseDefense = int.Parse(staticEliteDic.get_Item("defense_front"));
		DefenseAdd = int.Parse(staticEliteDic.get_Item("defense_add"));
		BaseMotorValue = int.Parse(staticEliteDic.get_Item("motor_value"));
		MotorValueAdd = int.Parse(staticEliteDic.get_Item("motor_add"));
		BaseWeaponForce = int.Parse(staticEliteDic.get_Item("weapon1_force"));
		SecondBaseWeaponForce = int.Parse(staticEliteDic.get_Item("weapon2_force"));
		WeaponForceAdd = int.Parse(staticEliteDic.get_Item("weapon1_force_add"));
		SecondWeaponForceAdd = int.Parse(staticEliteDic.get_Item("weapon2_force_add"));
		MainWeaponForcePercent = int.Parse(staticEliteDic.get_Item("weapon1_force_percent"));
		SecondWeaponForcePercent = int.Parse(staticEliteDic.get_Item("weapon2_force_percent"));
		MainWeapon = new WeaponModel();
		MainWeapon.WeaponCombo = int.Parse(staticEliteDic.get_Item("weapon1_combo"));
		MainWeapon.WeaponComboMax = int.Parse(staticEliteDic.get_Item("weapon1_combo_max"));
		MainWeapon.WeaponShootWay = (WeaponShootWay)int.Parse(staticEliteDic.get_Item("weapon1_shoot_way"));
		MainWeapon.canTriggerMaxHit = MainWeapon.WeaponComboMax > MainWeapon.WeaponCombo;
		SecondWeapon = new WeaponModel();
		SecondWeapon.WeaponCombo = int.Parse(staticEliteDic.get_Item("weapon2_combo"));
		SecondWeapon.WeaponComboMax = int.Parse(staticEliteDic.get_Item("weapon2_combo_max"));
		SecondWeapon.WeaponShootWay = (WeaponShootWay)int.Parse(staticEliteDic.get_Item("weapon2_shoot_way"));
		SecondWeapon.canTriggerMaxHit = SecondWeapon.WeaponComboMax > SecondWeapon.WeaponCombo;
		attackToAirType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_to_air_type"));
		attackBackToAirType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_back_to_air_type"));
		attackToLandType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_to_land_type"));
		attackBackToLandType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_back_to_land_type"));
		attackToSeaType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_to_sea_type"));
		attackBackToSeaType = (AttackWeaponType)int.Parse(staticEliteDic.get_Item("attack_back_to_sea_type"));
		attackToAirTimeline = staticEliteDic.get_Item("attack_to_air_timeline");
		attackBackToAirTimeline = staticEliteDic.get_Item("attack_back_to_air_timeline");
		attackToLandTimeline = staticEliteDic.get_Item("attack_to_land_timeline");
		attackBackToLandTimeline = staticEliteDic.get_Item("attack_back_to_land_timeline");
		weapon1TargetCount = int.Parse(staticEliteDic.get_Item("weapon1_target_count"));
		if (weapon1TargetCount == 0)
		{
			weapon1TargetCount = 1;
		}
		weapon2TargetCount = int.Parse(staticEliteDic.get_Item("weapon2_target_count"));
		if (weapon2TargetCount == 0)
		{
			weapon2TargetCount = 1;
		}
	}
}
