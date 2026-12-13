using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuideHintUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectInventory m_inventory;

	[AutoBind("./ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dragHintObj;

	private GuideDragHintUIController m_dragHintCtrl;

	private List<int> m_nextShowIdList = new List<int>();

	private int m_showingId = -1;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dragHintCtrl = GameObjectUtility.AddControllerToGameObject<GuideDragHintUIController>(m_dragHintObj);
		for (int i = 0; i < m_inventory.Count; i++)
		{
			m_inventory[i].SetActiveSafely(_1: false);
		}
		m_dragHintCtrl.SetActiveSafely(_1: false);
	}

	public void ShowHint(int _1, Vector3 _1, int _1)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(_1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: true);
			RectTransform obj = gameObject.transform as RectTransform;
			float x = (float)(_1 % 3) / 2f;
			float y = 1f - (float)(_1 / 3) / 2f;
			if (_1 % 3 == 0)
			{
				_1.x += Singleton<SDKProxy>.Instance.GetSafeAreaX();
			}
			obj.anchorMin = new Vector2(x, y);
			obj.anchorMax = new Vector2(x, y);
			obj.anchoredPosition = _1;
		}
	}

	public void ShowHintNextClick(int _1)
	{
		m_nextShowIdList.Add(_1);
	}

	public void ShowCachedHint(Vector2 _1)
	{
		for (int num = m_nextShowIdList.Count - 1; num >= 0; num--)
		{
			RectTransform component = m_inventory.GetComponent<RectTransform>(GetInventoryId(m_nextShowIdList.get_Item(num)));
			if (!(component == null))
			{
				component.SetActiveSafely(_1: true);
				component.anchorMin = Vector3.one / 2f;
				component.anchorMax = Vector3.one / 2f;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(component.parent as RectTransform, _1, SceneManager.Instance.m_uiSceneGroup1Camera, out var localPoint);
				component.anchoredPosition = localPoint;
				m_showingId = m_nextShowIdList.get_Item(num);
				break;
			}
		}
		m_nextShowIdList.Clear();
	}

	public void HideCachedHint()
	{
		if (m_showingId >= 0)
		{
			m_inventory.Get(GetInventoryId(m_showingId)).SetActiveSafely(_1: false);
			m_showingId = -1;
		}
	}

	public void ShowHintByGrid(int _1, List<Vector3> _1)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(_1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: true);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			Camera worldCamera = GetWorldCamera();
			if (!(worldCamera == null))
			{
				GuideUIUtility.GetScreenMinMax(_1, worldCamera, out var _2, out var _3);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent as RectTransform, (_2 + _3) / 2f, SceneManager.Instance.m_uiSceneGroup1Camera, out var localPoint);
				rectTransform.anchorMin = Vector3.one / 2f;
				rectTransform.anchorMax = Vector3.one / 2f;
				rectTransform.anchoredPosition = localPoint;
			}
		}
	}

	public void StartDragHint(GameObject _1, List<Vector3> _1)
	{
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(SceneManager.Instance.m_uiSceneGroup1Camera, _1.transform.position);
		Camera worldCamera = GetWorldCamera();
		if (!(worldCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(_1, worldCamera, out var _2, out var _3);
			Vector2 vector2 = (_2 + _3) / 2f;
			m_dragHintCtrl.StartHint(vector, vector2);
		}
	}

	public void SetDragHintActive(bool _1)
	{
		m_dragHintCtrl.SetActiveSafely(_1);
	}

	public void HideHint(int _1)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(_1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: false);
		}
	}

	public void HideAllHint()
	{
		for (int i = 0; i < m_inventory.Count; i++)
		{
			m_inventory[i].SetActiveSafely(_1: false);
		}
	}

	private int GetInventoryId(int _1)
	{
		return _1 - 1;
	}

	private Camera GetWorldCamera()
	{
		if (Singleton<BattleManager>.HasInstance && MonoSingleton<BattleSceneCameraManager>.HasInstance())
		{
			return MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera;
		}
		return null;
	}
}
