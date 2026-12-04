using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Main.Client;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

namespace CSnap.Client;

public class MiniMapPanelController : BattleBasePanelController
{
	[Header("FOV-点击ApplyFOVScale预览")]
	public float FieldOfViewScale = 1f;

	[Header("BlipScale-点击ApplyFOVScale预览")]
	public float MiniMapBlipScale = 1f;

	private RadarMapHandler _mapHandler;

	private MapStyle mMapStyle;

	private MonoMiniMapPanelController monoData;

	private uint _idMode;

	private EX_EarlyZUIUnit _exEarlyZuiUnit;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	[SerializeField]
	private float switchCd = 0.5f;

	private float clickCDTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
			OnShowImpl();
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
				service?.AddListenerCB(20001u, ShowBigMap);
				service?.AddListenerCB(20002u, SetBtnSettingState);
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		}
	}

	[ContextMenu("ApplyFOVScale")]
	public void ApplayFOVScale()
	{
		_mapHandler.SetFieldOfViewScale(FieldOfViewScale);
		_mapHandler.SetBlipScale(MiniMapBlipScale);
	}

	private void OnShowImpl()
	{
		if (mMapStyle == MapStyle.None)
		{
			mMapStyle = MapStyle.RadarSquare;
		}
		_mapHandler = new RadarMapHandler(mMapStyle, MiniMapBlipScale);
		_mapHandler.Init(monoData.transMask, monoData.transContainer, monoData.transElementContainer);
		_mapHandler.SetMiniMapToPortal(monoData.imgPoiLight.gameObject);
		_mapHandler.AddListeners();
		RefreshBtnSwitch();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
			SetEarlyZUI(active: false);
		}
		else
		{
			Show();
			SetEarlyZUI(active: true);
		}
	}

	protected override void OnClose()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB(20001u, ShowBigMap);
			service?.RemoveListenerCB(20002u, SetBtnSettingState);
		}
		_mapHandler?.RemoveListeners();
		_mapHandler?.Shutdown();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		_idMode = 0u;
		base.OnClose();
		SetEarlyZUI(active: false);
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (!BUIHide)
		{
			_mapHandler?.Update();
		}
	}

	public void ShowBigMap()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapShowPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("MiniMapPanelController");
	}

	public void SwitchMapStyle()
	{
		if (!(clickCDTime > Time.time))
		{
			clickCDTime = Time.time + switchCd;
			if (mMapStyle == MapStyle.MapMinimap)
			{
				mMapStyle = MapStyle.RadarSquare;
			}
			else
			{
				mMapStyle = MapStyle.MapMinimap;
			}
			_mapHandler?.ChangeMapstyle(mMapStyle, MiniMapBlipScale);
			_mapHandler?.Update();
			RefreshBtnSwitch();
		}
	}

	private void RefreshBtnSwitch()
	{
		UIUtils.SetActive(monoData.goSwitchBig, mMapStyle == MapStyle.MapMinimap);
		UIUtils.SetActive(monoData.goSwitchSmal, mMapStyle != MapStyle.MapMinimap);
	}

	public void SetBigMapState()
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MiniMapShowPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("MiniMapShowPanelController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapShowPanelController");
		}
	}

	public void SetBtnSettingState()
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingWindowController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
		}
	}

	private void OnClickBtnSetting()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
	}

	private void SetEarlyZUI(bool active)
	{
		if (null != _exEarlyZuiUnit)
		{
			_exEarlyZuiUnit.enabled = active;
		}
		else if (TryGetComponent<EX_EarlyZUIUnit>(out _exEarlyZuiUnit))
		{
			_exEarlyZuiUnit.enabled = active;
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		SetEarlyZUI(active: true);
	}

	protected override void OnHide()
	{
		base.OnHide();
		SetEarlyZUI(active: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoMiniMapPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRadar.onClick.AddListener(ShowBigMap);
		monoData.btnSwitch.onClick.AddListener(SwitchMapStyle);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRadar.onClick.RemoveListener(ShowBigMap);
		monoData.btnSwitch.onClick.RemoveListener(SwitchMapStyle);
	}
}
