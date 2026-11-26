using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DataSizeUnits;
using Lens.Framework.Core;
using Lens.Gameplay.PreDownload;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pagePreDownload")]
public class PagePreDownload : Page, IUpdateSystem, IEscSystem, IUISystem
{
	protected const string TXT_DOWNLOADING = "txt_downloading";

	protected const string TXT_DOWNLOAD_SIZE = "txt_downloadSize";

	protected const string BTN_PAUSE_DOWNLOAD = "btn_pauseDownload";

	protected const string SLIDER_PROGRESS = "slider_Progress";

	protected const string ACTIVE_PAUSE_DOWNLOAD = "active_pauseDownload";

	protected const string TXT_BTN_STOP = "txt_btnStop";

	protected const string BTN_CLOSE = "btn_close";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDownloading;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDownloadSize;

	protected LButtonBinderWrap<UnityAction> m_btnPauseDownload;

	protected LSliderBinderWrapFloat m_sliderProgress;

	protected GameObjectBinderWrapBool m_activePauseDownload;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnStop;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	private float m_progress;

	private float m_downloadInfoUpdateTimer = 1f;

	private long m_downloadInfoUpdateInterval = 1L;

	private long m_curPreDownloadBytes;

	private long m_lastPreDownloadBytes;

	private long m_totalSize;

	private long m_downloadSpeed;

	private bool m_isPageInit;

	private PreDownloadManager preDownloadManager => Singleton<PreDownloadManager>.Instance;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDownloading = new LTextMeshProUGUIBinderWrap<string>("txt_downloading", bind);
		m_txtDownloadSize = new LTextMeshProUGUIBinderWrap<string>("txt_downloadSize", bind);
		m_btnPauseDownload = new LButtonBinderWrap<UnityAction>("btn_pauseDownload", bind);
		m_sliderProgress = new LSliderBinderWrapFloat("slider_Progress", bind);
		m_activePauseDownload = new GameObjectBinderWrapBool("active_pauseDownload", bind);
		m_txtBtnStop = new LTextMeshProUGUIBinderWrap<string>("txt_btnStop", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		m_btnPauseDownload.Add = OnStopDownloadClick;
		m_btnClose.Add = OnStopDownloadClick;
		m_progress = 0f;
		m_sliderProgress.Value = 0f;
		m_txtBtnStop.Value = TDWordsTable.Get("ui_preload_notice_2");
		m_isPageInit = true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UpdateProgress();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnPauseDownload.Remove = OnStopDownloadClick;
		m_btnClose.Remove = OnStopDownloadClick;
	}

	public void OnUpdate(float time)
	{
		if (m_isPageInit)
		{
			UpdateProgress();
		}
	}

	public void OnEsc()
	{
	}

	private void UpdateProgress()
	{
		m_totalSize = preDownloadManager.GetPreDownloadSize();
		m_curPreDownloadBytes = preDownloadManager.GetCurPreDownloadBytes();
		m_progress = ((m_totalSize > 0) ? Mathf.Clamp01((float)m_curPreDownloadBytes * 1f / (float)m_totalSize) : 0f);
		m_sliderProgress.Value = m_progress;
		m_txtDownloading.Value = string.Format(TDWordsTable.Get("ui_preload_notice_1"), (m_progress * 100f).ToString("F2"));
		if (m_downloadInfoUpdateTimer < (float)m_downloadInfoUpdateInterval)
		{
			m_downloadInfoUpdateTimer += Time.deltaTime;
			return;
		}
		m_downloadInfoUpdateTimer = 0f;
		m_downloadSpeed = (m_curPreDownloadBytes - m_lastPreDownloadBytes) / m_downloadInfoUpdateInterval;
		if (m_downloadSpeed < 0)
		{
			m_downloadSpeed = 0L;
		}
		m_lastPreDownloadBytes = m_curPreDownloadBytes;
		DataSize dataSize = new DataSize(m_downloadSpeed).Normalize();
		DataSize dataSize2 = new DataSize(m_curPreDownloadBytes).Normalize();
		DataSize dataSize3 = new DataSize(m_totalSize).Normalize();
		m_txtDownloadSize.Value = dataSize.CustomToString() + "/s(" + dataSize2.CustomToString() + "/" + dataSize3.CustomToString() + ")";
	}

	private void OnStopDownloadClick()
	{
		preDownloadManager?.OnStopDownload();
	}
}
