using System;
using System.Collections.Generic;
using UnityEngine;

public class MapPointUnitData
{
	public const int DEFAULT_LEVEL = 0;

	public const int DEFAULT_ELITE = -1;

	private const int DEFAULT_INIT_HP_PERCENT = 100;

	public GridVector pos;

	public FaceTo faceTo;

	public List<GridVector> gridsPos = new List<GridVector>();

	public int cardId;

	public int skinId = 1;

	public AIType aiType;

	public EnemyBaseAI.AttackTendency attackTendency;

	public int delaySwitchToAttack;

	public int counterGroupId;

	public bool isEnableCounter;

	public int markId;

	public int moveOrder;

	public int winPoint;

	public int corpsIndex = -1;

	public int firstTargetCorpsIndex = -1;

	public bool isMonster;

	public int birthIndex;

	public int lv;

	public int elite = -1;

	public int skillId = -1;

	public int skillLv;

	public int skillId2 = -1;

	public int skillLv2;

	public int passiveId = -1;

	public int passiveLv;

	public int appendSkillId = -1;

	public int appendSkillLv;

	public string specialitySkillId = string.Empty;

	public string specialitySkillLv = string.Empty;

	public int initHpPercent = 100;

	public int initArmorPercent = 100;

	public int hpAddVal;

	public int armorAddVal;

	public int forceAddVal;

	public int destroyAddVal;

	public int defenseAddVal;

	public int fireCtrlAddVal;

	public int motorAddVal;

	public int causalAddVal;

	public DeadFinishType deadFinishType;

	public bool needUnitIcon = true;

	public static MapPointUnitData CreateByCardId(int cardId)
	{
		MapPointUnitData mapPointUnitData = new MapPointUnitData();
		mapPointUnitData.Refresh(cardId);
		return mapPointUnitData;
	}

	public void Refresh(int cardId)
	{
		bool flag = Define.CardIdIsMonster(cardId);
		faceTo = (flag ? FaceTo.Left : FaceTo.Right);
		gridsPos.Clear();
		this.cardId = cardId;
		aiType = BattleEditUtils.GetDefaultAI(cardId);
		birthIndex = 0;
		isMonster = flag;
		corpsIndex = (flag ? 1 : 0);
		skinId = 1;
		BattleEditUtils.SetCardSkill(this, cardId.ToString());
	}

	public string GetPath()
	{
		if (isMonster)
		{
			if (!LogicCache.DicMonsterConfig.ContainsKey(cardId))
			{
				Debug.LogError("not find: " + cardId);
				return null;
			}
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMonsterCardSkinConfig.get_Item(cardId + "_1");
			string text = LogicUtils.BattleModleSex(cardId.ToString(), readOnlyDictionary.get_Item("battle_model"));
			return Define.ModelPathRoot + text;
		}
		if (!LogicCache.DicCardConfig.ContainsKey(cardId))
		{
			Debug.LogError("not find: " + cardId);
			return null;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicCardSkinConfig.get_Item(cardId.ToString() + "_" + skinId);
		string text2 = LogicUtils.BattleModleSex(cardId.ToString(), readOnlyDictionary2.get_Item("battle_model"));
		return Define.ModelPathRoot + text2;
	}

	public object Serialize(char splitChar)
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			string str = string.Empty;
			Connect(ref str, splitChar, pos.ToInt());
			Connect(ref str, splitChar, (int)faceTo);
			Connect(ref str, splitChar, GridVector.ListToString(gridsPos, allowEmpty: false));
			Connect(ref str, splitChar, cardId);
			Connect(ref str, splitChar, (int)aiType);
			Connect(ref str, splitChar, (int)attackTendency);
			Connect(ref str, splitChar, delaySwitchToAttack);
			Connect(ref str, splitChar, counterGroupId);
			Connect(ref str, splitChar, (!isEnableCounter || attackTendency != EnemyBaseAI.AttackTendency.Defend) ? "0" : "1");
			Connect(ref str, splitChar, markId);
			Connect(ref str, splitChar, moveOrder);
			Connect(ref str, splitChar, winPoint);
			Connect(ref str, splitChar, firstTargetCorpsIndex);
			Connect(ref str, splitChar, (!isMonster) ? "0" : "1");
			Connect(ref str, splitChar, birthIndex);
			Connect(ref str, splitChar, lv);
			Connect(ref str, splitChar, elite);
			Connect(ref str, splitChar, skillId);
			Connect(ref str, splitChar, skillLv);
			Connect(ref str, splitChar, skillId2);
			Connect(ref str, splitChar, skillLv2);
			Connect(ref str, splitChar, passiveId);
			Connect(ref str, splitChar, passiveLv);
			Connect(ref str, splitChar, appendSkillId);
			Connect(ref str, splitChar, appendSkillLv);
			Connect(ref str, splitChar, specialitySkillId);
			Connect(ref str, splitChar, specialitySkillLv);
			Connect(ref str, splitChar, (int)deadFinishType);
			Connect(ref str, splitChar, initHpPercent);
			Connect(ref str, splitChar, initArmorPercent);
			Connect(ref str, splitChar, corpsIndex);
			Connect(ref str, splitChar, (!needUnitIcon) ? "0" : "1");
			Connect(ref str, splitChar, skinId);
			Connect(ref str, splitChar, hpAddVal);
			Connect(ref str, splitChar, armorAddVal);
			Connect(ref str, splitChar, forceAddVal);
			Connect(ref str, splitChar, destroyAddVal);
			Connect(ref str, splitChar, defenseAddVal);
			Connect(ref str, splitChar, fireCtrlAddVal);
			Connect(ref str, splitChar, motorAddVal);
			Connect(ref str, splitChar, causalAddVal);
			return TrimEndConnect(str, splitChar);
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	private void Connect(ref string str, char splitChar, object connectStr)
	{
		str = str + connectStr.ToString() + splitChar;
	}

	private string TrimEndConnect(string str, char splitChar)
	{
		return str.TrimEnd(splitChar);
	}

	public static MapPointUnitData DeSerialize(int serializeVer, string str, char splitChar)
	{
		MapPointUnitData mapPointUnitData = new MapPointUnitData();
		if (serializeVer == 1000)
		{
			string[] array = str.Split(splitChar);
			int num = 0;
			mapPointUnitData.pos = GridVector.FromInt(int.Parse(array[num++]));
			mapPointUnitData.faceTo = (FaceTo)int.Parse(array[num++]);
			mapPointUnitData.gridsPos = GridVector.ListFromString(array[num++]);
			mapPointUnitData.cardId = int.Parse(array[num++]);
			mapPointUnitData.aiType = (AIType)int.Parse(array[num++]);
			mapPointUnitData.attackTendency = (EnemyBaseAI.AttackTendency)int.Parse(array[num++]);
			mapPointUnitData.delaySwitchToAttack = int.Parse(array[num++]);
			mapPointUnitData.counterGroupId = int.Parse(array[num++]);
			mapPointUnitData.isEnableCounter = array[num++] == "1";
			mapPointUnitData.markId = int.Parse(array[num++]);
			mapPointUnitData.moveOrder = int.Parse(array[num++]);
			mapPointUnitData.winPoint = int.Parse(array[num++]);
			mapPointUnitData.firstTargetCorpsIndex = int.Parse(array[num++]);
			mapPointUnitData.isMonster = array[num++] == "1";
			mapPointUnitData.birthIndex = int.Parse(array[num++]);
			mapPointUnitData.lv = int.Parse(array[num++]);
			mapPointUnitData.elite = int.Parse(array[num++]);
			mapPointUnitData.skillId = int.Parse(array[num++]);
			mapPointUnitData.skillLv = int.Parse(array[num++]);
			mapPointUnitData.skillId2 = int.Parse(array[num++]);
			mapPointUnitData.skillLv2 = int.Parse(array[num++]);
			mapPointUnitData.passiveId = int.Parse(array[num++]);
			mapPointUnitData.passiveLv = int.Parse(array[num++]);
			mapPointUnitData.appendSkillId = int.Parse(array[num++]);
			mapPointUnitData.appendSkillLv = int.Parse(array[num++]);
			mapPointUnitData.specialitySkillId = array[num++];
			mapPointUnitData.specialitySkillLv = array[num++];
			mapPointUnitData.deadFinishType = (DeadFinishType)int.Parse(array[num++]);
			mapPointUnitData.initHpPercent = int.Parse(array[num++]);
			mapPointUnitData.initArmorPercent = int.Parse(array[num++]);
			int num2 = -1;
			num2 = int.Parse(array[num++]);
			if (num2 == -1)
			{
				num2 = (mapPointUnitData.isMonster ? 1 : 0);
			}
			mapPointUnitData.corpsIndex = num2;
			mapPointUnitData.needUnitIcon = array.Length <= num || array[num++] == "1";
			mapPointUnitData.skinId = ((array.Length <= num) ? 1 : int.Parse(array[num++]));
			mapPointUnitData.hpAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.armorAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.forceAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.destroyAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.defenseAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.fireCtrlAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.motorAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointUnitData.causalAddVal = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			return mapPointUnitData;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}
}
