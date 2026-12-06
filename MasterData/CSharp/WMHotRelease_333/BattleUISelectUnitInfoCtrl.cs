using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleUISelectUnitInfoCtrl : HotBehaviour
{
	public RawImage Face;

	public Text LV;

	public Text Attack;

	public Text Defend;

	public Image ArmyType;

	public Transform[] specifyPoints;

	public Image Elite;

	public Text UnitNum;

	public GameObject BuffParent;

	public Animator LeftAnimator;

	private UnitForces _unitForce;

	private WMTimer _buffTimer;

	private WMTimer _debuffTimer;

	protected List<BuffIconCtrl> _currentShowItem = new List<BuffIconCtrl>();

	protected BaseUnitCtrl _unit;

	protected BattleUISelectCardDetailInfoCtrl _detailCtrl;

	public BattleUISelectCardDetailInfoCtrl detailCtrl
	{
		[CompilerGenerated]
		get
		{
			return _detailCtrl;
		}
	}

	public static BattleUISelectUnitInfoCtrl GetTip(Transform parent, string path)
	{
		BattleUISelectUnitInfoCtrl battleUISelectUnitInfoCtrl = LogicUtils.AddChild<BattleUISelectUnitInfoCtrl>(parent, path, -1, string.Empty, isSetSizeZero: false);
		battleUISelectUnitInfoCtrl.Init();
		return battleUISelectUnitInfoCtrl;
	}

	protected virtual void Init()
	{
		BattleEventSystem.Inst.AddEventListener(17, OnAttributeChange, this);
	}

	public virtual void ShowInfo(BaseUnitCtrl unit, bool showStatic, bool hideSkillIcon)
	{
		_unit = unit;
		BaseUnitModel model = unit.model;
		_unitForce = model.unitForce;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			UnitNum.resizeTextForBestFit = true;
		}
		SetUnitAttriInfo();
		if (model.SpecialArmy != SpecialArmy.No)
		{
			WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", StringConcatCache.GetSpecialArmyImgName(model.SpecialArmy));
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(ArmyType, "SoldierType", "soldier_type_v5_" + (int)model.ArmySoldier);
		}
		ArmyType.SetNativeSize();
		string selectHeadPath = model.selectHeadPath;
		if (model.Info.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(Elite, "Battle", StringConcatCache.GetEliteImgName(model.Info.Elite));
		}
		else
		{
			Elite.enabled = false;
		}
		WMResourcesHelper.LoadTextureToRawImage(Face, selectHeadPath, (Texture rst) =>
		{
			Face.SetNativeSize();
			Transform transform = Face.transform;
			((RectTransform)transform).anchoredPosition = model.paintingBattlePosJl;
			transform.localScale = model.paintingBattleScaleJl;
		});
		List<BaseSkillStatus> allStatus = _unit.BuffContainer.GetAllStatus();
		int num = allStatus?.Count ?? 0;
		bool isFirst = _currentShowItem.Count == 0;
		for (int num2 = 0; num2 < 3; num2++)
		{
			if (num2 >= num)
			{
				GetBuffIconCtrl(num2, isFirst).Init(null);
			}
			else
			{
				GetBuffIconCtrl(num2, isFirst).Init(allStatus.get_Item(num2));
			}
		}
		int armySpecify = (int)_unit.model.ArmySpecify;
		for (int num3 = 0; num3 < specifyPoints.Length; num3++)
		{
			specifyPoints[num3].localScale = ((num3 > armySpecify) ? Vector3.zero : Vector3.one);
		}
	}

	private BuffIconCtrl GetBuffIconCtrl(int index, bool isFirst)
	{
		BuffIconCtrl buffIconCtrl = ((!isFirst) ? _currentShowItem.get_Item(index) : BuffIconCtrl.Show(BuffParent));
		if (isFirst)
		{
			_currentShowItem.Add(buffIconCtrl);
		}
		return buffIconCtrl;
	}

	public void RefreshBuffLayer()
	{
		for (int i = 0; i < _currentShowItem.Count; i++)
		{
			_currentShowItem.get_Item(i).Refresh();
		}
	}

	private void SetUnitAttriInfo()
	{
		BaseUnitModel model = _unit.model;
		LV.text = HotBehaviour.LANG("20") + model.level;
		Attack.text = model.GetAttributeStr(AttributeType.WeaponForce, out var state);
		Defend.text = model.GetAttributeStr(AttributeType.Defense, out state);
		UnitNum.text = model.NumberBasic;
	}

	public virtual void AttributeDetailBtnPress()
	{
		if (_detailCtrl == null)
		{
			_detailCtrl = BattleUISelectCardDetailInfoCtrl.GetInfoCtrl(ShowAfterCardInfo);
		}
		_detailCtrl.ShowInfo(_unit);
		LeftAnimator.Play("moveout");
	}

	protected virtual void ShowAfterCardInfo()
	{
		LeftAnimator.Play("movein");
	}

	public virtual void OnHide()
	{
		if (_detailCtrl != null)
		{
			_detailCtrl.Hide();
		}
		WMTimer.Cancel(_buffTimer);
		WMTimer.Cancel(_debuffTimer);
		_buffTimer = null;
		_debuffTimer = null;
		_unit = null;
		_detailCtrl = null;
	}

	private void OnAttributeChange(int eventId, IParam param)
	{
		if (!(_unit == null))
		{
			int dynamicId = (param as BattleUnitAttriChangeEvtParam).dynamicId;
			if (dynamicId == _unit.model.dynamicId)
			{
				SetUnitAttriInfo();
			}
		}
	}

	public virtual void BeforeDestroy()
	{
		OnHide();
		BattleEventSystem.Inst.RemoveEventListener(17, OnAttributeChange, this);
	}
}
