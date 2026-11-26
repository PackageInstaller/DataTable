using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Story;

internal sealed class QTEUiRootMount
{
	[NonSerialized]
	private Transform m_RawParent;

	[NonSerialized]
	private int m_RawSiblingIndex = -1;

	public void Reset()
	{
		m_RawParent = null;
		m_RawSiblingIndex = -1;
	}

	public void Capture(RectTransform qteRoot)
	{
		if (!(qteRoot == null))
		{
			m_RawParent = qteRoot.parent;
			m_RawSiblingIndex = qteRoot.GetSiblingIndex();
		}
	}

	public void MoveToUiRootForRuntime(RectTransform qteRoot)
	{
		if (!Application.isPlaying || qteRoot == null)
		{
			return;
		}
		Transform root = UIManager.root;
		if (!(root == null))
		{
			if (qteRoot.parent != root)
			{
				qteRoot.SetParent(root, worldPositionStays: false);
			}
			qteRoot.SetAsLastSibling();
			ConfigureQteCanvasForUiRoot(qteRoot);
		}
	}

	public void Restore(RectTransform qteRoot)
	{
		if (Application.isPlaying && !(qteRoot == null) && !(m_RawParent == null) && (bool)m_RawParent)
		{
			if (qteRoot.parent != m_RawParent)
			{
				qteRoot.SetParent(m_RawParent, worldPositionStays: false);
			}
			if (m_RawSiblingIndex >= 0)
			{
				qteRoot.SetSiblingIndex(Mathf.Min(m_RawSiblingIndex, m_RawParent.childCount - 1));
			}
		}
	}

	public void RestoreOrDestroyIfOwnerGone(RectTransform qteRoot)
	{
		if (Application.isPlaying && !(qteRoot == null))
		{
			if (m_RawParent == null || !m_RawParent)
			{
				UnityEngine.Object.Destroy(qteRoot.gameObject);
			}
			else
			{
				Restore(qteRoot);
			}
		}
	}

	private static void ConfigureQteCanvasForUiRoot(RectTransform qteRoot)
	{
		Canvas canvas = ((qteRoot != null) ? qteRoot.GetComponent<Canvas>() : null);
		if (!(canvas == null))
		{
			canvas.enabled = true;
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			if (CameraManager.uiCamera != null)
			{
				canvas.worldCamera = CameraManager.uiCamera;
			}
			canvas.overrideSorting = true;
		}
	}
}
