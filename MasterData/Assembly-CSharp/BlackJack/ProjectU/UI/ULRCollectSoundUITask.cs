using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectSoundUITask(string p1) : UITask(typeof(ULRCollectSoundUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode
	}

	private static string ParamKey_InitBoxId = "InitBoxId";

	private ULRCollectSoundUIController m_mainCtrl;

	private ULRCollectSoundDiscListUIController m_discListCtrl;

	private ULRCollectSoundVoiceListUIController m_voiceListCtrl;

	private int m_selectedBoxId;

	private int m_playingVoiceId;

	private uint m_akPlayingId;

	private bool m_isPlaying;

	private float m_playTime;

	private float m_totalTime;

	private const string m_discListMode = "DiscListMode";

	private const string m_VoiceListMode = "VoiceListMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectSoundUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionDiscUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectSoundUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectSoundUIController"),
			m_ctrlName = "ULRCollectSoundUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectSoundUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectSoundDiscListUIController"),
			m_ctrlName = "ULRCollectSoundDiscListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectSoundUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectSoundVoiceListUIController"),
			m_ctrlName = "ULRCollectSoundVoiceListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_ULRCollectSound, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ULRCollectSound);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ULRSound, p1))
		{
			result = false;
		}
		return result;
	}

	public static ULRCollectSoundUITask StartUITask(int p1, UIIntent p2)
	{
		if (!IsOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(ULRCollectSoundUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_InitBoxId, p1);
		ULRCollectSoundUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as ULRCollectSoundUITask;
		if (obj == null)
		{
			Debug.LogError("start ULRCollectSoundUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		PlayVoice(0);
	}

	protected override void OnStop()
	{
		PlayVoice(0);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
		}
		if (m_discListCtrl != null)
		{
			m_discListCtrl.EventOnBoxItemClick -= OnBoxItemClick;
			m_discListCtrl.EventOnBoxItemSelect -= OnBoxItemSelect;
		}
		if (m_voiceListCtrl != null)
		{
			m_voiceListCtrl.SetButtonClickListener("m_preVoiceButton", null);
			m_voiceListCtrl.SetButtonClickListener("m_nextVoidButton", null);
			m_voiceListCtrl.SetButtonClickListener("m_discListButton", null);
			m_voiceListCtrl.SetButtonClickListener("m_processButton", null);
			m_voiceListCtrl.SetButtonClickListener("m_pauseOrResumeButton", null);
			m_voiceListCtrl.EventOnVoiceItemClick -= OnVoiceItemClick;
			m_voiceListCtrl.EventOnSeekTo -= OnVoiceSeekTo;
			m_voiceListCtrl.EventOnVoicePlayEnd -= OnVoiceEnd;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectSoundUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_discListCtrl = m_uiCtrlArray[1] as ULRCollectSoundDiscListUIController;
		}
		if (m_discListCtrl != null)
		{
			m_discListCtrl.EventOnBoxItemClick += OnBoxItemClick;
			m_discListCtrl.EventOnBoxItemSelect += OnBoxItemSelect;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_voiceListCtrl = m_uiCtrlArray[2] as ULRCollectSoundVoiceListUIController;
		}
		if (m_voiceListCtrl != null)
		{
			m_voiceListCtrl.SetButtonClickListener("m_preVoiceButton", OnPlayPreVoice);
			m_voiceListCtrl.SetButtonClickListener("m_nextVoidButton", OnPlayNextVoice);
			m_voiceListCtrl.SetButtonClickListener("m_discListButton", OnDiscListButtonClick);
			m_voiceListCtrl.SetButtonClickListener("m_processButton", OnVoiceProcessButtonClick);
			m_voiceListCtrl.SetButtonClickListener("m_pauseOrResumeButton", OnVoiceProcessButtonClick);
			m_voiceListCtrl.EventOnVoiceItemClick += OnVoiceItemClick;
			m_voiceListCtrl.EventOnSeekTo += OnVoiceSeekTo;
			m_voiceListCtrl.EventOnVoicePlayEnd += OnVoiceEnd;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_currMode = "DiscListMode";
			m_playingVoiceId = 0;
			m_akPlayingId = 0u;
			if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_selectedBoxId) == null)
			{
				m_selectedBoxId = ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo().First().Key;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ResetCdRot();
		}
		switch (m_currMode)
		{
		case "DiscListMode":
			m_discListCtrl.UpdatePanel(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode), m_selectedBoxId);
			break;
		case "VoiceListMode":
			m_voiceListCtrl.UpdatePanel(m_selectedBoxId);
			PlayVoice(0);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetModeSwitchUIProcess(m_currMode == "DiscListMode"));
		if (m_currMode == "DiscListMode")
		{
			ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_selectedBoxId);
			if (configDataULRBoxInfo != null)
			{
				PlayVoice(configDataULRBoxInfo.PreviewCDId);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnBackButtonClick");
		PlayVoice(0);
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ULRCollectSound);
	}

	private void OnBoxItemSelect(int p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnBoxItemSelect");
		if (m_currMode == "VoiceListMode" || m_selectedBoxId == p1)
		{
			return;
		}
		m_selectedBoxId = p1;
		if (new List<ULRBoxInfo>(GameStaticVar.gamePlayer._0024FED()).Find((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == p1) == null)
		{
			PlayVoice(0);
			return;
		}
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1);
		if (configDataULRBoxInfo != null)
		{
			m_mainCtrl.ResetCdRot();
			PlayVoice(configDataULRBoxInfo.PreviewCDId, p2: true);
		}
	}

	private void OnBoxItemClick(int p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnBoxItemClick");
		if (!(m_currMode == "VoiceListMode"))
		{
			if (m_selectedBoxId != p1)
			{
				m_discListCtrl.SetBoxItemCenter(p1);
				return;
			}
			if (new List<ULRBoxInfo>(GameStaticVar.gamePlayer._0024FED()).Find((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == p1) == null)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ULRSoundDiscLockTip);
				return;
			}
			m_currMode = "VoiceListMode";
			m_selectedBoxId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
	}

	private void OnVoiceItemClick(int p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnVoiceItemClick");
		PlayVoice(p1);
	}

	private void PlayVoice(int p1, bool p2 = false)
	{
		Debug.Log("ULRCollectSoundUITask.OnPlayVoice");
		if (m_playingVoiceId == p1 && p1 != 0 && !p2)
		{
			return;
		}
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_selectedBoxId);
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(p1);
		if (p1 == 0 || configDataULRBoxInfo == null || !configDataULRBoxInfo.CDContents.Contains(p1) || configDataULRBoxCDVoiceInfo == null)
		{
			StopVoice();
			m_isPlaying = false;
			m_akPlayingId = 0u;
			m_playingVoiceId = 0;
			m_playTime = 0f;
			m_totalTime = 0f;
			if (m_voiceListCtrl != null && m_currMode == "VoiceListMode")
			{
				m_voiceListCtrl.OnVoicePlay(0, 0f);
				m_voiceListCtrl.LockProcessBar(p1: true);
			}
			return;
		}
		m_isPlaying = true;
		m_playingVoiceId = p1;
		m_playTime = 0f;
		m_totalTime = UIRCollectSoundUtils.GetVoiceLength(p1);
		configDataULRBoxInfo.CDContents.IndexOf(m_playingVoiceId);
		StopVoice();
		m_akPlayingId = AudioManager4Wwise.Instance.PlayVoice(configDataULRBoxCDVoiceInfo.VoiceAsset, null, null, 0);
		if (m_voiceListCtrl != null && m_currMode == "VoiceListMode")
		{
			m_voiceListCtrl.OnVoicePlay(m_playingVoiceId, m_totalTime);
			m_voiceListCtrl.LockProcessBar(p1: false);
		}
		m_mainCtrl.OnPlayVoice(m_selectedBoxId);
	}

	private void StopVoice()
	{
		AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Stop, m_akPlayingId, 200);
		if (State == TaskState.Running)
		{
			AkSoundEngine.StopPlayingID(m_akPlayingId);
		}
	}

	private void OnVoiceEnd()
	{
		Debug.Log("ULRCollectSoundUITask.OnVoiceEnd");
		m_isPlaying = false;
		if (m_currMode == "VoiceListMode")
		{
			OnPlayNextVoice();
		}
		else
		{
			PlayVoice(m_playingVoiceId, p2: true);
		}
	}

	private void OnPlayNextVoice(UIControllerBase p1 = null)
	{
		Debug.Log("ULRCollectSoundUITask.OnPlayNextVoice");
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_selectedBoxId);
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_playingVoiceId);
		if (configDataULRBoxInfo == null || !configDataULRBoxInfo.CDContents.Contains(m_playingVoiceId) || configDataULRBoxCDVoiceInfo == null)
		{
			PlayVoice(0);
			return;
		}
		int num = configDataULRBoxInfo.CDContents.IndexOf(m_playingVoiceId);
		int p2 = (configDataULRBoxInfo.CDContents.IsIndexValid(num + 1) ? configDataULRBoxInfo.CDContents.get_Item(num + 1) : 0);
		PlayVoice(p2);
	}

	private void OnPlayPreVoice(UIControllerBase p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnPlayPreVoice");
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_selectedBoxId);
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_playingVoiceId);
		if (configDataULRBoxInfo == null || !configDataULRBoxInfo.CDContents.Contains(m_playingVoiceId) || configDataULRBoxCDVoiceInfo == null)
		{
			PlayVoice(0);
			return;
		}
		int num = configDataULRBoxInfo.CDContents.IndexOf(m_playingVoiceId);
		int p2 = (configDataULRBoxInfo.CDContents.IsIndexValid(num - 1) ? configDataULRBoxInfo.CDContents.get_Item(num - 1) : 0);
		PlayVoice(p2);
	}

	private void OnVoiceProcessButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnVoiceProcessButtonClick");
		if (m_playingVoiceId != 0 && m_akPlayingId != 0 && m_voiceListCtrl != null)
		{
			if (m_isPlaying)
			{
				AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Pause, m_akPlayingId, 200);
				m_isPlaying = false;
				return;
			}
			ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_playingVoiceId);
			m_akPlayingId = AudioManager4Wwise.Instance.PlayVoice(configDataULRBoxCDVoiceInfo.VoiceAsset, null, null, 0);
			OnVoiceSeekTo(m_playTime);
			m_isPlaying = true;
		}
	}

	private void OnVoiceSeekTo(float p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnVoiceSeekTo");
		if (m_playingVoiceId != 0 && m_akPlayingId != 0)
		{
			m_playTime = p1;
			AkSoundEngine.SeekOnEvent(ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_playingVoiceId).VoiceAsset, null, (int)(p1 * 1000f), in_bSeekToNearestMarker: false, m_akPlayingId);
			if (m_voiceListCtrl != null && m_currMode == "VoiceListMode")
			{
				m_voiceListCtrl.OnVoiceSeekTo(p1);
			}
		}
	}

	private void OnDiscListButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectSoundUITask.OnDiscListButtonClick");
		if (!(m_currMode == "DiscListMode"))
		{
			m_currMode = "DiscListMode";
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running)
		{
			if (m_isPlaying)
			{
				m_playTime += Time.unscaledDeltaTime;
			}
			if (m_mainCtrl != null)
			{
				m_mainCtrl.OnTick(m_isPlaying);
			}
			if (m_voiceListCtrl != null && m_currMode == "VoiceListMode")
			{
				m_voiceListCtrl.OnTick(m_isPlaying, m_playTime);
			}
			if (m_isPlaying && m_playTime >= m_totalTime)
			{
				OnVoiceEnd();
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_selectedBoxId = uIIntentCustom.GetStructParam<int>(ParamKey_InitBoxId);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
