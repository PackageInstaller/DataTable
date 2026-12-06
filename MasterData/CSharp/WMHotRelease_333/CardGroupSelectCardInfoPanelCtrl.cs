using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupSelectCardInfoPanelCtrl : HotBehaviour
{
	public Toggle AttributeTg;

	public Toggle SkillTg;

	public Toggle SpecTg;

	public GameObject AttributeGo;

	public GameObject SkillGo;

	public GameObject SpecialityGo;

	public GameObject SkillContent;

	public GameObject SpecialityContent;

	public Text NumberBasicText;

	public Image ArmySoldierIcon;

	public Transform TagsAnchor;

	public Text TagText;

	public Text HpText;

	public Text ArmorText;

	public Text WeaponForceText;

	public Text DefenseText;

	public Text MotorText;

	public Text DestroyText;

	public Text FireCtrlText;

	public Text CausalText;

	public Text MoveText;

	public Text FieldOfViewText;

	public Text ShootWayText;

	public Transform AttackRangeAnchor;

	public Transform SkillItemAnchor;

	public ToggleGroup SkillItemToggleGroup;

	public GameObject SkillInfoContent;

	public Text SkillName;

	public Text SkillLevel;

	public Text SkillDesc;

	public Transform SkillContentLine;

	public Transform BuffGroup;

	public Text SkillTypeText;

	public Text SkillCdText;

	public Text SkillRangeText;

	public Text SkillFieldText;

	public RectTransform SkillContentRectTrans;

	public Transform SpecItemAnchor;

	public ToggleGroup SpecItemToggleGroup;

	public Text SpecBuffDescText;

	public Text SpecNameText;

	public Text SpecLevelText;

	public Text SpecDescText;

	public VerticalLayoutGroup SpecContentViewVLG;

	public VerticalLayoutGroup SpecBuffVLG;

	private CardBaseModel _curCard;

	private CardWeaponAttackRangeCtrl _attackRangeCtrl;

	private string[] _allSpecIdArr;

	private List<Text> _cloneTagTextList = new List<Text>();

	private List<Text> _specBuffDescTextList;

	private List<CardGroupSelectSkillItemCtrl> _skillItemList = new List<CardGroupSelectSkillItemCtrl>();

	private List<CardGroupSelectSpecItemCtrl> _specItemList = new List<CardGroupSelectSpecItemCtrl>();

	public static CardGroupSelectCardInfoPanelCtrl GetPanel(Transform parent, CardBaseModel card)
	{
		CardGroupSelectCardInfoPanelCtrl cardGroupSelectCardInfoPanelCtrl = LogicUtils.AddChild<CardGroupSelectCardInfoPanelCtrl>(parent, "ScenePrefabs/CardGroupV2/CardGroupSelectCardInfoPanel", -1, string.Empty);
		cardGroupSelectCardInfoPanelCtrl.Init(card);
		return cardGroupSelectCardInfoPanelCtrl;
	}

	private void Init(CardBaseModel card)
	{
		_specBuffDescTextList = new List<Text> { SpecBuffDescText };
		InitTabs();
		RefreshModelAndUI(card);
	}

	public void RefreshModelAndUI(CardBaseModel card)
	{
		_curCard = card;
		RefreshAttributesUI();
		RefreshSkillsUI();
		RefreshSpecialitiesUI();
	}

	private void InitTabs()
	{
		AttributeTg.onValueChanged.AddListener(OnAttributeTgValueChanged);
		SkillTg.onValueChanged.AddListener(OnSkillTgValueChanged);
		SpecTg.onValueChanged.AddListener(OnSpecTgValueChanged);
		AttributeTg.isOn = true;
	}

	private void OnAttributeTgValueChanged(bool isOn)
	{
		RefreshToggleUI(AttributeTg.transform, isOn);
		AttributeGo.SetActive(isOn);
	}

	private void OnSkillTgValueChanged(bool isOn)
	{
		RefreshToggleUI(SkillTg.transform, isOn);
		SkillGo.SetActive(isOn);
	}

	private void OnSpecTgValueChanged(bool isOn)
	{
		RefreshToggleUI(SpecTg.transform, isOn);
		SpecialityGo.SetActive(isOn);
	}

	private void RefreshToggleUI(Transform parent, bool isOn)
	{
		parent.GetChild(0).GetComponent<Text>().color = ((!isOn) ? WMUtilColor.HexStringToColorRGBA_New("#908F8A") : Color.white);
		parent.GetChild(1).gameObject.SetActive(isOn);
	}

	private void RefreshAttributesUI()
	{
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_v5_" + (int)_curCard.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
		NumberBasicText.text = _curCard.EliteStaticInfo.NumberBasic;
		RefreshTagsUI(_curCard);
		RefreshBaseAttributesUI(_curCard);
		ShootWayText.text = ((_curCard.EliteStaticInfo.MainWeapon.WeaponShootWay != WeaponShootWay.Line) ? HotBehaviour.LANG("349") : HotBehaviour.LANG("348"));
		if (_attackRangeCtrl == null)
		{
			_attackRangeCtrl = CardWeaponAttackRangeCtrl.Get(AttackRangeAnchor);
		}
		_attackRangeCtrl.Show(_curCard);
	}

	private void RefreshTagsUI(CardBaseModel _curCard)
	{
		if (string.IsNullOrEmpty(LogicCache.DicCardConfig.get_Item(_curCard.CardId).get_Item("tag_arr").Trim()))
		{
			TagsAnchor.gameObject.SetActive(value: false);
			return;
		}
		TagsAnchor.gameObject.SetActive(value: true);
		string[] array = LogicCache.DicCardConfig.get_Item(_curCard.CardId).get_Item("tag_arr").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			Text text;
			if (i == 0)
			{
				text = TagText;
			}
			else
			{
				if (i > _cloneTagTextList.Count)
				{
					Transform transform = UnityEngine.Object.Instantiate(TagText.gameObject).transform;
					transform.SetParent(TagsAnchor);
					transform.localScale = Vector3.one;
					transform.localPosition = Vector3.zero;
					transform.localEulerAngles = Vector3.zero;
					_cloneTagTextList.Add(transform.GetComponent<Text>());
				}
				else
				{
					_cloneTagTextList.get_Item(i - 1).gameObject.SetActive(value: true);
				}
				text = _cloneTagTextList.get_Item(i - 1);
			}
			text.text = HotBehaviour.LANG(array[i]);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(TagsAnchor.GetComponent<RectTransform>());
		for (int j = array.Length - 1; j < _cloneTagTextList.Count; j++)
		{
			_cloneTagTextList.get_Item(j).gameObject.SetActive(value: false);
		}
	}

	private void RefreshBaseAttributesUI(CardBaseModel _curCard)
	{
		HpText.text = _curCard.Hp.ToString();
		ArmorText.text = _curCard.Armor.ToString();
		WeaponForceText.text = _curCard.WeaponForce.ToString();
		DefenseText.text = _curCard.Defense.ToString();
		MotorText.text = _curCard.MotorValue.ToString();
		DestroyText.text = _curCard.Destroy.ToString();
		FireCtrlText.text = _curCard.FireCtrl.ToString();
		CausalText.text = _curCard.CausalAmend.ToString();
		MoveText.text = _curCard.EliteStaticInfo.MoveValue.ToString();
		FieldOfViewText.text = _curCard.FieldOfView.ToString();
	}

	private void RefreshSkillsUI()
	{
		if (_curCard.ActiveSkillList.Count == 1 && _curCard.ActiveSkillList.get_Item(0) == -1 && _curCard.CommandSkillId == -1)
		{
			SkillContent.SetActive(value: false);
			return;
		}
		SkillContent.SetActive(value: true);
		RefreshSkillItems();
	}

	private void RefreshSkillItems()
	{
		int num = 0;
		int num2 = -1;
		int skLv = 0;
		SkillMode skillMode = SkillMode.Active;
		for (int i = 0; i < _curCard.ActiveSkillList.Count; i++)
		{
			int num3 = _curCard.ActiveSkillList.get_Item(i);
			int num4 = _curCard.SkillActiveLvDic.get_Item(num3.ToString());
			if (i >= _skillItemList.Count)
			{
				GetSkillItem();
			}
			else
			{
				_skillItemList.get_Item(i).gameObject.SetActive(value: true);
			}
			_skillItemList.get_Item(i).InitAndRefresh(SkillMode.Active, num3, num4, OnSelectSkill);
			num++;
			if (num2 == -1)
			{
				num2 = num3;
				skLv = num4;
				skillMode = SkillMode.Active;
			}
		}
		if (_curCard.CommandSkillId != -1)
		{
			if (num >= _skillItemList.Count)
			{
				GetSkillItem();
			}
			else
			{
				_skillItemList.get_Item(num).gameObject.SetActive(value: true);
			}
			_skillItemList.get_Item(num).InitAndRefresh(SkillMode.Command, _curCard.CommandSkillId, 0, OnSelectSkill);
			num++;
			if (num2 == -1)
			{
				num2 = _curCard.CommandSkillId;
				skLv = 0;
				skillMode = SkillMode.Command;
			}
		}
		for (int j = num; j < _skillItemList.Count; j++)
		{
			_skillItemList.get_Item(num).gameObject.SetActive(value: false);
		}
		SkillInfoContent.SetActive(num > 0);
		if (num > 0)
		{
			if (_skillItemList.get_Item(0).Toggle.isOn)
			{
				SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(skillMode, num2, skLv);
				OnSelectSkill(new List<object> { skillInfo, skillMode });
				_skillItemList.get_Item(0).SelectedGo.SetActive(value: true);
			}
			else
			{
				_skillItemList.get_Item(0).Toggle.isOn = true;
			}
		}
	}

	private void GetSkillItem()
	{
		CardGroupSelectSkillItemCtrl item = CardGroupSelectSkillItemCtrl.GetItem(SkillItemAnchor, SkillItemToggleGroup);
		_skillItemList.Add(item);
	}

	private void OnSelectSkill(List<object> objList)
	{
		SkillInfo skillInfo = (SkillInfo)objList.get_Item(0);
		SkillMode skillMode = (SkillMode)objList.get_Item(1);
		SkillName.text = skillInfo.skBase.Name;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (skillMode == SkillMode.Command)
		{
			SkillLevel.text = HotBehaviour.LANG("1648");
		}
		else
		{
			SkillLevel.text = dicCardSkillLevelName.get_Item(_curCard.SkillActiveLvDic.get_Item(skillInfo.ID.ToString())).get_Item("new_name");
		}
		RefreshBuff(skillMode, skillInfo);
		SkillDesc.text = skillInfo.skBase.DescWithoutBuff;
		SkillDesc.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, SkillDesc.preferredHeight + 15f);
		SkillContentLine.localPosition = new Vector2(SkillContentLine.localPosition.x, SkillDesc.transform.localPosition.y - SkillDesc.rectTransform.rect.size.y);
		BuffGroup.localPosition = new Vector2(BuffGroup.localPosition.x, SkillContentLine.localPosition.y - (SkillContentLine as RectTransform).rect.size.y - 8f);
		RefreshSkillInfo(skillInfo);
		SetContentSize();
	}

	private void RefreshBuff(SkillMode skillmode, SkillInfo skillInfo)
	{
		BuffGroup.DestroyAllChildren();
		IReadOnlyDictionary<string, string> readOnlyDictionary = ((skillmode != SkillMode.Active) ? LogicCache.DicCommandSkill.get_Item(skillInfo.ID + "_" + skillInfo.Lv) : LogicCache.DicActiveSkill.get_Item(skillInfo.ID + "_" + skillInfo.Lv));
		string text = readOnlyDictionary.get_Item("buffs");
		SkillContentLine.gameObject.SetActive(value: true);
		if (string.IsNullOrEmpty(text))
		{
			SkillContentLine.gameObject.SetActive(value: false);
			return;
		}
		string[] array = text.Split(';');
		float num = 0f;
		foreach (string text2 in array)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text2, LogicCache.DicSkillStatus);
			CardSkillBuffItemCtrl cardSkillBuffItemCtrl = CardSkillBuffItemCtrl.Show(BuffGroup);
			cardSkillBuffItemCtrl.Init(text2, dicByKey.get_Item("desc"));
			num += (cardSkillBuffItemCtrl.transform as RectTransform).sizeDelta.y + 7f;
		}
		(BuffGroup as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
	}

	private void RefreshSkillInfo(SkillInfo skillInfo)
	{
		SkillTypeText.text = EnumToStr.GetSkillTypeStr(skillInfo.skBase.SkillType);
		if (skillInfo.skBase.CDType == SkillCDType.Charge && skillInfo.skBase.MaxPower > 0)
		{
			SkillCdText.text = skillInfo.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo.skBase.CDType == SkillCDType.CD && skillInfo.skBase.MaxCD > 0)
		{
			SkillCdText.text = skillInfo.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			SkillCdText.text = "--";
		}
		SkillRangeText.text = skillInfo.skBase.SkillRangeDesc;
		SkillFieldText.text = skillInfo.skBase.SkillFieldDesc;
		SkillTypeText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(SkillTypeText.text));
		SkillCdText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(SkillCdText.text));
		SkillRangeText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(SkillRangeText.text));
		SkillFieldText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(SkillFieldText.text));
	}

	private void SetContentSize()
	{
		float y = (SkillContentRectTrans.parent as RectTransform).rect.size.y;
		float size = Mathf.Max(y, 153f + SkillDesc.rectTransform.rect.size.y + (BuffGroup as RectTransform).rect.size.y);
		SkillContentRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
	}

	private void RefreshSpecialitiesUI()
	{
		string text = LogicCache.DicCardSkillConfig.get_Item(_curCard.CardId.ToString()).get_Item("speciality_skill");
		if (string.IsNullOrEmpty(text) || text == "-1")
		{
			SpecialityContent.SetActive(value: false);
			return;
		}
		SpecialityContent.SetActive(value: true);
		RefreshSpecItems(text);
	}

	private void RefreshSpecItems(string allSpecConfig)
	{
		_allSpecIdArr = allSpecConfig.Split(';');
		List<string> tacticsSkillId = _curCard.TacticsSkillId;
		for (int i = 0; i < _allSpecIdArr.Length; i++)
		{
			string text = _allSpecIdArr[i];
			bool flag = !tacticsSkillId.Contains(text) || _curCard.TacticsSkillLv.Count <= tacticsSkillId.IndexOf(text);
			int level = ((!flag) ? _curCard.TacticsSkillLv.get_Item(tacticsSkillId.IndexOf(text)) : 0);
			int num = i;
			if (i >= _specItemList.Count)
			{
				GetSpecItem();
			}
			else
			{
				_specItemList.get_Item(i).gameObject.SetActive(value: true);
			}
			_specItemList.get_Item(i).InitAndRefresh(int.Parse(text), level, flag, OnSelectSpec);
		}
		for (int j = _allSpecIdArr.Length; j < _specItemList.Count; j++)
		{
			_specItemList.get_Item(j).gameObject.SetActive(value: false);
		}
		if (_specItemList.get_Item(0).Toggle.isOn)
		{
			OnSelectSpec(int.Parse(_allSpecIdArr[0]));
			_specItemList.get_Item(0).SelectedGo.SetActive(value: true);
		}
		else
		{
			_specItemList.get_Item(0).Toggle.isOn = true;
		}
	}

	private void GetSpecItem()
	{
		CardGroupSelectSpecItemCtrl item = CardGroupSelectSpecItemCtrl.GetItem(SpecItemAnchor, SpecItemToggleGroup);
		_specItemList.Add(item);
	}

	private void OnSelectSpec(int specId)
	{
		bool flag = !_curCard.TacticsSkillId.Contains(specId.ToString()) || _curCard.TacticsSkillLv.Count <= _curCard.TacticsSkillId.IndexOf(specId.ToString());
		if (SpecTg.isOn && flag)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSpecSkillLockConfig.get_Item(_curCard.Stars + "_" + (Array.IndexOf(_allSpecIdArr, specId.ToString()) + 1)).get_Item(0);
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1676"), readOnlyDictionary.get_Item("elite")));
		}
		int num = ((!flag) ? _curCard.TacticsSkillLv.get_Item(_curCard.TacticsSkillId.IndexOf(specId.ToString())) : 0);
		int num2 = int.Parse(LogicCache.DicSpecialitySkillLvUpConfig.get_Item(_curCard.Potential).get_Item("max_lv"));
		bool flag2 = num == num2;
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, specId, num);
		SpecNameText.text = skillInfo.skBase.Name;
		SpecLevelText.text = ((!flag) ? string.Format(HotBehaviour.LANG((!flag2) ? "1639" : "1647"), num + 1) : HotBehaviour.LANG("474"));
		SpecDescText.text = skillInfo.skBase.DescWithoutBuff;
		SpecDescText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, SpecDescText.preferredHeight);
		float scrollAreaHeight = (SpecContentViewVLG.transform.parent as RectTransform).rect.size.y;
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicTacticsSkill.get_Item(specId + "_" + num);
		string text = readOnlyDictionary2.get_Item("buffs");
		if (string.IsNullOrEmpty(text))
		{
			SpecBuffVLG.gameObject.SetActive(value: false);
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				float size = Mathf.Max(scrollAreaHeight, SpecContentViewVLG.preferredHeight);
				(SpecContentViewVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
			});
			return;
		}
		SpecBuffVLG.gameObject.SetActive(value: true);
		string[] array = text.Split(';');
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			Text text2;
			if (num3 >= _specBuffDescTextList.Count)
			{
				text2 = UnityEngine.Object.Instantiate(SpecBuffDescText.gameObject).GetComponent<Text>();
				text2.transform.SetParent(SpecBuffVLG.transform);
				text2.transform.localScale = Vector3.one;
				text2.transform.localPosition = Vector3.zero;
				text2.transform.localEulerAngles = Vector3.zero;
				_specBuffDescTextList.Add(text2);
			}
			else
			{
				text2 = _specBuffDescTextList.get_Item(num3);
				text2.gameObject.SetActive(value: true);
			}
			string key = array[num3];
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(key, LogicCache.DicSkillStatus);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<color=#0072FF>");
			stringBuilder.Append(dicByKey.get_Item("name"));
			stringBuilder.Append("</color>\n");
			stringBuilder.Append(dicByKey.get_Item("desc"));
			text2.text = stringBuilder.ToString();
			text2.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text2.preferredHeight);
		}
		for (int num4 = array.Length; num4 < _specBuffDescTextList.Count; num4++)
		{
			_specBuffDescTextList.get_Item(num4).gameObject.SetActive(value: false);
		}
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			(SpecBuffVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, SpecBuffVLG.preferredHeight);
			float size = Mathf.Max(scrollAreaHeight, (float)(SpecContentViewVLG.padding.top + SpecContentViewVLG.padding.bottom) + SpecContentViewVLG.spacing + SpecDescText.preferredHeight + SpecBuffVLG.preferredHeight);
			(SpecContentViewVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		});
	}
}
