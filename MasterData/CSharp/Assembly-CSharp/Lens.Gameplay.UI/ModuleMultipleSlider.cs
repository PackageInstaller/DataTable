using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultipleSlider : UIModule
{
	private const string SLIDER = "slider";

	private LSlider m_slider;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_slider = bind.Get<RectTransform>("slider").GetComponent<LSlider>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
	}

	public void SetRatio(float ratio, Action playEnd)
	{
		m_slider.value = ratio;
		if (ratio >= 1f)
		{
			playEnd?.Invoke();
			playEnd = null;
		}
	}
}
