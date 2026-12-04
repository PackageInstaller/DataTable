using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class WatchingRescuedPanelController : APanelController
{
	private const string ProgressOpenChestItemView = "ProgressOpenChestItemView";

	private const string ProgressRescuedItemView = "ProgressRescuedItemView";

	private const string ProgressTeleportItemView = "ProgressTeleportItemView";

	private MonoWatchingRescuedPanelController monoData;

	private WatchingRescuedPanelControllerData watchingRescuedPanelControllerData;

	private uint mEntityId;

	private string mText;

	private float mStartTime;

	private float mTotalTime;

	private float mSpeedChangeBeforeCross;

	private float mSpeed;

	private Color mFillColor;

	private EInteractHandleUIEnum mHandleType;

	private float _leftTime;

	private Dictionary<EInteractHandleUIEnum, ProgressBarItemView> m_dicProgressBar;

	private HudState _hudState = HudState.GameResultHideUI;

	private bool stateSet;

	protected override void OnOpen()
	{
		stateSet = false;
		m_dicProgressBar = CollectionPool<Dictionary<EInteractHandleUIEnum, ProgressBarItemView>, KeyValuePair<EInteractHandleUIEnum, ProgressBarItemView>>.Get();
		Signals.Get<InteractProgressSliderSignal>().AddListener(InitDataBySignal);
		Signals.Get<InteractProgressSliderHideSignal>().AddListener(HideSlider);
		Signals.Get<InteractProgressRefreshSpeedSignal>().AddListener(RefreshSpeed);
		watchingRescuedPanelControllerData = Data as WatchingRescuedPanelControllerData;
		mSpeedChangeBeforeCross = 0f;
		if (watchingRescuedPanelControllerData != null)
		{
			mEntityId = watchingRescuedPanelControllerData.EntityId;
			mText = watchingRescuedPanelControllerData.Text;
			mHandleType = watchingRescuedPanelControllerData.HandleType;
			mTotalTime = watchingRescuedPanelControllerData.TotalTime;
			mSpeed = watchingRescuedPanelControllerData.Speed;
			mFillColor = watchingRescuedPanelControllerData.FillColor;
			mStartTime = watchingRescuedPanelControllerData.AlreadyCrossTime;
			InitItemView(watchingRescuedPanelControllerData.HandleType);
			AddUpdate();
		}
		_leftTime = 0f;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.InteractHideUI, value: false);
		RemoveUpdate();
		Signals.Get<InteractProgressSliderSignal>().RemoveListener(InitDataBySignal);
		Signals.Get<InteractProgressSliderHideSignal>().RemoveListener(HideSlider);
		Signals.Get<InteractProgressRefreshSpeedSignal>().RemoveListener(RefreshSpeed);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (m_dicProgressBar == null)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			PoolService poolService = world.GetService<IService>("NewPoolService") as PoolService;
			foreach (KeyValuePair<EInteractHandleUIEnum, ProgressBarItemView> item in m_dicProgressBar)
			{
				poolService?.GetDefault().Release(item.Value.gameObject);
			}
		}
		CollectionPool<Dictionary<EInteractHandleUIEnum, ProgressBarItemView>, KeyValuePair<EInteractHandleUIEnum, ProgressBarItemView>>.Release(m_dicProgressBar);
		m_dicProgressBar = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		if (_leftTime >= 0f)
		{
			_leftTime = mTotalTime - mSpeedChangeBeforeCross - (world.CommandFrameTime - mStartTime) * mSpeed;
			if (m_dicProgressBar.TryGetValue(mHandleType, out var value))
			{
				if (!stateSet)
				{
					MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.InteractHideUI, value: true);
					stateSet = true;
				}
				UIUtils.SetActive(value.gameObject, flag: true);
				value.txt_dec.SetText(mText);
				value.img_fill.fillAmount = 1f - _leftTime / mTotalTime;
			}
		}
		else
		{
			HideSliderAction();
		}
	}

	private void HideSliderAction()
	{
		if (m_dicProgressBar.TryGetValue(mHandleType, out var value))
		{
			UIUtils.SetActive(value.gameObject, flag: false);
		}
		if (stateSet)
		{
			MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.InteractHideUI, value: false);
			stateSet = false;
		}
	}

	private void HideSlider()
	{
		HideSliderAction();
		RemoveUpdate();
	}

	private void InitItemView(EInteractHandleUIEnum type)
	{
		if (m_dicProgressBar == null || m_dicProgressBar.TryGetValue(type, out var value))
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			PoolService poolService = world.GetService<IService>("NewPoolService") as PoolService;
			switch (type)
			{
			case EInteractHandleUIEnum.MultiHandleProgress:
			case EInteractHandleUIEnum.MultiTriggerProgress:
				value = poolService.GetDefault().Spawn("ProgressOpenChestItemView", null).GetGameObject()?.GetComponent<ProgressBarItemView>();
				break;
			case EInteractHandleUIEnum.Teleport:
				value = poolService.GetDefault().Spawn("ProgressTeleportItemView", null).GetGameObject()?.GetComponent<ProgressBarItemView>();
				break;
			default:
				value = poolService.GetDefault().Spawn("ProgressRescuedItemView", null).GetGameObject()?.GetComponent<ProgressBarItemView>();
				break;
			}
			if (value != null)
			{
				value.transform.SetParent(monoData.content);
				value.transform.localPosition = Vector3.zero;
				value.transform.localEulerAngles = Vector3.zero;
				value.transform.localScale = Vector3.one;
				UIUtils.SetActive(value.gameObject, flag: false);
				m_dicProgressBar.set_Item(type, value);
			}
		}
	}

	public void InitDataBySignal(InteractProgressData data)
	{
		mEntityId = data.EntityId;
		mText = data.Text;
		mHandleType = data.HandleType;
		mTotalTime = data.TotalTime;
		mSpeed = data.Speed;
		mFillColor = data.FillColor;
		mStartTime = data.StartTime;
		mSpeedChangeBeforeCross = data.CurrentProgress;
		InitItemView(data.HandleType);
		AddUpdate();
		_leftTime = 0f;
	}

	public void RefreshSpeed(uint entityId, float speed)
	{
		if (entityId == mEntityId && LevelUtils.ChecKWorldValid(MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			mSpeed = speed;
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWatchingRescuedPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
