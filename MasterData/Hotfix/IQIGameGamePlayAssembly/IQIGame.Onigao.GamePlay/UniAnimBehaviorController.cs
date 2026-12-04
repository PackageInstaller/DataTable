using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimBehaviorController : MonoBehaviour, IUIPausable
{
	public GameObject textBG;

	public RectTransform dragRoot;

	public List<RectTransform> touchRegions;

	public ExText text;

	public ParticleSystemRenderer[] effectRenderers;

	public RectTransform bgTrans;

	private UniAnim _uniAnim;

	public bool IsVisualPaused { get; private set; }

	public void SetUniAnim(UniAnim uniAnim)
	{
		_uniAnim = uniAnim;
	}

	public void SetTimelineAlpha(float alpha)
	{
		_uniAnim?.SetTimelineAlpha(alpha);
	}

	public virtual void Pause()
	{
		_uniAnim?.Pause();
	}

	public virtual void Resume()
	{
		_uniAnim?.Resume();
	}

	internal void ApplyPauseFromUniAnim()
	{
		if (!IsVisualPaused)
		{
			IsVisualPaused = true;
			OnPause();
		}
	}

	internal void ApplyResumeFromUniAnim()
	{
		if (IsVisualPaused)
		{
			OnResume();
			IsVisualPaused = false;
		}
	}

	protected virtual void OnPause()
	{
	}

	protected virtual void OnResume()
	{
	}
}
