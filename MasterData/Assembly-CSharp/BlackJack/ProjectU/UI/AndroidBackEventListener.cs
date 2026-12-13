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
		if (IsClickable(gameObject, out var ))
		{
			if (Click(gameObject))
			{
				m_hasFinishAndroidBackEvent = true;
			}
		}
		else
		{
			Debug.Log($"[AndroidBackEventListener] IsClickable = false, GameObject:{gameObject.name} Reason:{}");
		}
	}

	private bool Click(GameObject _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Debug.Log("[AndroidBackEventListener] Click GameObject:" + _1.name);
		List<Component> list = new List<Component>();
		_1.GetComponents(typeof(MonoBehaviour), list);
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

	private bool IsClickable(GameObject _1, out string _1)
	{
		_1 = string.Empty;
		if (m_hasFinishAndroidBackEvent)
		{
			_1 = "Already respond escape key!!";
			return false;
		}
		if (_1 == null)
		{
			_1 = "CurrObj is null!!";
			return false;
		}
		if (!UIManager.Instance.IsGlobalUIInputEnable())
		{
			_1 = "UI locked!!";
			return false;
		}
		if (LockUITask.IsLockUI())
		{
			_1 = "UI locked by LockUITask";
			return false;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		Vector2 _2 = Vector2.zero;
		if (m_suitableClickPosition != _2)
		{
			if (!WorldPosToScreenPos(_1.transform as RectTransform, m_suitableClickPosition, ref _2))
			{
				return false;
			}
		}
		else if (!GetCenterScreenPosition(_1.transform as RectTransform, ref _2))
		{
			return false;
		}
		if (!IsInsideScreen(_2))
		{
			_1 = "Position is outside screen!!";
			return false;
		}
		pointerEventData.position = _2;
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
			if (gameObject2 != null && (gameObject2 == _1 || IsChildTransform(_1.transform, gameObject2.transform)))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder("CurrObj not receive raycast!! raycastList:");
			foreach (RaycastResult item in list)
			{
				stringBuilder.Append(item.gameObject.name);
				stringBuilder.Append(" ");
			}
			_1 = stringBuilder.ToString();
		}
		else
		{
			_1 = "CurrObj not receive raycast!! raycastList is empty";
		}
		return false;
	}

	private bool WorldPosToScreenPos(RectTransform _1, Vector3 _1, ref Vector2 _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Canvas componentInParent = _1.gameObject.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		_1 = _1.TransformPoint(_1);
		if (componentInParent.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = componentInParent.worldCamera;
			if (worldCamera == null)
			{
				return false;
			}
			_1 = worldCamera.WorldToScreenPoint(_1);
			return true;
		}
		_1 = _1;
		return true;
	}

	private bool GetCenterScreenPosition(RectTransform _1, ref Vector2 _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Canvas componentInParent = _1.gameObject.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		Vector3[] array = new Vector3[4];
		_1.GetWorldCorners(array);
		if (componentInParent.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = componentInParent.worldCamera;
			if (worldCamera == null)
			{
				return false;
			}
			Vector2 vector = worldCamera.WorldToScreenPoint(array[0]);
			Vector2 vector2 = worldCamera.WorldToScreenPoint(array[2]);
			_1 = (vector + vector2) * 0.5f;
			return true;
		}
		Vector2 vector3 = array[0];
		Vector2 vector4 = array[2];
		_1 = (vector3 + vector4) * 0.5f;
		return true;
	}

	private bool ScreePosToAnchoredPos(RectTransform _1, Vector2 _1, out Vector2 _1)
	{
		_1 = _1;
		if (_1 == null)
		{
			return false;
		}
		Canvas componentInParent = _1.gameObject.GetComponentInParent<Canvas>();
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
			return RectTransformUtility.ScreenPointToLocalPointInRectangle(_1.parent as RectTransform, _1, worldCamera, out _1);
		}
		return true;
	}

	private bool IsInsideScreen(Vector2 _1)
	{
		if (_1.x >= 0f && _1.x <= (float)Screen.width && _1.y >= 0f)
		{
			return _1.y <= (float)Screen.height;
		}
		return false;
	}

	private bool IsChildTransform(Transform _1, Transform _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1 == _1)
		{
			return true;
		}
		for (int i = 0; i < _1.childCount; i++)
		{
			if (IsChildTransform(_1.GetChild(i), _1))
			{
				return true;
			}
		}
		return false;
	}
}
