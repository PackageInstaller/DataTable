using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class AllDeadSingleProgressPanelProxy
{
	private MonoWatchingTheBattlePanelController monoData;

	private CanvasGroup mCanvasGroup;

	private World mWorld;

	private float mStartTime;

	private float mTotalTime;

	private float mTotalTimeInterval;

	private bool mOpened;

	public bool Opened => mOpened;

	public void Init(MonoWatchingTheBattlePanelController _monoData)
	{
		monoData = _monoData;
		mCanvasGroup = monoData.transSingleCountDownPanel.GetComponent<CanvasGroup>();
		SetActive(_bool: false);
		mOpened = false;
	}

	public void Open(AllDeadTimeChangeInfo _openParam)
	{
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		SetActive(_bool: true);
		InitData(_openParam);
		InitShow();
		mOpened = true;
	}

	public void Close()
	{
		if (mOpened)
		{
			mOpened = false;
			SetActive(_bool: false);
			mWorld = null;
		}
	}

	public void Clear()
	{
		Close();
		monoData = null;
		mCanvasGroup = null;
	}

	private void SetActive(bool _bool)
	{
		if (!(null == mCanvasGroup))
		{
			if (_bool)
			{
				mCanvasGroup.alpha = 1f;
				mCanvasGroup.blocksRaycasts = true;
				mCanvasGroup.interactable = true;
			}
			else
			{
				mCanvasGroup.alpha = 0f;
				mCanvasGroup.blocksRaycasts = false;
				mCanvasGroup.interactable = false;
			}
		}
	}

	private void InitData(AllDeadTimeChangeInfo _openParam)
	{
		mStartTime = _openParam.StartTime;
		mTotalTime = GameConfigManager.GetCurModeConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld()).AllDeadWaitTime;
		if (mTotalTime <= 0f)
		{
			mTotalTime = 1f;
		}
		mTotalTimeInterval = 1f / mTotalTime;
	}

	private void InitShow()
	{
		LocalizationManager.Instance.TryGetLanguage(18085uL, out var _);
		monoData.txtProgressDesc2.SetText(18085uL);
		UpdateSliderProgress();
	}

	public void OnUpdate()
	{
		if (mOpened)
		{
			UpdateSliderProgress();
		}
	}

	private void UpdateSliderProgress()
	{
		float num = mWorld.CommandFrameTime - mStartTime;
		float value = math.clamp((mTotalTime - num) * mTotalTimeInterval, 0f, 1f);
		monoData.sliderProgressAllDead2.value = value;
	}
}
