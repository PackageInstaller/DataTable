using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Guide;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

[AddComponentMenu("UI/BlackJack/AndroidBackEventListener")]
public class AndroidBackEventListener : MonoBehaviour
{
	public static bool m_hasFinishAndroidBackEvent;

	[Header("合适点击区域(填写相对于当前节点的位置)")]
	public Vector2 m_suitableClickPosition;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			HandleEscape();
		}
	}

	private void HandleEscape()
	{
		if (Singleton<GuideManager>.HasInstance && Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		if (IsClickable(gameObject, out var p))
		{
			if (Click(gameObject))
			{
				m_hasFinishAndroidBackEvent = true;
			}
		}
		else
		{
			Debug.Log($"[AndroidBackEventListener] IsClickable = false, GameObject:{gameObject.name} Reason:{p}");
		}
	}

	private bool Click(GameObject p1)
	{
		if (p1 == null)
		{
			return false;
		}
		Debug.Log("[AndroidBackEventListener] Click GameObject:" + p1.name);
		List<Component> list = new List<Component>();
		p1.GetComponents(typeof(MonoBehaviour), list);
		bool result = false;
		foreach (Component item in list)
		{
			if (item is IPointerDownHandler pointerDownHandler)
			{
				pointerDownHandler.OnPointerDown(new PointerEventData(EventSystem.current));
				result = true;
			}
			if (item is IPointerUpHandler pointerUpHandler)
			{
				pointerUpHandler.OnPointerUp(new PointerEventData(EventSystem.current));
				result = true;
			}
			if (item is IPointerClickHandler pointerClickHandler)
			{
				pointerClickHandler.OnPointerClick(new PointerEventData(EventSystem.current));
				result = true;
			}
		}
		return result;
	}

	private bool IsClickable(GameObject p1, out string p2)
	{
		p2 = string.Empty;
		if (m_hasFinishAndroidBackEvent)
		{
			p2 = "Already respond escape key!!";
			return false;
		}
		if (p1 == null)
		{
			p2 = "CurrObj is null!!";
			return false;
		}
		if (!UIManager.Instance.IsGlobalUIInputEnable())
		{
			p2 = "UI locked!!";
			return false;
		}
		if (LockUITask.IsLockUI())
		{
			p2 = "UI locked by LockUITask";
			return false;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		Vector2 p3 = Vector2.zero;
		if (m_suitableClickPosition != p3)
		{
			if (!WorldPosToScreenPos(p1.transform as RectTransform, m_suitableClickPosition, ref p3))
			{
				return false;
			}
		}
		else if (!GetCenterScreenPosition(p1.transform as RectTransform, ref p3))
		{
			return false;
		}
		if (!IsInsideScreen(p3))
		{
			p2 = "Position is outside screen!!";
			return false;
		}
		pointerEventData.position = p3;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (list.Count != 0)
		{
			GameObject gameObject = ((CommonUITask.Instance != null) ? CommonUITask.Instance.m_mainCtrl.m_debugTouchMaskPool.gameObject : null);
			GameObject gameObject2 = list.get_Item(0).gameObject;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				if (gameObject.transform.GetChild(i).gameObject == gameObject)
				{
					gameObject2 = ((list.Count > 1) ? list.get_Item(1).gameObject : null);
					break;
				}
			}
			if (gameObject2 != null && (gameObject2 == p1 || IsChildTransform(p1.transform, gameObject2.transform)))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder("CurrObj not receive raycast!! raycastList:");
			foreach (RaycastResult item in list)
			{
				stringBuilder.Append(item.gameObject.name);
				stringBuilder.Append(" ");
			}
			p2 = stringBuilder.ToString();
		}
		else
		{
			p2 = "CurrObj not receive raycast!! raycastList is empty";
		}
		return false;
	}

	private bool WorldPosToScreenPos(RectTransform p1, Vector3 p2, ref Vector2 p3)
	{
		if (p1 == null)
		{
			return false;
		}
		Canvas componentInParent = p1.gameObject.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		p2 = p1.TransformPoint(p2);
		if (componentInParent.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = componentInParent.worldCamera;
			if (worldCamera == null)
			{
				return false;
			}
			p3 = worldCamera.WorldToScreenPoint(p2);
			return true;
		}
		p3 = p2;
		return true;
	}

	private bool GetCenterScreenPosition(RectTransform p1, ref Vector2 p2)
	{
		if (p1 == null)
		{
			return false;
		}
		Canvas componentInParent = p1.gameObject.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		Vector3[] array = new Vector3[4];
		p1.GetWorldCorners(array);
		if (componentInParent.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = componentInParent.worldCamera;
			if (worldCamera == null)
			{
				return false;
			}
			Vector2 vector = worldCamera.WorldToScreenPoint(array[0]);
			Vector2 vector2 = worldCamera.WorldToScreenPoint(array[2]);
			p2 = (vector + vector2) * 0.5f;
			return true;
		}
		Vector2 vector3 = array[0];
		Vector2 vector4 = array[2];
		p2 = (vector3 + vector4) * 0.5f;
		return true;
	}

	private bool ScreePosToAnchoredPos(RectTransform p1, Vector2 p2, out Vector2 p3)
	{
		p3 = p2;
		if (p1 == null)
		{
			return false;
		}
		Canvas componentInParent = p1.gameObject.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		if (componentInParent.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = componentInParent.worldCamera;
			if (worldCamera == null)
			{
				return false;
			}
			return RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.parent as RectTransform, p2, worldCamera, out p3);
		}
		return true;
	}

	private bool IsInsideScreen(Vector2 p1)
	{
		if (p1.x >= 0f && p1.x <= (float)Screen.width && p1.y >= 0f)
		{
			return p1.y <= (float)Screen.height;
		}
		return false;
	}

	private bool IsChildTransform(Transform p1, Transform p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1 == p2)
		{
			return true;
		}
		for (int i = 0; i < p1.childCount; i++)
		{
			if (IsChildTransform(p1.GetChild(i), p2))
			{
				return true;
			}
		}
		return false;
	}
}
