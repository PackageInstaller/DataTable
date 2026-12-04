using CSnap.Core;
using CustomGamePlay.MessageService;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class VotingHudPanelController : LobbyBasePanelController
{
	private MonoVotingHudPanelController monoData;

	private World currentWorld;

	private IMessageSystem messageService;

	private int index;

	private bool startCutDown;

	private float cutDownTime = 30f;

	private const float cutDownTimeConst = 30f;

	private bool startCutDownSlider;

	private float cutDownSliderTime = 12f;

	private const float cutDownSliderTimeConst = 12f;

	private uint lastPoiId;

	private float time = 1f;

	private HudState _hudState = HudState.PlayerDead | HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (currentWorld != null)
		{
			messageService = currentWorld.GetService<IMessageSystem>("MessageService");
			if (messageService != null)
			{
				messageService.AddListenerCB(40004u, ResetVoted);
			}
		}
		monoData.connectVoting.GetComponent<CanvasGroup>().alpha = 0f;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (messageService != null)
		{
			messageService.RemoveListenerCB(40004u, ResetVoted);
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected new virtual void Reset()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		_ = startCutDown;
		if (startCutDownSlider)
		{
			if (monoData.contentModule.gameObject.activeSelf)
			{
				monoData.contentModule.gameObject.SetActive(value: false);
			}
			cutDownSliderTime -= currentWorld.CurrentFrameCommandFrameInterval;
			monoData.sliderCutDownTime.value = cutDownSliderTime / 12f;
			if (cutDownSliderTime <= 0f)
			{
				HidAndResetVotingHud();
				startCutDownSlider = false;
			}
		}
		SetVotingHudPanelControllerPosition();
	}

	private void SetVotingHudPanelControllerPosition()
	{
		if ((object)monoData != null)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ChoosePoiLevelPanelController"))
			{
				monoData.connectVoting.transform.localPosition = new Vector3(monoData.connectVoting.transform.localPosition.x, -450f, monoData.connectVoting.transform.localPosition.z);
			}
			else if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MissionDescribePanelController"))
			{
				monoData.connectVoting.transform.localPosition = new Vector3(monoData.connectVoting.transform.localPosition.x, -30f, monoData.connectVoting.transform.localPosition.z);
			}
			else
			{
				monoData.connectVoting.transform.localPosition = new Vector3(monoData.connectVoting.transform.localPosition.x, 150f, monoData.connectVoting.transform.localPosition.z);
			}
		}
	}

	private void ResetVoted()
	{
		Invoke("HidAndResetVotingHud", 1f);
	}

	private void HidAndResetVotingHud()
	{
		messageService.DoBroadCast(6505u);
		monoData.connectVoting.GetComponent<CanvasGroup>().alpha = 0f;
		monoData.toggleConfirmed.GetComponent<UIToggleEx>().toggle.enabled = true;
		monoData.toggleConfirmed.GetComponent<UIToggleEx>().toggle.isOn = false;
		if (!monoData.contentModule.gameObject.activeSelf)
		{
			monoData.contentModule.gameObject.SetActive(value: true);
		}
		foreach (RectTransform item in monoData.listModule.listItem)
		{
			item.GetComponentInChildren<Image>().color = Color.white;
		}
		index = 0;
	}

	private void OnToggleConfirmed(bool isOn)
	{
		if (isOn)
		{
			monoData.toggleConfirmed.GetComponent<UIToggleEx>().toggle.enabled = false;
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
			monoData = GetComponent<MonoVotingHudPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleConfirmed.GetComponent<UIToggleEx>().onValueChanged.AddListener(OnToggleConfirmed);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleConfirmed.GetComponent<UIToggleEx>().onValueChanged.AddListener(OnToggleConfirmed);
	}
}
