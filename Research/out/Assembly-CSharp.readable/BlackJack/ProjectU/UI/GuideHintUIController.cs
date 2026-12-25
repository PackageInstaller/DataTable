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
			m_inventory[i].SetActiveSafely(p2: false);
		}
		m_dragHintCtrl.SetActiveSafely(p2: false);
	}

	public void ShowHint(int p1, Vector3 p2, int p3)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(p1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: true);
			RectTransform obj = gameObject.transform as RectTransform;
			float x = (float)(p3 % 3) / 2f;
			float y = 1f - (float)(p3 / 3) / 2f;
			if (p3 % 3 == 0)
			{
				p2.x += Singleton<SDKProxy>.Instance.GetSafeAreaX();
			}
			obj.anchorMin = new Vector2(x, y);
			obj.anchorMax = new Vector2(x, y);
			obj.anchoredPosition = p2;
		}
	}

	public void ShowHintNextClick(int p1)
	{
		m_nextShowIdList.Add(p1);
	}

	public void ShowCachedHint(Vector2 p1)
	{
		for (int num = m_nextShowIdList.Count - 1; num >= 0; num--)
		{
			RectTransform component = m_inventory.GetComponent<RectTransform>(GetInventoryId(m_nextShowIdList.get_Item(num)));
			if (!(component == null))
			{
				component.SetActiveSafely(p2: true);
				component.anchorMin = Vector3.one / 2f;
				component.anchorMax = Vector3.one / 2f;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(component.parent as RectTransform, p1, SceneManager.Instance.m_uiSceneGroup1Camera, out var localPoint);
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
			m_inventory.Get(GetInventoryId(m_showingId)).SetActiveSafely(p2: false);
			m_showingId = -1;
		}
	}

	public void ShowHintByGrid(int p1, List<Vector3> p2)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(p1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: true);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			Camera worldCamera = GetWorldCamera();
			if (!(worldCamera == null))
			{
				GuideUIUtility.GetScreenMinMax(p2, worldCamera, out var p3, out var p4);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent as RectTransform, (p3 + p4) / 2f, SceneManager.Instance.m_uiSceneGroup1Camera, out var localPoint);
				rectTransform.anchorMin = Vector3.one / 2f;
				rectTransform.anchorMax = Vector3.one / 2f;
				rectTransform.anchoredPosition = localPoint;
			}
		}
	}

	public void StartDragHint(GameObject p1, List<Vector3> p2)
	{
		Vector2 p3 = RectTransformUtility.WorldToScreenPoint(SceneManager.Instance.m_uiSceneGroup1Camera, p1.transform.position);
		Camera worldCamera = GetWorldCamera();
		if (!(worldCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(p2, worldCamera, out var p4, out var p5);
			Vector2 p6 = (p4 + p5) / 2f;
			m_dragHintCtrl.StartHint(p3, p6);
		}
	}

	public void SetDragHintActive(bool p1)
	{
		m_dragHintCtrl.SetActiveSafely(p1);
	}

	public void HideHint(int p1)
	{
		GameObject gameObject = m_inventory.Get(GetInventoryId(p1));
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: false);
		}
	}

	public void HideAllHint()
	{
		for (int i = 0; i < m_inventory.Count; i++)
		{
			m_inventory[i].SetActiveSafely(p2: false);
		}
	}

	private int GetInventoryId(int p1)
	{
		return p1 - 1;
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
