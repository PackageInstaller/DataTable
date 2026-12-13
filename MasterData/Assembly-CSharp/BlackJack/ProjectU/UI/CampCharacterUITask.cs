using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CampCharacterUITask : UITaskBase
{
	public List<CampCharacterHud> m_chrHudList = new List<CampCharacterHud>();

	public static List<CampCharacterHud> m_chrHudPopMsgList = new List<CampCharacterHud>(8);

	public GameObject m_hudItemPrefab;

	public EasyObjectPool m_hudObjPool;

	public float m_refreshPopMsgTimer;

	public static string hudPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampHudUIPrefab.prefab";

	protected override LayerDesc[] LayerDescArray => null;

	protected override UIControllerDesc[] UICtrlDescArray => null;

	public static CampCharacterUITask Start()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampCharacterUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CampCharacterUITask;
	}

	public CampCharacterUITask(string _1)
		: base(_1)
	{
	}

	public void Clear()
	{
		for (int i = 0; i < m_chrHudList.Count; i++)
		{
			m_hudObjPool.ReturnObjectToPool(m_chrHudList.get_Item(i).gameObject);
			m_chrHudList.get_Item(i).Clear();
		}
		m_chrHudList.Clear();
		m_chrHudPopMsgList.Clear();
	}

	public void ShowCharacterHud(CampCharacter _1)
	{
		if (!(_1.ChrObj == null))
		{
			CampCharacterHud campCharacterHud = GameObjectUtility.AddControllerToGameObject<CampCharacterHud>(m_hudObjPool.GetObjectFromPool("HudPool"));
			campCharacterHud.ShowChr(_1);
			campCharacterHud.transform.SetParent(MainLayer.transform);
			m_chrHudList.Add(campCharacterHud);
			if (campCharacterHud.HasShowPopMsg)
			{
				m_chrHudPopMsgList.Add(campCharacterHud);
			}
			if (!_1.GetShowCharObj.gameObject.activeSelf)
			{
				campCharacterHud.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdatePopMsgList()
	{
		m_chrHudPopMsgList.Clear();
		foreach (CampCharacterHud chrHud in m_chrHudList)
		{
			if (chrHud.HasShowPopMsg)
			{
				m_chrHudPopMsgList.Add(chrHud);
			}
		}
	}

	public bool ShowOrHideLayer(bool _1, SceneLayerBase _1 = null)
	{
		if (_1 == null)
		{
			_1 = MainLayer;
		}
		if (!_1)
		{
			if (_1 != null && _1.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(MainLayer);
				return true;
			}
		}
		else if (_1 != null && _1.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
			return true;
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		Clear();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { hudPrefabPath };
	}

	protected override void OnLoadAllResCompleted()
	{
		m_hudItemPrefab = ResourceManager.Instance.LoadAssetSync<GameObject>(hudPrefabPath);
		base.OnLoadAllResCompleted();
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_hudObjPool == null)
		{
			m_hudObjPool = MainLayer.gameObject.GetComponent<EasyObjectPool>();
			if (m_hudObjPool == null)
			{
				m_hudObjPool = MainLayer.gameObject.AddComponent<EasyObjectPool>();
				m_hudObjPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = "HudPool",
						prefab = m_hudItemPrefab
					}
				};
			}
		}
		m_hudObjPool.CreatePools();
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	public void ShowInteractPopMsg(CampCharacter _1)
	{
		foreach (CampCharacterHud chrHudPopMsg in m_chrHudPopMsgList)
		{
			if (chrHudPopMsg.Owner == _1)
			{
				chrHudPopMsg.ShowInteractPopMsg();
			}
			else
			{
				chrHudPopMsg.HidePopMsg();
			}
		}
		m_refreshPopMsgTimer = Time.frameCount % 5;
	}

	protected void UpdatePopMsg()
	{
		if (m_chrHudPopMsgList.Count == 0)
		{
			return;
		}
		m_refreshPopMsgTimer += Time.deltaTime;
		if (!(m_refreshPopMsgTimer > 18f))
		{
			return;
		}
		CampCharacterHud campCharacterHud = m_chrHudPopMsgList.get_Item(Time.frameCount % m_chrHudPopMsgList.Count);
		foreach (CampCharacterHud chrHudPopMsg in m_chrHudPopMsgList)
		{
			if (chrHudPopMsg == campCharacterHud)
			{
				chrHudPopMsg.ShowDefRandomPopMsg();
			}
			else
			{
				chrHudPopMsg.HidePopMsg();
			}
		}
		m_refreshPopMsgTimer = Time.frameCount % 5;
	}

	protected override void OnTick()
	{
		if (CampMapTask.Instance != null && CampMapTask.Instance.CanInteractionWithScene())
		{
			UpdatePopMsg();
			base.OnTick();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
	}

	protected override void UpdateView()
	{
	}

	protected override void StartLoadStaticRes()
	{
		m_layerArray = new SceneLayerBase[1];
		m_currPipeLineCtx.m_layerLoadedInPipe = true;
		SceneManager.Instance.CreateLayer(typeof(UISceneLayer), "CampHudRoot", null, (SceneLayerBase sceneLayerBase) =>
		{
			m_layerArray[0] = sceneLayerBase;
			OnLoadStaticResCompleted();
		});
	}
}
