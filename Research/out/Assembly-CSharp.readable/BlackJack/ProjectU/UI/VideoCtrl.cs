using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using CriMana;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class VideoCtrl : UIControllerBase
{
	public CommonUtility.VideoFileCheck mVideoCk = new CommonUtility.VideoFileCheck();

	private bool bPlayStart;

	private Action OnEnd;

	public bool AutoFitScreenRatio;

	public bool CanSkip = true;

	public float VideoRatio = 2.3529413f;

	private float fLogTimer = 1f;

	private bool m_needUpdateRatio;

	private bool m_showExitAni;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./VideoImage", AutoBindAttribute.InitState.NotInit, false)]
	public CriManaMovieControllerForUI m_video;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_FadeImg;

	public void Start()
	{
		FitScreen();
	}

	public void StartPlayVideo(ConfigDataCutInVideo p1, Action p2, bool p3 = true)
	{
		gameObject.SetActiveSafely(p2: true);
		OnEnd = p2;
		bPlayStart = false;
		m_uiStateCtrl.SetToUIStateExtra("Show");
		m_FadeImg.SetActiveSafely(p2: true);
		m_showExitAni = p3;
		StartCoroutine(PlayVideoCoroutine(p1));
	}

	public void OnEnable()
	{
	}

	private void FitScreen()
	{
		if (AutoFitScreenRatio)
		{
			RectTransform obj = transform as RectTransform;
			int num = (int)obj.rect.width;
			int num2 = (int)obj.rect.height;
			float num3 = (float)num / (float)num2;
			RectTransform rectTransform = m_video.transform as RectTransform;
			if (num3 > VideoRatio)
			{
				int num4 = (int)((float)num2 * VideoRatio);
				int num5 = num - num4;
				rectTransform.sizeDelta = new Vector2(-(num5 >> 1), 0f);
			}
			else if (num3 < VideoRatio)
			{
				int num6 = (int)((float)num / VideoRatio);
				int num7 = num2 - num6;
				rectTransform.sizeDelta = new Vector2(0f, -num7);
			}
			else
			{
				rectTransform.sizeDelta = Vector2.zero;
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		StopAllCoroutines();
		if (PDSDK.Instance != null)
		{
			PDSDK.Instance.EventSingleFileDownloadSuccess -= OnFileGetSuccess;
		}
		if (null != m_video && m_video.player != null && m_video.player.status != Player.Status.Stop)
		{
			m_video.Stop();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Clear();
	}

	public void OnFileGetSuccess(string p1, int p2)
	{
		Debug.Log("OnFileGetSuccess:" + p1 + "_" + p2);
		if (p1 == mVideoCk.FileNameCheck)
		{
			mVideoCk.iRet = p2;
		}
	}

	public IEnumerator PlayVideoCoroutine(ConfigDataCutInVideo p1)
	{
		Debug.LogWarning("PlayVideoCoroutine");
		if (m_video == null)
		{
			yield break;
		}
		if (m_video.player.status != Player.Status.Stop)
		{
			m_video.Stop();
			yield return 1;
		}
		while (m_video.player.status == Player.Status.StopProcessing)
		{
			yield return 1;
		}
		string videoFilePath = CommonUtility.GetVideoFilePath(p1.VideoAfter);
		AudioPlayUtility.PlaySoundIndependently(p1.AudioAfter);
		AudioPlayUtility.PlaySoundIndependently("NonWwiseVideoBegin");
		if (p1.ID == 1)
		{
			Singleton<SDKProxy>.Instance.Event(162);
		}
		else if (p1.ID == 2)
		{
			Singleton<SDKProxy>.Instance.Event(172);
		}
		Debug.LogWarning("SetVideoFile:" + videoFilePath);
		CommonUtility.ConfigureVideoPlayback(m_video);
		m_video.player.SetFile(null, videoFilePath);
		m_video.Play();
		Debug.LogWarning("SetVideoFileEnd:" + m_video.player.status);
		bPlayStart = true;
		if (CanSkip && CommonUITask.Instance != null && CommonUITask.Instance.m_mainCtrl != null)
		{
			CommonUITask.Instance.m_mainCtrl.m_goCommonSkip.SetActiveSafely(p2: true);
			if (CommonUITask.Instance.m_mainCtrl.m_btnSkip != null)
			{
				CommonUITask.Instance.m_mainCtrl.m_btnSkip.onClick.RemoveAllListeners();
				CommonUITask.Instance.m_mainCtrl.m_btnSkip.onClick.AddListener(OnSkip);
			}
		}
		m_needUpdateRatio = true;
		AutoFitScreenRatioByMovieDisplay();
	}

	private void Update()
	{
		if (!bPlayStart)
		{
			return;
		}
		if (m_video == null)
		{
			EndPlay();
			return;
		}
		if (fLogTimer < 0f)
		{
			Debug.LogWarning("VideoUpdate:" + m_video.player.status);
			fLogTimer = 2f;
		}
		else
		{
			fLogTimer -= Time.deltaTime;
		}
		if (m_video.player.status == Player.Status.Error || m_video.player.status == Player.Status.PlayEnd)
		{
			EndPlay();
		}
		else
		{
			AutoFitScreenRatioByMovieDisplay();
		}
	}

	private void EndPlay()
	{
		bPlayStart = false;
		Debug.LogWarning("EndPlay:" + m_video.player.status);
		AudioPlayUtility.PlaySoundIndependently("NonWwiseVideoStop");
		if (m_showExitAni)
		{
			m_uiStateCtrl.SetToUIStateExtra("Hide", p2: false, p3: true, OnStateFinished);
		}
		else
		{
			OnStateFinished(p1: true);
		}
		if (CanSkip && CommonUITask.Instance != null && CommonUITask.Instance.m_mainCtrl != null)
		{
			CommonUITask.Instance.m_mainCtrl.m_goCommonSkip.SetActiveSafely(p2: false);
			if (CommonUITask.Instance.m_mainCtrl.m_btnSkip != null)
			{
				CommonUITask.Instance.m_mainCtrl.m_btnSkip.onClick.RemoveListener(OnSkip);
			}
		}
	}

	private void OnStateFinished(bool p1)
	{
		gameObject.SetActiveSafely(p2: false);
		if (null != m_video && m_video.player != null && m_video.player.status != Player.Status.Stop)
		{
			m_video.Stop();
		}
		if (OnEnd != null)
		{
			OnEnd();
		}
		OnEnd = null;
	}

	private void OnDisable()
	{
		if (bPlayStart)
		{
			EndPlay();
		}
	}

	public void OnSkip()
	{
		EndPlay();
	}

	public void TryEnd()
	{
		if (bPlayStart)
		{
			EndPlay();
		}
	}

	private void AutoFitScreenRatioByMovieDisplay()
	{
		if (!m_needUpdateRatio || m_video == null || m_video.player == null || !bPlayStart)
		{
			return;
		}
		MovieInfo movieInfo = m_video.player.movieInfo;
		if (movieInfo != null)
		{
			m_needUpdateRatio = false;
			if (movieInfo.dispHeight != 0)
			{
				VideoRatio = (float)movieInfo.dispWidth / (float)movieInfo.dispHeight;
				FitScreen();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
