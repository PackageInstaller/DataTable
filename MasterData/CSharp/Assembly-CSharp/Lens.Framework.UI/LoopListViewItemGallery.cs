using UnityEngine;

namespace Lens.Framework.UI;

public class LoopListViewItemGallery : MonoBehaviour
{
	[SerializeField]
	private Transform m_ContentRoot;

	[SerializeField]
	private CanvasGroup m_ContentCanvasGroup;

	public Vector3 initPos;

	public Transform ContentRoot => m_ContentRoot;

	public CanvasGroup ContentCanvasGroup => m_ContentCanvasGroup;

	private void Awake()
	{
		if (ContentRoot != null)
		{
			initPos = ContentRoot.transform.localPosition;
		}
	}
}
