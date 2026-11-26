using System;
using Lens.Framework;
using Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public class TimerControl : IClass, IHUDAttachmentControl
{
	[SerializeField]
	[Readonly]
	private Counter m_Counter;

	public HUDAttachmentElement m_Element { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public TimerControl SetDuration(float duration)
	{
		m_Counter.Set(duration);
		return this;
	}

	public void Tick(float _deltaTime)
	{
		if (m_Counter.TickTrigger(_deltaTime))
		{
			this.RequestRecycle();
		}
	}

	public void OnDetach()
	{
		m_Counter.Set(0f);
	}

	public void OnReset()
	{
		OnDetach();
	}
}
