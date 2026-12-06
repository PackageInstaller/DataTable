using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleUnitIconCtrl : HotBehaviour, IUndo
{
	public RawImage icon;

	public Image Type;

	public GameObject Stay;

	public Transform RestTs;

	public bool horizontalDrag;

	public Text Lv;

	public Animator Animator;

	public Image wendu;

	public Image BGWk;

	public Image EliteImage;

	public Transform deadSign;

	public Transform armyTypeLogoBgForLand;

	public Transform armyTypeLogoBgForAir;

	private Tween _tween;

	private bool _isRiseUp;

	private BaseUnitCtrl _unitCtrl;

	public int BeingLoadedIntoUnit = -1;

	private int _hotLayer;

	private bool _isDead;

	private BaseUnitCtrl _tempUnit;

	private bool _dragTempUnit;

	private bool _beginDrag;

	private GameObject _lastDragSelectGrid;

	private bool _forbidClick;

	private List<Dictionary<string, object>> _recordList = new List<Dictionary<string, object>>();

	public CardBaseModel cardBaseModel { get; private set; }

	public int dynamic
	{
		[CompilerGenerated]
		get
		{
			return (!(_unitCtrl != null)) ? (-1) : _unitCtrl.model.dynamicId;
		}
	}

	public BattleUnitIcons.UnitIconState CurrentState { get; private set; } = BattleUnitIcons.UnitIconState.Substitude;

	public static BattleUnitIconCtrl Show(Transform parent, CardBaseModel model, SkeletonGraphic unitOnUI)
	{
		BattleUnitIconCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/BattleUI/BattleUnitIcon", -1, string.Empty).GetHotComponent<BattleUnitIconCtrl>();
		hotComponent.Init(model, unitOnUI);
		return hotComponent;
	}

	private void Init(CardBaseModel model, SkeletonGraphic unitOnUI)
	{
		UndoCtrl.inst.Add(this);
		cardBaseModel = model;
		string battleSmallHeadPath = model.SkinInfo.BattleSmallHeadPath;
		WMResourcesHelper.LoadTextureToRawImage(icon, battleSmallHeadPath);
		Lv.text = HotBehaviour.LANG("20") + model.Level;
		if (model.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "Battle", StringConcatCache.GetEliteImgName(model.Elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
		if (model.SpecialArmy != SpecialArmy.No)
		{
			WMResourcesHelper.LoadSpriteToImage(Type, "SoldierType", StringConcatCache.GetSpecialArmyImgName(model.SpecialArmy));
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(Type, "SoldierType", StringConcatCache.GetArmySoldierImgName(model.ArmySoldier));
		}
		Type.SetNativeSize();
		bool flag = model.ArmyTypes.Contains(ArmyType.Air);
		armyTypeLogoBgForLand.localScale = ((!flag) ? Vector3.one : Vector3.zero);
		armyTypeLogoBgForAir.localScale = ((!flag) ? Vector3.zero : Vector3.one);
		BattleEventSystem.Inst.AddEventListener(89, OnHotLayerChanged, this);
		BattleEventSystem.Inst.AddEventListener(19, OnUnitSubstituteOut, this);
		BattleEventSystem.Inst.AddEventListener(118, OnRoleEnter, this);
		if (GameCtrl.inst.MapInfo.tryCardList.Contains(model.CardId))
		{
			WMResourcesHelper.LoadSpriteToImage(BGWk, "Battle", "zd-jstxzsk1");
		}
		else if (cardBaseModel.IsSupportCard)
		{
			WMResourcesHelper.LoadSpriteToImage(BGWk, "Battle", "zd-jstxzsk2");
		}
	}

	private void OnDestroy()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(89, OnHotLayerChanged, this);
			BattleEventSystem.Inst.RemoveEventListener(19, OnUnitSubstituteOut, this);
			BattleEventSystem.Inst.RemoveEventListener(118, OnRoleEnter, this);
		}
	}

	public void ShowLeaveAnimation(CallBackInt onFinish)
	{
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			onFinish?.Invoke(cardBaseModel.CardId);
		});
	}

	private void OnUnitSubstituteOut(int eventId, IParam param)
	{
		BattleUnitRetreatEvtParam battleUnitRetreatEvtParam = param as BattleUnitRetreatEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitRetreatEvtParam.dynamicId);
		if (unitCtrl != null && cardBaseModel.CardId == unitCtrl.model.cardId)
		{
			SetIconState(BattleUnitIcons.UnitIconState.Rest);
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtPerformParam battleRoleEnterEvtPerformParam = param as BattleRoleEnterEvtPerformParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtPerformParam.DynamicId);
		if (unitCtrl != null && unitCtrl.model.cardId == cardBaseModel.CardId)
		{
			SetIconState(BattleUnitIcons.UnitIconState.InBattle);
		}
	}

	private void OnHotLayerChanged(int eventId, IParam param)
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = param as TwoIntNumberEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(twoIntNumberEvtParam.param1);
		if (unitCtrl != null && unitCtrl.model.cardId == cardBaseModel.CardId)
		{
			UpdateWenduIcon(twoIntNumberEvtParam.param2);
		}
	}

	private void UpdateWenduIcon(int hotLayer)
	{
		_hotLayer = hotLayer;
		if (hotLayer >= 1 && hotLayer <= 2)
		{
			WMResourcesHelper.LoadSpriteToImage(wendu, "Battle", "ui-zd-wdd");
		}
		else if (hotLayer >= 3 && hotLayer <= 4)
		{
			WMResourcesHelper.LoadSpriteToImage(wendu, "Battle", "ui-zd-wdc");
		}
		else if (hotLayer >= 5)
		{
			WMResourcesHelper.LoadSpriteToImage(wendu, "Battle", "ui-zd-wdh");
		}
		else
		{
			wendu.gameObject.SetActive(value: false);
		}
	}

	public void RiseUp()
	{
		_isRiseUp = true;
		if (_tween != null)
		{
			_tween.Kill();
		}
		_tween = transform.DOLocalMoveY(50f, 0.3f);
	}

	public void Fall()
	{
		if (_isRiseUp)
		{
			_isRiseUp = false;
			if (_tween != null)
			{
				_tween.Kill();
			}
			_tween = transform.DOLocalMoveY(0f, 0.3f);
		}
	}

	public void Dead()
	{
		_isDead = true;
		deadSign.localScale = Vector3.one;
		icon.ToGray();
	}

	public void UndoDead()
	{
		_isDead = false;
		deadSign.localScale = Vector3.zero;
		icon.ToGray(0f);
	}

	private bool CanDragIcon()
	{
		return FormationCtrl.inst.canDragCardToBattle || BattleSubstituteCtrl.Inst.IsEnable;
	}

	public void OnBeginDragCard(PointerEventData eventData)
	{
		if (CanDragIcon())
		{
			_beginDrag = true;
		}
	}

	private void TryCreatUnit(Vector3 position)
	{
		_dragTempUnit = false;
		if (CurrentState != BattleUnitIcons.UnitIconState.Substitude)
		{
			return;
		}
		if (!FormationCtrl.inst.IsInFormation)
		{
			if (!BattleSubstituteCtrl.Inst.CanSubstitutePreCheck(this))
			{
				return;
			}
			BattleSubstituteCtrl.Inst.ReadySubstitute();
		}
		else
		{
			FormationCtrl.inst.SetDragState(enable: false);
		}
		try
		{
			int unitDynamicId = UnitManager.CreateNewDynamicId();
			UnitInfo info = UnitInfo.CreateFromCard(cardBaseModel, GridVector.INVALID, unitDynamicId);
			_tempUnit = GameCtrl.inst.CreateSelfCharacter(info, addToUnitManager: false);
			_dragTempUnit = true;
		}
		catch (Exception ex)
		{
			Debug.LogError("创建角色出错,错误信息:" + ex.ToString());
		}
	}

	public void OnDragCard(PointerEventData eventData)
	{
		if (CanDragIcon())
		{
			if (_beginDrag)
			{
				_beginDrag = false;
				TryCreatUnit(eventData.pressPosition);
			}
			DragTempUnit(eventData);
		}
	}

	private void DragTempUnit(PointerEventData eventData)
	{
		if (CurrentState != BattleUnitIcons.UnitIconState.Substitude || !_dragTempUnit)
		{
			return;
		}
		Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap))
		{
			GridVector pos = MapCtrl.ToGridPos(hitInfo.point);
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
			if (byPos != null)
			{
				_tempUnit.transform.position = hitInfo.point;
			}
		}
	}

	public void OnEndDragCard(PointerEventData eventData)
	{
		if (CanDragIcon() && CurrentState == BattleUnitIcons.UnitIconState.Substitude && _dragTempUnit)
		{
			DragTempUnitEnd(eventData);
			FormationCtrl.inst.SetDragState(enable: true);
		}
	}

	private void DragTempUnitEnd(PointerEventData eventData)
	{
		try
		{
			if (BattleSubstituteCtrl.Inst.readySub)
			{
				SubstituteDragEnd(eventData);
			}
			else
			{
				FormationDragEnd(eventData);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("拖拽单位松手处理异常,错误信息:" + ex.ToString());
			RemoveTempUnit();
		}
	}

	private void SubstituteDragEnd(PointerEventData eventData)
	{
		if (eventData.hovered != null && eventData.hovered.Contains(icon.gameObject))
		{
			RemoveTempUnit();
			BattleSubstituteCtrl.Inst.SubFinish();
			return;
		}
		Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap))
		{
			GridVector pos = MapGridLayout.inst.ToGridPos(hitInfo.transform.position);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos != null && byPos.hasUnit)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				if (BattleSubstituteCtrl.Inst.CanSubstituteSuccess(unitCtrl))
				{
					BattleSubstituteCtrl.Inst.ReplaceUnit(unitCtrl);
				}
				else
				{
					if (BattleSubstituteCtrl.Inst.IsManned(unitCtrl))
					{
						AlertManager.ShowMini(HotBehaviour.LANG("1785"));
					}
					BattleSubstituteCtrl.Inst.SubFinish();
				}
			}
			else
			{
				BattleSubstituteCtrl.Inst.SubFinish();
			}
		}
		else
		{
			BattleSubstituteCtrl.Inst.SubFinish();
		}
		RemoveTempUnit();
	}

	private void FormationDragEnd(PointerEventData eventData)
	{
		if (eventData.hovered != null && eventData.hovered.Contains(icon.gameObject))
		{
			RemoveTempUnit();
			return;
		}
		Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerSelectGrid))
		{
			GridVector pos = MapGridLayout.inst.ToGridPos(hitInfo.transform.position);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos.data.enableForm && !byPos.hasUnit)
			{
				if (UnitManager.Inst.GetEnterCount() < MapGridLayout.inst.gridData.GetMaxUnitCount())
				{
					IntoBattlefield(byPos.gridPos);
				}
				else
				{
					RemoveTempUnit();
				}
			}
			else if (byPos == null || !byPos.hasUnit || (byPos.hasUnit && !UnitForcesManager.Inst.IsPlayerFriend(byPos.curUnit.unitForce)))
			{
				RemoveTempUnit();
			}
			else if (FormationCtrl.inst.CheckIsInTempPos(byPos.curUnit.dynamicId))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("772"));
				RemoveTempUnit();
			}
			else if (byPos.curUnit.isFromMap || !byPos.data.enableForm)
			{
				RemoveTempUnit();
			}
			else
			{
				ChangeUnit(byPos);
			}
		}
		else
		{
			RemoveTempUnit();
		}
	}

	private void RemoveTempUnit()
	{
		_tempUnit.DestroySelf();
	}

	private void ChangeUnit(MapGridItemCtrl mapItemCtrl)
	{
		if (mapItemCtrl.data.IsCannotStay(_tempUnit.model))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key88"));
			RemoveTempUnit();
		}
		else
		{
			DoChangeUnit(mapItemCtrl);
		}
	}

	private void DoChangeUnit(MapGridItemCtrl mapItemCtrl)
	{
		GridVector originPos = mapItemCtrl.curUnit.OriginPos;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(mapItemCtrl.curUnit.dynamicId);
		BattleUnitIconCtrl iconCtrlByCardId = BattleUnitIcons.inst.GetIconCtrlByCardId(unitCtrl.model.cardId);
		if (iconCtrlByCardId != null)
		{
			iconCtrlByCardId.SetIconState(BattleUnitIcons.UnitIconState.Substitude);
		}
		unitCtrl.Remove(needDestroy: true);
		IntoBattlefield(originPos);
	}

	private void IntoBattlefield(GridVector pos)
	{
		UnitHelper.IntoBattlefield(_tempUnit, pos, () =>
		{
			_unitCtrl = _tempUnit;
			SetIconState(BattleUnitIcons.UnitIconState.InBattle);
			BattleUI.inst.ShowUnitNumBeforeBattle();
		});
	}

	public void SetIconState(BattleUnitIcons.UnitIconState state)
	{
		CurrentState = state;
		switch (state)
		{
		case BattleUnitIcons.UnitIconState.InBattle:
			Stay.SetActive(value: false);
			RestTs.localScale = Vector3.zero;
			break;
		case BattleUnitIcons.UnitIconState.Substitude:
			Stay.SetActive(value: true);
			RestTs.localScale = Vector3.zero;
			break;
		case BattleUnitIcons.UnitIconState.Defeated:
			RestTs.localScale = Vector3.zero;
			Stay.SetActive(value: false);
			break;
		case BattleUnitIcons.UnitIconState.Retreat:
			RestTs.localScale = Vector3.zero;
			Stay.SetActive(value: false);
			break;
		case BattleUnitIcons.UnitIconState.Rest:
			RestTs.localScale = Vector3.one;
			Stay.SetActive(value: false);
			break;
		default:
			Stay.SetActive(value: false);
			RestTs.localScale = Vector3.zero;
			break;
		}
	}

	public void SetClickState(bool canClick)
	{
		_forbidClick = !canClick;
	}

	public void SetUnitCtrl(BaseUnitCtrl unit)
	{
		_unitCtrl = unit;
	}

	public void OnClickIcon()
	{
		if (_forbidClick)
		{
			return;
		}
		Animator.Play("MoveParent", 0, 0f);
		if (CurrentState == BattleUnitIcons.UnitIconState.Substitude)
		{
			PlayVoiceUtil.PlayVoiceOnClickSubstitudeUnit(cardBaseModel.CardId, cardBaseModel.SkinId);
			if (!FormationCtrl.inst.IsInFormation && BattleSubstituteCtrl.Inst.CanSubstitutePreCheck(this))
			{
				BattleSubstituteCtrl.Inst.ReadySubstitute();
			}
		}
		else
		{
			if (CurrentState != BattleUnitIcons.UnitIconState.InBattle)
			{
				return;
			}
			BattleSubstituteCtrl.Inst.SubFinish();
			if (!(_unitCtrl != null))
			{
				return;
			}
			if (BeingLoadedIntoUnit == -1)
			{
				GameCamera.inst.LookAtSmooth(_unitCtrl.transform.position, null, forceFocus: true);
				return;
			}
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(BeingLoadedIntoUnit);
			if (unitCtrl != null)
			{
				GameCamera.inst.LookAtSmooth(unitCtrl.transform.position, null, forceFocus: true);
			}
		}
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _recordList.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		_forbidClick = dictionary.get_Item("_forbidClick").ToString() == "1";
		bool flag = dictionary.get_Item("_isDead").ToString() == "1";
		if (_isDead != flag)
		{
			if (flag)
			{
				Dead();
			}
			else
			{
				UndoDead();
			}
		}
		int num = int.Parse(dictionary.get_Item("_hotLayer").ToString());
		if (num != _hotLayer)
		{
			UpdateWenduIcon(num);
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_forbidClick", _forbidClick ? 1 : 0);
		dictionary.Add("_isDead", _isDead ? 1 : 0);
		dictionary.Add("_hotLayer", _hotLayer);
		Dictionary<string, object> data = dictionary;
		_recordList.Record(data);
	}
}
