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

	public void Init(GameObjectPool<CTriditionalStyleStoryCharacterItemUIController> p1, Camera p2)
	{
		m_ownPool = p1;
		GameObjectUtility.AddControllerToGameObject<SimpleHeroItemController>(m_heroIconObj);
		m_heroItemPool.Setup(m_heroIconObj, gameObject);
		m_heroIconObj.SetActiveSafely(p2: false);
		m_sceneCamera = p2;
	}

	public void ShowItem(int p1, List<int> p2, GameObject p3)
	{
		m_mapPointId = p1;
		m_hudRoot = p3;
		m_heroItemPool.Deactive();
		foreach (int item in p2)
		{
			bool p4 = false;
			SimpleHeroItemController simpleHeroItemController = m_heroItemPool.Allocate(out p4);
			if (p4)
			{
				simpleHeroItemController.BindFields();
			}
			simpleHeroItemController.UpdateInfo(item);
		}
		m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_bgStateCtrl.SetToUIStateExtra((p2.Count > 0) ? "Normal" : "Empty", p2: false, p3: false);
		CTriditionalStyleStoryUIUtil.AdjustUIPosByHud(m_sceneCamera, gameObject, m_hudRoot.transform.position);
	}

	public void HideItem()
	{
		if (gameObject.activeSelf && m_mapPointId != 0)
		{
			m_mapPointId = 0;
			m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: false, (bool p1) =>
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
