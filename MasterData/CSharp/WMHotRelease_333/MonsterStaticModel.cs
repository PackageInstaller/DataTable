using System.Collections.Generic;
using UnityEngine;

public class MonsterStaticModel
{
	public WMInt CardId { get; protected set; }

	public WMInt Level { get; protected set; }

	public WMInt Elite { get; protected set; }

	public WMInt SkinId { get; protected set; }

	public string NumberNormal { get; protected set; }

	public string ResPath { get; protected set; }

	public List<ArmyType> ArmyTypes { get; protected set; } = new List<ArmyType>();

	public List<ArmyFamily> ArmyFamilys { get; protected set; } = new List<ArmyFamily>();

	public ArmySpecify ArmySpecify { get; protected set; }

	public ArmySoldier ArmySoldier { get; protected set; }

	public SpecialArmy SpecialArmy { get; protected set; }

	public BattleGroup BattleGroup { get; protected set; }

	public bool CanTurn { get; protected set; }

	public bool CanMove { get; protected set; }

	public WMInt Hp { get; protected set; }

	public WMInt CausalAmend { get; protected set; }

	public WMInt FireCtrl { get; protected set; }

	public WMInt SecondFireCtrl { get; protected set; }

	public WMInt Destroy { get; protected set; }

	public WMInt SecondDestroy { get; protected set; }

	public WMInt Armor { get; protected set; }

	public WMInt Defense { get; protected set; }

	public WMInt MotorValue { get; protected set; }

	public bool CanAttackBack { get; protected set; }

	public WMInt WeaponForce { get; protected set; }

	public WMInt SecondWeaponForce { get; protected set; }

	public string Desc { get; protected set; }

	public Dictionary<string, WMInt> SkillActiveLvDic { get; protected set; } = new Dictionary<string, WMInt>();

	public List<int> ActiveSkillList { get; protected set; } = new List<int>();

	public int SelectAppendSkillId { get; protected set; }

	public List<string> SpecialitySkillId { get; protected set; } = new List<string>();

	public List<int> SpecialitySkillLv { get; protected set; } = new List<int>();

	public int PassiveSkillId { get; protected set; } = -1;

	public Vector2 PaintingBattlePosJl { get; protected set; }

	public Vector2 PaintingBattleScaleJl { get; protected set; }

	public Vector2 PaintingBattlePosXx { get; protected set; }

	public Vector2 PaintingBattleScaleXx { get; protected set; }

	public string mainWeaponAttackPosConfigStr { get; protected set; }

	public string secondWeaponAttackPosConfigStr { get; protected set; }

	public List<GridVector> mainAttackOffsets { get; protected set; }

	public List<GridVector> secondAttackOffsets { get; protected set; }

	public CardEliteStaticInfo EliteStaticInfo { get; protected set; }

	public List<List<GridVector>> weaknessPoints { get; protected set; }

	public GridVector corePos { get; protected set; } = GridVector.INVALID;

	public bool attackRangeCenterIsCore { get; protected set; }

	public float weaknessDamageRate { get; protected set; }

	public bool isBoss { get; protected set; }

	public MonsterStaticModel(int cardId, int elite, int lv)
	{
		if (!LogicCache.DicMonsterConfig.ContainsKey(cardId))
		{
			Debug.LogError("没有此敌人卡ID：" + cardId + "  敌人卡牌id应该大于" + 10000);
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMonsterConfig.get_Item(cardId);
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicMonsterCardSkinConfig.get_Item(cardId + "_1");
		CardId = int.Parse(readOnlyDictionary.get_Item("id"));
		Elite = elite;
		SkinId = 1;
		Level = lv;
		NumberNormal = readOnlyDictionary.get_Item("number_normal");
		string[] array = readOnlyDictionary.get_Item("army_type").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ArmyTypes.Add((ArmyType)int.Parse(array[i]));
		}
		if (readOnlyDictionary.ContainsKey("family") && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("family")))
		{
			string[] array2 = readOnlyDictionary.get_Item("family").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				ArmyFamilys.Add((ArmyFamily)int.Parse(array2[j]));
			}
		}
		ArmySpecify = (ArmySpecify)int.Parse(readOnlyDictionary.get_Item("army_specify"));
		ArmySoldier = (ArmySoldier)int.Parse(readOnlyDictionary.get_Item("army_soldier"));
		SpecialArmy = (SpecialArmy)int.Parse(readOnlyDictionary.get_Item("special_soldier"));
		BattleGroup = (BattleGroup)int.Parse(readOnlyDictionary.get_Item("battle_group"));
		CanTurn = int.Parse(readOnlyDictionary.get_Item("can_turn")) == 1;
		CanMove = int.Parse(readOnlyDictionary.get_Item("can_move")) == 1;
		CanAttackBack = readOnlyDictionary.get_Item("attack_back") == "1";
		Desc = readOnlyDictionary.get_Item("desc");
		isBoss = readOnlyDictionary.get_Item("boss") == "1";
		weaknessPoints = GetWeaknessPoints(readOnlyDictionary.get_Item("weakness"));
		string text = readOnlyDictionary.get_Item("center");
		corePos = ((!string.IsNullOrEmpty(text)) ? GridVector.FromString(text) : GridVector.INVALID);
		attackRangeCenterIsCore = readOnlyDictionary.get_Item("rangeCenterType") == "1";
		weaknessDamageRate = ((!string.IsNullOrEmpty(readOnlyDictionary.get_Item("weaknessDamageRate"))) ? float.Parse(readOnlyDictionary.get_Item("weaknessDamageRate")) : 1f);
		EliteStaticInfo = CardEliteStaticInfoCache.inst.Get(cardId.ToString(), elite.ToString());
		string text2 = LogicUtils.BattleModleSex(cardId.ToString(), readOnlyDictionary2.get_Item("battle_model"));
		ResPath = Define.ModelPathRoot + text2;
		PaintingBattlePosJl = LogicUtils.StringToVector2(readOnlyDictionary2.get_Item("painting_battle_pos_jl"), ",");
		PaintingBattleScaleJl = LogicUtils.StringToVector2(readOnlyDictionary2.get_Item("painting_battle_scale_jl"), ",");
		if (PaintingBattleScaleJl == Vector2.zero)
		{
			PaintingBattleScaleJl = Vector2.one;
		}
		PaintingBattlePosXx = LogicUtils.StringToVector2(readOnlyDictionary2.get_Item("painting_battle_pos_xx"), ",");
		PaintingBattleScaleXx = LogicUtils.StringToVector2(readOnlyDictionary2.get_Item("painting_battle_scale_xx"), ",");
		if (PaintingBattleScaleXx == Vector2.zero)
		{
			PaintingBattleScaleXx = Vector2.one;
		}
		mainWeaponAttackPosConfigStr = readOnlyDictionary.get_Item("main_attack_range").ToString();
		secondWeaponAttackPosConfigStr = readOnlyDictionary.get_Item("second_attack_range").ToString();
		mainAttackOffsets = MapGridRange.CalcRange(mainWeaponAttackPosConfigStr);
		secondAttackOffsets = MapGridRange.CalcRange(secondWeaponAttackPosConfigStr);
		CalcNoBonus();
	}

	private List<List<GridVector>> GetWeaknessPoints(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		List<List<GridVector>> list = new List<List<GridVector>>();
		string[] array = str.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('_');
			List<GridVector> list2 = new List<GridVector>();
			for (int j = 0; j < array2.Length; j++)
			{
				list2.Add(GridVector.FromString(array2[j]));
			}
			list.Add(list2);
		}
		return list;
	}

	private void CalcNoBonus()
	{
		Hp = CardFormulaManager.Calc_Hp(EliteStaticInfo, Level, 0, 0);
		Armor = CardFormulaManager.Calc_Armor(EliteStaticInfo, Level, 0, 0);
		WeaponForce = CardFormulaManager.Calc_MainWeaponForce(EliteStaticInfo, Level, 0, 0);
		SecondWeaponForce = CardFormulaManager.Calc_SecondWeaponForce(EliteStaticInfo, Level, 0, 0);
		MotorValue = CardFormulaManager.Calc_MotorValue(EliteStaticInfo, Level, 0, 0);
		Defense = CardFormulaManager.Calc_Defense(EliteStaticInfo, Level, 0, 0);
		CausalAmend = CardFormulaManager.Calc_Causal(EliteStaticInfo, Level, 0, 0);
		FireCtrl = CardFormulaManager.Calc_FireCtrl(EliteStaticInfo, Level, 0, 0);
		SecondFireCtrl = CardFormulaManager.Calc_SecondFireCtrl(EliteStaticInfo, Level, 0, 0);
		Destroy = CardFormulaManager.Calc_Destroy(EliteStaticInfo, Level, 0);
		SecondDestroy = CardFormulaManager.Calc_SecondDestroy(EliteStaticInfo, Level, 0);
	}
}
