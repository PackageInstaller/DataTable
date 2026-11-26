using System;
using UnityEngine;

namespace Lens.Framework.UI;

public class LRendererGroupChildChangeNotifier : MonoBehaviour
{
	public LRendererGroupSoftMask target;

	[SerializeField]
	private LScrollRect m_ScrollRect;

	[SerializeField]
	private LScrollView m_ScrollView;

	[SerializeField]
	private bool m_AutoGenerateCell;

	private void OnEnable()
	{
		if (m_ScrollRect != null)
		{
			LScrollRect scrollRect = m_ScrollRect;
			scrollRect.cellOnInstantiateDelegate = (Action<LTableViewCell>)Delegate.Combine(scrollRect.cellOnInstantiateDelegate, new Action<LTableViewCell>(OnCellInstantiated));
			m_ScrollRect.onValueChanged.AddListener(OnScrollValueChanged);
		}
		if (m_ScrollView != null)
		{
			m_ScrollView.onValueChanged.AddListener(OnScrollValueChanged);
		}
	}

	private void OnDisable()
	{
		if (m_ScrollRect != null)
		{
			LScrollRect scrollRect = m_ScrollRect;
			scrollRect.cellOnInstantiateDelegate = (Action<LTableViewCell>)Delegate.Remove(scrollRect.cellOnInstantiateDelegate, new Action<LTableViewCell>(OnCellInstantiated));
			m_ScrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
		}
		if (m_ScrollView != null)
		{
			m_ScrollView.onValueChanged.RemoveListener(OnScrollValueChanged);
		}
	}

	private void OnCellInstantiated(LTableViewCell cell)
	{
		if (target != null)
		{
			target.SetRenderersDirty();
		}
	}

	private void OnScrollValueChanged(Vector2 position)
	{
		if (target != null)
		{
			target.SetRenderersDirty();
		}
	}

	private void LateUpdate()
	{
		if (m_AutoGenerateCell)
		{
			target.SetRenderersDirty();
		}
	}
}
