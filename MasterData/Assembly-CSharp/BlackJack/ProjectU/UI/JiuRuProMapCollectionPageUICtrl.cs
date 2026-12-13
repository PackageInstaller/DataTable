using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProMapCollectionPageUICtrl : UIControllerBase
{
	private HashSet<string> m_mapSet = new HashSet<string>();

	[AutoBind("./ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mapItemPrefab;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mapParent;

	private GameObjectPool<JiuRuProMapCollectionItemUICtrl> m_mapItemPool = new GameObjectPool<JiuRuProMapCollectionItemUICtrl>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mapItemPrefab.AddPrefabController<JiuRuProMapCollectionItemUICtrl>();
		m_mapItemPrefab.SetActiveSafely(_1: false);
		m_mapItemPool.Setup(m_mapItemPrefab, m_mapParent);
	}

	public void UpdateMapItem(List<int> _1)
	{
		m_mapItemPool.Deactive();
		foreach (int item in _1)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(item);
			if (!m_mapSet.Contains(configDataBattleSceneInfo.MinMap))
			{
				m_mapSet.Add(configDataBattleSceneInfo.MinMap);
				m_mapItemPool.Allocate().UpdateMapItem(configDataBattleSceneInfo.MinMap, configDataBattleSceneInfo.SceneName);
			}
		}
	}
}
