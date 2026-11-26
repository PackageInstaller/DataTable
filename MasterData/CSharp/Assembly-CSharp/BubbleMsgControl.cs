using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.HUD2;
using UnityEngine;

[Serializable]
public sealed class BubbleMsgControl : IClass, IHUDAttachmentControl
{
	private BubbleMsgMono m_Mono;

	public HUDAttachmentElement m_Element { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnAttach()
	{
		m_Mono = m_Element?.m_Instance?.GetComponent<BubbleMsgMono>();
		if (m_Mono == null)
		{
			Debug.LogError(string.Format("[{0}] Missing {1}. Element:{2}", "BubbleMsgControl", "BubbleMsgMono", m_Element));
			m_Element?.RequestRecycle();
		}
		else
		{
			m_Mono.m_Element = m_Element;
			m_Mono.OnAttach();
		}
	}

	public bool IsVisible()
	{
		if (!(m_Mono == null))
		{
			return m_Mono.IsVisible();
		}
		return true;
	}

	public void Configure(string _text, string _backgroundPath, string _iconPath, float _duration)
	{
		m_Mono?.Configure(_text, _backgroundPath, _iconPath, _duration);
	}

	public void Tick(float _deltaTime)
	{
		m_Mono?.Tick(_deltaTime);
	}

	public void OnDetach()
	{
		if (m_Mono != null)
		{
			m_Mono.OnDetach();
			m_Mono.m_Element = null;
		}
	}

	public void OnReset()
	{
		OnDetach();
		m_Mono = null;
	}
}
