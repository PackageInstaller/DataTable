using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUISelectCardDetailInfoCtrl : WMBaseDialog
{
	public Transform[] specifyPoints;

	public Graphic PanelImage;

	public Empty4Raycast SkillBG;

	public Empty4Raycast AttriBG;

	public Empty4Raycast SpecialityBG;

	public RawImage Face;

	public Text Lv;

	public Text UnitNum;

	public Image ArmyType;

	public Text HpValue;

	public Text WeaponForceValue;

	public Text MotorValue;

	public Text Accurate;

	public Text ArmorValue;

	public Text DefenseValue;

	public Text CausalValue;

	public Text DestroyValue;

	public GameObject TalentParent;

	public GameObject BuffParent;

	public Transform ActiveSkill1;

	public Transform ActiveSkill2;

	public Transform CommandSkill3;

	public Image EliteIcon;

	public ScrollRect TalentScroll;

	public UIButtonLongPress SkillInfoBtn;

	public UIButtonLongPress TalentInfoBtn;

	public UIButtonLongPress AttributeInfoBtn;

	public GameObject BG;

	protected BaseUnitCtrl _unit;

	protected BaseUnitModel _model;

	private UnitForces _unitForce;

	private bool _isShow = true;

	private CallbackVoid _callback;

	private List<BuffIconCtrl> _currentShowItem = new List<BuffIconCtrl>();

	private Vector2 _tempTextSizeDelta = new Vector2(100f, 50f);

	private BattleSelectDetailedInfoCtrl _detailedInfo;

	public static BattleUISelectCardDetailInfoCtrl GetInfoCtrl(CallbackVoid callback)
	{
		BattleUISelectCardDetailInfoCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleCardInfo/SelectCardDetailInfo", -1, string.Empty, isSetSizeZero: true).GetHotComponent<BattleUISelectCardDetailInfoCtrl>();
		hotComponent.Init(callback);
		return hotComponent;
	}

	private void Init(CallbackVoid callback)
	{
		_callback = callback;
	}

	public virtual void ShowInfo(BaseUnitCtrl unit)
	{
		_unit = unit;
		_model = unit.model;
		_unitForce = _model.unitForce;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			UnitNum.resizeTextForBestFit = true;
		}
		SetUnitAttriInfo();
		SetSkillInfo();
		SetTalentInfo();
		SetBuffInfo();
		SetArmyTypeAndSpecifyInfo();
		string selectHeadPath = _model.selectHeadPath;
		WMResourcesHelper.LoadTextureToRawImage(Face, selectHeadPath, (Texture rst) =>
		{
			Face.SetNativeSize();
			Face.GetComponent<RectTransform>().anchoredPosition = _model.paintingBattlePosXx;
			Face.transform.localScale = _model.paintingBattleScaleXx;
		});
		AttributeInfoBtn.OnPointerUpCB = AttributeBtnPress;
		SkillInfoBtn.OnPointerUpCB = SkillBtnPress;
		TalentInfoBtn.OnPointerUpCB = TalentBtnPress;
		TalentInfoBtn.SetScrollUI(TalentScroll);
		BG.SetActive(value: true);
		ActiveRaycast();
		int armySpecify = (int)_unit.model.ArmySpecify;
		for (int num = 0; num < specifyPoints.Length; num++)
		{
			specifyPoints[num].localScale = ((num > armySpecify) ? Vector3.zero : Vector3.one);
		}
		_isShow = true;
	}

	private void SetUnitAttriInfo()
	{
		Lv.text = HotBehaviour.LANG("20") + _model.level;
		UnitNum.text = _model.NumberBasic;
		HpValue.text = string.Concat(_model.Hp, "/", _model.GetAttributeStr(AttributeType.MaxHp, out var state));
		ArmorValue.text = string.Concat(_model.Armor, "/", _model.GetAttributeStr(AttributeType.MaxArmor, out state));
		WeaponForceValue.text = _model.GetAttributeStr(AttributeType.WeaponForce, out state);
		RefreshUpAndDownArr(WeaponForceValue, state);
		MotorValue.text = _model.GetAttributeStr(AttributeType.MotorValue, out state);
		RefreshUpAndDownArr(MotorValue, state);
		Accurate.text = _model.GetAttributeStr(AttributeType.FireCtrl, out state);
		RefreshUpAndDownArr(Accurate, state);
		DefenseValue.text = _model.GetAttributeStr(AttributeType.Defense, out state);
		RefreshUpAndDownArr(DefenseValue, state);
		CausalValue.text = _model.GetAttributeStr(AttributeType.Causal, out state);
		RefreshUpAndDownArr(CausalValue, state);
		DestroyValue.text = _model.GetAttributeStr(AttributeType.Destroy, out state);
		RefreshUpAndDownArr(DestroyValue, state);
		if (_model.Info.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteIcon, "Battle", StringConcatCache.GetEliteImgName(_model.Info.Elite));
		}
		else
		{
			EliteIcon.gameObject.SetActive(value: false);
		}
	}

	private void RefreshUpAndDownArr(Text text, AttributeUpState state)
	{
		if (state != AttributeUpState.None)
		{
			float x = Mathf.Min(100f, text.preferredWidth);
			_tempTextSizeDelta.x = x;
			RectTransform rectTransform = text.transform as RectTransform;
			rectTransform.sizeDelta = _tempTextSizeDelta;
			if (state == AttributeUpState.Up)
			{
				Transform transform = rectTransform.Find("up");
				transform.localScale = Vector3.one;
			}
			else
			{
				Transform transform2 = rectTransform.Find("down");
				transform2.localScale = Vector3.one;
			}
		}
	}

	private void AttributeBtnPress()
	{
		if (!(_detailedInfo == null))
		{
			return;
		}
		List<BaseSkillStatus> allStatus = _unit.BuffContainer.GetAllStatus();
		if (allStatus != null && allStatus.Count != 0)
		{
			_detailedInfo = BattleSelectDetailedInfoCtrl.GetInfoCtrl(() =>
			{
				_detailedInfo = null;
			});
			_detailedInfo.ShowBuffPanel(allStatus);
		}
	}

	private void SkillBtnPress()
	{
		if (_detailedInfo == null && (_model.CommandSkill != null || (_model.ActiveSkill != null && _model.ActiveSkill.Count != 0)))
		{
			_detailedInfo = BattleSelectDetailedInfoCtrl.GetInfoCtrl(() =>
			{
				_detailedInfo = null;
			});
			_detailedInfo.ShowSkillPanel(_model);
		}
	}

	private void TalentBtnPress()
	{
		if (_detailedInfo == null && _model.TacticsSkill != null)
		{
			_detailedInfo = BattleSelectDetailedInfoCtrl.GetInfoCtrl(() =>
			{
				_detailedInfo = null;
			});
			_detailedInfo.ShowTalentPanel(_model.TacticsSkill);
		}
	}

	private void SetBuffInfo()
	{
		List<BaseSkillStatus> allStatus = _unit.BuffContainer.GetAllStatus();
		int b = allStatus?.Count ?? 0;
		int num = Mathf.Max(3, b);
		for (int i = 0; i < num; i++)
		{
			if (i >= allStatus.Count)
			{
				BuffIconCtrl buffIconCtrl = GetBuffIconCtrl(i);
				buffIconCtrl.Init(null);
			}
			else
			{
				BuffIconCtrl buffIconCtrl2 = GetBuffIconCtrl(i);
				buffIconCtrl2.Init(allStatus.get_Item(i));
			}
		}
	}

	private BuffIconCtrl GetBuffIconCtrl(int index)
	{
		if (_currentShowItem.Count > index)
		{
			return _currentShowItem.get_Item(index);
		}
		BuffIconCtrl buffIconCtrl = BuffIconCtrl.Show(BuffParent);
		_currentShowItem.Add(buffIconCtrl);
		return buffIconCtrl;
	}

	private void SetArmyTypeAndSpecifyInfo()
	{
		if (_model.SpecialArmy != SpecialArmy.No)
		{
			WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", StringConcatCache.GetSpecialArmyImgName(_model.SpecialArmy));
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", "soldier_type_v5_" + (int)_model.ArmySoldier);
		}
		ArmyType.SetNativeSize();
	}

	private void SetTalentInfo()
	{
		Common.ClearChilds(TalentParent.transform);
		if (_model.TacticsSkill != null)
		{
			string path = "ScenePrefabs/Battle/BattleCardInfo/TalentInfoItem";
			for (int i = 0; i < _model.TacticsSkill.Count; i++)
			{
				BattleCardTalentItemCtrl battleCardTalentItemCtrl = BattleCardTalentItemCtrl.Show(TalentParent, path);
				battleCardTalentItemCtrl.Init(_model.TacticsSkill.get_Item(i).skBase.Name);
			}
		}
	}

	private void SetSkillInfo()
	{
		if (_model.ActiveSkill != null && _model.ActiveSkill.Count != 0)
		{
			ActiveSkill1.DestroyAllChildren();
			SkillInfo skillInfo = _model.ActiveSkill.get_Item(0);
			if (skillInfo.skBase.CDType == SkillCDType.CD)
			{
				BtnSkillCtrl btnSkillCtrl = LogicUtils.AddChild<BtnSkillCtrl>(ActiveSkill1, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
				btnSkillCtrl.InitOnlyShowUI(SkillMode.Active, skillInfo, _unit);
			}
			else
			{
				ChargeBtnSkillCtrl chargeBtnSkillCtrl = LogicUtils.AddChild<ChargeBtnSkillCtrl>(ActiveSkill1, "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab", -1, string.Empty);
				chargeBtnSkillCtrl.InitOnlyShowUI(skillInfo, _unit);
			}
		}
		else
		{
			ActiveSkill1.DestroyAllChildren();
			BtnSkillCtrl btnSkillCtrl2 = LogicUtils.AddChild<BtnSkillCtrl>(ActiveSkill1, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
			btnSkillCtrl2.InitOnlyShowUI(SkillMode.Active, null, _unit);
		}
		if (_model.ActiveSkill.Count > 1)
		{
			ActiveSkill2.DestroyAllChildren();
			SkillInfo skillInfo2 = _model.ActiveSkill.get_Item(1);
			if (skillInfo2.skBase.CDType == SkillCDType.CD)
			{
				BtnSkillCtrl btnSkillCtrl3 = LogicUtils.AddChild<BtnSkillCtrl>(ActiveSkill2, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
				btnSkillCtrl3.InitOnlyShowUI(SkillMode.Active, skillInfo2, _unit);
			}
			else
			{
				ChargeBtnSkillCtrl chargeBtnSkillCtrl2 = LogicUtils.AddChild<ChargeBtnSkillCtrl>(ActiveSkill2, "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab", -1, string.Empty);
				chargeBtnSkillCtrl2.InitOnlyShowUI(skillInfo2, _unit);
			}
		}
		else
		{
			ActiveSkill2.DestroyAllChildren();
			BtnSkillCtrl btnSkillCtrl4 = LogicUtils.AddChild<BtnSkillCtrl>(ActiveSkill2, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
			btnSkillCtrl4.InitOnlyShowUI(SkillMode.Active, null, _unit);
		}
		if (_model.CommandSkill != null && _model.CommandSkill.ID != -1)
		{
			CommandSkill3.DestroyAllChildren();
			SkillInfo commandSkill = _model.CommandSkill;
			if (commandSkill.skBase.CDType == SkillCDType.CD)
			{
				BtnSkillCtrl btnSkillCtrl5 = LogicUtils.AddChild<BtnSkillCtrl>(CommandSkill3, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
				btnSkillCtrl5.InitOnlyShowUI(SkillMode.Command, commandSkill, _unit);
			}
			else
			{
				ChargeBtnSkillCtrl chargeBtnSkillCtrl3 = LogicUtils.AddChild<ChargeBtnSkillCtrl>(CommandSkill3, "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab", -1, string.Empty);
				chargeBtnSkillCtrl3.InitOnlyShowUI(commandSkill, _unit);
			}
		}
		else
		{
			CommandSkill3.DestroyAllChildren();
			BtnSkillCtrl btnSkillCtrl6 = LogicUtils.AddChild<BtnSkillCtrl>(CommandSkill3, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
			btnSkillCtrl6.InitOnlyShowUI(SkillMode.Command, null, _unit);
		}
	}

	public void Hide()
	{
		if (_isShow)
		{
			_isShow = false;
			if (_callback != null)
			{
				_callback();
			}
			BG.SetActive(value: false);
			HideRaycast();
			for (int i = 0; i < _currentShowItem.Count; i++)
			{
				_currentShowItem.get_Item(i).Hide();
			}
			HideDialog();
		}
	}

	private void HideRaycast()
	{
		PanelImage.raycastTarget = false;
		SkillBG.raycastTarget = false;
		AttriBG.raycastTarget = false;
		SpecialityBG.raycastTarget = false;
	}

	private void ActiveRaycast()
	{
		PanelImage.raycastTarget = true;
		SkillBG.raycastTarget = true;
		AttriBG.raycastTarget = true;
		SpecialityBG.raycastTarget = true;
	}
}
