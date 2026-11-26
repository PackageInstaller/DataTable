using System;
using DataSizeUnits;
using Lens.Framework;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class VersionUpdateUI : MonoBehaviour
{
	private enum VersionUpdatePhase
	{
		None,
		CheckingUpdatePhase,
		DownloadPhase,
		ImportPhase
	}

	public Image bgImage;

	public TextMeshProUGUI checkProgressText;

	public TextMeshProUGUI progressText;

	public TextMeshProUGUI updateText;

	public Text appVersionText;

	public Text assetVersionText;

	public TextMeshProUGUI statusText;

	public TextMeshProUGUI downloadSpeedText;

	public TextMeshProUGUI downloadSizeText;

	public TextMeshProUGUI backgroundDownloadText;

	public Slider progressSlider;

	private const string FILE_PATH = "UI/StaticPages/updatableBuiltInLangString.csv";

	private bool m_inDownloadPhase;

	private const string ANIM_DONE = "anim_updateprogress_done";

	private const string ANIM_SHOW = "anim_updateprogress_show";

	private VersionUpdatePhase m_versionUpdatePhase = VersionUpdatePhase.CheckingUpdatePhase;

	public GameObject mainUi;

	public GameObject sdkLoggingUi;

	public Button sdkLoginButton;

	public GameObject speedLayoutObj;

	public Animation animProgress;

	public GameObject downloadTip;

	public CompilerCell compilerCell;

	private Action _loginOkCallback;

	private long m_downloadInfoUpdateInterval = 1L;

	private float m_downloadInfoUpdateTimer = 1f;

	private long m_downloadingDataSize;

	private long m_totalDownloadedSize;

	private long m_totalImportedSize;

	private long m_totalSize;

	private long m_downloadSpeed;

	private long m_downloadedDataSize;

	private float m_checkingUpdateProgress;

	private bool m_isShaderWarmUping;

	private bool? m_resVerifyPrevCheckProgressTextActive;

	private bool? m_resVerifyPrevStatusTextActive;

	private bool m_resourceVerifyProgressUiActive;

	public string AppVersion;

	public string AssetVersion;

	public static VersionUpdateUI Current { get; private set; }

	public float CheckingUpdateProgress
	{
		set
		{
			m_checkingUpdateProgress = value;
		}
	}

	private void Awake()
	{
		Current = this;
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<TextAsset>("UI/StaticPages/updatableBuiltInLangString.csv");
		if (assetHandle.Status == EOperationStatus.Succeed)
		{
			BuiltInLangStringUtility.Initialize(assetHandle.GetAssetObject<TextAsset>().text);
		}
		assetHandle?.Release();
		if (progressSlider != null)
		{
			progressSlider.minValue = 0f;
			progressSlider.maxValue = 1f;
		}
		bgImage.gameObject.SetActive(value: true);
		progressSlider.gameObject.SetActive(value: false);
		if (backgroundDownloadText != null)
		{
			backgroundDownloadText.gameObject.SetActive(value: false);
		}
	}

	private void Start()
	{
		if (appVersionText != null)
		{
			appVersionText.text = AppVersion;
		}
		if (assetVersionText != null)
		{
			assetVersionText.text = AssetVersion;
		}
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("initializing");
		}
		if (!m_resourceVerifyProgressUiActive)
		{
			ResetDownloadView();
		}
		m_versionUpdatePhase = VersionUpdatePhase.CheckingUpdatePhase;
		sdkLoginButton.onClick.AddListener(LoginBtnOnClick);
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		if (Current == this)
		{
			Current = null;
		}
	}

	private void Update()
	{
		switch (m_versionUpdatePhase)
		{
		case VersionUpdatePhase.CheckingUpdatePhase:
			UpdateChecking();
			break;
		case VersionUpdatePhase.DownloadPhase:
			UpdateDownloading();
			break;
		case VersionUpdatePhase.ImportPhase:
			UpdateImporting();
			break;
		}
	}

	private void ResetStatusView()
	{
		if (statusText != null && !m_isShaderWarmUping)
		{
			statusText.text = "";
		}
	}

	private void ResetDownloadView()
	{
		ResetDownloadText();
		if (progressSlider != null)
		{
			animProgress.Stop();
			animProgress.Play("anim_updateprogress_done");
			progressSlider.gameObject.SetActive(value: false);
			progressSlider.value = 0f;
		}
	}

	private void ResetDownloadText()
	{
		if ((bool)downloadSpeedText)
		{
			downloadSpeedText.text = "";
		}
		if ((bool)downloadSizeText)
		{
			downloadSizeText.text = "";
		}
		if ((bool)progressText)
		{
			progressText.text = "";
		}
		if (updateText != null && !m_resourceVerifyProgressUiActive)
		{
			updateText.text = "";
		}
		if ((bool)checkProgressText)
		{
			checkProgressText.text = "";
		}
		if (backgroundDownloadText != null)
		{
			backgroundDownloadText.text = "";
		}
	}

	private void UpdateChecking()
	{
		if (checkProgressText != null)
		{
			checkProgressText.text = $"（{m_checkingUpdateProgress * 100f:F2}%）";
		}
	}

	private void UpdateDownloading()
	{
		float num = (float)m_totalDownloadedSize * 1f / (float)m_totalSize;
		if (progressSlider != null)
		{
			if (!progressSlider.gameObject.activeSelf)
			{
				progressSlider.gameObject.SetActive(value: true);
			}
			progressSlider.value = num;
			progressText.text = $"{num * 100f:F2}%";
		}
		if (m_downloadInfoUpdateTimer < (float)m_downloadInfoUpdateInterval)
		{
			m_downloadInfoUpdateTimer += Time.deltaTime;
			return;
		}
		m_downloadInfoUpdateTimer = 0f;
		m_downloadSpeed = (m_totalDownloadedSize - m_downloadedDataSize) / m_downloadInfoUpdateInterval;
		if (m_downloadSpeed < 0)
		{
			m_downloadSpeed = 0L;
		}
		m_downloadedDataSize = m_totalDownloadedSize;
		if (downloadSpeedText != null)
		{
			DataSize dataSize = new DataSize(m_downloadSpeed).Normalize();
			downloadSpeedText.text = dataSize.CustomToString() + "/s";
		}
		if (downloadSizeText != null)
		{
			DataSize dataSize2 = new DataSize(m_downloadedDataSize).Normalize();
			DataSize dataSize3 = new DataSize(m_totalSize).Normalize();
			downloadSizeText.text = "(" + dataSize2.CustomToString() + "/" + dataSize3.CustomToString() + ")";
		}
	}

	private void UpdateImporting()
	{
		float num = ((m_totalSize == 0L) ? 1f : ((float)m_totalImportedSize * 1f / (float)m_totalSize));
		if (progressSlider != null)
		{
			if (!progressSlider.gameObject.activeSelf)
			{
				progressSlider.gameObject.SetActive(value: true);
			}
			progressSlider.value = num;
			progressText.text = ((num >= 1f) ? $"{num * 100f}%" : $"{num * 100f:F2}%");
		}
	}

	public void OnCheckUpdateStart()
	{
		m_versionUpdatePhase = VersionUpdatePhase.CheckingUpdatePhase;
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("requesting_info");
		}
		if (backgroundDownloadText != null)
		{
			backgroundDownloadText.text = "";
		}
	}

	public void OnDownloadStart(long totalSize)
	{
		ResetDownloadView();
		ResetStatusView();
		m_totalDownloadedSize = 0L;
		m_totalSize = totalSize;
		m_downloadInfoUpdateTimer = 1f;
		m_versionUpdatePhase = VersionUpdatePhase.DownloadPhase;
		if (updateText != null)
		{
			string key = (m_isShaderWarmUping ? "shader_loading" : "downloading");
			updateText.text = BuiltInLangStringUtility.Get(key);
		}
		if (backgroundDownloadText != null)
		{
			backgroundDownloadText.text = (m_isShaderWarmUping ? "" : BuiltInLangStringUtility.Get("download_ui_1001"));
		}
	}

	public void OnImportStart(long totalSize, string content)
	{
		ResetDownloadView();
		ResetStatusView();
		m_totalImportedSize = 0L;
		m_totalSize = totalSize;
		m_downloadInfoUpdateTimer = 1f;
		m_versionUpdatePhase = VersionUpdatePhase.ImportPhase;
		if (updateText != null)
		{
			updateText.text = content;
		}
	}

	public void ImportSizeChange(long size)
	{
		m_totalImportedSize = size;
	}

	public void DownloadSizeChange(long size)
	{
		m_totalDownloadedSize = size;
	}

	public void OnDownloadEnd()
	{
		m_versionUpdatePhase = VersionUpdatePhase.None;
		ResetDownloadView();
	}

	public void OnUpdateComplete()
	{
		ResetDownloadView();
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("entering_game");
		}
	}

	public void OnClearUnusedCache()
	{
		ResetDownloadView();
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("clear_unused_assets");
		}
	}

	public void OnInitializeStart()
	{
		ResetDownloadView();
		m_versionUpdatePhase = VersionUpdatePhase.CheckingUpdatePhase;
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("initializing");
		}
	}

	public void OnCheckVersionStart()
	{
		ResetDownloadView();
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("requesting_info");
		}
	}

	public void OnLoadManifestStart()
	{
		ResetDownloadView();
		m_versionUpdatePhase = VersionUpdatePhase.CheckingUpdatePhase;
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("checking_update");
		}
	}

	public void OnCompareAssetsStart()
	{
		ResetDownloadView();
		if (statusText != null)
		{
			statusText.text = BuiltInLangStringUtility.Get("compare_assets");
		}
	}

	public void OnPackageDownload()
	{
		ResetDownloadView();
		if (statusText != null)
		{
			statusText.text = "";
		}
	}

	public void OnCheckingStop()
	{
		ResetDownloadView();
		ResetStatusView();
		m_versionUpdatePhase = VersionUpdatePhase.None;
		m_checkingUpdateProgress = 0f;
	}

	public void OnLoadManifestEnd()
	{
		ResetDownloadView();
		ResetStatusView();
		m_versionUpdatePhase = VersionUpdatePhase.None;
		m_checkingUpdateProgress = 0f;
	}

	public void OnBeginSdkLogin()
	{
		mainUi.SetActive(value: false);
		sdkLoginButton.gameObject.SetActive(value: false);
		OpenMask();
	}

	public void OnSdkLoginOk()
	{
		mainUi.SetActive(value: true);
		sdkLoginButton.gameObject.SetActive(value: false);
		CloseMask();
	}

	public void SetLoginOkCallback(Action loginOkCallback = null)
	{
		_loginOkCallback = loginOkCallback;
	}

	public void OnSdkLoginNotOk()
	{
		mainUi.SetActive(value: false);
		sdkLoginButton.gameObject.SetActive(value: true);
		CloseMask();
	}

	public void OpenMask()
	{
		sdkLoggingUi.SetActive(value: true);
	}

	public void CloseMask()
	{
		sdkLoggingUi.SetActive(value: false);
	}

	public void CompilerCellShow(bool isStart)
	{
		compilerCell?.gameObject.SetActive(isStart);
		compilerCell?.SetCompilerState(isStart);
	}

	public void UpdateCompilerShaderTips(bool isStart)
	{
		speedLayoutObj?.SetActive(!isStart);
		m_isShaderWarmUping = isStart;
		if (!isStart)
		{
			ResetDownloadView();
			ResetStatusView();
			return;
		}
		string text = "";
		text = ((Application.platform != RuntimePlatform.IPhonePlayer) ? BuiltInLangStringUtility.Get("shader_waiting_defult_tips") : BuiltInLangStringUtility.Get("shader_waiting_ios_tips"));
		if (backgroundDownloadText != null)
		{
			backgroundDownloadText.text = "";
		}
		if (statusText != null)
		{
			statusText.text = text;
		}
		if (updateText != null)
		{
			updateText.text = BuiltInLangStringUtility.Get("shader_loading");
		}
	}

	private void LoginBtnOnClick()
	{
		OnBeginSdkLogin();
		MJSDKManager.Login((MJSDKData param) =>
		{
			if (param.code == 0)
			{
				OnSdkLoginOk();
				_loginOkCallback?.Invoke();
			}
			else
			{
				OnSdkLoginNotOk();
			}
		});
	}

	public void BeginResourceVerifyProgressUI(string statusMessage = null)
	{
		m_resourceVerifyProgressUiActive = true;
		ResetStatusView();
		if (checkProgressText != null)
		{
			m_resVerifyPrevCheckProgressTextActive = checkProgressText.gameObject.activeSelf;
			checkProgressText.gameObject.SetActive(value: false);
		}
		else
		{
			m_resVerifyPrevCheckProgressTextActive = null;
		}
		if (statusText != null)
		{
			m_resVerifyPrevStatusTextActive = statusText.gameObject.activeSelf;
			statusText.gameObject.SetActive(value: false);
		}
		else
		{
			m_resVerifyPrevStatusTextActive = null;
		}
		speedLayoutObj?.SetActive(value: false);
		if (downloadTip != null)
		{
			downloadTip.SetActive(value: false);
		}
		if (updateText != null)
		{
			string text = BuiltInLangStringUtility.Get("local_assets_checking");
			updateText.text = text ?? string.Empty;
			updateText.gameObject.SetActive(value: true);
		}
		if (sdkLoginButton != null)
		{
			sdkLoginButton.gameObject.SetActive(value: false);
		}
		ApplyResourceVerifyProgressUI(0f);
	}

	public void ApplyResourceVerifyProgressUI(float progress01)
	{
		progress01 = Mathf.Clamp01(progress01);
		if (progressSlider != null)
		{
			if (!progressSlider.gameObject.activeSelf)
			{
				progressSlider.gameObject.SetActive(value: true);
				if (animProgress != null)
				{
					animProgress.Stop();
					animProgress.Play("anim_updateprogress_show");
				}
			}
			progressSlider.minValue = 0f;
			progressSlider.maxValue = 1f;
			progressSlider.value = progress01;
		}
		if (checkProgressText != null && checkProgressText.gameObject.activeSelf)
		{
			checkProgressText.text = $"{progress01 * 100f:F2}%";
		}
		if (progressText != null)
		{
			progressText.text = $"{progress01 * 100f:F2}%";
		}
	}

	public void EndResourceVerifyProgressUI()
	{
		m_resourceVerifyProgressUiActive = false;
		ResetDownloadView();
		if (sdkLoginButton != null)
		{
			sdkLoginButton.gameObject.SetActive(value: true);
		}
		CloseMask();
		speedLayoutObj?.SetActive(value: true);
		downloadTip?.SetActive(value: true);
		if (checkProgressText != null && m_resVerifyPrevCheckProgressTextActive.HasValue)
		{
			checkProgressText.gameObject.SetActive(m_resVerifyPrevCheckProgressTextActive.Value);
			m_resVerifyPrevCheckProgressTextActive = null;
		}
		if (statusText != null && m_resVerifyPrevStatusTextActive.HasValue)
		{
			statusText.gameObject.SetActive(m_resVerifyPrevStatusTextActive.Value);
			m_resVerifyPrevStatusTextActive = null;
		}
	}
}
