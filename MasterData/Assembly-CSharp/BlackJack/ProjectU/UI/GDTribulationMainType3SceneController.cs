using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType3SceneController : UIControllerBase
{
	public Action<GDTribulationMainType3SceneItemController> EventOn3DSceneItemClick;

	public Action m_onTimelineEnd;

	private bool m_isInit;

	private bool m_isFirstActiveItem;

	private float m_activeItemDelayTime = 0.3f;

	private List<GDTribulationMainType3SceneItemController> m_clickableItems = new List<GDTribulationMainType3SceneItemController>();

	private CampCamera m_levelCamera;

	private CampCamera m_bossCamera;

	private Camera m_sceneMainCamera;

	private Action m_updateEnd;

	private PhysicsRaycaster m_physicsRaycaster;

	private List<GDTribulationSceneItemData> m_itemDataList;

	public void InitLayer(UnitySceneLayer p1)
	{
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		GameObject p2 = p1.UnitySceneRootObjs.Find((GameObject gameObject2) => string.Equals(gameObject2.name, "CampMapCinemachineCamera", StringComparison.OrdinalIgnoreCase));
		m_levelCamera = new CampCamera(p2);
		m_levelCamera.Init();
		GameObject p3 = p1.UnitySceneRootObjs.Find((GameObject gameObject2) => string.Equals(gameObject2.name, "BOSSCinemachineCamera02", StringComparison.OrdinalIgnoreCase));
		m_bossCamera = new CampCamera(p3);
		m_bossCamera.Init();
		m_physicsRaycaster = (m_sceneMainCamera = p1.LayerCamera).GetComponent<PhysicsRaycaster>();
		GameObject gameObject = p1.UnitySceneRootObjs.Find((GameObject gameObject2) => string.Equals(gameObject2.name, "LVFX_Root", StringComparison.OrdinalIgnoreCase));
		if (null != gameObject)
		{
			for (int num = 0; num < gameObject.transform.childCount; num++)
			{
				GDTribulationMainType3SceneItemController gDTribulationMainType3SceneItemController = GameObjectUtility.AddControllerToGameObject<GDTribulationMainType3SceneItemController>(gameObject.transform.GetChild(num).gameObject);
				gDTribulationMainType3SceneItemController.LayerCamera = m_sceneMainCamera;
				gDTribulationMainType3SceneItemController.EventOnClick = OnClickableItemClick;
				m_clickableItems.Add(gDTribulationMainType3SceneItemController);
			}
		}
	}

	public void UpdateSceneItems(float p1, int p2, List<GDTribulationSceneItemData> p3, Action p4 = null)
	{
		m_updateEnd = p4;
		m_itemDataList = p3;
		m_isFirstActiveItem = true;
		m_activeItemDelayTime = p1;
		SetLevelCameraPathPos(p2);
		ProcessNextItem(0);
	}

	public void ChangeToCamera(int p1)
	{
		GDTribulationMainType3SceneItemController itemCtrl = GetItemCtrl(GDTribulationMainType3SceneItemController.boss_tl);
		switch (p1)
		{
		case 1:
			m_levelCamera.Root.SetActive(value: true);
			m_bossCamera.Root.SetActive(value: false);
			if (null != itemCtrl)
			{
				itemCtrl.SetTimeLineVisible(p1: false);
			}
			if (null != m_physicsRaycaster)
			{
				m_physicsRaycaster.enabled = true;
			}
			break;
		case 2:
			m_levelCamera.Root.SetActive(value: false);
			m_bossCamera.Root.SetActive(value: true);
			if (null != itemCtrl)
			{
				itemCtrl.SetTimeLineVisible(p1: true);
			}
			if (null != m_physicsRaycaster)
			{
				m_physicsRaycaster.enabled = false;
			}
			break;
		}
	}

	private void ProcessNextItem(int p1)
	{
		Debug.LogWarning("ProcessNextItem:" + p1 + " total:" + m_itemDataList.Count);
		if (p1 >= m_itemDataList.Count)
		{
			if (m_updateEnd != null)
			{
				m_updateEnd();
			}
			return;
		}
		GDTribulationSceneItemData data = m_itemDataList.get_Item(p1);
		GDTribulationMainType3SceneItemController ctrl = GetItemCtrl(data.RootName);
		if (ctrl == null)
		{
			ProcessNextItem(p1 + 1);
			return;
		}
		string completeState = GDTribulationMainType3SceneItemController.completeState;
		string unlockState = GDTribulationMainType3SceneItemController.unlockState;
		string activeStateName = default;
		ref string reference = ref activeStateName;
		string text;
		if (ctrl.IsBossTL)
		{
			text = string.Empty;
		}
		else if (data.ShowCompleteActiveState())
		{
			text = completeState;
		}
		else
		{
			text = (data.ShowUnlockActiveState() ? unlockState : string.Empty);
		}
		reference = text;
		Debug.LogWarning("ProcessNextItem:" + data.RootName + " active:" + activeStateName + "  isUnlock:" + data.IsUnlock + " isLocalUnlock:" + data.IsLocalUnlock + " isComplete:" + data.IsComplete + " isLocalComplete:" + data.IsLocalComplete);
		if (!string.IsNullOrEmpty(activeStateName))
		{
			bool isFirstActiveItem = m_isFirstActiveItem;
			m_isFirstActiveItem = false;
			Action action = () =>
			{
				ctrl.PlayActiveState(activeStateName, () =>
				{
					data.FreshServerToLocal();
					ctrl.UpdateSceneItem(data);
					ProcessNextItem(p1 + 1);
				});
			};
			if (isFirstActiveItem)
			{
				ctrl.UpdateSceneStableStateItem(p1: false, data.IsComplete);
				StartCoroutine(DelayAction(m_activeItemDelayTime, action));
			}
			else
			{
				action();
			}
		}
		else
		{
			ctrl.UpdateSceneItem(data);
			ProcessNextItem(p1 + 1);
		}
	}

	private void SetLevelCameraPathPos(int p1)
	{
		if (m_itemDataList != null && m_itemDataList.Count != 0)
		{
			int entryId = m_itemDataList.get_Item(0).EntryId;
			int num = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(entryId).Levelds.IndexOf(p1);
			float p2;
			if (num < 10)
			{
				p2 = 0f;
			}
			else
			{
				p2 = ((num < 19) ? 0.5f : 0.8f);
			}
			m_levelCamera.SetCampCameraZoomNormalPosition(p2, p2: true);
		}
	}

	private void Update()
	{
		if (m_levelCamera.Root.activeInHierarchy)
		{
			m_levelCamera.Tick(Time.deltaTime);
		}
		if (m_bossCamera.Root.activeInHierarchy)
		{
			m_bossCamera.Tick(Time.deltaTime);
		}
	}

	private void OnClickableItemClick(GDTribulationMainType3SceneItemController p1)
	{
		if (EventOn3DSceneItemClick != null)
		{
			EventOn3DSceneItemClick(p1);
		}
	}

	public GDTribulationMainType3SceneItemController GetItemCtrl(string p1)
	{
		foreach (GDTribulationMainType3SceneItemController clickableItem in m_clickableItems)
		{
			if (string.Compare(clickableItem.ItemName, p1, ignoreCase: true) == 0)
			{
				return clickableItem;
			}
		}
		return null;
	}

	private IEnumerator DelayAction(float p1, Action p2)
	{
		yield return new WaitForSeconds(p1);
		p2?.Invoke();
	}
}
