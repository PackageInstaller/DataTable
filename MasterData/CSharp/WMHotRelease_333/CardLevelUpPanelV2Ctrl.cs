using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CardLevelUpPanelV2Ctrl : WMBaseDialog
{
	public Text NewLevelTxt;

	public Text OldLevelTxt;

	public RectTransform ExpSliderBgTrans;

	public RectTransform ExpSliderFill1;

	public Image ExpSliderFill2Img;

	public Text MaxExpTxt;

	public Text CurExpTxt;

	public RawImage Mask;

	public Text TotalAddExpTxt;

	public Text SelfLmbTxt;

	public Text NeedLmbTxt;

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

	public float ExpSliderFillFadeOutDuration = 1f;

	public float ExpSliderFillFadeInDuration = 1f;

	public float ExpSliderFillDuration = 1f;

	public float ExpSliderEffectStartTime;

	public Transform EffectAnchor;

	public Transform EffectAnchor2;

	private const float expSliderFill1BaseWidth = 18f;

	private CardBaseModel _model;

	private CallBackVoid _onClosedCb;

	private CallBackVoid _onClickEliteCb;

	private float _expSliderBgWidth;

	private List<int> _totalLvExpList = new List<int>();

	private List<int> _needExpList = new List<int>();

	private List<int> _eachLvExpList = new List<int>();

	private int _addLevel;

	private int _addExp;

	private int _needLmb;

	private int _canAddMaxExp;

	private List<DogFoodItemCtrl> _foodItemlList = new List<DogFoodItemCtrl>();

	private List<DogFoodItemCtrl> _foodItemPool = new List<DogFoodItemCtrl>();

	private List<DogFoodItemCtrl> _tempFoodItemList = new List<DogFoodItemCtrl>();

	private bool _seted;

	private long _selfLmb;

	private GameObject _effect;

	private GameObject _effect2;

	private Sequence _flashSeq;

	public static CardLevelUpPanelV2Ctrl GetPanel()
	{
		return LogicUtils.AddChild<CardLevelUpPanelV2Ctrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardLevelUp/CardLevelUpPanelV2", -1, string.Empty);
	}

	public void Show(CardBaseModel model, CallBackVoid onClosedCb, CallBackVoid onClickEliteCb)
	{
		_model = model;
		_onClosedCb = onClosedCb;
		_onClickEliteCb = onClickEliteCb;
		_expSliderBgWidth = ExpSliderBgTrans.sizeDelta.x;
		_selfLmb = ClientCache.GetResourceContainer().GetResById(4001).r_num;
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		RefreshModel(_model);
	}

	public void ShowDoTween()
	{
		gameObject.SetActive(value: true);
	}

	public void HideDoTween()
	{
		gameObject.SetActive(value: false);
	}

	public void RefreshModel(CardBaseModel model, bool showLvUpAnim = false)
	{
		_model = model;
		_addLevel = 0;
		_addExp = 0;
		_needLmb = 0;
		_canAddMaxExp = 0;
		_totalLvExpList.Clear();
		_eachLvExpList.Clear();
		string key = _model.Stars + "_" + _model.Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		LogicCache.OrderByDic(listByKey, "level", key, "DicCardExpConfig");
		int num = 0;
		for (int i = 0; i < listByKey.Count; i++)
		{
			int num2 = int.Parse(listByKey.get_Item(i).get_Item("exp"));
			num += num2;
			_totalLvExpList.Add(num);
			_eachLvExpList.Add(num2);
		}
		_needExpList.Clear();
		for (int j = _model.Level; j < _totalLvExpList.Count; j++)
		{
			_needExpList.Add(_totalLvExpList.get_Item(j) - _model.Exp);
			if (j == _totalLvExpList.Count - 1)
			{
				_canAddMaxExp = _totalLvExpList.get_Item(j) - _model.Exp;
				break;
			}
		}
		if (_canAddMaxExp == 0 && !showLvUpAnim)
		{
			HideDialog();
			return;
		}
		List<IReadOnlyDictionary<string, string>> listByKey2 = LogicCache.GetListByKey("3", LogicCache.DicResoureceInfoByr_typeConfig);
		LogicCache.OrderByDic(listByKey2, "r_id", "3", "DicResoureceInfoByr_typeConfig");
		for (int k = 0; k < _tempFoodItemList.Count; k++)
		{
			_foodItemPool.Add(_tempFoodItemList.get_Item(k));
		}
		_foodItemlList.Clear();
		_tempFoodItemList.Clear();
		for (int l = 0; l < listByKey2.Count; l++)
		{
			bool canAdd = _canAddMaxExp != 0;
			DogFoodItemCtrl dogFoodItemCtrl;
			if (_foodItemPool.Count == 0)
			{
				dogFoodItemCtrl = DogFoodItemCtrl.Show(DogFoodAnchor);
			}
			else
			{
				dogFoodItemCtrl = _foodItemPool.get_Item(0);
				dogFoodItemCtrl.Revert();
				_foodItemPool.Remove(dogFoodItemCtrl);
			}
			_tempFoodItemList.Add(dogFoodItemCtrl);
			long num3 = dogFoodItemCtrl.Init(listByKey2.get_Item(l), canAdd, CallBackExp);
			if (num3 > 0)
			{
				_foodItemlList.Add(dogFoodItemCtrl);
				dogFoodItemCtrl.GetNowResidueLMB(_selfLmb);
			}
		}
		int curExp = CalcShowNowExp();
		NewLevelTxt.text = _model.Level.ToString("00");
		OldLevelTxt.text = _model.Level.ToString("00");
		RefreshExpSliderFlashAnimStatus();
		RefreshExpSlider(curExp, _model.MaxExp, showLvUpAnim);
		TotalAddExpTxt.text = string.Empty;
		SelfLmbTxt.text = _selfLmb.ToString();
		SelfLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SelfLmbTxt.preferredWidth);
		NeedLmbTxt.text = "/0";
		NeedLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NeedLmbTxt.preferredWidth);
		ShowCurVal();
		CalcNewVal(0);
	}

	private void RefreshExpSlider(int curExp, int maxExp, bool showAnim = false)
	{
		MaxExpTxt.text = "/" + maxExp;
		float num;
		if (_canAddMaxExp - _addExp <= 0)
		{
			num = 1f;
			CurExpTxt.text = maxExp.ToString();
		}
		else
		{
			num = (float)curExp / (float)maxExp;
			CurExpTxt.text = curExp.ToString();
		}
		if (showAnim && curExp > 0)
		{
			ExpSliderFill1.DOSizeDelta(new Vector2(18f + num * _expSliderBgWidth, ExpSliderFill1.sizeDelta.y), ExpSliderFillDuration);
			ExpSliderFill2Img.DOFillAmount(num, ExpSliderFillDuration);
			WMTimer.Delay(ExpSliderFillDuration + ExpSliderEffectStartTime, () =>
			{
				if ((bool)_effect)
				{
					_effect.SetActive(value: false);
					_effect.SetActive(value: true);
				}
				else
				{
					_effect = Common.AddChild(EffectAnchor, "Effect/UIEffect/CardLevelUp/effect_CardLevelUpPanelV2").gameObject;
				}
				if ((bool)_effect2)
				{
					_effect2.SetActive(value: false);
					_effect2.SetActive(value: true);
				}
				else
				{
					_effect2 = Common.AddChild(EffectAnchor2, "Effect/UIEffect/CardLevelUp/effect_CardLevelUpPanelV2_2").gameObject;
				}
			});
			return;
		}
		ExpSliderFill1.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((num != 0f) ? 18f : 0f) + num * _expSliderBgWidth);
		ExpSliderFill2Img.fillAmount = num;
		if (_canAddMaxExp == 0)
		{
			if (_model.Elite != _model.GetMaxEliteLevel())
			{
				CardLevelMaxPanelCtrl panel = CardLevelMaxPanelCtrl.GetPanel();
				panel.Show(_model, _onClickEliteCb);
			}
			HideDialog();
		}
	}

	private void ShowCurVal()
	{
		HpTxt.text = CardFormulaManager.Calc_Hp(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		ArmorTxt.text = CardFormulaManager.Calc_Armor(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		WeaponForceTxt.text = CardFormulaManager.Calc_MainWeaponForce(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		DefenseTxt.text = CardFormulaManager.Calc_Defense(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		MotorTxt.text = CardFormulaManager.Calc_MotorValue(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		DestroyTxt.text = CardFormulaManager.Calc_Destroy(_model.EliteStaticInfo, _model.Level, 0).ToString();
		FireCtrlTxt.text = CardFormulaManager.Calc_FireCtrl(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
		CausalTxt.text = CardFormulaManager.Calc_Causal(_model.EliteStaticInfo, _model.Level, 0, 0).ToString();
	}

	private void CalcNewVal(int addLv)
	{
		int num = _model.Level + addLv;
		CardEliteStaticInfo eliteStaticInfo = _model.EliteStaticInfo;
		bool flag = false;
		HpNewTxt.text = CardFormulaManager.Calc_Hp(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(HpNewTxt.text) > int.Parse(HpTxt.text);
		SetTextColor(HpNewTxt, flag);
		HpUpArrow.SetActive(flag);
		HpUpImg.SetActive(flag);
		HpLine.SetActive(!flag);
		ArmorNewTxt.text = CardFormulaManager.Calc_Armor(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(ArmorNewTxt.text) > int.Parse(ArmorTxt.text);
		SetTextColor(ArmorNewTxt, flag);
		ArmorUpArrow.SetActive(flag);
		ArmorUpImg.SetActive(flag);
		ArmorLine.SetActive(!flag);
		WeaponForceNewTxt.text = CardFormulaManager.Calc_MainWeaponForce(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(WeaponForceNewTxt.text) > int.Parse(WeaponForceTxt.text);
		SetTextColor(WeaponForceNewTxt, flag);
		WeaponForceUpArrow.SetActive(flag);
		WeaponForceUpImg.SetActive(flag);
		WeaponForceLine.SetActive(!flag);
		DefenseNewTxt.text = CardFormulaManager.Calc_Defense(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(DefenseNewTxt.text) > int.Parse(DefenseTxt.text);
		SetTextColor(DefenseNewTxt, flag);
		DefenseUpArrow.SetActive(flag);
		DefenseUpImg.SetActive(flag);
		DefenseLine.SetActive(!flag);
		MotorNewTxt.text = CardFormulaManager.Calc_MotorValue(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(MotorNewTxt.text) > int.Parse(MotorTxt.text);
		SetTextColor(MotorNewTxt, flag);
		MotorUpArrow.SetActive(flag);
		MotorUpImg.SetActive(flag);
		MotorLine.SetActive(!flag);
		DestroyNewTxt.text = CardFormulaManager.Calc_Destroy(eliteStaticInfo, num, 0).ToString();
		flag = int.Parse(DestroyNewTxt.text) > int.Parse(DestroyTxt.text);
		SetTextColor(DestroyNewTxt, flag);
		DestroyUpArrow.SetActive(flag);
		DestroyUpImg.SetActive(flag);
		DestroyLine.SetActive(!flag);
		FireCtrlNewTxt.text = CardFormulaManager.Calc_FireCtrl(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(FireCtrlNewTxt.text) > int.Parse(FireCtrlTxt.text);
		SetTextColor(FireCtrlNewTxt, flag);
		FireCtrlUpArrow.SetActive(flag);
		FireCtrlUpImg.SetActive(flag);
		FireCtrlLine.SetActive(!flag);
		CausalNewTxt.text = CardFormulaManager.Calc_Causal(eliteStaticInfo, num, 0, 0).ToString();
		flag = int.Parse(CausalNewTxt.text) > int.Parse(CausalTxt.text);
		SetTextColor(CausalNewTxt, flag);
		CausalUpArrow.SetActive(flag);
		CausalUpImg.SetActive(flag);
		CausalLine.SetActive(!flag);
	}

	private void SetTextColor(Text text, bool showOrange)
	{
		if (!showOrange)
		{
			text.text = "<color=FAF7EF>" + text.text + "</color>";
		}
	}

	private void RefreshExpSliderFlashAnimStatus()
	{
		if (_addExp > 0)
		{
			if (_flashSeq == null)
			{
				_flashSeq = DOTween.Sequence();
				_flashSeq.Append(ExpSliderFill1.GetComponent<Image>().DOFade(0.3f, ExpSliderFillFadeOutDuration));
				_flashSeq.Insert(0f, ExpSliderFill2Img.DOFade(0.3f, ExpSliderFillFadeOutDuration));
				_flashSeq.Append(ExpSliderFill1.GetComponent<Image>().DOFade(1f, ExpSliderFillFadeInDuration));
				_flashSeq.Insert(ExpSliderFillFadeOutDuration, ExpSliderFill2Img.DOFade(1f, ExpSliderFillFadeInDuration));
				_flashSeq.SetLoops(-1);
			}
			else if (!_flashSeq.IsPlaying())
			{
				_flashSeq.Restart();
			}
		}
		else if (_flashSeq != null && _flashSeq.IsPlaying())
		{
			_flashSeq.Pause();
			ExpSliderFill1.GetComponent<Image>().DOFade(1f, 0f);
			ExpSliderFill2Img.DOFade(1f, 0f);
		}
	}

	private void CallBackExp(int addExp, int addNeddLmb)
	{
		_addExp += addExp;
		_needLmb += addNeddLmb;
		if (_addExp >= _canAddMaxExp || _needLmb >= _selfLmb)
		{
			_seted = true;
			for (int i = 0; i < _foodItemlList.Count; i++)
			{
				_foodItemlList.get_Item(i).SetCanAddState(state: false);
			}
		}
		else if (_seted)
		{
			_seted = false;
			for (int j = 0; j < _foodItemlList.Count; j++)
			{
				_foodItemlList.get_Item(j).SetCanAddState(state: true);
			}
		}
		for (int k = 0; k < _foodItemlList.Count; k++)
		{
			long canUse = _selfLmb - _needLmb;
			_foodItemlList.get_Item(k).GetNowResidueLMB(canUse);
		}
		for (int num = _needExpList.Count - 1; num >= 0; num--)
		{
			if (_addExp >= _needExpList.get_Item(num))
			{
				_addLevel = num + 1;
				break;
			}
			if (_addExp < _needExpList.get_Item(num) && num == 0)
			{
				_addLevel = num;
				break;
			}
		}
		NewLevelTxt.text = (_model.Level + _addLevel).ToString("00");
		int curExp = CalcShowNowExp();
		UpdateAttributeValues();
		int maxExp = ((_model.Level + _addLevel != _model.EliteStaticInfo.LvMax) ? _eachLvExpList.get_Item(_model.Level + _addLevel) : _eachLvExpList.get_Item(_model.Level + _addLevel - 1));
		RefreshExpSlider(curExp, maxExp);
		NeedLmbTxt.text = "/" + _needLmb;
		NeedLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NeedLmbTxt.preferredWidth);
		TotalAddExpTxt.text = ((_addExp != 0) ? ("+" + _addExp) : string.Empty);
		RefreshExpSliderFlashAnimStatus();
	}

	private int CalcShowNowExp()
	{
		return _model.Exp + _addExp - _totalLvExpList.get_Item(_model.Level + _addLevel - 1);
	}

	private void UpdateAttributeValues()
	{
		CalcNewVal(_addLevel);
	}

	public void OnClickOnekeyBtn()
	{
		OnClickClearBtn();
		long num = _canAddMaxExp;
		long canUseLMB = ClientCache.GetResourceContainer().GetResById(4001).r_num;
		for (int i = 0; i < _foodItemlList.Count; i++)
		{
			if (num <= 0)
			{
				break;
			}
			if (i == _foodItemlList.Count - 1)
			{
				_foodItemlList.get_Item(i).SetMaxCount(num, canUseLMB);
				break;
			}
			long[] array = _foodItemlList.get_Item(i).SetMaxCount(num, canUseLMB);
			num = array[0];
			canUseLMB = array[1];
		}
	}

	public void OnClickClearBtn()
	{
		_addLevel = 0;
		_addExp = 0;
		_needLmb = 0;
		for (int i = 0; i < _foodItemlList.Count; i++)
		{
			bool canAddState = _canAddMaxExp != 0;
			_foodItemlList.get_Item(i).SetCanAddState(canAddState);
			_foodItemlList.get_Item(i).ResetCount();
			_foodItemlList.get_Item(i).GetNowResidueLMB(_selfLmb);
		}
		int curExp = CalcShowNowExp();
		NewLevelTxt.text = _model.Level.ToString("00");
		RefreshExpSlider(curExp, _model.MaxExp);
		TotalAddExpTxt.text = string.Empty;
		NeedLmbTxt.text = "/0";
		NeedLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NeedLmbTxt.preferredWidth);
		CalcNewVal(0);
		RefreshExpSliderFlashAnimStatus();
	}

	public void OnClickConfirmBtn()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int[]> list = new List<int[]>();
		for (int i = 0; i < _foodItemlList.Count; i++)
		{
			int[] subResParas = _foodItemlList.get_Item(i).GetSubResParas();
			if (subResParas[1] != 0)
			{
				list.Add(subResParas);
			}
		}
		if (list.Count == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key97"));
			return;
		}
		if (int.Parse(NewLevelTxt.text) > int.Parse(OldLevelTxt.text))
		{
			ExpSliderFill1.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
			ExpSliderFill2Img.fillAmount = 0f;
		}
		else
		{
			int num = _model.Exp - _totalLvExpList.get_Item(_model.Level - 1);
			float num2 = (float)num / (float)_model.MaxExp;
			ExpSliderFill1.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((num != 0) ? 18f : 0f) + num2 * _expSliderBgWidth);
			ExpSliderFill2Img.fillAmount = num2;
		}
		dictionary.set_Item("res", (object)list);
		dictionary.set_Item("cardId", (object)_model.CardId);
		dictionary.set_Item("cardStar", (object)_model.Stars);
		RpcClient.inst.RpcWait("main.logic_card.on_cardLevelUp", dictionary, (object rst) =>
		{
			LevelUpTips.ShowMini(HotBehaviour.LANG("98"));
			GameAudioManger.Inst.PlayVoice(_model.CardId, "15", null, _model.SkinId);
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickMask()
	{
		HideDialog();
	}

	private void OnResChanged(ResourceModel rm)
	{
		if (rm.r_id == 4001)
		{
			_selfLmb = rm.r_num;
			SelfLmbTxt.text = _selfLmb.ToString();
			SelfLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SelfLmbTxt.preferredWidth);
		}
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += OnResChanged;
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= OnResChanged;
		}
	}

	public override void AfterHide()
	{
		base.AfterHide();
		if (_onClosedCb != null)
		{
			_onClosedCb();
		}
	}
}
