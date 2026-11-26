using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Otaku;

public class BaseOtakuPlane : MonoBehaviour
{
	public GameObject showViewGo;

	public float length = 4f;

	public float width = 6f;

	public Color showViewColor = new Color(1f, 1f, 1f, 0.2f);

	protected bool m_showView;

	protected LImage viewImg;

	protected static Transform m_viewNode;

	public bool showView
	{
		get
		{
			return m_showView;
		}
		set
		{
			if (m_showView != value)
			{
				m_showView = value;
				DoShowView(m_showView);
			}
		}
	}

	public static Transform viewNode
	{
		get
		{
			if (!m_viewNode && !GameObject.Find("[Otaku-SurfaceView]"))
			{
				GameObject gameObject = new GameObject("[Otaku-SurfaceView]");
				gameObject.layer = 16;
				gameObject.AddComponent<Canvas>().worldCamera = Camera.main;
				m_viewNode = gameObject.transform;
			}
			return m_viewNode;
		}
	}

	protected void DoShowView(bool state)
	{
		if (state)
		{
			if (!viewImg)
			{
				viewImg = Object.Instantiate(showViewGo).GetComponent<LImage>();
			}
			viewImg.gameObject.transform.SetParent(viewNode);
			viewImg.gameObject.SetActive(value: true);
			RefreshShowView();
		}
		else if ((bool)viewImg)
		{
			viewImg.gameObject.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		showView = false;
	}

	protected void OnDestroy()
	{
		if (!viewImg)
		{
			return;
		}
		if (viewNode.childCount == 1)
		{
			viewNode.gameObject.name = "[Otaku-SurfaceView]-Deleting";
			if (Application.isPlaying)
			{
				Object.Destroy(viewNode.gameObject);
			}
			else
			{
				Object.DestroyImmediate(viewNode.gameObject);
			}
			m_viewNode = null;
		}
		else if (Application.isPlaying)
		{
			Object.Destroy(viewImg.gameObject);
		}
		else
		{
			Object.DestroyImmediate(viewImg.gameObject);
		}
	}

	public void RefreshShowView()
	{
		if ((bool)viewImg)
		{
			viewImg.rectTransform.sizeDelta = new Vector2(length, width);
			viewImg.color = showViewColor;
			viewImg.gameObject.transform.position = transform.position;
			viewImg.gameObject.transform.rotation = transform.rotation * Quaternion.Euler(Vector3.left * 90f);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(44f / 255f, 165f / 255f, 86f / 255f);
		Vector3 center = transform.position + transform.rotation * Vector3.up * 2f;
		Gizmos.DrawLine(transform.position, transform.position + transform.rotation * Vector3.up * 2f);
		Gizmos.DrawLine(transform.position, transform.position + transform.rotation * Vector3.forward * 2f);
		Vector3 vector = transform.position + transform.rotation * new Vector3(length / 2f, 0f, width / 2f);
		Vector3 vector2 = transform.position + transform.rotation * new Vector3(length / 2f, 0f, (0f - width) / 2f);
		Vector3 vector3 = transform.position + transform.rotation * new Vector3((0f - length) / 2f, 0f, width / 2f);
		Vector3 vector4 = transform.position + transform.rotation * new Vector3((0f - length) / 2f, 0f, (0f - width) / 2f);
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector4, vector3);
		Gizmos.DrawLine(vector3, vector);
		Gizmos.DrawLine(vector, vector4);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawCube(center, Vector3.one / 5f);
		if (!Application.isPlaying)
		{
			showView = true;
			RefreshShowView();
		}
	}
}
