using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[Serializable]
public class UIStateDesc
{
	public string StateName;

	public int StateColorSetIndex = -1;

	public List<GameObject> SetToShowGameObjectList = new List<GameObject>();

	public List<TweenMain> TweenAnimationList = new List<TweenMain>();

	public List<UIStateShadowColorDesc> ShadowColorDescList = new List<UIStateShadowColorDesc>();

	public List<UIStateGradientColorDesc> GradientDescList = new List<UIStateGradientColorDesc>();

	public string m_enterStateSound;

	public bool m_soundAutoStop = true;

	[HideInInspector]
	private bool m_isTweenFinished;

	[HideInInspector]
	private bool m_isAnimationFinished;

	[HideInInspector]
	public Action m_eventFinished;

	[HideInInspector]
	public bool AnimationFinished
	{
		get
		{
			return m_isAnimationFinished;
		}
		set
		{
			if (m_isAnimationFinished != value)
			{
				m_isAnimationFinished = value;
				if (m_eventFinished != null && m_isAnimationFinished && m_isTweenFinished)
				{
					m_eventFinished();
				}
			}
		}
	}

	[HideInInspector]
	public bool TweenFinished
	{
		get
		{
			return m_isTweenFinished;
		}
		set
		{
			if (m_isTweenFinished != value)
			{
				m_isTweenFinished = value;
				if (m_eventFinished != null && m_isAnimationFinished && m_isTweenFinished)
				{
					m_eventFinished();
				}
			}
		}
	}
}
