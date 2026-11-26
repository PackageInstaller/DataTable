using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
public class UIHoverGlowOcclusion : MonoBehaviour
{
	private static readonly int PointPosId = Shader.PropertyToID("PointPos");

	private static readonly Vector4 HiddenPointPos = new Vector4(-99999f, -99999f, 0f, 0f);

	private static readonly List<RaycastResult> s_raycastResults = new List<RaycastResult>(16);

	private static readonly List<UIHoverGlowOcclusion> s_instances = new List<UIHoverGlowOcclusion>(64);

	private static PointerEventData s_pointerEventData;

	private static EventSystem s_eventSystem;

	private static int s_lastTickFrame = -1;

	private Transform m_host;

	private void Awake()
	{
		ResolveHost();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			enabled = false;
		}
	}

	private void OnEnable()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			ResolveHost();
			if (!s_instances.Contains(this))
			{
				s_instances.Add(this);
			}
		}
	}

	private void OnDisable()
	{
		s_instances.Remove(this);
	}

	private void OnTransformParentChanged()
	{
		ResolveHost();
	}

	private void LateUpdate()
	{
		int frameCount = Time.frameCount;
		if (frameCount != s_lastTickFrame)
		{
			s_lastTickFrame = frameCount;
			TickPointPos();
		}
	}

	private void ResolveHost()
	{
		Transform parent = transform.parent;
		if (parent == null)
		{
			m_host = transform;
			return;
		}
		if (parent.GetComponent<LButton>() != null)
		{
			m_host = parent;
			return;
		}
		int i = 0;
		for (int childCount = parent.childCount; i < childCount; i++)
		{
			if (parent.GetChild(i).GetComponent<LButton>() != null)
			{
				m_host = parent;
				return;
			}
		}
		LButton componentInParent = parent.GetComponentInParent<LButton>();
		m_host = ((componentInParent != null) ? componentInParent.transform : parent);
	}

	private static void TickPointPos()
	{
		Transform transform = RaycastTop();
		if (transform == null)
		{
			return;
		}
		int i = 0;
		for (int count = s_instances.Count; i < count; i++)
		{
			Transform host = s_instances.get_Item(i).m_host;
			if (host != null && transform.IsChildOf(host))
			{
				return;
			}
		}
		Shader.SetGlobalVector(PointPosId, HiddenPointPos);
	}

	private static Transform RaycastTop()
	{
		if (!Application.isFocused)
		{
			return null;
		}
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return null;
		}
		if (s_pointerEventData == null || s_eventSystem != current)
		{
			s_pointerEventData = new PointerEventData(current);
			s_eventSystem = current;
		}
		s_pointerEventData.Reset();
		s_pointerEventData.position = Input.mousePosition;
		s_raycastResults.Clear();
		current.RaycastAll(s_pointerEventData, s_raycastResults);
		if (s_raycastResults.Count <= 0)
		{
			return null;
		}
		return s_raycastResults.get_Item(0).gameObject.transform;
	}
}
