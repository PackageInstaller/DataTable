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

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "mode")
		{
			p2 = miFadeType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "duration":
			p2 = mfFadeDurationTime;
			return true;
		case "start":
			p2 = mfFadeStartTime;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "mode")
		{
			miFadeType = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "duration":
			mfFadeDurationTime = p2;
			break;
		case "start":
			mfFadeStartTime = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	public override bool SetDataFromActionProcess(ActionProcess p1)
	{
		ActionProcessCameraFade actionProcessCameraFade = (ActionProcessCameraFade)p1;
		Set("start", actionProcessCameraFade.m_start);
		Set("duration", actionProcessCameraFade.m_duration);
		Set("mode", actionProcessCameraFade.m_mode);
		return base.SetDataFromActionProcess(p1);
	}

	protected override void OnStart()
	{
		mFadeImg = Object.FindObjectOfType<Image>();
		mFadeImg.gameObject.SetActiveSafely(p2: false);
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

	private void Fade(E_FadeType p1)
	{
		mFadeImg.gameObject.SetActiveSafely(p2: true);
		switch (p1)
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
		mFadeImg.gameObject.SetActiveSafely(p2: false);
		mbCheckEnd = true;
	}
}
