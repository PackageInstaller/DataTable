using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCSceneController : UIControllerBase
{
	public Action<UnRealSea3DBLZCSceneItemController> EventOn3DSceneItemClick;

	public Action<List<UnRealSea3DBLZCSceneItemController>> EventOnFocusCameraTouchEnd;

	private bool m_isInit;

	private UnRealSea3DBLZCSceneCameraManager m_cameraManager = new UnRealSea3DBLZCSceneCameraManager();

	private List<UnRealSea3DBLZCSceneItemController> m_clickableItems = new List<UnRealSea3DBLZCSceneItemController>();

	private List<UnRealSea3DBLZCSceneItemController> m_touchedItems = new List<UnRealSea3DBLZCSceneItemController>();

	public List<UnRealSea3DBLZCSceneItemController> ClickableItems => m_clickableItems;

	public void InitLayer(UnitySceneLayer p1, Dictionary<string, UnRealSea3DBLZCSceneItemInfo> p2)
	{
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		GameObject p3 = p1.UnitySceneRootObjs.Find((GameObject gameObject2) => string.Equals(gameObject2.name, "BLZCCinemachineCameraPrefab", StringComparison.OrdinalIgnoreCase));
		m_cameraManager.Init(p3);
		m_cameraManager.EventOnFocusCameraTouchEnd = OnFocusCameraTouchedEnd;
		Camera layerCamera = p1.LayerCamera;
		GameObject gameObject = p1.UnitySceneRootObjs.Find((GameObject gameObject2) => string.Equals(gameObject2.name, "DynamicObjectsPrefab", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject)
		{
			for (int num = 0; num < gameObject.transform.childCount; num++)
			{
				Transform child = gameObject.transform.GetChild(num);
				UnRealSea3DBLZCSceneItemController unRealSea3DBLZCSceneItemController = GameObjectUtility.AddControllerToGameObject<UnRealSea3DBLZCSceneItemController>(child.gameObject);
				UnRealSea3DBLZCSceneItemInfo p4 = (p2.ContainsKey(child.name) ? p2.get_Item(child.name) : null);
				unRealSea3DBLZCSceneItemController.SetSceneItemInfo(layerCamera, p4);
				unRealSea3DBLZCSceneItemController.EventOnClick = OnClickableItemClick;
				m_clickableItems.Add(unRealSea3DBLZCSceneItemController);
			}
		}
	}

	public void FaceToSceneItem(UnRealSea3DBLZCSceneItemController p1, Action<bool> p2)
	{
		if (null == p1)
		{
			p2?.Invoke(obj: false);
		}
		else
		{
			m_cameraManager.OrbitToTarget(p1.gameObject, p2);
		}
	}

	public void FaceFocusSceneItem(UnRealSea3DBLZCSceneItemController p1, Action<bool> p2)
	{
		if (null == p1)
		{
			p2?.Invoke(obj: false);
		}
		else
		{
			m_cameraManager.OrbitFaceTarget(p1.gameObject, p2);
		}
	}

	public void SwitchToOrbitCamera(Action<bool> p1)
	{
		m_cameraManager.SwitchCamera(UnRealSea3DBLZCSceneCameraManager.CameraMode.scene, p1);
	}

	public UnRealSea3DBLZCSceneItemController GetSceneItemCtrlByConfigId(UnRealSea3DBLZCSceneItemType p1, int p2)
	{
		foreach (UnRealSea3DBLZCSceneItemController clickableItem in m_clickableItems)
		{
			if (clickableItem.SceneItemInfo != null && clickableItem.SceneItemInfo.ConfigID == p2 && clickableItem.SceneItemInfo.ItemType == p1)
			{
				return clickableItem;
			}
		}
		return null;
	}

	public void OrbitSetting(OrbitCameraMoveMode p1, float p2)
	{
		m_cameraManager.OrbitSetting(p1, p2);
	}

	public void CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus p1, UnRealSea3DBLZCSceneCameraManager.CameraStatus? p2, Action<UnRealSea3DBLZCSceneCameraManager.CameraStatus, bool> p3)
	{
		m_cameraManager.CameraStatusSetting(p1, p2, p3);
	}

	public void UpdateSceneItems()
	{
		foreach (UnRealSea3DBLZCSceneItemController clickableItem in m_clickableItems)
		{
			clickableItem.UpdateSceneItemState();
		}
	}

	private void Update()
	{
		m_cameraManager.Tick(Time.deltaTime);
	}

	private void OnClickableItemClick(UnRealSea3DBLZCSceneItemController p1)
	{
		if (EventOn3DSceneItemClick != null)
		{
			EventOn3DSceneItemClick(p1);
		}
	}

	private void OnFocusCameraTouchedEnd(List<Transform> p1)
	{
		m_touchedItems.Clear();
		foreach (Transform item in p1)
		{
			UnRealSea3DBLZCSceneItemController component = item.GetComponent<UnRealSea3DBLZCSceneItemController>();
			if (null != component)
			{
				m_touchedItems.Add(component);
			}
		}
		if (EventOnFocusCameraTouchEnd != null)
		{
			EventOnFocusCameraTouchEnd(m_touchedItems);
		}
	}
}
