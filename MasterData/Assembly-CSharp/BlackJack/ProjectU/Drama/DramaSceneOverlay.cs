using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSceneOverlay : DramaBase
{
	private Color mDestColor;

	private Sequence mSequence;

	private float mfFadeStartTime = 0.3f;

	private float mfFadeDurationTime = 1f;

	private Color mCurrentColor;

	private static readonly string msShaderProperty = "_SceneColor";

	private static int miShaderHash = 0;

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
		bool result = false;
		Vector3 p = new Vector3(0.5f, 0.5f, 0.5f);
		if (TryGet("color", ref p))
		{
			mDestColor = new Color(p.x, p.y, p.z);
			result = true;
		}
		base.ParseData();
		return result;
	}

	protected override void OnTick(float p1)
	{
		SetColorGlobalReverse();
	}

	protected override void OnStart()
	{
		if (miShaderHash == 0)
		{
			miShaderHash = Shader.PropertyToID(msShaderProperty);
		}
		Fade();
		base.OnStart();
	}

	public override void Stop()
	{
		if (!mbCheckEnd && mSequence != null && mSequence.IsActive())
		{
			mSequence.Kill();
			mCurrentColor = Color.white;
			SetColorGlobalReverse();
		}
		base.Stop();
	}

	private void Fade()
	{
		mCurrentColor = Color.white;
		if (mSequence != null)
		{
			mSequence.Kill();
		}
		mSequence = DOTween.Sequence();
		mSequence.Append(DOTween.To(() => mCurrentColor, (Color p1) =>
		{
			mCurrentColor = p1;
		}, mDestColor, mfFadeStartTime).SetEase(Ease.OutCubic)).AppendInterval(mfFadeDurationTime).Append(DOTween.To(() => mCurrentColor, (Color p1) =>
		{
			mCurrentColor = p1;
		}, Color.white, mfFadeStartTime).SetUpdate(isIndependentUpdate: true).SetEase(Ease.InCubic))
			.OnComplete(OnSequenceEnd);
	}

	private void OnSequenceEnd()
	{
		mCurrentColor = Color.white;
		SetColorGlobalReverse();
		mbCheckEnd = true;
	}

	private void SetColorGlobalReverse()
	{
		Shader.SetGlobalColor(miShaderHash, Color.white - mCurrentColor);
	}
}
