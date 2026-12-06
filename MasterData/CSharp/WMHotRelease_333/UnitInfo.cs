using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class UnitInfo
{
	public int unitDynamicId { get; protected set; }

	public int cardId { get; protected set; }

	public int level { get; protected set; }

	public int Elite { get; protected set; }

	public int Stars { get; protected set; }

	public int SkinId { get; protected set; }

	public GridVector InitPos { get; protected set; }

	public int Hp { get; protected set; }

	public int Armor { get; protected set; }

	public int MoveValue { get; protected set; }

	public bool CanTurn { get; protected set; }

	public bool CanMove { get; protected set; }

	public int FieldOfView { get; protected set; }

	public List<ArmyType> ArmyTypes { get; protected set; } = new List<ArmyType>();

	public List<ArmyFamily> ArmyFamilys { get; protected set; } = new List<ArmyFamily>();

	public ArmySpecify ArmySpecify { get; protected set; }

	public ArmySoldier ArmySoldier { get; protected set; }

	public SpecialArmy SpecialArmy { get; protected set; }

	public DefenceArea DefenceArea { get; protected set; }

	public BattleGroup BattleGroup { get; protected set; }

	public bool IsSummoned { get; protected set; }

	public AIType AIType { get; protected set; }

	public string Name { get; protected set; }

	public string NumberBasic { get; protected set; }

	public string BattleHeadPath { get; protected set; }

	public string BattleSmallHeadPath { get; protected set; }

	public string ResPath { get; protected set; }

	public string headPath { get; protected set; }

	public List<ElementBrokenData> brokenDatas { get; protected set; } = new List<ElementBrokenData>();

	public string finalPath { get; protected set; }

	public string extraPath { get; protected set; }

	public bool canBeDestroy { get; protected set; } = true;

	public bool canClick { get; protected set; }

	public bool needHideWhenStart { get; protected set; } = true;

	public bool isVisibleInFOW { get; protected set; }

	public bool needShowInBattle { get; protected set; } = true;

	public List<string> dxEffectAfterBroken { get; protected set; } = new List<string>();

	public bool needCameraFocusWhenTrigger { get; protected set; }

	public bool needFocusEffectRotate { get; protected set; }

	public bool isRotateByCamera { get; protected set; }

	public string mainWeaponAttackPosConfigStr { get; protected set; }

	public string secondWeaponAttackPosConfigStr { get; protected set; }

	public List<GridVector> mainWeaponAttackPosOffset { get; protected set; } = new List<GridVector>();

	public List<GridVector> secondWeaponAttackPosOffset { get; protected set; } = new List<GridVector>();

	public int WeaponForce { get; protected set; }

	public int SecondWeaponForce { get; protected set; }

	public int MainWeaponForcePercent { get; protected set; }

	public int SecondWeaponForcePercent { get; protected set; }

	public WeaponModel mainWeaponModel { get; protected set; }

	public WeaponModel secondWeaponModel { get; protected set; }

	public int Defense { get; protected set; }

	public Dictionary<string, int> SkillActiveLvDic { get; protected set; } = new Dictionary<string, int>();

	public List<int> ActiveSkillList { get; protected set; } = new List<int>();

	public int AppendSkillId { get; protected set; }

	public int PassiveSkillId { get; protected set; }

	public List<string> SpecialitySkillId { get; protected set; } = new List<string>();

	public int AppendSkillLv { get; protected set; }

	public int PassiveSkillLv { get; protected set; }

	public List<int> SpecialitySkillLv { get; protected set; } = new List<int>();

	public int MotorValue { get; protected set; }

	public int Causal { get; protected set; }

	public int FireCtrl { get; protected set; }

	public int SecondFireCtrl { get; protected set; }

	public float Crit { get; protected set; }

	public int Destroy { get; protected set; }

	public int SecondDestroy { get; protected set; }

	public bool CanAttackBack { get; protected set; }

	public string Desc { get; protected set; }

	public List<List<GridVector>> weaknessPoints { get; protected set; }

	public GridVector corePos { get; protected set; } = GridVector.INVALID;

	public bool attackRangeCenterIsCore { get; protected set; }

	public float weaknessDamageRate { get; protected set; }

	public bool isBoss { get; protected set; }

	public Vector2 PaintingBattlePosJl { get; protected set; }

	public Vector2 PaintingBattleScaleJl { get; protected set; }

	public Vector2 PaintingBattlePosXx { get; protected set; }

	public Vector2 PaintingBattleScaleXx { get; protected set; }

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

	public Dictionary<string, int> KitPos { get; protected set; } = new Dictionary<string, int>();

	public void SetHp(int hp)
	{
		Hp = hp;
	}

	public void SetWeaponForce(int force)
	{
		WeaponForce = force;
	}

	public void SetDefense(int defense)
	{
		Defense = defense;
	}

	public void SetDestroy(int destroy)
	{
		Destroy = destroy;
	}

	public void SetFireCtrl(int fireCtrl)
	{
		FireCtrl = fireCtrl;
	}

	public void SetMotor(int motorValue)
	{
		MotorValue = motorValue;
	}

	public void SetElite(int elite)
	{
		Elite = elite;
	}

	public void SetMoveValue(int moveValue)
	{
		MoveValue = moveValue;
	}

	public void SetLevel(int level)
	{
		this.level = level;
	}

	public static UnitInfo CreateFromCard(CardBaseModel card, GridVector initPos, int unitDynamicId)
	{
		UnitInfo unitInfo = new UnitInfo();
		CardEliteStaticInfo eliteStaticInfo = card.EliteStaticInfo;
		unitInfo.unitDynamicId = unitDynamicId;
		unitInfo.cardId = card.CardId;
		unitInfo.level = card.Level;
		unitInfo.Elite = card.Elite;
		unitInfo.Stars = card.Stars;
		unitInfo.SkinId = card.SkinId;
		unitInfo.InitPos = initPos;
		unitInfo.Hp = card.Hp;
		unitInfo.Armor = card.Armor;
		unitInfo.MoveValue = eliteStaticInfo.MoveValue;
		unitInfo.CanTurn = card.CanTurn;
		unitInfo.CanMove = card.CanMove;
		unitInfo.ArmyTypes.AddRange(card.ArmyTypes);
		unitInfo.ArmyFamilys.AddRange(card.ArmyFamilys);
		unitInfo.ArmySpecify = card.ArmySpecify;
		unitInfo.ArmySoldier = card.ArmySoldier;
		unitInfo.SpecialArmy = card.SpecialArmy;
		unitInfo.DefenceArea = card.DefenceArea;
		unitInfo.BattleGroup = card.BattleGroup;
		unitInfo.IsSummoned = card.IsSummoned;
		unitInfo.AIType = card.AIType;
		unitInfo.Name = card.NumberNormal;
		unitInfo.NumberBasic = eliteStaticInfo.NumberBasic;
		unitInfo.BattleHeadPath = card.SkinInfo.BattleHeadPath;
		unitInfo.BattleSmallHeadPath = card.SkinInfo.BattleSmallHeadPath;
		unitInfo.ResPath = card.SkinInfo.BattleModelPath;
		unitInfo.WeaponForce = card.WeaponForce;
		unitInfo.SecondWeaponForce = card.SecondWeaponForce;
		unitInfo.MainWeaponForcePercent = eliteStaticInfo.MainWeaponForcePercent;
		unitInfo.SecondWeaponForcePercent = eliteStaticInfo.SecondWeaponForcePercent;
		unitInfo.mainWeaponModel = eliteStaticInfo.MainWeapon;
		unitInfo.secondWeaponModel = eliteStaticInfo.SecondWeapon;
		unitInfo.Defense = card.Defense;
		unitInfo.MotorValue = card.MotorValue;
		unitInfo.Causal = card.CausalAmend;
		unitInfo.FireCtrl = card.FireCtrl;
		unitInfo.SecondFireCtrl = card.SecondFireCtrl;
		unitInfo.Crit = eliteStaticInfo.Crit;
		unitInfo.Destroy = card.Destroy;
		unitInfo.SecondDestroy = card.SecondDestroy;
		unitInfo.CanAttackBack = true;
		unitInfo.Desc = string.Empty;
		unitInfo.FieldOfView = card.FieldOfView;
		unitInfo.mainWeaponAttackPosConfigStr = card.mainWeaponAttackPosConfigStr;
		unitInfo.secondWeaponAttackPosConfigStr = card.secondWeaponAttackPosConfigStr;
		unitInfo.mainWeaponAttackPosOffset.AddRange(card.mainAttackOffsets);
		unitInfo.secondWeaponAttackPosOffset.AddRange(card.secondAttackOffsets);
		foreach (KeyValuePair<string, int> item in card.SkillActiveLvDic)
		{
			unitInfo.SkillActiveLvDic.Add(item.Key, item.Value);
		}
		unitInfo.ActiveSkillList.AddRange(card.ActiveSkillList);
		unitInfo.AppendSkillId = card.CommandSkillId;
		unitInfo.PassiveSkillId = card.PassiveSkillId;
		unitInfo.SpecialitySkillId.AddRange(card.TacticsSkillId);
		unitInfo.SpecialitySkillLv.AddRange(card.TacticsSkillLv);
		unitInfo.PaintingBattlePosJl = card.SkinInfo.PaintingBattlePosJl;
		unitInfo.PaintingBattleScaleJl = card.SkinInfo.PaintingBattleScaleJl;
		unitInfo.PaintingBattlePosXx = card.SkinInfo.PaintingBattlePosXx;
		unitInfo.PaintingBattleScaleXx = card.SkinInfo.PaintingBattleScaleXx;
		unitInfo.attackToAirType = eliteStaticInfo.attackToAirType;
		unitInfo.attackBackToAirType = eliteStaticInfo.attackBackToAirType;
		unitInfo.attackToLandType = eliteStaticInfo.attackToLandType;
		unitInfo.attackBackToLandType = eliteStaticInfo.attackBackToLandType;
		unitInfo.attackToAirTimeline = eliteStaticInfo.attackToAirTimeline;
		unitInfo.attackBackToAirTimeline = eliteStaticInfo.attackBackToAirTimeline;
		unitInfo.attackToLandTimeline = eliteStaticInfo.attackToLandTimeline;
		unitInfo.attackBackToLandTimeline = eliteStaticInfo.attackBackToLandTimeline;
		unitInfo.attackToSeaType = eliteStaticInfo.attackToSeaType;
		unitInfo.attackBackToSeaType = eliteStaticInfo.attackBackToSeaType;
		unitInfo.weapon1TargetCount = eliteStaticInfo.weapon1TargetCount;
		unitInfo.weapon2TargetCount = eliteStaticInfo.weapon2TargetCount;
		foreach (KeyValuePair<string, int> kitPo in card.KitPos)
		{
			unitInfo.KitPos.Add(kitPo.Key, kitPo.Value);
		}
		return unitInfo;
	}

	public static UnitInfo CreateFromMonster(MonsterStaticModel card, GridVector initPos, int unitDynamicId)
	{
		UnitInfo unitInfo = new UnitInfo();
		CardEliteStaticInfo eliteStaticInfo = card.EliteStaticInfo;
		unitInfo.unitDynamicId = unitDynamicId;
		unitInfo.cardId = card.CardId;
		unitInfo.level = card.Level;
		unitInfo.Elite = card.Elite;
		unitInfo.Stars = 1;
		unitInfo.SkinId = card.SkinId;
		unitInfo.InitPos = initPos;
		unitInfo.Hp = card.Hp;
		unitInfo.Armor = card.Armor;
		unitInfo.MoveValue = eliteStaticInfo.MoveValue;
		unitInfo.CanTurn = card.CanTurn;
		unitInfo.CanMove = card.CanMove;
		unitInfo.ArmyTypes.AddRange(card.ArmyTypes);
		unitInfo.ArmyFamilys.AddRange(card.ArmyFamilys);
		unitInfo.ArmySpecify = card.ArmySpecify;
		unitInfo.ArmySoldier = card.ArmySoldier;
		unitInfo.SpecialArmy = card.SpecialArmy;
		unitInfo.BattleGroup = card.BattleGroup;
		unitInfo.Name = card.NumberNormal;
		unitInfo.NumberBasic = eliteStaticInfo.NumberBasic;
		unitInfo.BattleHeadPath = string.Concat("CardFace/BattleSelectUnitInfoEnemy/info_mon_tx_", card.CardId, ".png");
		unitInfo.BattleSmallHeadPath = string.Concat("CardFace/BattleSelectAttackTarget_Monster/zd-tx-", card.CardId, ".png");
		unitInfo.ResPath = card.ResPath;
		unitInfo.WeaponForce = card.WeaponForce;
		unitInfo.SecondWeaponForce = card.SecondWeaponForce;
		unitInfo.MainWeaponForcePercent = eliteStaticInfo.MainWeaponForcePercent;
		unitInfo.SecondWeaponForcePercent = eliteStaticInfo.SecondWeaponForcePercent;
		unitInfo.mainWeaponModel = eliteStaticInfo.MainWeapon;
		unitInfo.secondWeaponModel = eliteStaticInfo.SecondWeapon;
		unitInfo.Defense = card.Defense;
		unitInfo.MotorValue = card.MotorValue;
		unitInfo.Causal = card.CausalAmend;
		unitInfo.FireCtrl = card.FireCtrl;
		unitInfo.SecondFireCtrl = card.SecondFireCtrl;
		unitInfo.Crit = eliteStaticInfo.Crit;
		unitInfo.Destroy = card.Destroy;
		unitInfo.SecondDestroy = card.SecondDestroy;
		unitInfo.CanAttackBack = card.CanAttackBack;
		unitInfo.Desc = string.Empty;
		if (card.weaknessPoints != null)
		{
			unitInfo.weaknessPoints = new List<List<GridVector>>();
			foreach (List<GridVector> weaknessPoint in card.weaknessPoints)
			{
				unitInfo.weaknessPoints.Add(new List<GridVector>(weaknessPoint));
			}
		}
		unitInfo.attackRangeCenterIsCore = card.attackRangeCenterIsCore;
		unitInfo.weaknessDamageRate = card.weaknessDamageRate;
		unitInfo.corePos = card.corePos;
		unitInfo.mainWeaponAttackPosConfigStr = card.mainWeaponAttackPosConfigStr;
		unitInfo.secondWeaponAttackPosConfigStr = card.secondWeaponAttackPosConfigStr;
		unitInfo.mainWeaponAttackPosOffset.AddRange(card.mainAttackOffsets);
		unitInfo.secondWeaponAttackPosOffset.AddRange(card.secondAttackOffsets);
		foreach (KeyValuePair<string, WMInt> item in card.SkillActiveLvDic)
		{
			unitInfo.SkillActiveLvDic.Add(item.Key, item.Value);
		}
		unitInfo.ActiveSkillList.AddRange(card.ActiveSkillList);
		unitInfo.AppendSkillId = card.SelectAppendSkillId;
		unitInfo.PassiveSkillId = card.PassiveSkillId;
		unitInfo.SpecialitySkillId.AddRange(card.SpecialitySkillId);
		unitInfo.SpecialitySkillLv.AddRange(card.SpecialitySkillLv);
		unitInfo.PaintingBattlePosJl = card.PaintingBattlePosJl;
		unitInfo.PaintingBattleScaleJl = card.PaintingBattleScaleJl;
		unitInfo.PaintingBattlePosXx = card.PaintingBattlePosXx;
		unitInfo.PaintingBattleScaleXx = card.PaintingBattleScaleXx;
		unitInfo.attackToAirType = eliteStaticInfo.attackToAirType;
		unitInfo.attackBackToAirType = eliteStaticInfo.attackBackToAirType;
		unitInfo.attackToLandType = eliteStaticInfo.attackToLandType;
		unitInfo.attackBackToLandType = eliteStaticInfo.attackBackToLandType;
		unitInfo.attackToAirTimeline = eliteStaticInfo.attackToAirTimeline;
		unitInfo.attackBackToAirTimeline = eliteStaticInfo.attackBackToAirTimeline;
		unitInfo.attackToLandTimeline = eliteStaticInfo.attackToLandTimeline;
		unitInfo.attackBackToLandTimeline = eliteStaticInfo.attackBackToLandTimeline;
		unitInfo.attackToSeaType = eliteStaticInfo.attackToSeaType;
		unitInfo.attackBackToSeaType = eliteStaticInfo.attackBackToSeaType;
		unitInfo.weapon1TargetCount = eliteStaticInfo.weapon1TargetCount;
		unitInfo.weapon2TargetCount = eliteStaticInfo.weapon2TargetCount;
		unitInfo.isBoss = card.isBoss;
		return unitInfo;
	}

	public static UnitInfo CreateFromBlockUnit(BlockUnitStaticModel card, GridVector initPos, int unitDynamicId)
	{
		UnitInfo unitInfo = new UnitInfo();
		unitInfo.unitDynamicId = unitDynamicId;
		unitInfo.cardId = card.CardId;
		unitInfo.InitPos = initPos;
		unitInfo.Hp = card.Hp;
		unitInfo.ArmyTypes.Add(card.armyType);
		unitInfo.ArmySoldier = ArmySoldier.BlockUnit;
		unitInfo.SpecialArmy = SpecialArmy.No;
		unitInfo.Name = card.Name;
		unitInfo.CanAttackBack = false;
		unitInfo.Desc = string.Empty;
		unitInfo.canClick = card.canClick;
		unitInfo.needHideWhenStart = card.needHideWhenStart;
		unitInfo.isVisibleInFOW = card.isVisibleInFOW;
		unitInfo.needShowInBattle = card.showInBattle;
		unitInfo.needCameraFocusWhenTrigger = card.needCameraFocusWhenTrigger;
		unitInfo.needFocusEffectRotate = card.needFocusEffectRotate;
		unitInfo.isRotateByCamera = card.isRotateByCamera;
		unitInfo.dxEffectAfterBroken.AddRange(card.dxEffectAfterBroken);
		unitInfo.ResPath = card.battleModel;
		unitInfo.brokenDatas.AddRange(card.brokenDatas);
		unitInfo.headPath = card.headPath;
		unitInfo.finalPath = card.finalPath;
		unitInfo.extraPath = card.extraEffectPath;
		unitInfo.canBeDestroy = card.elementData.canBeDestroy;
		unitInfo.BattleSmallHeadPath = card.headPath;
		unitInfo.NumberBasic = card.Name;
		return unitInfo;
	}

	public void InitSkillFromConfig(int activeLv = 0, int activeLv2 = 0, int appendLv = 0, int passiveLv = 0, int specialityLv = 0)
	{
		if (cardId > 99999)
		{
			return;
		}
		bool flag = Define.CardIdIsMonster(cardId);
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		try
		{
			readOnlyDictionary = ((!flag) ? LogicCache.DicCardSkillConfig.get_Item(cardId.ToString()) : LogicCache.DicMonsterSkillConfig.get_Item(cardId.ToString()));
		}
		catch
		{
			return;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
		int num = 999;
		int num2 = ((!flag) ? int.Parse(dicByKey.get_Item("active")) : num);
		SkillActiveLvDic.Clear();
		ActiveSkillList.Clear();
		string text = readOnlyDictionary.get_Item("active_skill");
		if (SkillConfigValid(text))
		{
			string[] array = text.Split(';');
			if (array.Length > 0 && num2 > 0)
			{
				SkillActiveLvDic.Add(array[0].ToString(), activeLv);
				ActiveSkillList.Add(int.Parse(array[0]));
			}
			if (array.Length > 1 && num2 >= 1)
			{
				SkillActiveLvDic.Add(array[1].ToString(), activeLv2);
				ActiveSkillList.Add(int.Parse(array[1]));
			}
		}
		string text2 = readOnlyDictionary.get_Item("append_skill");
		if (SkillConfigValid(text2))
		{
			AppendSkillId = int.Parse(text2);
			AppendSkillLv = appendLv;
		}
		string text3 = readOnlyDictionary.get_Item("passive_skill");
		if (SkillConfigValid(text3))
		{
			PassiveSkillId = int.Parse(text3);
			PassiveSkillLv = passiveLv;
		}
		int num3 = ((!flag) ? int.Parse(dicByKey.get_Item("speciality")) : num);
		string text4 = readOnlyDictionary.get_Item("speciality_skill");
		string[] array2 = text4.Split(';');
		SpecialitySkillId.Clear();
		SpecialitySkillLv.Clear();
		for (int i = 0; i < array2.Length; i++)
		{
			if (!string.IsNullOrEmpty(array2[i]) && i < num3)
			{
				SpecialitySkillId.Add(array2[i]);
				SpecialitySkillLv.Add(specialityLv);
			}
		}
	}

	public void UpdateSkillLV2Max()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, int> item in SkillActiveLvDic)
		{
			dictionary.Add(item.Key, 4);
		}
		SkillActiveLvDic = dictionary;
		for (int i = 0; i < SpecialitySkillLv.Count; i++)
		{
			SpecialitySkillLv.set_Item(i, 2);
		}
	}

	private bool SkillConfigValid(string configStr)
	{
		return !string.IsNullOrEmpty(configStr) && configStr != "-1";
	}

	public void SwitchSkill(int skillId, int lv, int skillId2, int lv2, int passiveSkillId, int PassiveSkillLv, int appendSkillId, int appendSkillLv, string specialitySkillId, string specialitySkillLv)
	{
		SkillActiveLvDic.Clear();
		ActiveSkillList.Clear();
		SkillActiveLvDic.Add(skillId.ToString(), lv);
		ActiveSkillList.Add(skillId);
		if (skillId2 != -1)
		{
			SkillActiveLvDic.Add(skillId2.ToString(), lv2);
			ActiveSkillList.Add(skillId2);
		}
		PassiveSkillId = passiveSkillId;
		this.PassiveSkillLv = PassiveSkillLv;
		AppendSkillId = appendSkillId;
		AppendSkillLv = appendSkillLv;
		string[] array = specialitySkillId.Split('_');
		SpecialitySkillId.Clear();
		SpecialitySkillLv.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				SpecialitySkillId.Add(array[i]);
			}
		}
		string[] array2 = specialitySkillLv.Split('_');
		for (int j = 0; j < array2.Length; j++)
		{
			if (!string.IsNullOrEmpty(array2[j]))
			{
				SpecialitySkillLv.Add(int.Parse(array2[j]));
			}
		}
	}

	public string Serialize()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(unitDynamicId);
		stringBuilder.Append("*");
		stringBuilder.Append(cardId);
		stringBuilder.Append("*");
		stringBuilder.Append(level);
		stringBuilder.Append("*");
		stringBuilder.Append(Elite);
		stringBuilder.Append("*");
		stringBuilder.Append(Stars);
		stringBuilder.Append("*");
		stringBuilder.Append(SkinId);
		stringBuilder.Append("*");
		stringBuilder.Append(InitPos.ToString());
		stringBuilder.Append("*");
		stringBuilder.Append(Hp);
		stringBuilder.Append("*");
		stringBuilder.Append(Armor);
		stringBuilder.Append("*");
		stringBuilder.Append(MoveValue);
		stringBuilder.Append("*");
		stringBuilder.Append(CanTurn);
		stringBuilder.Append("*");
		stringBuilder.Append(CanMove);
		stringBuilder.Append("*");
		stringBuilder.Append(FieldOfView);
		stringBuilder.Append("*");
		for (int i = 0; i < ArmyTypes.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append((int)ArmyTypes.get_Item(i));
		}
		stringBuilder.Append("*");
		for (int j = 0; j < ArmyFamilys.Count; j++)
		{
			if (j > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append((int)ArmyFamilys.get_Item(j));
		}
		stringBuilder.Append("*");
		stringBuilder.Append((int)ArmySpecify);
		stringBuilder.Append("*");
		stringBuilder.Append((int)ArmySoldier);
		stringBuilder.Append("*");
		stringBuilder.Append((int)SpecialArmy);
		stringBuilder.Append("*");
		stringBuilder.Append((int)DefenceArea);
		stringBuilder.Append("*");
		stringBuilder.Append((int)BattleGroup);
		stringBuilder.Append("*");
		stringBuilder.Append(IsSummoned);
		stringBuilder.Append("*");
		stringBuilder.Append((int)AIType);
		stringBuilder.Append("*");
		stringBuilder.Append(Name);
		stringBuilder.Append("*");
		stringBuilder.Append(NumberBasic);
		stringBuilder.Append("*");
		stringBuilder.Append(BattleHeadPath);
		stringBuilder.Append("*");
		stringBuilder.Append(BattleSmallHeadPath);
		stringBuilder.Append("*");
		stringBuilder.Append(ResPath);
		stringBuilder.Append("*");
		stringBuilder.Append(headPath);
		stringBuilder.Append("*");
		for (int k = 0; k < brokenDatas.Count; k++)
		{
			if (k > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(brokenDatas.get_Item(k).Serialize());
		}
		stringBuilder.Append("*");
		stringBuilder.Append(finalPath);
		stringBuilder.Append("*");
		stringBuilder.Append(extraPath);
		stringBuilder.Append("*");
		stringBuilder.Append(canBeDestroy);
		stringBuilder.Append("*");
		stringBuilder.Append(canClick);
		stringBuilder.Append("*");
		stringBuilder.Append(needHideWhenStart);
		stringBuilder.Append("*");
		stringBuilder.Append(isVisibleInFOW);
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(dxEffectAfterBroken));
		stringBuilder.Append("*");
		stringBuilder.Append(needCameraFocusWhenTrigger);
		stringBuilder.Append("*");
		stringBuilder.Append(needFocusEffectRotate);
		stringBuilder.Append("*");
		stringBuilder.Append(mainWeaponAttackPosConfigStr);
		stringBuilder.Append("*");
		stringBuilder.Append(secondWeaponAttackPosConfigStr);
		stringBuilder.Append("*");
		for (int l = 0; l < mainWeaponAttackPosOffset.Count; l++)
		{
			if (l > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(mainWeaponAttackPosOffset.get_Item(l).ToString());
		}
		stringBuilder.Append("*");
		for (int m = 0; m < secondWeaponAttackPosOffset.Count; m++)
		{
			if (m > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(secondWeaponAttackPosOffset.get_Item(m).ToString());
		}
		stringBuilder.Append("*");
		stringBuilder.Append(WeaponForce);
		stringBuilder.Append("*");
		stringBuilder.Append(SecondWeaponForce);
		stringBuilder.Append("*");
		stringBuilder.Append(MainWeaponForcePercent);
		stringBuilder.Append("*");
		stringBuilder.Append(SecondWeaponForcePercent);
		stringBuilder.Append("*");
		stringBuilder.Append(WeaponModel.Serialize(mainWeaponModel));
		stringBuilder.Append("*");
		stringBuilder.Append(WeaponModel.Serialize(secondWeaponModel));
		stringBuilder.Append("*");
		stringBuilder.Append(Defense);
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(SkillActiveLvDic));
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(ActiveSkillList));
		stringBuilder.Append("*");
		stringBuilder.Append(AppendSkillId);
		stringBuilder.Append("*");
		stringBuilder.Append(PassiveSkillId);
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(SpecialitySkillId));
		stringBuilder.Append("*");
		stringBuilder.Append(AppendSkillLv);
		stringBuilder.Append("*");
		stringBuilder.Append(PassiveSkillLv);
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(SpecialitySkillLv));
		stringBuilder.Append("*");
		stringBuilder.Append(MotorValue);
		stringBuilder.Append("*");
		stringBuilder.Append(Causal);
		stringBuilder.Append("*");
		stringBuilder.Append(FireCtrl);
		stringBuilder.Append("*");
		stringBuilder.Append(SecondFireCtrl);
		stringBuilder.Append("*");
		stringBuilder.Append(Crit);
		stringBuilder.Append("*");
		stringBuilder.Append(Destroy);
		stringBuilder.Append("*");
		stringBuilder.Append(SecondDestroy);
		stringBuilder.Append("*");
		stringBuilder.Append(CanAttackBack);
		stringBuilder.Append("*");
		stringBuilder.Append(Desc);
		stringBuilder.Append("*");
		stringBuilder.Append(PaintingBattlePosJl.ToString());
		stringBuilder.Append("*");
		stringBuilder.Append(PaintingBattleScaleJl.ToString());
		stringBuilder.Append("*");
		stringBuilder.Append(PaintingBattlePosXx.ToString());
		stringBuilder.Append("*");
		stringBuilder.Append(PaintingBattleScaleXx.ToString());
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackToAirType);
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackBackToAirType);
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackToLandType);
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackBackToLandType);
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackToSeaType);
		stringBuilder.Append("*");
		stringBuilder.Append((int)attackBackToSeaType);
		stringBuilder.Append("*");
		stringBuilder.Append(attackToAirTimeline);
		stringBuilder.Append("*");
		stringBuilder.Append(attackBackToAirTimeline);
		stringBuilder.Append("*");
		stringBuilder.Append(attackToLandTimeline);
		stringBuilder.Append("*");
		stringBuilder.Append(attackBackToLandTimeline);
		stringBuilder.Append("*");
		stringBuilder.Append(weapon1TargetCount);
		stringBuilder.Append("*");
		stringBuilder.Append(weapon2TargetCount);
		stringBuilder.Append("*");
		stringBuilder.Append(isRotateByCamera);
		stringBuilder.Append("*");
		stringBuilder.Append(WMJson.Serialize(KitPos));
		return stringBuilder.ToString();
	}

	public static UnitInfo Deserialize(string info)
	{
		UnitInfo unitInfo = new UnitInfo();
		string[] array = info.Split('*');
		int num = 0;
		unitInfo.unitDynamicId = int.Parse(array[num++]);
		unitInfo.cardId = int.Parse(array[num++]);
		unitInfo.level = int.Parse(array[num++]);
		unitInfo.Elite = int.Parse(array[num++]);
		unitInfo.Stars = int.Parse(array[num++]);
		unitInfo.SkinId = int.Parse(array[num++]);
		unitInfo.InitPos = GridVector.FromString(array[num++]);
		unitInfo.Hp = int.Parse(array[num++]);
		unitInfo.Armor = int.Parse(array[num++]);
		unitInfo.MoveValue = int.Parse(array[num++]);
		unitInfo.CanTurn = bool.Parse(array[num++]);
		unitInfo.CanMove = bool.Parse(array[num++]);
		unitInfo.FieldOfView = int.Parse(array[num++]);
		string[] array2 = array[num++].Split(',');
		for (int i = 0; i < array2.Length; i++)
		{
			unitInfo.ArmyTypes.Add((ArmyType)int.Parse(array2[i]));
		}
		string text = array[num++];
		if (!string.IsNullOrEmpty(text))
		{
			string[] array3 = text.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				unitInfo.ArmyFamilys.Add((ArmyFamily)int.Parse(array3[j]));
			}
		}
		unitInfo.ArmySpecify = (ArmySpecify)int.Parse(array[num++]);
		unitInfo.ArmySoldier = (ArmySoldier)int.Parse(array[num++]);
		unitInfo.SpecialArmy = (SpecialArmy)int.Parse(array[num++]);
		unitInfo.DefenceArea = (DefenceArea)int.Parse(array[num++]);
		unitInfo.BattleGroup = (BattleGroup)int.Parse(array[num++]);
		unitInfo.IsSummoned = bool.Parse(array[num++]);
		unitInfo.AIType = (AIType)int.Parse(array[num++]);
		unitInfo.Name = array[num++];
		unitInfo.NumberBasic = array[num++];
		unitInfo.BattleHeadPath = array[num++];
		unitInfo.BattleSmallHeadPath = array[num++];
		unitInfo.ResPath = array[num++];
		unitInfo.headPath = array[num++];
		string value = array[num++];
		if (!string.IsNullOrEmpty(value))
		{
			string[] array4 = array[num++].Split(',');
			for (int k = 0; k < array4.Length; k++)
			{
				ElementBrokenData elementBrokenData = new ElementBrokenData();
				elementBrokenData.Deserialize(array4[k]);
				unitInfo.brokenDatas.Add(elementBrokenData);
			}
		}
		unitInfo.finalPath = array[num++];
		unitInfo.extraPath = array[num++];
		unitInfo.canBeDestroy = bool.Parse(array[num++]);
		unitInfo.canClick = bool.Parse(array[num++]);
		unitInfo.needHideWhenStart = bool.Parse(array[num++]);
		unitInfo.isVisibleInFOW = bool.Parse(array[num++]);
		List<object> list = WMJson.Deserialize(array[num++]) as List<object>;
		for (int l = 0; l < list.Count; l++)
		{
			unitInfo.dxEffectAfterBroken.Add(list.get_Item(l).ToString());
		}
		unitInfo.needCameraFocusWhenTrigger = bool.Parse(array[num++]);
		unitInfo.needFocusEffectRotate = bool.Parse(array[num++]);
		unitInfo.mainWeaponAttackPosConfigStr = array[num++];
		unitInfo.secondWeaponAttackPosConfigStr = array[num++];
		string[] array5 = array[num++].Split(';');
		unitInfo.mainWeaponAttackPosOffset = new List<GridVector>();
		for (int m = 0; m < array5.Length; m++)
		{
			unitInfo.mainWeaponAttackPosOffset.Add(GridVector.FromString(array5[m]));
		}
		string[] array6 = array[num++].Split(';');
		unitInfo.secondWeaponAttackPosOffset = new List<GridVector>();
		for (int n = 0; n < array6.Length; n++)
		{
			unitInfo.secondWeaponAttackPosOffset.Add(GridVector.FromString(array6[n]));
		}
		unitInfo.WeaponForce = int.Parse(array[num++]);
		unitInfo.SecondWeaponForce = int.Parse(array[num++]);
		unitInfo.MainWeaponForcePercent = int.Parse(array[num++]);
		unitInfo.SecondWeaponForcePercent = int.Parse(array[num++]);
		string s = array[num++];
		unitInfo.mainWeaponModel = WeaponModel.Deserialize(s);
		string s2 = array[num++];
		unitInfo.secondWeaponModel = WeaponModel.Deserialize(s2);
		unitInfo.Defense = int.Parse(array[num++]);
		Dictionary<string, object> dictionary = WMJson.Deserialize(array[num++]) as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			unitInfo.SkillActiveLvDic.Add(item.Key, int.Parse(item.Value.ToString()));
		}
		List<object> list2 = WMJson.Deserialize(array[num++]) as List<object>;
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			unitInfo.ActiveSkillList.Add(int.Parse(list2.get_Item(num2).ToString()));
		}
		unitInfo.AppendSkillId = int.Parse(array[num++]);
		unitInfo.PassiveSkillId = int.Parse(array[num++]);
		List<object> list3 = WMJson.Deserialize(array[num++]) as List<object>;
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			unitInfo.SpecialitySkillId.Add(list3.get_Item(num3).ToString());
		}
		unitInfo.AppendSkillLv = int.Parse(array[num++]);
		unitInfo.PassiveSkillLv = int.Parse(array[num++]);
		List<object> list4 = WMJson.Deserialize(array[num++]) as List<object>;
		for (int num4 = 0; num4 < list4.Count; num4++)
		{
			unitInfo.SpecialitySkillLv.Add(int.Parse(list4.get_Item(num4).ToString()));
		}
		unitInfo.MotorValue = int.Parse(array[num++]);
		unitInfo.Causal = int.Parse(array[num++]);
		unitInfo.FireCtrl = int.Parse(array[num++]);
		unitInfo.SecondFireCtrl = int.Parse(array[num++]);
		unitInfo.Crit = float.Parse(array[num++]);
		unitInfo.Destroy = int.Parse(array[num++]);
		unitInfo.SecondDestroy = int.Parse(array[num++]);
		unitInfo.CanAttackBack = bool.Parse(array[num++]);
		unitInfo.Desc = array[num++];
		unitInfo.PaintingBattlePosJl = LogicUtils.TryStringToVector2WithBrackets(array[num++]);
		unitInfo.PaintingBattleScaleJl = LogicUtils.TryStringToVector2WithBrackets(array[num++]);
		unitInfo.PaintingBattlePosXx = LogicUtils.TryStringToVector2WithBrackets(array[num++]);
		unitInfo.PaintingBattleScaleXx = LogicUtils.TryStringToVector2WithBrackets(array[num++]);
		unitInfo.attackToAirType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackBackToAirType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackToLandType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackBackToLandType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackToSeaType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackBackToSeaType = (AttackWeaponType)int.Parse(array[num++]);
		unitInfo.attackToAirTimeline = array[num++];
		unitInfo.attackBackToAirTimeline = array[num++];
		unitInfo.attackToLandTimeline = array[num++];
		unitInfo.attackBackToLandTimeline = array[num++];
		unitInfo.weapon1TargetCount = int.Parse(array[num++]);
		unitInfo.weapon2TargetCount = int.Parse(array[num++]);
		unitInfo.isRotateByCamera = bool.Parse(array[num++]);
		Dictionary<string, object> dictionary2 = WMJson.Deserialize(array[num++]) as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item2 in dictionary2)
		{
			unitInfo.KitPos.Add(item2.Key, int.Parse(item2.Value.ToString()));
		}
		return unitInfo;
	}

	public void ChangeAppendSkillId(int skillId)
	{
		AppendSkillId = skillId;
	}
}
