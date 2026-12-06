using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardAttributePanelCtrl : HotBehaviour
{
	public GameObject[] HideGosWhenView;

	public Text CurLevelText;

	public Text MaxLevelText;

	public Image EliteImg;

	public Text EliteText;

	public Text ExpText;

	public Image ExpSliderFillImg;

	public Text HpText;

	public Text ArmorText;

	public Text WeaponForceText;

	public Text DefenseText;

	public Text MotorText;

	public Text FitProgressText;

	public Image FitSliderFillImg;

	public GameObject LevelUpBtn;

	public GameObject EliteBtn;

	public GameObject MaxEliteLvTips;

	public GameObject EliteBtnRP;

	public GameObject DetailsPanel;

	public GameObject PanelCloseMask;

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

	public Text DetailFieldOfViewFitText;

	public Text ShootWayText;

	public RectTransform ShootWay;

	public Transform AttackRangeAnchor;

	public GameObject Feature;

	public GameObject LvUpBtnLock;

	private CardBaseModel _model;

	private bool _isMaxElite;

	private CardWeaponAttackRangeCtrl _attackRangeCtrl;

	private CardLevelUpPanelV2Ctrl _levelUpPanelCtrl;

	private Action<bool> _onStartViewCb;

	private Action<bool> _onShowDetailsPanelCb;

	private Action _onRefreshRoleImgCb;

	private bool _isViewing;

	public bool _isMaxLevel { get; private set; }

	private void Start()
	{
		RedPoint.Show(EliteBtnRP.transform);
		EliteBtnRP.SetActive(value: false);
	}

	public static CardAttributePanelCtrl GetPanel(Transform parent)
	{
		return LogicUtils.AddChild<CardAttributePanelCtrl>(parent, "ScenePrefabs/CardAttribute/CardAttributePanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, Action<bool> onStartViewCb, Action<bool> onShowDetailsPanelCb, Action onRefreshRoleImgCb)
	{
		_model = model;
		_onStartViewCb = onStartViewCb;
		_onRefreshRoleImgCb = onRefreshRoleImgCb;
		_onShowDetailsPanelCb = onShowDetailsPanelCb;
		LvUpBtnLock.SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.CardLevelUp));
		RefreshUI();
	}

	private void RefreshUI()
	{
		CurLevelText.text = _model.Level.ToString("00");
		MaxLevelText.text = "/" + _model.EliteStaticInfo.LvMax;
		RefreshEliteLvUI();
		HpText.text = _model.Hp.ToString();
		ArmorText.text = _model.Armor.ToString();
		WeaponForceText.text = _model.WeaponForce.ToString();
		DefenseText.text = _model.Defense.ToString();
		MotorText.text = _model.MotorValue.ToString();
		int exp = _model.FitInfo.Exp;
		int num = 600;
		int num2 = 0;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardFitLevelConfig = LogicCache.DicCardFitLevelConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicCardFitLevelConfig)
		{
			if (num2 < int.Parse(item.Value.get_Item("need_exp")))
			{
				num2 = int.Parse(item.Value.get_Item("need_exp"));
			}
		}
		float num3 = (float)exp / (float)num;
		FitSliderFillImg.fillAmount = (float)exp / (float)num2;
		int num4 = Mathf.FloorToInt(num3 * 100f);
		FitProgressText.text = num4 + "%";
		RefreshDetailsPanel();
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
		}
		else
		{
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
		LevelUpBtn.SetActive(!_isMaxLevel);
		EliteBtn.SetActive(_isMaxLevel && !_isMaxElite);
		MaxEliteLvTips.SetActive(_isMaxElite && _isMaxLevel);
	}

	private void RefreshDetailsPanel()
	{
		Common.ClearChilds(Feature.transform);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(_model.CardId);
		string[] array = readOnlyDictionary.get_Item("tag_arr").Split(';');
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
		float size = Mathf.Max((TypeDescriptionText.transform.parent as RectTransform).rect.size.y, TypeDescriptionText.preferredHeight + 10f);
		TypeDescriptionText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		CardBonusManager inst = CardBonusManager.Inst;
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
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
		DetailDestroyText.text = _model.Destroy.ToString();
		int num6 = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.FireCtrl), 0);
		DetailFireCtrlText.text = num6.ToString();
		DetailFireCtrlFitText.text = "+" + (_model.FireCtrl - num6);
		int num7 = CardFormulaManager.Calc_Causal(eliteStaticInfo, level, inst.GetAttributeBounsInfo(cardId, eliteStaticInfo, AttributeType.Causal), 0);
		DetailCausalText.text = num7.ToString();
		DetailCausalFitText.text = "+" + (_model.CausalAmend - num7);
		DetailMoveText.text = eliteStaticInfo.MoveValue.ToString();
		DetailFieldOfViewText.text = readOnlyDictionary.get_Item("field_of_view");
		DetailFieldOfViewFitText.text = "+" + (_model.FieldOfView - int.Parse(readOnlyDictionary.get_Item("field_of_view")));
		ShootWayText.text = ((eliteStaticInfo.MainWeapon.WeaponShootWay != WeaponShootWay.Line) ? HotBehaviour.LANG("349") : HotBehaviour.LANG("348"));
		ShootWay.sizeDelta = new Vector2(ShootWayText.preferredWidth + 10f, ShootWay.sizeDelta.y);
		if (_attackRangeCtrl == null)
		{
			_attackRangeCtrl = CardWeaponAttackRangeCtrl.Get(AttackRangeAnchor);
		}
		_attackRangeCtrl.Show(_model);
	}

	private void RefreshRoleImg()
	{
		if (_onRefreshRoleImgCb != null)
		{
			_onRefreshRoleImgCb();
		}
	}

	private void OnClickView()
	{
		_isViewing = !_isViewing;
		for (int i = 0; i < HideGosWhenView.Length; i++)
		{
			HideGosWhenView[i]?.SetActive(!_isViewing);
		}
		if (_onStartViewCb != null)
		{
			_onStartViewCb(_isViewing);
		}
	}

	public void OnClickSkin()
	{
		CardBoardSceneCtrl.Show(ChooseLayer.Skin, _model.CardId, RefreshRoleImg);
	}

	private void OnClickDetailsBtn()
	{
		DetailsPanel.SetActive(!DetailsPanel.activeSelf);
		if (_onShowDetailsPanelCb != null)
		{
			_onShowDetailsPanelCb(DetailsPanel.activeSelf);
		}
		PanelCloseMask.SetActive(DetailsPanel.activeSelf);
	}

	public void OnClickLevelUpBtn()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardLevelUp, showTips: true))
		{
			if (_isMaxLevel)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("624"));
				return;
			}
			_levelUpPanelCtrl = CardLevelUpPanelV2Ctrl.GetPanel();
			_levelUpPanelCtrl.Show(_model, OnLevelUpPanelClosed, OnClickEliteUpBtn);
		}
	}

	private void OnClickEliteUpBtn()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardElite, showTips: true) && _isMaxLevel && !_isMaxElite)
		{
			CardElitePanelCtrl panel = CardElitePanelCtrl.GetPanel();
			panel.Show(_model);
		}
	}

	private void OnLevelUpPanelClosed()
	{
		_levelUpPanelCtrl = null;
	}

	public void RefreshModel(CardBaseModel model)
	{
		_model = model;
		RefreshUI();
		if ((object)_levelUpPanelCtrl != null)
		{
			_levelUpPanelCtrl.RefreshModel(model, showLvUpAnim: true);
		}
	}

	public void RefreshRedPoint(bool eliteUp)
	{
		EliteBtnRP.SetActive(eliteUp);
	}
}
