using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardPotenStageUpPanelCtrl : WMBaseDialog
{
	public RawImage Mask;

	public GameObject AttributesUp;

	public Image AttrOldStageImg;

	public Text AttrOldStageText;

	public Image AttrNewStageImg;

	public Text AttrNewStageText;

	public HorizontalLayoutGroup AttrOldStageHLG;

	public GameObject SpecialityUp;

	public Transform SpecOldContentView;

	public Image SpecOldStageImg;

	public Text SpecOldStageText;

	public GameObject SpecOldNameAndLevel;

	public GameObject SpecOldDesc;

	public Transform SpecNewContentView;

	public Image SpecNewStageImg;

	public Text SpecNewStageText;

	public GameObject SpecNewNameAndLevel;

	public GameObject SpecNewDesc;

	public Text HpTxt;

	public Text HpNewTxt;

	public GameObject HpUpArrow;

	public GameObject HpUpImg;

	public GameObject HpLine;

	public Text ArmorTxt;

	public Text ArmorNewTxt;

	public GameObject ArmorUpArrow;

	public GameObject ArmorUpImg;

	public GameObject ArmorLine;

	public Text WeaponForceTxt;

	public Text WeaponForceNewTxt;

	public GameObject WeaponForceUpArrow;

	public GameObject WeaponForceUpImg;

	public GameObject WeaponForceLine;

	public Text DefenseTxt;

	public Text DefenseNewTxt;

	public GameObject DefenseUpArrow;

	public GameObject DefenseUpImg;

	public GameObject DefenseLine;

	public Text MotorTxt;

	public Text MotorNewTxt;

	public GameObject MotorUpArrow;

	public GameObject MotorUpImg;

	public GameObject MotorLine;

	public Text DestroyTxt;

	public Text DestroyNewTxt;

	public GameObject DestroyUpArrow;

	public GameObject DestroyUpImg;

	public GameObject DestroyLine;

	public Text FireCtrlTxt;

	public Text FireCtrlNewTxt;

	public GameObject FireCtrlUpArrow;

	public GameObject FireCtrlUpImg;

	public GameObject FireCtrlLine;

	public Text CausalTxt;

	public Text CausalNewTxt;

	public GameObject CausalUpArrow;

	public GameObject CausalUpImg;

	public GameObject CausalLine;

	public GameObject DogFoodAnchor;

	public Transform SpecLvUpEffectAnchor;

	public Transform AttrUpEffectAnchor;

	public float UpEffectTime = 2f;

	private CardBaseModel _model;

	private DogFoodItemCtrl _foodItem;

	private bool _resEnough;

	private bool _isSpecLvUp = true;

	private GameObject _specLvUpEffects;

	private GameObject _attrUpEffects;

	private CallBackVoid _refreshCallBack;

	private const int _maxLevel = 5;

	private List<GameObject> _specOldNameAndLevelGoList = new List<GameObject>();

	private List<GameObject> _specOldDescGoList = new List<GameObject>();

	private List<GameObject> _specNewNameAndLevelGoList = new List<GameObject>();

	private List<GameObject> _specNewDescGoList = new List<GameObject>();

	private List<AttributeType> _showAttrTypeList = new List<AttributeType>
	{
		AttributeType.Hp,
		AttributeType.Armor,
		AttributeType.WeaponForce,
		AttributeType.Defense,
		AttributeType.MotorValue,
		AttributeType.Destroy,
		AttributeType.FireCtrl,
		AttributeType.Causal
	};

	private bool _canClickUp = true;

	public static CardPotenStageUpPanelCtrl GetPanel()
	{
		CardPotenStageUpPanelCtrl cardPotenStageUpPanelCtrl = LogicUtils.AddChild<CardPotenStageUpPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardPotential/CardPotenStageUpPanel", -1, string.Empty);
		cardPotenStageUpPanelCtrl._specOldNameAndLevelGoList.Add(cardPotenStageUpPanelCtrl.SpecOldNameAndLevel);
		cardPotenStageUpPanelCtrl._specOldDescGoList.Add(cardPotenStageUpPanelCtrl.SpecOldDesc);
		cardPotenStageUpPanelCtrl._specNewNameAndLevelGoList.Add(cardPotenStageUpPanelCtrl.SpecNewNameAndLevel);
		cardPotenStageUpPanelCtrl._specNewDescGoList.Add(cardPotenStageUpPanelCtrl.SpecNewDesc);
		return cardPotenStageUpPanelCtrl;
	}

	public void Show(CardBaseModel model, IReadOnlyDictionary<string, string> nextLevelConfig, CallBackVoid refreshCallBack)
	{
		_refreshCallBack = refreshCallBack;
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		RefreshModel(model, nextLevelConfig);
	}

	public void RefreshModel(CardBaseModel model, IReadOnlyDictionary<string, string> nextLevelConfig)
	{
		_model = model;
		int potential = model.Potential;
		int num = potential + 1;
		string text = nextLevelConfig.get_Item("attributeBonusType");
		_isSpecLvUp = string.IsNullOrEmpty(text);
		if (_isSpecLvUp)
		{
			WMResourcesHelper.LoadSpriteToImage(SpecOldStageImg, "CardPoten", "ui-rwzl-qn-qnjb" + potential);
			if ((object)SpecOldStageImg != null)
			{
				SpecOldStageImg.SetNativeSize();
			}
			SpecOldStageText.text = string.Format(HotBehaviour.LANG("1638"), potential);
			WMResourcesHelper.LoadSpriteToImage(SpecNewStageImg, "CardPoten", "ui-rwzl-qn-qnjb" + num);
			if ((object)SpecNewStageImg != null)
			{
				SpecNewStageImg.SetNativeSize();
			}
			SpecNewStageText.text = string.Format(HotBehaviour.LANG("1638"), num);
			List<string> tacticsSkillId = model.TacticsSkillId;
			List<string> list = new List<string>(LogicCache.DicCardSkillConfig.get_Item(model.CardId.ToString()).get_Item("speciality_skill").Split(';'));
			string[] array = LogicCache.DicSpecialitySkillLvUpConfig.get_Item(potential).get_Item("now_tactics_lv").Split(';');
			string[] array2 = LogicCache.DicSpecialitySkillLvUpConfig.get_Item(num).get_Item("now_tactics_lv").Split(';');
			int num2 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				string item = list.get_Item(i);
				bool flag = !tacticsSkillId.Contains(item);
				int num3 = int.Parse(array[i]);
				int num4 = int.Parse(array2[i]);
				if (num4 != num3)
				{
					string arg = LogicCache.DicSpecSkillLockConfig.get_Item(_model.Stars + "_" + (i + 1)).get_Item(0).get_Item("elite");
					SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(list.get_Item(i)), num3);
					SkillInfo skillInfo2 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(list.get_Item(i)), num4);
					Text component;
					Text component2;
					if (num2 < _specOldNameAndLevelGoList.Count)
					{
						_specOldNameAndLevelGoList.get_Item(num2).transform.Find("Name").GetComponent<Text>().text = ((!flag) ? skillInfo.skBase.Name : string.Format(HotBehaviour.LANG("1706"), skillInfo.skBase.Name, arg));
						_specOldNameAndLevelGoList.get_Item(num2).transform.Find("Level").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1639"), num3 + 1);
						_specOldNameAndLevelGoList.get_Item(num2).SetActive(value: true);
						_specOldDescGoList.get_Item(num2).SetActive(value: true);
						component = _specOldDescGoList.get_Item(num2).GetComponent<Text>();
						_specNewNameAndLevelGoList.get_Item(num2).transform.Find("Name").GetComponent<Text>().text = ((!flag) ? skillInfo2.skBase.Name : string.Format(HotBehaviour.LANG("1706"), skillInfo2.skBase.Name, arg));
						_specNewNameAndLevelGoList.get_Item(num2).transform.Find("Level").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1639"), num4 + 1);
						_specNewNameAndLevelGoList.get_Item(num2).SetActive(value: true);
						_specNewDescGoList.get_Item(num2).SetActive(value: true);
						component2 = _specNewDescGoList.get_Item(num2).GetComponent<Text>();
					}
					else
					{
						Transform transform = Object.Instantiate(SpecOldNameAndLevel).transform;
						_specOldNameAndLevelGoList.Add(transform.gameObject);
						transform.SetParent(SpecOldContentView);
						transform.localScale = Vector3.one;
						transform.localPosition = Vector3.zero;
						transform.localEulerAngles = Vector3.zero;
						transform.Find("Name").GetComponent<Text>().text = ((!flag) ? skillInfo.skBase.Name : string.Format(HotBehaviour.LANG("1706"), skillInfo.skBase.Name, arg));
						transform.Find("Level").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1639"), num3 + 1);
						component = Object.Instantiate(SpecOldDesc).GetComponent<Text>();
						_specOldDescGoList.Add(component.gameObject);
						component.transform.SetParent(SpecOldContentView);
						component.transform.localScale = Vector3.one;
						component.transform.localPosition = Vector3.zero;
						component.transform.localEulerAngles = Vector3.zero;
						Transform transform2 = Object.Instantiate(SpecNewNameAndLevel).transform;
						_specNewNameAndLevelGoList.Add(transform2.gameObject);
						transform2.SetParent(SpecNewContentView);
						transform2.localScale = Vector3.one;
						transform2.localPosition = Vector3.zero;
						transform2.localEulerAngles = Vector3.zero;
						transform2.Find("Name").GetComponent<Text>().text = ((!flag) ? skillInfo2.skBase.Name : string.Format(HotBehaviour.LANG("1706"), skillInfo2.skBase.Name, arg));
						transform2.Find("Level").GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1639"), num4 + 1);
						component2 = Object.Instantiate(SpecNewDesc).GetComponent<Text>();
						_specNewDescGoList.Add(component2.gameObject);
						component2.transform.SetParent(SpecNewContentView);
						component2.transform.localScale = Vector3.one;
						component2.transform.localPosition = Vector3.zero;
						component2.transform.localEulerAngles = Vector3.zero;
					}
					component.text = skillInfo.skBase.Desc;
					component.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, component.preferredHeight);
					component2.text = skillInfo2.skBase.Desc;
					component2.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, component2.preferredHeight);
					num2++;
				}
			}
			for (int j = num2; j < _specOldNameAndLevelGoList.Count; j++)
			{
				_specOldNameAndLevelGoList.get_Item(j).SetActive(value: false);
				_specOldDescGoList.get_Item(j).SetActive(value: false);
				_specNewNameAndLevelGoList.get_Item(j).SetActive(value: false);
				_specNewDescGoList.get_Item(j).SetActive(value: false);
			}
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(AttrOldStageImg, "CardPoten", "ui-rwzl-qn-qnjb" + potential);
			AttrOldStageImg.SetNativeSize();
			AttrOldStageText.text = string.Format(HotBehaviour.LANG("1638"), potential);
			AttrOldStageText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, AttrOldStageText.preferredWidth);
			WMResourcesHelper.LoadSpriteToImage(AttrNewStageImg, "CardPoten", "ui-rwzl-qn-qnjb" + num);
			AttrNewStageImg.SetNativeSize();
			AttrNewStageText.text = string.Format(HotBehaviour.LANG("1638"), num);
			ShowCurVal();
			CalcNewVal(text);
		}
		AttributesUp.SetActive(!_isSpecLvUp);
		SpecialityUp.SetActive(_isSpecLvUp);
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		string[] array3 = nextLevelConfig.get_Item("cost").Split(';');
		_resEnough = true;
		for (int k = 0; k < array3.Length; k++)
		{
			if (!string.IsNullOrEmpty(array3[k]))
			{
				string[] array4 = array3[k].Split('-');
				CardSubResItemCtrl.Show(DogFoodAnchor, array3[k]);
				int id = int.Parse(array4[1]);
				int count = int.Parse(array4[2]);
				if (_resEnough)
				{
					_resEnough = resourceContainer.CheckResEnoughById(id, count);
				}
			}
		}
	}

	private void ShowCurVal()
	{
		CardBonusManager inst = CardBonusManager.Inst;
		int cardId = _model.CardId;
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		HpTxt.text = CardFormulaManager.Calc_Hp(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Hp), 0).ToString();
		ArmorTxt.text = CardFormulaManager.Calc_Armor(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Armor), 0).ToString();
		WeaponForceTxt.text = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.WeaponForce), 0).ToString();
		DefenseTxt.text = CardFormulaManager.Calc_Defense(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Defense), 0).ToString();
		MotorTxt.text = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.MotorValue), 0).ToString();
		DestroyTxt.text = CardFormulaManager.Calc_Destroy(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Destroy)).ToString();
		FireCtrlTxt.text = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.FireCtrl), 0).ToString();
		CausalTxt.text = CardFormulaManager.Calc_Causal(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Causal), 0).ToString();
	}

	private void CalcNewVal(string attrStr)
	{
		CardBonusManager inst = CardBonusManager.Inst;
		int cardId = _model.CardId;
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		List<AttributeType> list = new List<AttributeType>();
		string[] array = attrStr.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(',');
			AttributeType attributeType = (AttributeType)int.Parse(array3[0]);
			int extraAddPercent = int.Parse(array3[1]);
			list.Add(attributeType);
			switch (attributeType)
			{
			case AttributeType.Hp:
				HpNewTxt.text = CardFormulaManager.Calc_Hp(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				HpUpArrow.SetActive(value: true);
				HpUpImg.SetActive(value: true);
				HpLine.SetActive(value: false);
				break;
			case AttributeType.Armor:
				ArmorNewTxt.text = CardFormulaManager.Calc_Armor(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				ArmorUpArrow.SetActive(value: true);
				ArmorUpImg.SetActive(value: true);
				ArmorLine.SetActive(value: false);
				break;
			case AttributeType.WeaponForce:
				WeaponForceNewTxt.text = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				WeaponForceUpArrow.SetActive(value: true);
				WeaponForceUpImg.SetActive(value: true);
				WeaponForceLine.SetActive(value: false);
				break;
			case AttributeType.Defense:
				DefenseNewTxt.text = CardFormulaManager.Calc_Defense(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				DefenseUpArrow.SetActive(value: true);
				DefenseUpImg.SetActive(value: true);
				DefenseLine.SetActive(value: false);
				break;
			case AttributeType.MotorValue:
				MotorNewTxt.text = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				MotorUpArrow.SetActive(value: true);
				MotorUpImg.SetActive(value: true);
				MotorLine.SetActive(value: false);
				break;
			case AttributeType.Destroy:
				DestroyNewTxt.text = CardFormulaManager.Calc_Destroy(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent)).ToString();
				DestroyUpArrow.SetActive(value: true);
				DestroyUpImg.SetActive(value: true);
				DestroyLine.SetActive(value: false);
				break;
			case AttributeType.FireCtrl:
				FireCtrlNewTxt.text = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				FireCtrlUpArrow.SetActive(value: true);
				FireCtrlUpImg.SetActive(value: true);
				FireCtrlLine.SetActive(value: false);
				break;
			case AttributeType.Causal:
				CausalNewTxt.text = CardFormulaManager.Calc_Causal(eliteStaticInfo, _model.Level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, attributeType, extraAddPercent), 0).ToString();
				CausalUpArrow.SetActive(value: true);
				CausalUpImg.SetActive(value: true);
				CausalLine.SetActive(value: false);
				break;
			}
		}
		foreach (AttributeType showAttrType in _showAttrTypeList)
		{
			if (!list.Contains(showAttrType))
			{
				switch (showAttrType)
				{
				case AttributeType.Hp:
					HpNewTxt.text = "<color=FAF7EF>" + HpTxt.text + "</color>";
					HpUpArrow.SetActive(value: false);
					HpUpImg.SetActive(value: false);
					HpLine.SetActive(value: true);
					break;
				case AttributeType.Armor:
					ArmorNewTxt.text = "<color=FAF7EF>" + ArmorTxt.text + "</color>";
					ArmorUpArrow.SetActive(value: false);
					ArmorUpImg.SetActive(value: false);
					ArmorLine.SetActive(value: true);
					break;
				case AttributeType.WeaponForce:
					WeaponForceNewTxt.text = "<color=FAF7EF>" + WeaponForceTxt.text + "</color>";
					WeaponForceUpArrow.SetActive(value: false);
					WeaponForceUpImg.SetActive(value: false);
					WeaponForceLine.SetActive(value: true);
					break;
				case AttributeType.Defense:
					DefenseNewTxt.text = "<color=FAF7EF>" + DefenseTxt.text + "</color>";
					DefenseUpArrow.SetActive(value: false);
					DefenseUpImg.SetActive(value: false);
					DefenseLine.SetActive(value: true);
					break;
				case AttributeType.MotorValue:
					MotorNewTxt.text = "<color=FAF7EF>" + MotorTxt.text + "</color>";
					MotorUpArrow.SetActive(value: false);
					MotorUpImg.SetActive(value: false);
					MotorLine.SetActive(value: true);
					break;
				case AttributeType.Destroy:
					DestroyNewTxt.text = "<color=FAF7EF>" + DestroyTxt.text + "</color>";
					DestroyUpArrow.SetActive(value: false);
					DestroyUpImg.SetActive(value: false);
					DestroyLine.SetActive(value: true);
					break;
				case AttributeType.FireCtrl:
					FireCtrlNewTxt.text = "<color=FAF7EF>" + FireCtrlTxt.text + "</color>";
					FireCtrlUpArrow.SetActive(value: false);
					FireCtrlUpImg.SetActive(value: false);
					FireCtrlLine.SetActive(value: true);
					break;
				case AttributeType.Causal:
					CausalNewTxt.text = "<color=FAF7EF>" + CausalTxt.text + "</color>";
					CausalUpArrow.SetActive(value: false);
					CausalUpImg.SetActive(value: false);
					CausalLine.SetActive(value: true);
					break;
				}
			}
		}
	}

	public void OnClickConfirmBtn()
	{
		if (!_canClickUp)
		{
			return;
		}
		if (!_resEnough)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key161"));
			return;
		}
		_canClickUp = false;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("id", (object)(_model.Potential + 1));
		RpcClient.inst.RpcWait("main.logic_card.on_payPoten", dictionary, (object rst) =>
		{
			LevelUpTips.ShowMini(HotBehaviour.LANG("133"));
			ShowEffect();
			WMTimer.Delay(UpEffectTime, () =>
			{
				if (_model.Potential == 5)
				{
					HideDialog();
				}
				else
				{
					if (_refreshCallBack != null)
					{
						_refreshCallBack();
					}
					_canClickUp = true;
				}
			});
		}, (string ex) =>
		{
			_canClickUp = true;
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ShowEffect()
	{
		if (_isSpecLvUp)
		{
			if ((bool)_specLvUpEffects)
			{
				_specLvUpEffects.SetActive(value: false);
				_specLvUpEffects.SetActive(value: true);
			}
			else
			{
				_specLvUpEffects = Common.AddChild(SpecLvUpEffectAnchor, "Effect/UIEffect/PotenStageUp/effect_CardPotenStageUpPanel").gameObject;
			}
		}
		else if ((bool)_attrUpEffects)
		{
			_attrUpEffects.SetActive(value: false);
			_attrUpEffects.SetActive(value: true);
		}
		else
		{
			_attrUpEffects = Common.AddChild(AttrUpEffectAnchor, "Effect/UIEffect/PotenStageUp/effect_CardPotenStageUpPanel").gameObject;
		}
	}
}
