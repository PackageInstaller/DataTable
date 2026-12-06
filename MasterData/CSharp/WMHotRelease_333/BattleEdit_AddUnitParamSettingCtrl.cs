using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_AddUnitParamSettingCtrl : HotBehaviour
{
	public Text textId;

	public InputField lvText;

	public InputField skillIdInput;

	public InputField skillLvInput;

	public InputField skillIdInput2;

	public InputField skillLvInput2;

	public InputField passiveIdInput;

	public InputField passiveLvInput;

	public InputField appendSkillIdInput;

	public InputField appendSkillLvInput;

	public InputField specialitySkillIdInput;

	public InputField specialitySkillLvInput;

	public Text eliteText;

	public GameObject TendencyAnchor;

	public GameObject TendencyDelayAnchor;

	public Toggle DelaySwitchToggle;

	public InputField TendencyDelaySwitch;

	public Text TendencyText;

	public Dropdown dropAI;

	public Text faceToText;

	public GameObject firstTargetAnchor;

	private MapPointUnitData _data;

	private CallbackString _cb;

	public Text corpsIndexText;

	public Text corpsDescText;

	public Text firstTargetCorpsIndex;

	public Text firstTargetInfoText;

	public InputField initHpInput;

	public InputField initArmorInput;

	public InputField markIdInput;

	public InputField moveOrderInput;

	public InputField winPointInput;

	public Dropdown skinDropDown;

	public void Show(string param, CallbackString cb)
	{
		try
		{
			_data = MapPointUnitData.DeSerialize(1000, param, '&');
			RefreshUI();
		}
		catch
		{
		}
		gameObject.SetActive(value: true);
		_cb = cb;
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
		if (_cb != null)
		{
			_cb(_data.Serialize('&').ToString());
		}
	}

	public void OnClickSelectMonster()
	{
		Dictionary<string, BattleEditGridArtData> enemyCardArtDatas = BattleEditUtils.GetEnemyCardArtDatas();
		OnClickSelectUnit(enemyCardArtDatas);
	}

	public void OnClickSelectSelf()
	{
		Dictionary<string, BattleEditGridArtData> friendCardArtDatas = BattleEditUtils.GetFriendCardArtDatas();
		OnClickSelectUnit(friendCardArtDatas);
	}

	private void OnClickSelectUnit(Dictionary<string, BattleEditGridArtData> datas)
	{
		BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.Card, datas, string.Empty, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			_data = MapPointUnitData.CreateByCardId(int.Parse(data.id));
			_data.pos = GridVector.zero;
			_data.gridsPos.Add(_data.pos);
			RefreshUI();
		});
	}

	private void RefreshUI()
	{
		moveOrderInput.transform.parent.gameObject.SetActive(MapGridLayout.inst.gridData.useCertainEnemyOrder);
		firstTargetAnchor.SetActive(value: true);
		textId.text = _data.cardId.ToString();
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
		object data = _data;
		Type typeFromHandle = typeof(MapPointUnitData);
		int curIndex = list2.IndexOf((int)_data.aiType);
		BattleEditUtils.RefreshDropdown(typeFromHandle, data, dropAI, "aiType", list, list2, curIndex, () =>
		{
			RefreshAttackTendencyUI();
		});
		skinDropDown.transform.parent.gameObject.SetActive(!_data.isMonster);
		List<int> cardAllSkin = BattleEditUtils.GetCardAllSkin(_data.cardId);
		List<string> names = Common.ListIntToListString(cardAllSkin);
		int curIndex2 = cardAllSkin.IndexOf(_data.skinId);
		BattleEditUtils.RefreshDropdown(typeFromHandle, data, skinDropDown, "skinId", names, cardAllSkin, curIndex2, () =>
		{
		});
		BattleEditUtils.RefreshInput(typeFromHandle, data, lvText, "lv", _data.lv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillIdInput, "skillId", _data.skillId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillLvInput, "skillLv", _data.skillLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillIdInput2, "skillId2", _data.skillId2.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, skillLvInput2, "skillLv2", _data.skillLv2.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, passiveIdInput, "passiveId", _data.passiveId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, passiveLvInput, "passiveLv", _data.passiveLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, appendSkillIdInput, "appendSkillId", _data.appendSkillId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, appendSkillLvInput, "appendSkillLv", _data.appendSkillLv.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, specialitySkillIdInput, "specialitySkillId", _data.specialitySkillId.ToString(), isInt: false);
		BattleEditUtils.RefreshInput(typeFromHandle, data, specialitySkillLvInput, "specialitySkillLv", _data.specialitySkillLv.ToString(), isInt: false);
		BattleEditUtils.RefreshInput(typeFromHandle, data, TendencyDelaySwitch, "delaySwitchToAttack", _data.delaySwitchToAttack.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, initHpInput, "initHpPercent", _data.initHpPercent.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, initArmorInput, "initArmorPercent", _data.initArmorPercent.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, markIdInput, "markId", _data.markId.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, moveOrderInput, "moveOrder", _data.moveOrder.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, winPointInput, "winPoint", _data.winPoint.ToString(), isInt: true);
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
				_data.delaySwitchToAttack = 0;
			}
		});
		RefreshEliteText();
		RefreshAttackTendencyUI();
		RefreshFaceto();
		RefreshCorpsInfo();
		RefreshFirstTargetCorpsUI();
	}

	public void OnClickAddElite()
	{
		_data.elite++;
		RefreshEliteText();
	}

	public void OnClickSubElite()
	{
		_data.elite--;
		RefreshEliteText();
	}

	private void RefreshEliteText()
	{
		_data.elite = Mathf.Clamp(_data.elite, -1, 3);
		eliteText.text = _data.elite.ToString();
	}

	public void OnClickRotate()
	{
		_data.faceTo = ((_data.faceTo != FaceTo.Left) ? FaceTo.Left : FaceTo.Right);
		RefreshFaceto();
	}

	private void RefreshFaceto()
	{
		faceToText.text = ((_data.faceTo != FaceTo.Left) ? "朝右" : "朝左");
	}

	public void OnClickSwitchAiAttackTenDency()
	{
		if (_data.attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			_data.attackTendency = EnemyBaseAI.AttackTendency.Defend;
		}
		else
		{
			_data.attackTendency = EnemyBaseAI.AttackTendency.Attack;
		}
		RefreshAttackTendencyUI();
	}

	private void RefreshAttackTendencyUI()
	{
		if (AIHelper.HasAttackAttency(_data.aiType))
		{
			TendencyAnchor.SetActive(value: true);
			if (_data.attackTendency == EnemyBaseAI.AttackTendency.Defend)
			{
				TendencyText.text = "防守型";
				TendencyDelayAnchor.SetActive(value: true);
				if (_data.delaySwitchToAttack == 0)
				{
					DelaySwitchToggle.isOn = false;
				}
				else
				{
					DelaySwitchToggle.isOn = true;
				}
			}
			else
			{
				TendencyText.text = "攻击型";
				TendencyDelayAnchor.SetActive(value: false);
			}
		}
		else
		{
			TendencyAnchor.SetActive(value: false);
			TendencyDelayAnchor.SetActive(value: false);
		}
	}

	public void OnClickShowInfo()
	{
		BattleEditUtils.ShowUnitBaseInfo(_data);
	}

	public void OnClickAddCorpsIndex()
	{
		_data.corpsIndex++;
		if (_data.corpsIndex >= MapGridLayout.inst.gridData.unitForcesDatas.Count)
		{
			_data.corpsIndex = MapGridLayout.inst.gridData.unitForcesDatas.Count - 1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshCorpsInfo();
	}

	public void OnClickSubCorpsIndex()
	{
		_data.corpsIndex--;
		if (_data.corpsIndex < 0)
		{
			_data.corpsIndex = 0;
			AlertManager.ShowMini("已经超过下限!");
		}
		RefreshCorpsInfo();
	}

	private void RefreshCorpsInfo()
	{
		int corpsIndex = _data.corpsIndex;
		corpsIndexText.text = corpsIndex.ToString();
		UnitForcesData unitForcesData = MapGridLayout.inst.gridData.corpsId2ForcesData.get_Item(corpsIndex);
		corpsDescText.text = string.Concat(unitForcesData.unitCtrlType, "控制,阵营", (int)unitForcesData.forces, ",行动", unitForcesData.turnIndex);
	}

	public void OnClickAddFirstTargetCorps()
	{
		_data.firstTargetCorpsIndex++;
		if (_data.firstTargetCorpsIndex >= MapGridLayout.inst.gridData.unitForcesDatas.Count)
		{
			_data.firstTargetCorpsIndex = MapGridLayout.inst.gridData.unitForcesDatas.Count - 1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshFirstTargetCorpsUI();
	}

	public void OnClickSubFirstTargetCorps()
	{
		_data.firstTargetCorpsIndex--;
		if (_data.firstTargetCorpsIndex < -1)
		{
			_data.firstTargetCorpsIndex = -1;
			AlertManager.ShowMini("已经超过上限!");
		}
		RefreshFirstTargetCorpsUI();
	}

	private void RefreshFirstTargetCorpsUI()
	{
		if (_data.firstTargetCorpsIndex == -1)
		{
			firstTargetCorpsIndex.text = "无";
			firstTargetInfoText.text = string.Empty;
			return;
		}
		firstTargetCorpsIndex.text = _data.firstTargetCorpsIndex.ToString();
		UnitForcesData unitForcesData = MapGridLayout.inst.gridData.corpsId2ForcesData.get_Item(_data.firstTargetCorpsIndex);
		firstTargetInfoText.text = "优先目标:军团" + unitForcesData.corpsIndex + ",阵营" + (int)unitForcesData.forces;
	}
}
