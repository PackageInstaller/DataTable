using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Extension;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFormation : UIBaseWindow
{
	protected class UIB_UIFormation
	{
		public ExButton btn_SetDefaultForm { get; protected set; }

		public ExButton btn_Edit { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject formationSoulCell { get; protected set; }

		public ExText fightPower { get; protected set; }

		public ExText textFormId { get; protected set; }

		public ExText textFormName { get; protected set; }

		public GameObject defaultEnabling { get; protected set; }

		public ExLoopHorizontalScrollRect loopHorizontalScrollRect { get; protected set; }

		public UIDragRelay dragRelay { get; protected set; }

		public RectTransform dragIconRoot { get; protected set; }

		public ExImage dragIcon { get; protected set; }

		public ExButton btnQuickPick { get; protected set; }

		public ObjectBinding modelRenderStage { get; protected set; }

		public ExToggle tg3DModel { get; protected set; }

		public ExToggle tg2DModel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_SetDefaultForm", out var value);
			btn_SetDefaultForm = value;
			__binding.TryGetVariableValue<ExButton>("btn_Edit", out var value2);
			btn_Edit = value2;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value3);
			topLeftBack = value3;
			__binding.TryGetVariableValue<GameObject>("formationSoulCell", out var value4);
			formationSoulCell = value4;
			__binding.TryGetVariableValue<ExText>("fightPower", out var value5);
			fightPower = value5;
			__binding.TryGetVariableValue<ExText>("textFormId", out var value6);
			textFormId = value6;
			__binding.TryGetVariableValue<ExText>("textFormName", out var value7);
			textFormName = value7;
			__binding.TryGetVariableValue<GameObject>("defaultEnabling", out var value8);
			defaultEnabling = value8;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("loopHorizontalScrollRect", out var value9);
			loopHorizontalScrollRect = value9;
			__binding.TryGetVariableValue<UIDragRelay>("dragRelay", out var value10);
			dragRelay = value10;
			__binding.TryGetVariableValue<RectTransform>("dragIconRoot", out var value11);
			dragIconRoot = value11;
			__binding.TryGetVariableValue<ExImage>("dragIcon", out var value12);
			dragIcon = value12;
			__binding.TryGetVariableValue<ExButton>("btnQuickPick", out var value13);
			btnQuickPick = value13;
			__binding.TryGetVariableValue<ObjectBinding>("modelRenderStage", out var value14);
			modelRenderStage = value14;
			__binding.TryGetVariableValue<ExToggle>("tg3DModel", out var value15);
			tg3DModel = value15;
			__binding.TryGetVariableValue<ExToggle>("tg2DModel", out var value16);
			tg2DModel = value16;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFormation",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private LoopScrollAdapter<UIN_FormationTab> tabs;

	private ListScrollAdapter<UIN_FormationSoulCell> forms;

	private FormationData formData;

	private int indexSelectedTab = -1;

	private OperableCharacterExposure _characterExposure;

	private float exposure;

	private PlayerPreferenceInt _showMode = new PlayerPreferenceInt("Game_UIFormationShowMode", 1);

	private FormationHeroData _dragingHero;

	private int _dragingIndex = -1;

	private UIModelRTController _modelRTController;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFormation ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFormation();
		ui.InitBinding(csObjBind);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, OnFormationChanged);
		uiMsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
	}

	protected override void OnInit()
	{
		isLateUpdate = true;
		tabs = InitLoopScroll<UIN_FormationTab>(ui.loopHorizontalScrollRect, OnTabItemRefresh);
		tabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		forms = InitListScroll<UIN_FormationSoulCell>(ui.formationSoulCell, OnFormCellRefresh);
		ui.btn_Edit.onClick.AddListener(OnClickEdit);
		ui.btn_SetDefaultForm.onClick.AddListener(OnClickSetDefaultForm);
		ui.tg2DModel.onValueChanged.AddListener(OnClickToggle2DModel);
		ui.tg3DModel.onValueChanged.AddListener(OnClickToggle3DModel);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		GameObject gameObject = GameObject.Find("CameraRoot");
		if (gameObject != null)
		{
			_characterExposure = gameObject.GetComponent<OperableCharacterExposure>();
			if (_characterExposure != null)
			{
				exposure = _characterExposure.value;
				_characterExposure.value = 0f;
			}
		}
		ui.modelRenderStage.gameObject.SetActive(value: true);
		_modelRTController = new FullScreenUIModelRTController(ui.modelRenderStage);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_Formation uD_Formation)
		{
			indexSelectedTab = uD_Formation.tabIndex;
		}
		UIN_FormationSoulCell.ShowMode value = (UIN_FormationSoulCell.ShowMode)_showMode.Value;
		ui.tg2DModel.SetIsOnWithoutNotify(value == UIN_FormationSoulCell.ShowMode.Type2D);
		ui.tg3DModel.SetIsOnWithoutNotify(value == UIN_FormationSoulCell.ShowMode.Type3D);
		RefreshStartFromTab();
	}

	protected override void OnShow()
	{
		_modelRTController.Enable();
		if (_characterExposure != null)
		{
			_characterExposure.value = 0f;
		}
		GameRender.SetToneOutlineDistanceFadeDisable(enabled: true);
	}

	protected override void OnLateUpdate()
	{
		_modelRTController.LateUpdateRender();
	}

	protected override void OnHide()
	{
		ClearDragState();
		_modelRTController.Disable();
		formData = null;
		indexSelectedTab = -1;
		if (_characterExposure != null)
		{
			_characterExposure.value = exposure;
		}
		GameRender.SetToneOutlineDistanceFadeDisable(enabled: false);
	}

	protected override void AddUGUIListener()
	{
		UIDragRelay dragRelay = ui.dragRelay;
		dragRelay.onBeginDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay.onBeginDrag, new Action<PointerEventData>(OnBeginDrag));
		UIDragRelay dragRelay2 = ui.dragRelay;
		dragRelay2.onDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay2.onDrag, new Action<PointerEventData>(OnDrag));
		UIDragRelay dragRelay3 = ui.dragRelay;
		dragRelay3.onEndDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay3.onEndDrag, new Action<PointerEventData>(OnEndDrag));
		ui.btnQuickPick.AddClickEvent(OnClickBtnQuickPick);
	}

	private void OnBeginDrag(PointerEventData data)
	{
		Vector2 screenPoint = Input.mousePosition;
		for (int i = 0; i < forms.nodes.Count; i++)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(forms.nodes.get_Item(i).transform, screenPoint, ManagerCenter.UI.UICamera))
			{
				SetHeroOnDrag(i, isDraging: true);
				break;
			}
		}
	}

	private void OnDrag(PointerEventData data)
	{
		if (_dragingHero != null)
		{
			Vector3 position = ManagerCenter.UI.UICamera.ScreenToWorldPoint(Input.mousePosition);
			position.z = gameObject.transform.position.z;
			ui.dragIconRoot.position = position;
			Vector3 localPosition = ui.dragIconRoot.localPosition;
			localPosition.z = -300f;
			ui.dragIconRoot.localPosition = localPosition;
			Vector2 screenPoint = Input.mousePosition;
			for (int i = 0; i < forms.nodes.Count; i++)
			{
				UIN_FormationSoulCell uIN_FormationSoulCell = forms.nodes.get_Item(i);
				uIN_FormationSoulCell.SetGray(!RectTransformUtility.RectangleContainsScreenPoint(uIN_FormationSoulCell.transform, screenPoint, ManagerCenter.UI.UICamera) && i != _dragingIndex);
			}
		}
	}

	private void OnEndDrag(PointerEventData data)
	{
		if (_dragingHero == null)
		{
			return;
		}
		Vector2 screenPoint = Input.mousePosition;
		for (int i = 0; i < forms.nodes.Count; i++)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(forms.nodes.get_Item(i).transform, screenPoint, ManagerCenter.UI.UICamera))
			{
				SetHeroOnDrag(i, isDraging: false);
				return;
			}
		}
		SetHeroOnDrag(-1, isDraging: false);
	}

	private void SetHeroOnDrag(int targetCellIndex, bool isDraging)
	{
		FormationData formationByIndex = Singleton<FormationModule>.Instance.GetFormationByIndex(indexSelectedTab);
		if (isDraging)
		{
			int pos = Singleton<FormationModule>.Instance.FormIndex2Pos(targetCellIndex);
			FormationHeroData formationHeroData = formationByIndex.GetFormationHeroData(pos);
			if (formationHeroData.heroData != null)
			{
				_dragingHero = formationHeroData;
				_dragingIndex = targetCellIndex;
				ui.dragIconRoot.gameObject.SetActive(value: true);
				CfgSkin cfgSkin = _dragingHero.heroData.cfgSkin;
				SetImageSprite(ui.dragIcon, cfgSkin.LittleStoryHeadIcon_fullPath);
				for (int i = 0; i < forms.nodes.Count; i++)
				{
					forms.nodes.get_Item(i).SetGray(i != targetCellIndex);
				}
			}
			return;
		}
		if (targetCellIndex != -1)
		{
			int num = Singleton<FormationModule>.Instance.FormIndex2Pos(_dragingIndex);
			int num2 = Singleton<FormationModule>.Instance.FormIndex2Pos(targetCellIndex);
			bool flag = false;
			if (formationByIndex.formId == Singleton<FormationModule>.Instance.defaultFormId && formationByIndex.GetRegularCount() == 1 && num < FormationConst.BenchStartPos && num2 >= FormationConst.BenchStartPos && forms.nodes.get_Item(targetCellIndex).heroData == null)
			{
				flag = true;
			}
			if (flag)
			{
				NoticeModule.ShowNoticeNoCall(20021);
			}
			else
			{
				FormationModule.NetCore.CS_setHero(formationByIndex.formId, num2, _dragingHero.cid).Forget();
			}
		}
		ClearDragState();
	}

	private void ClearDragState()
	{
		_dragingHero = null;
		_dragingIndex = -1;
		ui.dragIconRoot.gameObject.SetActive(value: false);
		ui.dragIcon.sprite = null;
		for (int i = 0; i < forms.nodes.Count; i++)
		{
			forms.nodes.get_Item(i).SetGray(value: false);
		}
	}

	protected override void OnDispose()
	{
	}

	private void RefreshStartFromTab()
	{
		int maxCount = FormationConst.MaxCount;
		int num = indexSelectedTab;
		if (num == -1)
		{
			num = GameDataCenter.PlayerData.formation.defaultFormId - 1;
		}
		tabs.RefillCells(maxCount, num);
	}

	private void OnTabItemRefresh(UIN_FormationTab item, int index)
	{
		FormationData formationByIndex = Singleton<FormationModule>.Instance.GetFormationByIndex(index);
		item.Show(formationByIndex);
	}

	private void OnTabSelected(int index, UIN_FormationTab item, bool isOn)
	{
		if (isOn)
		{
			indexSelectedTab = index;
			formData = Singleton<FormationModule>.Instance.GetFormationByIndex(index);
			RefreshMainFormationView();
		}
	}

	private void RefreshMainFormationView()
	{
		if (formData != null)
		{
			ui.textFormId.text = APIUIFormation.GetFormIdText(formData.formId);
			ui.textFormName.text = APIUIFormation.GetFormNameText(formData.formName, formData.formId);
			ui.fightPower.text = formData.fightPower.ToString();
			bool flag = formData.formId == Singleton<FormationModule>.Instance.defaultFormId;
			ui.btn_SetDefaultForm.SetActive(!flag);
			ui.defaultEnabling.SetActive(flag);
			forms.RefillCells(FormationConst.MaxMemberCount, -1);
		}
	}

	private void OnFormCellRefresh(UIN_FormationSoulCell item, int index)
	{
		int pos = Singleton<FormationModule>.Instance.FormIndex2Pos(index);
		FormationHeroData formationHeroData = formData.GetFormationHeroData(pos);
		item.Show(formationHeroData, (UIN_FormationSoulCell.ShowMode)_showMode.Value, index);
	}

	private void OnClickEdit()
	{
		OpenUI<UIFormationEditName>(UIFormationEditName.CreateUIData(indexSelectedTab));
	}

	private void OnClickSetDefaultForm()
	{
		if (formData.GetRegularCount() <= 0)
		{
			NoticeModule.ShowNoticeNoCall(20020);
		}
		else
		{
			SendSetDefaultFrom(formData.formId).Forget();
		}
	}

	private async UniTaskVoid SendSetDefaultFrom(int formId)
	{
		if ((await FormationModule.NetCore.CS_setDefault(formId)).IsSuccess)
		{
			RefreshStartFromTab();
			MsgDispatcher.Broadcast(MsgEventType.FormationDefaultChanged);
		}
	}

	private void OnClickToggle3DModel(bool isOn)
	{
		if (isOn)
		{
			OnSwitchModelViewMode(UIN_FormationSoulCell.ShowMode.Type3D);
		}
	}

	private void OnClickToggle2DModel(bool isOn)
	{
		if (isOn)
		{
			OnSwitchModelViewMode(UIN_FormationSoulCell.ShowMode.Type2D);
		}
	}

	private void OnSwitchModelViewMode(UIN_FormationSoulCell.ShowMode mode)
	{
		_showMode.Value = (int)mode;
		forms.RefillCells(FormationConst.MaxMemberCount, -1);
	}

	private void OnFormationChanged(FormationData formationData)
	{
		if (formData != null && formData.formId == formationData.formId)
		{
			RefreshMainFormationView();
		}
	}

	private void OnHeroChanged(int heroCid)
	{
		foreach (KeyValuePair<int, FormationHeroData> hero in formData.heroes)
		{
			hero.Deconstruct(out var _, out var value);
			if (value.cid == heroCid)
			{
				RefreshMainFormationView();
				break;
			}
		}
	}

	private void OnClickBtnQuickPick()
	{
		UD_FormationQuickPick uData = UD_FormationQuickPick.Create(formData);
		OpenUI<UIFormationQuickPick>(uData);
	}
}
