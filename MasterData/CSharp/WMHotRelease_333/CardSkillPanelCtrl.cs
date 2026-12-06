using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CardSkillPanelCtrl : HotBehaviour
{
	public GameObject SkillGroup;

	public Text Type;

	public Text Cd;

	public Text Rang;

	public Text Aim;

	public Text SkillDescribe;

	public Transform BuffGroup;

	public GameObject Ban;

	public RectTransform ContentRectTrans;

	public GameObject LevelUp;

	public GameObject SkillInfo;

	public GameObject Line;

	private CardBaseModel _model;

	public SkillInfo _skillInfo;

	public Text SkillName;

	public Text SlillLevel;

	public GameObject OnClickBack;

	public Toggle ExchangeBtn;

	public Text ExchangeName;

	private Dictionary<int, int> _skillMaxLevel = new Dictionary<int, int>();

	private List<CardSkillItemCtrl> _skillList = new List<CardSkillItemCtrl>();

	private int _index;

	private bool isOpenSkillDes;

	private ToggleGroup _skillGroup;

	private Action<bool> _onShowLeftPanel;

	private List<ArmySoldier> _changeSoldierList = new List<ArmySoldier>();

	private bool _canShowLvBtn = true;

	private SkillLevelUpDialogCtrl _levelUpPanel;

	public static CardSkillPanelCtrl GetPanel(Transform parent)
	{
		return LogicUtils.AddChild<CardSkillPanelCtrl>(parent, "ScenePrefabs/CardSkillUp/CardSkillPanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, Action<bool> onShowLeftPanel = null)
	{
		_skillGroup = SkillGroup.GetComponent<ToggleGroup>();
		ExchangeBtn.onValueChanged.AddListener(OnChangeSkill);
		_onShowLeftPanel = onShowLeftPanel;
		RefreshModel(model);
	}

	public void ShowDoTween()
	{
		gameObject.SetActive(value: true);
	}

	public void HideDoTween()
	{
		gameObject.SetActive(value: false);
	}

	public void RefreshModel(CardBaseModel model, bool needRefreshSkill = true)
	{
		_index = 0;
		_model = model;
		if (needRefreshSkill)
		{
			CheckNeedShowChange();
			_canShowLvBtn = true;
		}
		int num = 0;
		string[] array = new string[3] { "1066", "1067", "1068" };
		int num2 = 0;
		foreach (CardSkillItemCtrl skill in _skillList)
		{
			skill.gameObject.SetActive(value: false);
		}
		foreach (int activeSkill in _model.ActiveSkillList)
		{
			int num3 = activeSkill;
			if (num3 != -1)
			{
				int skillLv = _model.SkillActiveLvDic.get_Item(num3.ToString());
				GetCardSkillItemCtrl(SkillMode.Active, num3, skillLv, num++, array[num2]);
				num2++;
			}
		}
		if (_model.CommandSkillId != -1)
		{
			GetCardSkillItemCtrl(SkillMode.Command, _model.CommandSkillId, 0, num++, array[2]);
		}
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(_model.Stars.ToString(), LogicCache.DicSkillLockStarListConfig);
		_skillMaxLevel.Clear();
		for (int i = 0; i < listByKey.Count; i++)
		{
			int key = int.Parse(listByKey.get_Item(i).get_Item("elite"));
			int value = int.Parse(listByKey.get_Item(i).get_Item("level"));
			_skillMaxLevel.Add(key, value);
		}
	}

	private void GetCardSkillItemCtrl(SkillMode skillMode, int skillId, int skillLv, int index, string skillType)
	{
		if (_skillList.Count > index)
		{
			_skillList.get_Item(index).Init(skillMode, skillId, skillLv, index, ShowSkillInfo, skillType, CloseSkillInfo);
			_skillList.get_Item(index).gameObject.SetActive(value: true);
		}
		else
		{
			CardSkillItemCtrl cardSkillItemCtrl = CardSkillItemCtrl.Show(SkillGroup, skillMode, skillId, skillLv, index, ShowSkillInfo, skillType, CloseSkillInfo);
			cardSkillItemCtrl.GetComponent<Toggle>().group = _skillGroup;
			_skillList.Add(cardSkillItemCtrl);
		}
	}

	public void CheckNeedShowChange()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(_model.CardId);
		_changeSoldierList.Clear();
		if (readOnlyDictionary.ContainsKey("change_soldier"))
		{
			string text = readOnlyDictionary.get_Item("change_soldier");
			ExchangeBtn.gameObject.SetActive(!string.IsNullOrEmpty(text));
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					_changeSoldierList.Add((ArmySoldier)int.Parse(array[i]));
				}
				ExchangeName.text = HotBehaviour.LANG("2087") + Define.GetArmySoldierName(_changeSoldierList.get_Item(1)) + HotBehaviour.LANG("2086");
			}
		}
		else
		{
			ExchangeBtn.gameObject.SetActive(value: false);
		}
	}

	public void OnChangeSkill(bool isChange)
	{
		if (isChange)
		{
			int num = 0;
			string[] array = new string[3] { "1066", "1067", "1068" };
			int num2 = 0;
			foreach (CardSkillItemCtrl skill in _skillList)
			{
				skill.gameObject.SetActive(value: false);
			}
			foreach (int activeSkill in _model.ActiveSkillList)
			{
				int num3 = activeSkill;
				if (num3 != -1)
				{
					int num4 = _model.SkillActiveLvDic.get_Item(num3.ToString());
					string s = LogicCache.DicActiveSkill.get_Item(num3 + "_" + num4).get_Item("exchange_skill");
					GetCardSkillItemCtrl(SkillMode.Active, int.Parse(s), num4, num++, array[num2]);
					num2++;
				}
			}
			if (_model.CommandSkillId != -1)
			{
				string s2 = LogicCache.DicCommandSkill.get_Item(_model.CommandSkillId + "_" + 0).get_Item("exchange_skill");
				GetCardSkillItemCtrl(SkillMode.Command, int.Parse(s2), 0, num++, array[2]);
			}
			ExchangeName.text = HotBehaviour.LANG("360");
		}
		else
		{
			RefreshModel(_model, needRefreshSkill: false);
			ExchangeName.text = HotBehaviour.LANG("2087") + Define.GetArmySoldierName(_changeSoldierList.get_Item(1)) + HotBehaviour.LANG("2086");
		}
		_canShowLvBtn = !isChange;
		if (isOpenSkillDes)
		{
			ClosePanel();
		}
	}

	public void CloseSkillInfo()
	{
		if (!_skillGroup.AnyTogglesOn())
		{
			SkillInfo.SetActive(value: false);
			OnClickBack.SetActive(value: false);
			_onShowLeftPanel(obj: false);
			isOpenSkillDes = false;
		}
	}

	public void ChangeSelectSkill(int index)
	{
		SkillGroup.GetComponent<ToggleGroup>().allowSwitchOff = true;
		foreach (CardSkillItemCtrl skill in _skillList)
		{
			skill.GetComponent<Toggle>().isOn = false;
		}
		_skillList.get_Item(index).GetComponent<Toggle>().isOn = true;
	}

	private void ShowSkillInfo(SkillInfo skillInfo, SkillMode skillMode, int index)
	{
		if (!isOpenSkillDes)
		{
			SkillInfo.SetActive(value: true);
			isOpenSkillDes = true;
			_onShowLeftPanel(obj: true);
			OnClickBack.SetActive(value: true);
		}
		_index = index;
		_skillInfo = skillInfo;
		SkillName.text = _skillInfo.skBase.Name;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (skillMode == SkillMode.Command)
		{
			SlillLevel.text = HotBehaviour.LANG("1648");
		}
		else if (!_model.SkillActiveLvDic.ContainsKey(_skillInfo.ID.ToString()))
		{
			string key = LogicCache.DicActiveSkill.get_Item(_skillInfo.ID + "_" + 0).get_Item("exchange_skill");
			SlillLevel.text = dicCardSkillLevelName.get_Item(_model.SkillActiveLvDic.get_Item(key)).get_Item("new_name");
		}
		else
		{
			SlillLevel.text = dicCardSkillLevelName.get_Item(_model.SkillActiveLvDic.get_Item(_skillInfo.ID.ToString())).get_Item("new_name");
		}
		if (skillMode == SkillMode.Command)
		{
			LevelUp.SetActive(value: false);
		}
		else if (!_canShowLvBtn)
		{
			LevelUp.SetActive(value: false);
		}
		else
		{
			LevelUp.SetActive(value: true);
			if (_skillInfo.Lv < 4 && skillMode == SkillMode.Active)
			{
				LevelUp.SetActive(value: true);
				Ban.SetActive(value: false);
			}
			else
			{
				LevelUp.SetActive(value: false);
				Ban.SetActive(value: true);
			}
		}
		RefreshBuff(skillMode);
		SkillDescribe.text = skillInfo.skBase.DescWithoutBuff;
		SkillDescribe.rectTransform.sizeDelta = new Vector2(SkillDescribe.rectTransform.sizeDelta.x, SkillDescribe.preferredHeight + 15f);
		Line.transform.localPosition = new Vector2(Line.transform.localPosition.x, SkillDescribe.transform.localPosition.y - SkillDescribe.rectTransform.sizeDelta.y);
		BuffGroup.localPosition = new Vector2(BuffGroup.localPosition.x, Line.transform.localPosition.y - Line.GetComponent<RectTransform>().sizeDelta.y - 8f);
		RefreshSkillInfo(skillInfo);
		SetContentSize();
	}

	private void RefreshSkillInfo(SkillInfo skillInfo)
	{
		Type.text = EnumToStr.GetSkillTypeStr(skillInfo.skBase.SkillType);
		if ((skillInfo.skBase.CDType == SkillCDType.Charge || skillInfo.skBase.CDType == SkillCDType.Charge2) && skillInfo.skBase.MaxPower > 0)
		{
			Cd.text = skillInfo.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo.skBase.CDType == SkillCDType.CD && skillInfo.skBase.MaxCD > 0)
		{
			Cd.text = skillInfo.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			Cd.text = "--";
		}
		Rang.text = skillInfo.skBase.SkillRangeDesc;
		Aim.text = skillInfo.skBase.SkillFieldDesc;
		Type.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type.text));
		Cd.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Cd.text));
		Rang.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Rang.text));
		Aim.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Aim.text));
	}

	private void RefreshBuff(SkillMode skillmode)
	{
		BuffGroup.transform.DestroyAllChildren();
		(BuffGroup as RectTransform).sizeDelta = new Vector2((BuffGroup as RectTransform).sizeDelta.x, 0f);
		IReadOnlyDictionary<string, string> readOnlyDictionary = ((skillmode != SkillMode.Active) ? LogicCache.DicCommandSkill.get_Item(_skillInfo.ID + "_" + _skillInfo.Lv) : LogicCache.DicActiveSkill.get_Item(_skillInfo.ID + "_" + _skillInfo.Lv));
		string text = readOnlyDictionary.get_Item("buffs");
		Line.SetActive(value: true);
		if (string.IsNullOrEmpty(text))
		{
			Line.SetActive(value: false);
			return;
		}
		string[] array = text.Split(';');
		foreach (string text2 in array)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text2, LogicCache.DicSkillStatus);
			CardSkillBuffItemCtrl cardSkillBuffItemCtrl = CardSkillBuffItemCtrl.Show(BuffGroup);
			cardSkillBuffItemCtrl.Init(text2, dicByKey.get_Item("desc"));
			(BuffGroup as RectTransform).sizeDelta = new Vector2((BuffGroup as RectTransform).sizeDelta.x, (BuffGroup as RectTransform).sizeDelta.y + cardSkillBuffItemCtrl.gameObject.GetComponent<RectTransform>().sizeDelta.y + 7f);
		}
	}

	private void SetContentSize()
	{
		float y = (ContentRectTrans.parent as RectTransform).rect.size.y;
		float y2 = Mathf.Max(y, 153f + SkillDescribe.rectTransform.sizeDelta.y + (BuffGroup as RectTransform).sizeDelta.y);
		ContentRectTrans.sizeDelta = new Vector2(ContentRectTrans.sizeDelta.x, y2);
	}

	public void ShowLevelUpDialog()
	{
		if (_skillInfo != null && _skillInfo.Lv < 4)
		{
			SkillInfo.SetActive(value: false);
			SkillGroup.SetActive(value: false);
			isOpenSkillDes = false;
			_levelUpPanel = SkillLevelUpDialogCtrl.GetDialog();
			_levelUpPanel.Init(_skillInfo.ID, _model, SkillUpCallBack, HidePageMessage);
		}
	}

	public void HidePageMessage()
	{
		SkillInfo.SetActive(value: true);
		SkillGroup.SetActive(value: true);
		isOpenSkillDes = true;
	}

	private void SkillUpCallBack(int skillId)
	{
		int num = _skillMaxLevel.get_Item(_model.Elite);
		if (_model.SkillActiveLvDic.get_Item(skillId.ToString()) >= num)
		{
			_levelUpPanel._isLeveling = false;
			if (int.Parse(_model.SkillActiveLvDic.First().Key) == skillId)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key135"));
			}
			else
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key136"));
			}
			return;
		}
		int curIndex = _index;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("skillId", (object)skillId);
		RpcClient.inst.RpcWait("main.logic_card.on_cardActiveSkillUp", dictionary, (object rst) =>
		{
			LevelUpTips.ShowMini(HotBehaviour.LANG("137"));
			_levelUpPanel.ShowEffect();
			_levelUpPanel.Refresh();
			ChangeSelectSkill(curIndex);
		}, (string ex) =>
		{
			_levelUpPanel._isLeveling = false;
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ClosePanel()
	{
		_onShowLeftPanel(obj: false);
		SkillInfo.SetActive(value: false);
		OnClickBack.SetActive(value: false);
		isOpenSkillDes = false;
		foreach (CardSkillItemCtrl skill in _skillList)
		{
			skill.CardSkillToggle.isOn = false;
		}
	}
}
