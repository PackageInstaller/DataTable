using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryCharacterItemUIController : UIControllerBase
{
	private int m_mapPointId;

	private GameObjectPool<CTriditionalStyleStoryCharacterItemUIController> m_ownPool;

	private GameObject m_hudRoot;

	private Camera m_sceneCamera;

	private GameObjectPool<SimpleHeroItemController> m_heroItemPool = new GameObjectPool<SimpleHeroItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BgState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconObj;

	public int MapPointId => m_mapPointId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<SimpleHeroItemController>(m_heroIconObj);
	}

	public void Init(GameObjectPool<CTriditionalStyleStoryCharacterItemUIController> _1, Camera _1)
	{
		m_ownPool = _1;
		GameObjectUtility.AddControllerToGameObject<SimpleHeroItemController>(m_heroIconObj);
		m_heroItemPool.Setup(m_heroIconObj, gameObject);
		m_heroIconObj.SetActiveSafely(_1: false);
		m_sceneCamera = _1;
	}

	public void ShowItem(int _1, List<int> _1, GameObject _1)
	{
		m_mapPointId = _1;
		m_hudRoot = _1;
		m_heroItemPool.Deactive();
		foreach (int item in _1)
		{
			bool _2 = false;
			SimpleHeroItemController simpleHeroItemController = m_heroItemPool.Allocate(out _2);
			if (_2)
			{
				simpleHeroItemController.BindFields();
			}
			simpleHeroItemController.UpdateInfo(item);
		}
		m_stateCtrl.SetToUIStateExtra("Show", false, false);
		m_bgStateCtrl.SetToUIStateExtra((_1.Count > 0) ? "Normal" : "Empty", false, false);
		CTriditionalStyleStoryUIUtil.AdjustUIPosByHud(m_sceneCamera, gameObject, m_hudRoot.transform.position);
	}

	public void HideItem()
	{
		if (gameObject.activeSelf && m_mapPointId != 0)
		{
			m_mapPointId = 0;
			m_stateCtrl.SetToUIStateExtra("Close", _1: false, _1: false, delegate
			{
				m_hudRoot = null;
				m_ownPool.DeactiveGoByComp(this);
			});
		}
	}

	private void Update()
	{
		if (m_sceneCamera != null && m_hudRoot != null)
		{
			CTriditionalStyleStoryUIUtil.AdjustUIPosByHud(m_sceneCamera, gameObject, m_hudRoot.transform.position);
		}
	}
}
