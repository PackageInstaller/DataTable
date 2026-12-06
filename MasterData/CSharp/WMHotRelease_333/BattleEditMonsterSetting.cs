using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditMonsterSetting : HotBehaviour
{
	public Text textGridPos;

	public Text textGrids;

	public Text textId;

	public Text textHP;

	public Dropdown dropAI;

	public Button btnToDecoration;

	public Text birthIndex;

	public InputField lvText;

	public InputField skillIdInput;

	public InputField skillLvInput;

	public InputField skillIdInput2;

	public InputField skillLvInput2;

	public InputField appendSkillIdInput;

	public InputField appendSkillLvInput;

	public InputField passiveIdInput;

	public InputField passiveLvInput;

	public InputField specialitySkillIdInput;

	public InputField specialitySkillLvInput;

	public Text eliteText;

	public Text deadFinishTypeText;

	public GameObject TendencyAnchor;

	public GameObject TendencyDelayAnchor;

	public Toggle DelaySwitchToggle;

	public InputField TendencyDelaySwitch;

	public Text TendencyText;

	public GameObject firstTargetAnchor;

	public Dropdown dropFirstForce;

	public Toggle CounterToggle;

	public GameObject counterGoupAnchor;

	public Text CounterGroupText;

	public GameObject CounterInfoAnchor;

	public Text corpsIndexText;

	public Text corpsDescText;

	public Text firstTargetCorpsIndex;

	public GameObject[] attributeInfo;

	public InputField hpAddVal;

	public InputField armorAddVal;

	public InputField forceAddVal;

	public InputField destroyAddVal;

	public InputField defenseAddVal;

	public InputField fireCtrlAddVal;

	public InputField motorAddVal;

	public InputField causalAddVal;

	public Text hpBase;

	public Text armorBase;

	public Text forceBase;

	public Text destroyBase;

	public Text defenseBase;

	public Text fireCtrlBase;

	public Text motorBase;

	public Text causalBase;

	public Text attributeInfoText;

	public GameObject[] skillInfo;

	public Text skillInfoText;

	public Text firstTargetInfoText;

	public InputField initHpInput;

	public InputField initArmorInput;

	public InputField markIdInput;

	public Text markIdVerify;

	public InputField moveOrderInput;

	public InputField winPointInput;

	public Toggle isShowHead;

	public GameObject btnToBlock;

	public Dropdown skinDropDown;

	private BattleEditMapPointUnit _item;

	private List<GridVector> _lastGridPos = new List<GridVector>();

	public GameObject eliteTip;

	private bool _showSkill;

	private bool _showAttribute;

	public void Clear()
	{
		_item = null;
		_lastGridPos.Clear();
	}

	private void RefreshUI()
	{
		moveOrderInput.transform.parent.gameObject.SetActive(MapGridLayout.inst.gridData.useCertainEnemyOrder);
		firstTargetAnchor.SetActive(value: true);
		textGridPos.text = "(" + _item.data.pos.ToString() + ")";
		textGrids.text = _item.data.gridsPos.Count + "个";
		textId.text = _item.data.cardId.ToString();
		textHP.text = "TODO...";
		Array values = Enum.GetValues(typeof(AIType));
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < values.Length; i++)
		{
			int num = (int)values.GetValue(i);
			list2.Add(num);
			string aIByType = AIHelper.GetAIByType((AIType)num);
			if (!(aIByType == "null"))
			{
				list.Add(aIByType);
			}
		}
		object data = _item.data;
		Type typeFromHandle = typeof(MapPointUnitData);
		int curIndex = list2.IndexOf((int)_item.data.aiType);
		BattleEditUtils.RefreshDropdown(typeFromHandle, data, dropAI, "aiType", list, list2, curIndex, () =>
		{
			RefreshAttackTendencyUI();
		});
		skinDropDown.transform.parent.gameObject.SetActive(!_item.data.isMonster);
		List<int> cardAllSkin = BattleEditUtils.GetCardAllSkin(_item.data.cardId);
		List<string> names = Common.ListIntToListString(cardAllSkin);
		int curIndex2 = cardAllSkin.IndexOf(_item.data.skinId);
		BattleEditUtils.RefreshDropdown(typeFromHandle, data, skinDropDown, "skinId", names, cardAllSkin, curIndex2, () =>
		{
			_item.Refresh();
		});
		btnToDecoration.interactable = BattleEditScene.inst.HasDecoration(_item.data.pos);
		BattleEditUtils.RefreshInput(typeFromHandle, data, lvText, "lv", _item.data.lv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillIdInput, "skillId", _item.data.skillId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillLvInput, "skillLv", _item.data.skillLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillIdInput2, "skillId2", _item.data.skillId2.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillLvInput2, "skillLv2", _item.data.skillLv2.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, passiveIdInput, "passiveId", _item.data.passiveId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, passiveLvInput, "passiveLv", _item.data.passiveLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, appendSkillIdInput, "appendSkillId", _item.data.appendSkillId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, appendSkillLvInput, "appendSkillLv", _item.data.appendSkillLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, specialitySkillIdInput, "specialitySkillId", _item.data.specialitySkillId.ToString(), isInt: false);
		BattleEditUtils.RefreshInput(typeFromHandle, data, specialitySkillLvInput, "specialitySkillLv", _item.data.specialitySkillLv.ToString(), isInt: false);
		BattleEditUtils.RefreshInput(typeFromHandle, data, TendencyDelaySwitch, "delaySwitchToAttack", _item.data.delaySwitchToAttack.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, initHpInput, "initHpPercent", _item.data.initHpPercent.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, initArmorInput, "initArmorPercent", _item.data.initArmorPercent.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, markIdInput, "markId", _item.data.markId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, moveOrderInput, "moveOrder", _item.data.moveOrder.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, winPointInput, "winPoint", _item.data.winPoint.ToString(), isInt: true);
		BattleEditUtils.RefreshToggle(typeFromHandle, data, isShowHead, "needUnitIcon", _item.data.needUnitIcon);
		BattleEditUtils.RefreshInput(typeFromHandle, data, hpAddVal, "hpAddVal", _item.data.hpAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, armorAddVal, "armorAddVal", _item.data.armorAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, forceAddVal, "forceAddVal", _item.data.forceAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, destroyAddVal, "destroyAddVal", _item.data.destroyAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, defenseAddVal, "defenseAddVal", _item.data.defenseAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, fireCtrlAddVal, "fireCtrlAddVal", _item.data.fireCtrlAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, motorAddVal, "motorAddVal", _item.data.motorAddVal.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, causalAddVal, "causalAddVal", _item.data.causalAddVal.ToString(), isInt: true);
		MarkIdRepeatCheck(_item.data.markId.ToString());
		markIdInput.onValueChanged.AddListener((string r) =>
		{
			MarkIdRepeatCheck(r);
		});
		DelaySwitchToggle.onValueChanged.RemoveAllListeners();
		DelaySwitchToggle.onValueChanged.AddListener((bool check) =>
		{
			if (check)
			{
				TendencyDelaySwitch.gameObject.SetActive(value: true);
			}
			else
			{
				TendencyDelaySwitch.gameObject.SetActive(value: false);
				_item.data.delaySwitchToAttack = 0;
			}
		});
		ShowCounterGroupId(_item.data.counterGroupId);
		CounterToggle.onValueChanged.RemoveAllListeners();
		CounterToggle.onValueChanged.AddListener((bool check) =>
		{
			_item.data.isEnableCounter = check;
		});
		birthIndex.text = _item.data.birthIndex.ToString();
		RefreshEliteText();
		RefreshDeadFinishTypeText();
		RefreshAttackTendencyUI();
		counterGoupAnchor.SetActive(value: true);
		RefreshCorpsInfo();
		RefreshFirstTargetCorpsUI();
		RefreshSkillInfoUI();
		RefreshAttributeInfo();
		isShowHead.transform.parent.gameObject.SetActive(!_item.data.isMonster);
		btnToBlock.SetActive(BattleEditScene.inst.HasBlock(_item.data.pos));
	}

	public void OnClickSelectArt()
	{
		string curId = _item.data.cardId + string.Empty;
		Dictionary<string, BattleEditGridArtData> datas = ((!_item.data.isMonster) ? BattleEditUtils.GetFriendCardArtDatas() : BattleEditUtils.GetEnemyCardArtDatas());
		BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.Card, datas, curId, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			int cardId = int.Parse(data.id);
			_item.data.Refresh(cardId);
			_item.Refresh();
			SelectMonster(_item);
		});
	}

	public void OnClickRotate()
	{
		_item.data.faceTo = ((_item.data.faceTo != FaceTo.Left) ? FaceTo.Left : FaceTo.Right);
		_item.RefreshRotate();
		_item.RefreshDataByCtrl();
		SelectMonster(_item);
	}

	public void AddMonster(GridVector curPos, BattleEditGridArtData artData, bool isMonster)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		int cardId = int.Parse(artData.id);
		MapPointUnitData mapPointUnitData = MapPointUnitData.CreateByCardId(cardId);
		mapPointUnitData.pos = curPos;
		BattleEditMapPointUnit item = BattleEditMapGridLayoutExt.inst.AddMonsterPoint(mapPointUnitData);
		SelectMonster(item);
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.MonsterSetting);
	}

	public void SelectMonster(BattleEditMapPointUnit item)
	{
		BattleEditScene.inst.gridSetting.ClearSelect();
		DeSelectLastMonster();
		_item = item;
		_lastGridPos.Clear();
		_lastGridPos.AddRange(item.data.gridsPos);
		for (int i = 0; i < item.data.gridsPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item.data.gridsPos.get_Item(i));
			BattleEditUtils.SetGridEnableColor(byPos);
		}
		RefreshUI();
	}

	public void DeSelectLastMonster()
	{
		if (_lastGridPos.Count > 0)
		{
			for (int i = 0; i < _lastGridPos.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_lastGridPos.get_Item(i));
				BattleEditUtils.ClearGridColor(byPos);
			}
			_lastGridPos.Clear();
		}
	}

	public void OnClickDelete()
	{
		DeleteSelectUnit(_item);
	}

	public void DeleteSelectUnit(BattleEditMapPointUnit item)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item.data.pos);
		BattleEditMapGridLayoutExt.inst.DeleteMonsterPoint(item);
		DeSelectLastMonster();
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.GridSetting);
		BattleEditScene.inst.gridSetting.RefreshSelectOne(byPos, withCtrl: false);
	}

	public void OnClickGrid()
	{
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.GridSetting);
		BattleEditScene.inst.gridSetting.RefreshSelectOne(MapGridLayout.inst.GetByPos(_item.data.pos), withCtrl: false);
	}

	public void OnClickBlock()
	{
		BattleEditScene.inst.ShowRightSetting(BattleEditScene.RightSettingType.BlockSetting);
		BattleEditScene.inst.blockSetting.SelectBlock(BattleEditMapGridLayoutExt.inst.GetBlockPointByPos(_item.data.pos));
	}

	public void OnClickAddBirthIndex()
	{
		birthIndex.text = (++_item.data.birthIndex).ToString();
	}

	public void OnClickSubBirthIndex()
	{
		birthIndex.text = (--_item.data.birthIndex).ToString();
	}

	public void OnClickShowInfo()
	{
		BattleEditUtils.ShowUnitBaseInfo(_item.data);
	}

	public void OnClickAddElite()
	{
		_item.data.elite++;
		RefreshEliteText();
	}

	public void OnClickSubElite()
	{
		_item.data.elite--;
		RefreshEliteText();
	}

	private void RefreshEliteText()
	{
		_item.data.elite = Mathf.Clamp(_item.data.elite, -1, 3);
		eliteText.text = _item.data.elite.ToString();
		eliteTip.SetActive(_item.data.elite == -1);
	}

	public void OnClickSwitchDeadFinishType()
	{
		_item.data.deadFinishType = (DeadFinishType)((int)(_item.data.deadFinishType + 1) % 3);
		RefreshDeadFinishTypeText();
	}

	private void RefreshDeadFinishTypeText()
	{
		switch (_item.data.deadFinishType)
		{
		case DeadFinishType.None:
			deadFinishTypeText.text = "无";
			break;
		case DeadFinishType.SelfWin:
			deadFinishTypeText.text = "己方胜利";
			break;
		case DeadFinishType.SelfLose:
			deadFinishTypeText.text = "己方失败";
			break;
		}
	}

	public void OnClickSwitchAiAttackTenDency()
	{
		if (_item.data.attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			_item.data.attackTendency = EnemyBaseAI.AttackTendency.Defend;
		}
		else
		{
			_item.data.attackTendency = EnemyBaseAI.AttackTendency.Attack;
		}
		RefreshAttackTendencyUI();
	}

	private void RefreshAttackTendencyUI()
	{
		if (AIHelper.HasAttackAttency(_item.data.aiType))
		{
			TendencyAnchor.SetActive(value: true);
			if (_item.data.attackTendency == EnemyBaseAI.AttackTendency.Defend)
			{
				TendencyText.text = "防守型";
				TendencyDelayAnchor.SetActive(value: true);
				if (_item.data.delaySwitchToAttack == 0)
				{
					DelaySwitchToggle.isOn = false;
				}
				else
				{
					DelaySwitchToggle.isOn = true;
				}
				CounterToggle.isOn = _item.data.isEnableCounter;
				CounterInfoAnchor.SetActive(value: true);
			}
			else
			{
				TendencyText.text = "攻击型";
				TendencyDelayAnchor.SetActive(value: false);
				CounterInfoAnchor.SetActive(value: false);
			}
		}
		else
		{
			TendencyAnchor.SetActive(value: false);
			TendencyDelayAnchor.SetActive(value: false);
			CounterInfoAnchor.SetActive(value: false);
		}
	}

	public void OnClickAddCounterGroup()
	{
		ShowCounterGroupId(++_item.data.counterGroupId);
	}

	public void OnClickSubCounterGroup()
	{
		_item.data.counterGroupId--;
		_item.data.counterGroupId = Mathf.Max(0, _item.data.counterGroupId);
		ShowCounterGroupId(_item.data.counterGroupId);
	}

	private void ShowCounterGroupId(int id)
	{
		if (id == 0)
		{
			CounterGroupText.text = "无";
		}
		else
		{
			CounterGroupText.text = "组" + id;
		}
	}

	public void OnClickAddCorpsIndex()
	{
		_item.data.corpsIndex++;
		if (_item.data.corpsIndex >= MapGridLayout.inst.gridData.unitForcesDatas.Count)
		{
			_item.data.corpsIndex = MapGridLayout.inst.gridData.unitForcesDatas.Count - 1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshCorpsInfo();
	}

	public void OnClickSubCorpsIndex()
	{
		_item.data.corpsIndex--;
		if (_item.data.corpsIndex < 0)
		{
			_item.data.corpsIndex = 0;
			AlertManager.ShowMini("已经超过下限!");
		}
		RefreshCorpsInfo();
	}

	private void RefreshCorpsInfo()
	{
		int corpsIndex = _item.data.corpsIndex;
		corpsIndexText.text = corpsIndex.ToString();
		UnitForcesData unitForcesData = MapGridLayout.inst.gridData.corpsId2ForcesData.get_Item(corpsIndex);
		if (unitForcesData.unitCtrlType == UnitCtrlType.None)
		{
			corpsDescText.text = string.Concat(unitForcesData.unitCtrlType, "控制,阵营", (int)unitForcesData.forces);
			return;
		}
		corpsDescText.text = string.Concat(unitForcesData.unitCtrlType, "控制,阵营", (int)unitForcesData.forces, ",行动", unitForcesData.turnIndex);
	}

	public void OnClickAddFirstTargetCorps()
	{
		_item.data.firstTargetCorpsIndex++;
		if (_item.data.firstTargetCorpsIndex >= MapGridLayout.inst.gridData.unitForcesDatas.Count)
		{
			_item.data.firstTargetCorpsIndex = MapGridLayout.inst.gridData.unitForcesDatas.Count - 1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshFirstTargetCorpsUI();
	}

	public void OnClickSubFirstTargetCorps()
	{
		_item.data.firstTargetCorpsIndex--;
		if (_item.data.firstTargetCorpsIndex < -1)
		{
			_item.data.firstTargetCorpsIndex = -1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshFirstTargetCorpsUI();
	}

	private void RefreshFirstTargetCorpsUI()
	{
		if (_item.data.firstTargetCorpsIndex == -1)
		{
			firstTargetCorpsIndex.text = "无";
			firstTargetInfoText.text = string.Empty;
			return;
		}
		firstTargetCorpsIndex.text = _item.data.firstTargetCorpsIndex.ToString();
		UnitForcesData unitForcesData = MapGridLayout.inst.gridData.corpsId2ForcesData.get_Item(_item.data.firstTargetCorpsIndex);
		firstTargetInfoText.text = "优先目标:军团" + unitForcesData.corpsIndex + ",阵营" + (int)unitForcesData.forces;
	}

	public void OnClickSkillBtn()
	{
		_showSkill = !_showSkill;
		RefreshSkillInfoUI();
	}

	private void RefreshSkillInfoUI()
	{
		for (int i = 0; i < skillInfo.Length; i++)
		{
			skillInfo[i].SetActive(_showSkill);
		}
		skillInfoText.text = ((!_showSkill) ? "显示技能面板" : "隐藏技能面板");
	}

	public void OnClickAttributeBtn()
	{
		_showAttribute = !_showAttribute;
		RefreshAttributeInfo();
	}

	private void RefreshAttributeInfo()
	{
		for (int i = 0; i < attributeInfo.Length; i++)
		{
			attributeInfo[i].SetActive(_showAttribute);
		}
		attributeInfoText.text = ((!_showAttribute) ? "显示属性面板" : "隐藏属性面板");
		hpBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.Hp).ToString();
		armorBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.Armor).ToString();
		forceBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.WeaponForce).ToString();
		destroyBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.Destroy).ToString();
		defenseBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.Defense).ToString();
		fireCtrlBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.FireCtrl).ToString();
		motorBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.MotorValue).ToString();
		causalBase.text = BattleEditUtils.GetAttribute(_item.data, AttributeType.Causal).ToString();
	}

	private void MarkIdRepeatCheck(string markId)
	{
		if (markId == "0")
		{
			markIdVerify.text = string.Empty;
			return;
		}
		bool flag = false;
		List<MapPointUnitData> dicMonsterPoints = MapGridLayout.inst.gridData.dicMonsterPoints;
		for (int i = 0; i < dicMonsterPoints.Count; i++)
		{
			MapPointUnitData mapPointUnitData = dicMonsterPoints.get_Item(i);
			if (_item.data != mapPointUnitData && mapPointUnitData.markId.ToString() == markId)
			{
				markIdVerify.text = "重复";
				markIdVerify.color = Color.yellow;
				flag = true;
				return;
			}
		}
		if (!flag)
		{
			markIdVerify.text = "唯一";
			markIdVerify.color = Color.green;
		}
	}
}
