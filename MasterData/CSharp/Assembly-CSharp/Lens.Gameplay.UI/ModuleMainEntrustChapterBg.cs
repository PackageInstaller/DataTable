using System;
using System.Collections;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMainEntrustChapterBg : UIModule
{
	protected const string ANIMATION = "animation";

	protected Animation m_animation;

	private AnimationState m_state;

	private float m_length;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
	}

	public override void Created()
	{
		IEnumerator enumerator = m_animation.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				AnimationState state = (AnimationState)enumerator.Current;
				m_state = state;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		OnInit();
		if (!(m_state == null))
		{
			m_state.speed = 0f;
		}
	}

	public void SetProgress(float progress)
	{
		if (!(m_state == null))
		{
			float time = m_state.length * progress;
			m_state.time = time;
			m_animation.Play(m_state.name);
			OnProgressChanged(progress);
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnProgressChanged(float progress)
	{
	}
}
