using BlackJack.ProjectU.Common;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Drama;

public class DramaCameraFade : DramaBase
{
	public enum E_FadeType
	{
		E_BLACK,
		E_WHITE
	}

	private int miFadeType;

	private Image mFadeImg;

	private Camera mCamera;

	private Sequence mSequence;

	private float mfFadeStartTime = 0.3f;

	private float mfFadeDurationTime = 1f;

	private static readonly string msFadeRes = "";

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "mode")
		{
			_1 = miFadeType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "duration":
			_1 = mfFadeDurationTime;
			return true;
		case "start":
			_1 = mfFadeStartTime;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "mode")
		{
			miFadeType = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "duration":
			mfFadeDurationTime = _1;
			break;
		case "start":
			mfFadeStartTime = _1;
			break;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	public override bool SetDataFromActionProcess(ActionProcess _1)
	{
		ActionProcessCameraFade actionProcessCameraFade = (ActionProcessCameraFade)_1;
		Set("start", actionProcessCameraFade.m_start);
		Set("duration", actionProcessCameraFade.m_duration);
		Set("mode", actionProcessCameraFade.m_mode);
		return base.SetDataFromActionProcess(_1);
	}

	protected override void OnStart()
	{
		mFadeImg = Object.FindObjectOfType<Image>();
		mFadeImg.gameObject.SetActiveSafely(_1: false);
		Fade((E_FadeType)miFadeType);
		base.OnStart();
	}

	public override void Release()
	{
		if (mFadeImg != null)
		{
			Object.Destroy(mFadeImg);
		}
		base.Release();
	}

	public override void Stop()
	{
		if (!mbCheckEnd && mSequence != null && mSequence.IsActive())
		{
			mSequence.Kill();
		}
		base.Stop();
	}

	private void Fade(E_FadeType _1)
	{
		mFadeImg.gameObject.SetActiveSafely(_1: true);
		switch (_1)
		{
		case E_FadeType.E_BLACK:
			mFadeImg.color = new Color(0f, 0f, 0f, 0f);
			break;
		case E_FadeType.E_WHITE:
			mFadeImg.color = new Color(1f, 1f, 1f, 0f);
			break;
		}
		if (mSequence != null)
		{
			mSequence.Kill();
		}
		mSequence = DOTween.Sequence();
		mSequence.Append(mFadeImg.DOFade(1f, mfFadeStartTime).SetEase(Ease.OutCubic)).AppendInterval(mfFadeDurationTime).Append(mFadeImg.DOFade(0f, mfFadeStartTime).SetEase(Ease.InCubic))
			.OnComplete(OnSequenceEnd);
	}

	private void OnSequenceEnd()
	{
		mFadeImg.gameObject.SetActiveSafely(_1: false);
		mbCheckEnd = true;
	}
}
