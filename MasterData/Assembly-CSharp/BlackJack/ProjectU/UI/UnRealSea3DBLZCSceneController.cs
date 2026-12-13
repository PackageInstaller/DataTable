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

	public void InitLayer(UnitySceneLayer _1, Dictionary<string, UnRealSea3DBLZCSceneItemInfo> _1)
	{
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		GameObject gameObject = _1.UnitySceneRootObjs.Find((GameObject gameObject3) => string.Equals(gameObject3.name, "BLZCCinemachineCameraPrefab", StringComparison.OrdinalIgnoreCase));
		m_cameraManager.Init(gameObject);
		m_cameraManager.EventOnFocusCameraTouchEnd = OnFocusCameraTouchedEnd;
		Camera layerCamera = _1.LayerCamera;
		GameObject gameObject2 = _1.UnitySceneRootObjs.Find((GameObject gameObject3) => string.Equals(gameObject3.name, "DynamicObjectsPrefab", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject2)
		{
			for (int num = 0; num < gameObject2.transform.childCount; num++)
			{
				Transform child = gameObject2.transform.GetChild(num);
				UnRealSea3DBLZCSceneItemController unRealSea3DBLZCSceneItemController = GameObjectUtility.AddControllerToGameObject<UnRealSea3DBLZCSceneItemController>(child.gameObject);
				UnRealSea3DBLZCSceneItemInfo unRealSea3DBLZCSceneItemInfo = (_1.ContainsKey(child.name) ? _1.get_Item(child.name) : null);
				unRealSea3DBLZCSceneItemController.SetSceneItemInfo(layerCamera, unRealSea3DBLZCSceneItemInfo);
				unRealSea3DBLZCSceneItemController.EventOnClick = OnClickableItemClick;
				m_clickableItems.Add(unRealSea3DBLZCSceneItemController);
			}
		}
	}

	public void FaceToSceneItem(UnRealSea3DBLZCSceneItemController _1, Action<bool> _1)
	{
		if (null == _1)
		{
			_1?.Invoke(obj: false);
		}
		else
		{
			m_cameraManager.OrbitToTarget(_1.gameObject, _1);
		}
	}

	public void FaceFocusSceneItem(UnRealSea3DBLZCSceneItemController _1, Action<bool> _1)
	{
		if (null == _1)
		{
			_1?.Invoke(obj: false);
		}
		else
		{
			m_cameraManager.OrbitFaceTarget(_1.gameObject, _1);
		}
	}

	public void SwitchToOrbitCamera(Action<bool> _1)
	{
		m_cameraManager.SwitchCamera(UnRealSea3DBLZCSceneCameraManager.CameraMode.scene, _1);
	}

	public UnRealSea3DBLZCSceneItemController GetSceneItemCtrlByConfigId(UnRealSea3DBLZCSceneItemType _1, int _1)
	{
		foreach (UnRealSea3DBLZCSceneItemController clickableItem in m_clickableItems)
		{
			if (clickableItem.SceneItemInfo != null && clickableItem.SceneItemInfo.ConfigID == _1 && clickableItem.SceneItemInfo.ItemType == _1)
			{
				return clickableItem;
			}
		}
		return null;
	}

	public void OrbitSetting(OrbitCameraMoveMode _1, float _1)
	{
		m_cameraManager.OrbitSetting(_1, _1);
	}

	public void CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus _1, UnRealSea3DBLZCSceneCameraManager.CameraStatus? _1, Action<UnRealSea3DBLZCSceneCameraManager.CameraStatus, bool> _1)
	{
		m_cameraManager.CameraStatusSetting(_1, _1, _1);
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

	private void OnClickableItemClick(UnRealSea3DBLZCSceneItemController _1)
	{
		if (EventOn3DSceneItemClick != null)
		{
			EventOn3DSceneItemClick(_1);
		}
	}

	private void OnFocusCameraTouchedEnd(List<Transform> _1)
	{
		m_touchedItems.Clear();
		foreach (Transform item in _1)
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
