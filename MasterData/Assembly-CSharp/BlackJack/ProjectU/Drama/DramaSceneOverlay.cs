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
		bool result = false;
		Vector3  = new Vector3(0.5f, 0.5f, 0.5f);
		if (TryGet("color", ref ))
		{
			mDestColor = new Color(.x, .y, .z);
			result = true;
		}
		base.ParseData();
		return result;
	}

	protected override void OnTick(float _1)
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
		mSequence.Append(DOTween.To(() => mCurrentColor, (Color color) =>
		{
			mCurrentColor = color;
		}, mDestColor, mfFadeStartTime).SetEase(Ease.OutCubic)).AppendInterval(mfFadeDurationTime).Append(DOTween.To(() => mCurrentColor, (Color color) =>
		{
			mCurrentColor = color;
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
