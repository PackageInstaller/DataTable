using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordMainSceneTask(string p1) : MapSceneTaskBase(p1)
{
	private LayerDesc[] m_layerDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XuanYuanSword_WangZuo_Layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/XuanYuanSword/Maps/XuanYuanSword_Wangzuo.unity",
			m_isUILayer = false
		}
	};

	private bool m_isLoadComplete;

	private GameObject m_rootObj;

	private Camera m_mainCamera;

	private UnityEngine.SceneManagement.Scene m_scene;

	private XuanYuanSwordMainBgUIController m_gbCtrl;

	public static string TaskName = "XuanYuanSwordMainSceneTask";

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public bool IsLoadComplete => m_isLoadComplete;

	public Camera MainCamera => m_mainCamera;

	public static void StopTask()
	{
		TaskManager.Instance.StopTaskWithTaskName(TaskName);
	}

	public void InitScene(int p1, Dictionary<int, bool> p2)
	{
		m_gbCtrl.InitChainList(p1);
		m_gbCtrl.InitObjState(p2);
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_scene = unitySceneLayer.Scene;
			m_rootObj = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject) => gameObject.name == "Root");
			if (!(m_rootObj == null))
			{
				m_gbCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordMainBgUIController>(m_rootObj);
				base.OnLoadStaticResCompleted(p1);
				m_isLoadComplete = true;
			}
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_gbCtrl != null && !m_pipeCtxDefault.IsRunning())
		{
			m_gbCtrl.OnTick();
		}
	}

	public void PlayChainBreak(List<int> p1, Action p2)
	{
		m_gbCtrl.PlayChainBreakEffect(p1, p2);
	}

	public void PlayWangZuoTurnBack()
	{
		m_gbCtrl.WangZuoTurnToBack();
	}

	public void SetActive(bool p1)
	{
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_scene);
		}
		m_rootObj.SetActiveSafely(p1);
	}
}
