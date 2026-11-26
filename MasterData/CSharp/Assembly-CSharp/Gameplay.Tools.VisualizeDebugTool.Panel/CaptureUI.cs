using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using Lens.Tools.RuntimeDebug.Systems;
using RefLibs.AVProMovieCapture.Runtime.Scripts.Utility;
using RenderHeads.Media.AVProMovieCapture;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CaptureUI : BaseCaptureUI
{
	[SerializeField]
	private LDropDown dropDownButton;

	[SerializeField]
	private LDropDown captureDropDownButton;

	[SerializeField]
	private LButton addItemButton;

	[SerializeField]
	private LButton delItemButton;

	[SerializeField]
	private LButton captureUIButton;

	[SerializeField]
	private LText captureUIButtonText;

	[SerializeField]
	private LButton captureButton;

	[SerializeField]
	private LText captureButtonText;

	[SerializeField]
	private LImage captureButtonBlack;

	[SerializeField]
	private LButton browseButton;

	[SerializeField]
	private LButton viewButton;

	[SerializeField]
	private LToggle hiddenUIToggle;

	[SerializeField]
	private LToggle forceShowUIToggle;

	[SerializeField]
	private LToggle hiddenDamageTextToggle;

	[SerializeField]
	private LToggle closeBgmToggle;

	[SerializeField]
	private LToggle closeFxSoundToggle;

	[SerializeField]
	private LToggle closeVoiceToggle;

	[SerializeField]
	private LButton cancelCaptureButton;

	[SerializeField]
	private LButton pauseCaptureButton;

	[SerializeField]
	private LButton freshButton;

	[SerializeField]
	private LText pauseCaptureText;

	[SerializeField]
	private GameObject capturePrefab;

	[SerializeField]
	private Transform captureItemRoot;

	[SerializeField]
	private LDropDown cameraTagDropdown;

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private LText stateText;

	[SerializeField]
	private LRawImage showTexture;

	[SerializeField]
	private MovieCapturePanel mainCapturePanel;

	[SerializeField]
	private Capture m_capture;

	private List<Dropdown.OptionData> listOptions = new List<Dropdown.OptionData>();

	private List<Capture> m_captures = new List<Capture>();

	private bool screenHideUI = true;

	private bool forceShowUI = true;

	private bool hideDamageText;

	private bool init = true;

	private int captureModeType;

	private GameObject close;

	private GameObject pageFps;

	private GameObject task_hud;

	private GameObject page_shortcut_guidePc;

	private GameObject uiRoot;

	private Dictionary<Transform, bool> needShowNodes = new Dictionary<Transform, bool>(64);

	private bool testHide;

	private void Start()
	{
		captureUIButton.onClick.AddListener(OnCaptureUIButtonClick);
		captureButton.onClick.AddListener(OnCaptureButtonClick);
		browseButton.onClick.AddListener(OnBrowseButtonClick);
		viewButton.onClick.AddListener(OnViewButtonClick);
		cancelCaptureButton.onClick.AddListener(OnCancelCaptureClick);
		pauseCaptureButton.onClick.AddListener(OnPauseCaptureClick);
		freshButton.onClick.AddListener(OnFreshButtonClick);
		addItemButton.onClick.AddListener(OnAddItemButtonClick);
		delItemButton.onClick.AddListener(OnDelItemButtonClick);
		cameraTagDropdown.onValueChanged.AddListener(OnCameraTagValueChanged);
		closeBgmToggle.onValueChanged.AddListener(CloseBgmToggle);
		closeFxSoundToggle.onValueChanged.AddListener(CloseFxSoundToggle);
		closeVoiceToggle.onValueChanged.AddListener(CloseVoiceToggle);
		showTexture.enabled = false;
		dropDownButton.options.Clear();
		listOptions.Clear();
		listOptions.Add(new Dropdown.OptionData("相机录制"));
		listOptions.Add(new Dropdown.OptionData("屏幕录制"));
		dropDownButton.AddOptions(listOptions);
		dropDownButton.onValueChanged.AddListener(OnDropdownValueChanged);
		dropDownButton.value = 0;
		listOptions.Clear();
		captureDropDownButton.options.Clear();
		captureDropDownButton.onValueChanged.AddListener(OnCaptureDropdownValueChanged);
		hiddenUIToggle.onValueChanged.AddListener(OnHiddenUIToggle);
		hiddenUIToggle.isOn = true;
		forceShowUIToggle.onValueChanged.AddListener(OnForceShowUIToggle);
		forceShowUIToggle.isOn = true;
		hiddenDamageTextToggle.onValueChanged.AddListener(OnHiddenDamageTextToggle);
		OnAddItemButtonClick();
		UIDataInit();
	}

	private void UIDataInit()
	{
		if ((bool)m_capture)
		{
			CaptureUtility.captureUISetData = CaptureSaveUtility.LoadData(typeof(CaptureUISetData), CaptureUtility.KeyName) as CaptureUISetData;
			closeBgmToggle.isOn = CaptureUtility.captureUISetData.closeBgmToggle;
			CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 0, closeBgmToggle.isOn);
			closeFxSoundToggle.isOn = CaptureUtility.captureUISetData.closeFxSoundToggle;
			CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 1, closeFxSoundToggle.isOn);
			closeVoiceToggle.isOn = CaptureUtility.captureUISetData.closeVoiceToggle;
			CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 2, closeVoiceToggle.isOn);
		}
	}

	private void SaveUIData()
	{
		if ((bool)m_capture)
		{
			CaptureSaveUtility.SaveData(CaptureUtility.captureUISetData, CaptureUtility.KeyName);
		}
	}

	private void CloseBgmToggle(bool close)
	{
		CaptureUtility.captureUISetData.closeBgmToggle = close;
		SaveUIData();
		CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 0, close);
	}

	private void CloseFxSoundToggle(bool close)
	{
		CaptureUtility.captureUISetData.closeFxSoundToggle = close;
		SaveUIData();
		CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 1, close);
	}

	private void CloseVoiceToggle(bool close)
	{
		CaptureUtility.captureUISetData.closeVoiceToggle = close;
		SaveUIData();
		CaptureUtility.AudioSourceControl(AudioCaptureSource.Wwise, 2, close);
	}

	private void OnHiddenUIToggle(bool hide)
	{
		if (!(m_capture == null))
		{
			screenHideUI = hide;
		}
	}

	private void OnForceShowUIToggle(bool force)
	{
		if (!(m_capture == null))
		{
			forceShowUI = force;
		}
	}

	private void OnHiddenDamageTextToggle(bool hide)
	{
		if (!(m_capture == null))
		{
			hideDamageText = hide;
		}
	}

	public void ScreenHideUI(bool hide)
	{
		if (m_captures.Count == 0)
		{
			return;
		}
		if (hideDamageText)
		{
			(UIManager.GetBlock<DamageTextBlock>() as DamageTextBlock)?.SetRenderState(!hide);
		}
		if (!screenHideUI)
		{
			return;
		}
		VisualizeDebugSystem.GetDebugSystemPanel().GetComponent<CanvasGroup>().alpha = ((!hide) ? 1 : 0);
		VisualizeDebugSystem.GetDebugSystemPanel().GetComponent<CanvasGroup>().blocksRaycasts = !hide;
		VisualizeDebugSystem.GetDebugSystemPanel().dragMenu.GetComponent<Canvas>().enabled = !hide;
		mainCapturePanel.GetComponent<CanvasGroup>().alpha = ((!hide) ? 1 : 0);
		mainCapturePanel.transform.localScale = (hide ? Vector3.zero : Vector3.one);
		Canvas canvas = RuntimeDebugSystem.UIHandler?.GetComponent<Canvas>();
		if (canvas != null)
		{
			canvas.enabled = !hide;
		}
		close = (close ? close : GameObject.Find("close (1)"));
		pageFps = (pageFps ? pageFps : GameObject.Find("pageFps"));
		task_hud = (task_hud ? task_hud : GameObject.Find("module_left_task_hud"));
		page_shortcut_guidePc = (page_shortcut_guidePc ? page_shortcut_guidePc : GameObject.Find("pageShortcutGuidePc"));
		close?.SetActive(!hide);
		pageFps?.SetActive(!hide);
		GroupAlphaSet(task_hud?.transform, !hide);
		GroupAlphaSet(page_shortcut_guidePc?.transform, !hide);
		if (captureModeType == 0)
		{
			uiRoot = (uiRoot ? uiRoot : GameObject.Find("[UI Root]"));
			if (forceShowUI)
			{
				FindAllParentNode("stackEffect", !hide);
			}
			else
			{
				uiRoot.SetActive(!hide);
			}
			(UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock).head_root?.gameObject.SetActive(!hide);
		}
	}

	private void GroupAlphaSet(Transform t, bool active)
	{
		if (!t.IsNull())
		{
			CanvasGroup component = t.GetComponent<CanvasGroup>();
			if (!(component == null))
			{
				component.alpha = (active ? 1 : 0);
			}
		}
	}

	private void FindAllParentNode(string nodeName, bool show)
	{
		Transform transform = null;
		Transform[] componentsInChildren = uiRoot.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform2 in componentsInChildren)
		{
			if (transform == null && transform2.name == nodeName)
			{
				transform = transform2;
			}
			if (!needShowNodes.ContainsKey(transform2))
			{
				needShowNodes.Add(transform2, transform2.gameObject.activeSelf);
			}
			if (needShowNodes.TryGetValue(transform2, out var value))
			{
				transform2.gameObject.SetActive(value & show);
			}
		}
		if (show || transform == null)
		{
			return;
		}
		transform.gameObject.SetActive(value: true);
		FindAllParentNode(transform.transform);
		componentsInChildren = transform.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform3 in componentsInChildren)
		{
			if (needShowNodes.TryGetValue(transform3, out var value2))
			{
				transform3.gameObject.SetActive(value2);
			}
		}
	}

	private void FindAllParentNode(Transform node)
	{
		Transform parent = node.parent;
		if (!(parent == null) && parent.GetHashCode() != uiRoot.GetHashCode())
		{
			parent.gameObject.SetActive(value: true);
			FindAllParentNode(parent);
		}
	}

	private void OnCameraTagValueChanged(int value)
	{
		if (m_capture.captureUI.MovieCapture is CaptureFromCamera captureFromCamera)
		{
			captureFromCamera.CameraSelector.SelectTag = cameraTagDropdown.options.get_Item(value).text;
		}
	}

	private void OnDelItemButtonClick()
	{
		if ((bool)m_capture)
		{
			m_captures.Remove(m_capture);
			captureDropDownButton.options.Remove(m_capture.optionData);
			captureDropDownButton.RefreshShownValue();
		}
		if (m_captures.Count > 0)
		{
			captureDropDownButton.value = 0;
			OnCaptureDropdownValueChanged(0);
		}
	}

	private void OnAddItemButtonClick()
	{
		if (!init)
		{
			m_capture = Object.Instantiate(capturePrefab, captureItemRoot).GetComponent<Capture>();
		}
		init = false;
		int count = captureDropDownButton.options.Count;
		captureModeType = 0;
		m_capture.SetCaptureUI(0, rectTransform.rect.width);
		m_captures.Add(m_capture);
		m_capture.gameObject.SetActive(value: true);
		m_capture.optionData = new Dropdown.OptionData("录制通道_" + count);
		captureDropDownButton.options.Insert(0, m_capture.optionData);
		captureDropDownButton.RefreshShownValue();
		captureDropDownButton.value = 0;
		OnCaptureDropdownValueChanged(0);
		if (m_captures.Count == 1)
		{
			OnFreshButtonClick();
		}
	}

	private void OnCaptureDropdownValueChanged(int value)
	{
		if (m_captures.Count > value)
		{
			if ((bool)m_capture)
			{
				m_capture.ShowCapture(show: false);
			}
			m_capture = m_captures.get_Item(value);
			m_capture.ShowCapture(show: true);
			FreshCameraTagDropdown();
		}
	}

	private void OnFreshButtonClick()
	{
		if (!(m_capture.captureUI.MovieCapture is CaptureFromCamera captureFromCamera))
		{
			return;
		}
		captureFromCamera.CameraSelector.UpdateCameraCache(forceScanHiddenCameras: true);
		listOptions.Clear();
		Camera[] cameraCache = captureFromCamera.CameraSelector.CameraCache;
		foreach (Camera camera in cameraCache)
		{
			if (!camera.tag.Equals("Untagged"))
			{
				listOptions.Add(new Dropdown.OptionData(camera.tag));
			}
		}
		cameraTagDropdown.options.Clear();
		cameraTagDropdown.AddOptions(listOptions);
		cameraTagDropdown.RefreshShownValue();
		for (int j = 0; j < listOptions.Count; j++)
		{
			if (listOptions.get_Item(j).text.Equals(captureFromCamera.CameraSelector.SelectTag))
			{
				cameraTagDropdown.value = j;
				OnCameraTagValueChanged(j);
				return;
			}
		}
		cameraTagDropdown.value = 0;
		OnCameraTagValueChanged(0);
	}

	private void FreshCameraTagDropdown()
	{
		if (m_capture.captureUI.MovieCapture is CaptureFromCamera captureFromCamera)
		{
			cameraTagDropdown.gameObject.SetActive(value: true);
			cameraTagDropdown.captionText.text = captureFromCamera.CameraSelector.SelectTag;
		}
		else
		{
			cameraTagDropdown.gameObject.SetActive(value: false);
		}
	}

	private void OnDropdownValueChanged(int value)
	{
		captureModeType = value;
		m_capture.SetCaptureUI(0, rectTransform.rect.width);
		FreshCameraTagDropdown();
	}

	private void Update()
	{
		if (m_capture == null)
		{
			return;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.J))
		{
			OnCaptureButtonClick();
		}
		CaptureGUI captureUI = m_capture.captureUI;
		if (captureUI.MovieCapture.IsCapturing())
		{
			float num = (captureUI.MovieCapture.IsRealTime ? captureUI.MovieCapture.CaptureStats.TotalEncodedSeconds : ((float)(uint)Mathf.FloorToInt((float)captureUI.MovieCapture.CaptureStats.NumEncodedFrames / captureUI.MovieCapture.FrameRate)));
			float num2 = num / 60f;
			num %= 60f;
			float num3 = captureUI.MovieCapture.CaptureStats.NumEncodedFrames % (uint)captureUI.MovieCapture.FrameRate;
			stateText.text = $"时长{num2}：{num}.{num3}";
			if (!captureUI.ShowUI)
			{
				showTexture.enabled = true;
				Texture previewTexture = captureUI.MovieCapture.GetPreviewTexture();
				if (previewTexture != null)
				{
					float num4 = (float)previewTexture.width / (float)previewTexture.height;
					showTexture.texture = previewTexture;
					Vector2 sizeDelta = showTexture.rectTransform.sizeDelta;
					showTexture.rectTransform.sizeDelta = new Vector2(sizeDelta.x, sizeDelta.x / num4);
				}
			}
		}
		else
		{
			stateText.text = "";
			showTexture.enabled = false;
		}
		captureButtonText.text = (captureUI.MovieCapture.IsCapturing() ? "结束录制" : "开始录制");
		captureButtonBlack.color = (captureUI.MovieCapture.IsCapturing() ? Color.green : Color.white);
	}

	private void OnCaptureUIButtonClick()
	{
		m_capture.captureUI.ShowUI = !m_capture.captureUI.ShowUI;
		captureUIButtonText.text = (m_capture.captureUI.ShowUI ? "关闭录制设置" : "打开录制设置");
	}

	private void OnCaptureButtonClick()
	{
		if (m_capture.captureUI.MovieCapture.IsCapturing())
		{
			foreach (Capture capture in m_captures)
			{
				capture.captureUI.StopCapture();
			}
			ScreenHideUI(hide: false);
			Singleton<TimeManager>.Instance.SetUseCaptureTime(use: false);
			return;
		}
		foreach (Capture capture2 in m_captures)
		{
			capture2.captureUI.StartCapture();
		}
		ScreenHideUI(hide: true);
		Singleton<TimeManager>.Instance.SetUseCaptureTime(use: true);
	}

	private void OnBrowseButtonClick()
	{
		Utils.ShowInExplorer(CaptureBase.LastFileSaved);
	}

	private void OnViewButtonClick()
	{
		Utils.OpenInDefaultApp(CaptureBase.LastFileSaved);
	}

	private void OnCancelCaptureClick()
	{
		foreach (Capture capture in m_captures)
		{
			if (capture.captureUI.MovieCapture.IsCapturing())
			{
				capture.captureUI.CancelCapture();
			}
		}
	}

	private void OnPauseCaptureClick()
	{
		if (m_capture.captureUI.MovieCapture.IsPaused())
		{
			foreach (Capture capture in m_captures)
			{
				capture.captureUI.ResumeCapture();
			}
		}
		else
		{
			foreach (Capture capture2 in m_captures)
			{
				capture2.captureUI.PauseCapture();
			}
		}
		pauseCaptureText.text = (m_capture.captureUI.MovieCapture.IsPaused() ? "继续录制" : "停止录制");
	}

	public override void Open()
	{
		gameObject.SetActive(value: true);
	}

	public override void Close()
	{
		if ((bool)m_capture && (bool)m_capture.captureUI)
		{
			m_capture.captureUI.ShowUI = false;
		}
		gameObject.SetActive(value: false);
	}
}
