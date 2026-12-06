using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DrawCardInfoDialogCtrlV2 : WMBaseDialog
{
	public RawImage RoleImage;

	public RawImage Country;

	public Text CurLevelText;

	public Text MaxLevelText;

	public Image EliteImg;

	public Text EliteText;

	public Text ExpText;

	public Image ExpSliderFillImg;

	public GameObject DetailsPanel;

	public Image ArmySoldierIcon;

	public Text TypeNameText;

	public Text TypeDescriptionText;

	public Text DetailHpText;

	public Text DetailHpFitText;

	public Text DetailArmorText;

	public Text DetailArmorFitText;

	public Text DetailWeaponForceText;

	public Text DetailWeaponForceFitText;

	public Text DetailDefenseText;

	public Text DetailDefenseFitText;

	public Text DetailMotorText;

	public Text DetailMotorFitText;

	public Text DetailDestroyText;

	public Text DetailFireCtrlText;

	public Text DetailFireCtrlFitText;

	public Text DetailCausalText;

	public Text DetailCausalFitText;

	public Text DetailMoveText;

	public Text DetailFieldOfViewText;

	public Text ShootWayText;

	public Transform AttackRangeAnchor;

	public Text CodeNameText;

	public Text NameText;

	public RawImage StarsBgImg;

	public List<GameObject> StarsList;

	public GameObject SkillInfoPanelObj;

	public GameObject CardNumInfoPanelObj;

	public GameObject SpcialPanelObj;

	public GameObject SkillGroup;

	public GameObject SpcialGroup;

	public Text SkillText;

	public Text SpcialText;

	public SkillInfo _skillInfo;

	public Text SkillName;

	public Text SlillLevel;

	public Text SkillDescribe;

	public GameObject PictureLine;

	public Transform BuffGroup;

	public GameObject Content;

	public Text Type;

	public Text Cd;

	public Text Rang;

	public Text Aim;

	public Text SpcialSkillName;

	public Text SpcialSlillLevel;

	public Text SpcialSkillDescribe;

	public GameObject SpcialPictureLine;

	public Transform SpcialBuffGroup;

	public GameObject SpcialContent;

	public GameObject SpcialLVUpTipObj;

	public Text SpcialLVUpTip;

	public CardInfoClickAreaBtnCtrl SkillCtrl;

	public CardInfoClickAreaBtnCtrl SpecialCtrl;

	public Text FitProgressText;

	public Image FitSliderFillImg;

	public GameObject FitPanelObj;

	public GameObject Feature;

	private int _index;

	private ToggleGroup _skillGroup;

	private CardBaseModel _model;

	private CardWeaponAttackRangeCtrl _attackRangeCtrl;

	private bool _isStaticModel;

	private bool _isMaxLevel;

	private bool _isMaxElite;

	private List<CardPotenSpecItemCtrl> _potenItemList = new List<CardPotenSpecItemCtrl>();

	private List<CardSkillItemCtrl> _skillItemList = new List<CardSkillItemCtrl>();

	public static DrawCardInfoDialogCtrlV2 GetDialog(Transform parent)
	{
		DrawCardInfoDialogCtrlV2 drawCardInfoDialogCtrlV = LogicUtils.AddChild<DrawCardInfoDialogCtrlV2>(parent, "ScenePrefabs/DrawCard/DrawCardInfoDialogV2.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(drawCardInfoDialogCtrlV.transform);
		return drawCardInfoDialogCtrlV;
	}

	public void Show(int cardId, bool isStaticModel = true, CardBaseModel cardModel = null)
	{
		_skillGroup = SkillGroup.GetComponent<ToggleGroup>();
		_isStaticModel = isStaticModel;
		if (_isStaticModel)
		{
			_model = new CardBaseModel().InitStaticModel(cardId, 3, 1);
			if (LogicCache.DicCardSkillConfig.ContainsKey(cardId.ToString()))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(cardId.ToString());
				if (readOnlyDictionary.get_Item("active_skill") != "-1" && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("active_skill")))
				{
					string[] array = readOnlyDictionary.get_Item("active_skill").Split(';');
					foreach (string key in array)
					{
						if (!_model.SkillActiveLvDic.ContainsKey(key))
						{
							_model.SkillActiveLvDic.Add(key, 4);
						}
						else
						{
							_model.SkillActiveLvDic.set_Item(key, 4);
						}
					}
				}
				if (readOnlyDictionary.get_Item("append_skill") != "-1" && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("append_skill")))
				{
					_model.CommandSkillId = int.Parse(readOnlyDictionary.get_Item("append_skill"));
				}
				if (readOnlyDictionary.get_Item("speciality_skill") != "-1" && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("speciality_skill")))
				{
					_model.TacticsSkillId = new List<string>();
					_model.TacticsSkillLv = new List<int>();
					string[] array2 = readOnlyDictionary.get_Item("speciality_skill").Split(';');
					foreach (string item in array2)
					{
						_model.TacticsSkillId.Add(item);
						_model.TacticsSkillLv.Add(2);
					}
				}
			}
		}
		else
		{
			_model = cardModel;
		}
		Init();
		DetailsPanel.SetActive(value: true);
		CardNumInfoPanelObj.SetActive(value: true);
		SkillInfoPanelObj.SetActive(value: false);
		SpcialPanelObj.SetActive(value: false);
		SkillCtrl.Init(() =>
		{
			SkillGroup.SetActive(value: true);
			SpcialGroup.SetActive(value: false);
			CloseAllSpcialToggle();
		}, HotBehaviour.LANG("150"));
		SpecialCtrl.Init(() =>
		{
			SpcialGroup.SetActive(value: true);
			SkillGroup.SetActive(value: false);
			CloseAllSkillToggle();
		}, HotBehaviour.LANG("353"));
		SkillCtrl.GetComponent<Toggle>().isOn = true;
	}

	private void CloseAllSkillToggle()
	{
		_skillGroup.allowSwitchOff = true;
		foreach (CardSkillItemCtrl skillItem in _skillItemList)
		{
			skillItem.GetComponent<Toggle>().isOn = false;
		}
		_skillGroup.allowSwitchOff = false;
	}

	private void CloseAllSpcialToggle()
	{
		SpcialGroup.GetComponent<ToggleGroup>().allowSwitchOff = true;
		foreach (CardPotenSpecItemCtrl potenItem in _potenItemList)
		{
			potenItem.Toggle.isOn = false;
		}
		SpcialGroup.GetComponent<ToggleGroup>().allowSwitchOff = false;
	}

	private void Init()
	{
		CodeNameText.text = _model.EliteStaticInfo.NumberBasic;
		NameText.text = _model.NumberNormal;
		WMResourcesHelper.LoadTextureToRawImage(StarsBgImg, "Textures/CardAttribute/ui-rwzl-mzd" + _model.Stars + ".png");
		for (int i = 0; i < StarsList.Count; i++)
		{
			if (i < _model.Stars)
			{
				StarsList.get_Item(i).SetActive(value: true);
			}
			else
			{
				StarsList.get_Item(i).SetActive(value: false);
			}
		}
		WMResourcesHelper.LoadTextureToRawImage(Country, "Textures/NationLogo/CardAttriMain/ui-rwsx-" + _model.Country + ".png", (Texture tex) =>
		{
			Country.SetNativeSize();
		});
		WMResourcesHelper.LoadTextureToRawImage(RoleImage, StringConcatCache.GetCardSkinPath(_model.CardId, _model.SkinId), (Texture tex) =>
		{
			RoleImage.SetNativeSize();
			RoleImage.transform.localPosition = _model.SkinInfo.PaintingPosYL;
			RoleImage.transform.localScale = _model.SkinInfo.PaintingScaleYL;
		});
		CurLevelText.text = _model.Level.ToString("00");
		MaxLevelText.text = "/" + _model.EliteStaticInfo.LvMax;
		RefreshEliteLvUI();
		if (!_isStaticModel)
		{
			FitPanelObj.SetActive(value: true);
			int exp = _model.FitInfo.Exp;
			int num = 600;
			int num2 = 0;
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardFitLevelConfig = LogicCache.DicCardFitLevelConfig;
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in dicCardFitLevelConfig)
			{
				if (num2 < int.Parse(item2.Value.get_Item("need_exp")))
				{
					num2 = int.Parse(item2.Value.get_Item("need_exp"));
				}
			}
			float num3 = (float)exp / (float)num;
			FitSliderFillImg.fillAmount = (float)exp / (float)num2;
			int num4 = Mathf.FloorToInt(num3 * 100f);
			FitProgressText.text = num4 + "%";
		}
		else
		{
			FitPanelObj.SetActive(value: false);
		}
		RefreshDetailsPanel();
		int num5 = 0;
		string[] array = new string[3] { "1066", "1067", "1068" };
		int num6 = 0;
		_skillItemList.Clear();
		foreach (KeyValuePair<string, int> item3 in _model.SkillActiveLvDic)
		{
			if (item3.Key != "-1")
			{
				GetCardSkillItemCtrl(SkillMode.Active, int.Parse(item3.Key), item3.Value, num5++, array[num6]);
				num6++;
			}
		}
		if (_model.CommandSkillId != -1)
		{
			GetCardSkillItemCtrl(SkillMode.Command, _model.CommandSkillId, 0, num5++, array[2]);
		}
		ToggleGroup component = SpcialGroup.GetComponent<ToggleGroup>();
		_potenItemList.Clear();
		for (int num7 = 0; num7 < _model.TacticsSkillId.Count; num7++)
		{
			if (_model.TacticsSkillId.get_Item(num7) != "-1")
			{
				int temp = num7;
				CardPotenSpecItemCtrl item = CardPotenSpecItemCtrl.GetItem(SpcialGroup.transform);
				item.Init(num7 + 1, int.Parse(_model.TacticsSkillId.get_Item(num7)), _model.TacticsSkillLv.get_Item(num7), component, (bool isOn) =>
				{
					ShowSpecialPanel(isOn, temp);
				});
				_potenItemList.Add(item);
			}
		}
	}

	private void ShowSpecialPanel(bool isOn, int index)
	{
		if (isOn)
		{
			DetailsPanel.SetActive(value: true);
			SkillInfoPanelObj.SetActive(value: false);
			CardNumInfoPanelObj.gameObject.SetActive(value: false);
			SpcialPanelObj.SetActive(value: true);
			_skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(_model.TacticsSkillId.get_Item(index)), _model.TacticsSkillLv.get_Item(index));
			SpcialSkillName.text = _skillInfo.skBase.Name;
			if (_skillInfo.Lv < 2)
			{
				SpcialSlillLevel.text = string.Format(HotBehaviour.LANG("1639"), _skillInfo.Lv + 1);
			}
			else
			{
				SpcialSlillLevel.text = string.Format(HotBehaviour.LANG("1647"), _skillInfo.Lv + 1);
			}
			int indexSpecialLvUpNeedPoten = GetIndexSpecialLvUpNeedPoten(index, _model.TacticsSkillLv.get_Item(index));
			if (indexSpecialLvUpNeedPoten < 6)
			{
				SpcialLVUpTip.text = string.Format(HotBehaviour.LANG("1640"), indexSpecialLvUpNeedPoten);
				SpcialLVUpTipObj.SetActive(value: true);
			}
			else
			{
				SpcialLVUpTipObj.SetActive(value: false);
			}
			RefreshBuff2();
			SpcialSkillDescribe.text = _skillInfo.skBase.DescWithoutBuff;
			SpcialSkillDescribe.rectTransform.sizeDelta = new Vector2(SpcialSkillDescribe.rectTransform.sizeDelta.x, SpcialSkillDescribe.preferredHeight + 15f);
			SpcialPictureLine.transform.localPosition = new Vector2(SpcialPictureLine.transform.localPosition.x, SpcialSkillDescribe.transform.localPosition.y - SpcialSkillDescribe.rectTransform.sizeDelta.y);
			SpcialBuffGroup.localPosition = new Vector2(SpcialBuffGroup.localPosition.x, SpcialPictureLine.transform.localPosition.y - SpcialPictureLine.GetComponent<RectTransform>().sizeDelta.y - 8f);
			SetContentSize2();
		}
	}

	private int GetIndexSpecialLvUpNeedPoten(int index, int lv)
	{
		int result = 6;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicSpecialitySkillLvUpConfig = LogicCache.DicSpecialitySkillLvUpConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicSpecialitySkillLvUpConfig)
		{
			if (int.Parse(item.Value.get_Item("now_tactics_lv").Split(';')[index]) > lv)
			{
				result = item.Key;
				break;
			}
		}
		return result;
	}

	private void RefreshEliteLvUI()
	{
		WMResourcesHelper.LoadSpriteToImage(EliteImg, "CardAttribute", StringConcatCache.GetBigEliteImgName(_model.Elite));
		EliteText.text = string.Format(HotBehaviour.LANG("1611"), _model.Elite);
		string key = _model.Stars + "_" + _model.Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		LogicCache.OrderByDic(listByKey, "level", key, "DicCardExpConfig");
		_isMaxLevel = int.Parse(listByKey.get_Item(listByKey.Count - 1).get_Item("level")) == _model.Level;
		_isMaxElite = _model.Elite == _model.GetMaxEliteLevel();
		if (_isMaxLevel)
		{
			ExpText.text = "0/<color=#faf7ef>0</color>";
			ExpSliderFillImg.fillAmount = 1f;
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		for (int i = 0; i < listByKey.Count; i++)
		{
			num += int.Parse(listByKey.get_Item(i).get_Item("exp"));
			list.Add(num);
		}
		int num2 = _model.Exp - list.get_Item(_model.Level - 1);
		ExpText.text = num2 + "/<color=#faf7ef>" + _model.MaxExp + "</color>";
		ExpSliderFillImg.fillAmount = (float)num2 / (float)_model.MaxExp;
	}

	private void RefreshDetailsPanel()
	{
		Common.ClearChilds(Feature.transform);
		string[] array = LogicCache.DicCardConfig.get_Item(_model.CardId).get_Item("tag_arr").Split(';');
		string[] array2 = array;
		foreach (string featrueStr in array2)
		{
			PersonalFeatureCtrl item = PersonalFeatureCtrl.GetItem(Feature);
			item.Init(featrueStr);
		}
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_v5_" + (int)_model.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey((int)_model.ArmySoldier + "_" + (int)_model.ArmySpecify, LogicCache.DicArmyTypeConfig);
		TypeNameText.text = dicByKey.get_Item("name");
		TypeDescriptionText.text = dicByKey.get_Item("desc");
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		if (_isStaticModel)
		{
			DetailHpText.text = _model.Hp.ToString();
			DetailArmorText.text = _model.Armor.ToString();
			DetailWeaponForceText.text = _model.WeaponForce.ToString();
			DetailDefenseText.text = _model.Defense.ToString();
			DetailMotorText.text = _model.MotorValue.ToString();
			DetailDestroyText.text = _model.Destroy.ToString();
			DetailFireCtrlText.text = _model.FireCtrl.ToString();
			DetailCausalText.text = _model.CausalAmend.ToString();
			DetailMoveText.text = eliteStaticInfo.MoveValue.ToString();
			DetailFieldOfViewText.text = _model.FieldOfView.ToString();
		}
		else
		{
			CardBonusManager inst = CardBonusManager.Inst;
			int level = _model.Level;
			int cardId = _model.CardId;
			int num = CardFormulaManager.Calc_Hp(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Hp), 0);
			DetailHpText.text = num.ToString();
			DetailHpFitText.text = "+" + (_model.Hp - num);
			int num2 = CardFormulaManager.Calc_Armor(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Armor), 0);
			DetailArmorText.text = num2.ToString();
			DetailArmorFitText.text = "+" + (_model.Armor - num2);
			int num3 = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.WeaponForce), 0);
			DetailWeaponForceText.text = num3.ToString();
			DetailWeaponForceFitText.text = "+" + (_model.WeaponForce - num3);
			int num4 = CardFormulaManager.Calc_Defense(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Defense), 0);
			DetailDefenseText.text = num4.ToString();
			DetailDefenseFitText.text = "+" + (_model.Defense - num4);
			int num5 = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.MotorValue), 0);
			DetailMotorText.text = num5.ToString();
			DetailMotorFitText.text = "+" + (_model.MotorValue - num5);
			int num6 = CardFormulaManager.Calc_Destroy(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Destroy));
			DetailDestroyText.text = num6.ToString();
			int num7 = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.FireCtrl), 0);
			DetailFireCtrlText.text = num7.ToString();
			DetailFireCtrlFitText.text = "+" + (_model.FireCtrl - num7);
			int num8 = CardFormulaManager.Calc_Causal(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Causal), 0);
			DetailCausalText.text = num8.ToString();
			DetailCausalFitText.text = "+" + (_model.CausalAmend - num8);
			DetailMoveText.text = eliteStaticInfo.MoveValue.ToString();
			DetailFieldOfViewText.text = _model.FieldOfView.ToString();
		}
		ShootWayText.text = ((eliteStaticInfo.MainWeapon.WeaponShootWay != WeaponShootWay.Line) ? HotBehaviour.LANG("349") : HotBehaviour.LANG("348"));
		if (_attackRangeCtrl == null)
		{
			_attackRangeCtrl = CardWeaponAttackRangeCtrl.Get(AttackRangeAnchor);
		}
		_attackRangeCtrl.Show(_model);
	}

	public void Return()
	{
		HideDialog();
	}

	public void ReturnMainScene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}

	private void OnClickDetailsBtn()
	{
		CloseAllSkillToggle();
		CloseAllSpcialToggle();
		DetailsPanel.SetActive(value: true);
		SkillInfoPanelObj.SetActive(value: false);
		SpcialPanelObj.SetActive(value: false);
		CardNumInfoPanelObj.SetActive(value: true);
	}

	private void OnClickClosePanel()
	{
	}

	private void GetCardSkillItemCtrl(SkillMode skillMode, int skillId, int skillLv, int index, string skillType)
	{
		CardSkillItemCtrl cardSkillItemCtrl = CardSkillItemCtrl.Show(SkillGroup, skillMode, skillId, skillLv, index, ShowSkillInfo, skillType, null, "ScenePrefabs/DrawCard/CardSkillItemV2");
		cardSkillItemCtrl.GetComponent<Toggle>().group = _skillGroup;
		_skillItemList.Add(cardSkillItemCtrl);
	}

	private void ShowSkillInfo(SkillInfo skillInfo, SkillMode skillMode, int index)
	{
		DetailsPanel.SetActive(value: true);
		SkillInfoPanelObj.SetActive(value: true);
		SpcialPanelObj.SetActive(value: false);
		CardNumInfoPanelObj.gameObject.SetActive(value: false);
		_index = index;
		_skillInfo = skillInfo;
		SkillName.text = _skillInfo.skBase.Name;
		if (_skillInfo.Lv < 4)
		{
			SlillLevel.text = string.Format(HotBehaviour.LANG("1639"), _skillInfo.Lv + 1);
		}
		else
		{
			SlillLevel.text = string.Format(HotBehaviour.LANG("1647"), _skillInfo.Lv + 1);
		}
		RefreshBuff(skillMode);
		SkillDescribe.text = skillInfo.skBase.DescWithoutBuff;
		SkillDescribe.rectTransform.sizeDelta = new Vector2(SkillDescribe.rectTransform.sizeDelta.x, SkillDescribe.preferredHeight + 15f);
		PictureLine.transform.localPosition = new Vector2(PictureLine.transform.localPosition.x, SkillDescribe.transform.localPosition.y - SkillDescribe.rectTransform.sizeDelta.y);
		BuffGroup.localPosition = new Vector2(BuffGroup.localPosition.x, PictureLine.transform.localPosition.y - PictureLine.GetComponent<RectTransform>().sizeDelta.y - 8f);
		RefreshSkillInfo(skillInfo);
		SetContentSize();
	}

	private void RefreshBuff(SkillMode skillmode)
	{
		BuffGroup.DestroyAllChildren();
		(BuffGroup as RectTransform).sizeDelta = new Vector2((BuffGroup as RectTransform).sizeDelta.x, 0f);
		IReadOnlyDictionary<string, string> readOnlyDictionary = ((skillmode != SkillMode.Active) ? LogicCache.DicCommandSkill.get_Item(_skillInfo.ID + "_" + _skillInfo.Lv) : LogicCache.DicActiveSkill.get_Item(_skillInfo.ID + "_" + _skillInfo.Lv));
		string text = readOnlyDictionary.get_Item("buffs");
		PictureLine.SetActive(value: true);
		if (string.IsNullOrEmpty(text))
		{
			PictureLine.SetActive(value: false);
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

	private void RefreshBuff2()
	{
		SpcialBuffGroup.DestroyAllChildren();
		(SpcialBuffGroup as RectTransform).sizeDelta = new Vector2((SpcialBuffGroup as RectTransform).sizeDelta.x, 0f);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicTacticsSkill.get_Item(_skillInfo.ID + "_" + _skillInfo.Lv);
		string text = readOnlyDictionary.get_Item("buffs");
		SpcialPictureLine.SetActive(value: true);
		if (string.IsNullOrEmpty(text))
		{
			SpcialPictureLine.SetActive(value: false);
			return;
		}
		string[] array = text.Split(';');
		foreach (string text2 in array)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(text2, LogicCache.DicSkillStatus);
			CardSkillBuffItemCtrl cardSkillBuffItemCtrl = CardSkillBuffItemCtrl.Show(SpcialBuffGroup);
			cardSkillBuffItemCtrl.Init(text2, dicByKey.get_Item("desc"));
			(SpcialBuffGroup as RectTransform).sizeDelta = new Vector2((SpcialBuffGroup as RectTransform).sizeDelta.x, (SpcialBuffGroup as RectTransform).sizeDelta.y + cardSkillBuffItemCtrl.gameObject.GetComponent<RectTransform>().sizeDelta.y + 7f);
		}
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
		Aim.text = EnumToStr.GetSkillRangeTypeStr(skillInfo.skBase.SkillRangeType);
		Type.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type.text));
		Cd.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Cd.text));
		Rang.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Rang.text));
		Aim.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Aim.text));
	}

	private void SetContentSize()
	{
		Content.GetComponent<RectTransform>().sizeDelta = new Vector2(Content.GetComponent<RectTransform>().sizeDelta.x, 153f + SkillDescribe.rectTransform.sizeDelta.y + (BuffGroup as RectTransform).sizeDelta.y);
		if (Content.GetComponent<RectTransform>().sizeDelta.y < 600f)
		{
			Content.GetComponent<RectTransform>().sizeDelta = new Vector2(Content.GetComponent<RectTransform>().sizeDelta.x, 600f);
		}
	}

	private void SetContentSize2()
	{
		SpcialContent.GetComponent<RectTransform>().sizeDelta = new Vector2(SpcialContent.GetComponent<RectTransform>().sizeDelta.x, 153f + SpcialSkillDescribe.rectTransform.sizeDelta.y + (SpcialBuffGroup as RectTransform).sizeDelta.y);
		if (SpcialContent.GetComponent<RectTransform>().sizeDelta.y < 600f)
		{
			SpcialContent.GetComponent<RectTransform>().sizeDelta = new Vector2(SpcialContent.GetComponent<RectTransform>().sizeDelta.x, 600f);
		}
	}
}
