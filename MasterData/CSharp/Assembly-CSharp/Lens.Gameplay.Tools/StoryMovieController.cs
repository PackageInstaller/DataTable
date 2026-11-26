using System;
using CriWare;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools;

public class StoryMovieController : MonoBehaviour
{
	public CriManaMovieControllerForUI movieCtrl;

	public Image bg;

	[NonSerialized]
	private object m_CurrentOwner;

	public bool TryGetAspect(out float aspect)
	{
		aspect = 0f;
		RectTransform rectTransform = ((movieCtrl != null) ? (movieCtrl.transform as RectTransform) : null);
		if (rectTransform == null)
		{
			return false;
		}
		Rect rect = rectTransform.rect;
		if (rect.width <= 0f || rect.height <= 0f)
		{
			return false;
		}
		aspect = rect.width / rect.height;
		return true;
	}

	public bool IsOwner(object owner)
	{
		return m_CurrentOwner == owner;
	}

	public void Acquire(object owner)
	{
		m_CurrentOwner = owner;
	}

	public void Release(object owner)
	{
		if (m_CurrentOwner == owner)
		{
			m_CurrentOwner = null;
		}
	}
}
