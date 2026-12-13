using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.MLActivity;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MLActivityHudTask : UITaskBase
{
	public List<MLActivityHud> m_nodeHudList = new List<MLActivityHud>();

	public GameObject m_hudItemPrefab;

	public EasyObjectPool m_hudObjPool;

	public static string hudPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MishiZhiYinHud.prefab";

	protected override LayerDesc[] LayerDescArray => null;

	protected override UIControllerDesc[] UICtrlDescArray => null;

	public static MLActivityHudTask Start()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MLActivityHudTask).Name);
		return UIManager.Instance.StartUITask(uIIntentCustom) as MLActivityHudTask;
	}

	public MLActivityHudTask(string _1)
		: base(_1)
	{
	}

	public void Clear()
	{
		for (int i = 0; i < m_nodeHudList.Count; i++)
		{
			m_hudObjPool.ReturnObjectToPool(m_nodeHudList.get_Item(i).gameObject);
			m_nodeHudList.get_Item(i).Clear();
		}
		m_nodeHudList.Clear();
	}

	public void CreateNodeHud(MLCharacterSlotSetting _1)
	{
		if (!(_1.HudRoot == null))
		{
			MLActivityHud mLActivityHud = GameObjectUtility.AddControllerToGameObject<MLActivityHud>(m_hudObjPool.GetObjectFromPool("HudPool"));
			mLActivityHud.ShowHud(_1);
			mLActivityHud.transform.SetParent(MainLayer.transform);
			m_nodeHudList.Add(mLActivityHud);
		}
	}

	public void Refresh()
	{
		for (int i = 0; i < m_nodeHudList.Count; i++)
		{
			m_nodeHudList.get_Item(i).StartShow();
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

	protected override void OnTick()
	{
		base.OnTick();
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
		SceneManager.Instance.CreateLayer(typeof(UISceneLayer), "HudRoot", null, (SceneLayerBase sceneLayerBase) =>
		{
			m_layerArray[0] = sceneLayerBase;
			OnLoadStaticResCompleted();
		});
	}
}
