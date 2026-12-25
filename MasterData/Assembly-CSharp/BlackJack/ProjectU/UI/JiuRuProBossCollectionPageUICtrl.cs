using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBossCollectionPageUICtrl : UIControllerBase
{
	[AutoBind("./ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossItemPrefab;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossParent;

	private GameObjectPool<JiuRuProBossCollectionItemUICtrl> m_bossItemPool = new GameObjectPool<JiuRuProBossCollectionItemUICtrl>();

	public event Action<int> EventOnBossBtnClick;

	public event Action<int> EventOnBossDescBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bossItemPrefab.AddPrefabController<JiuRuProBossCollectionItemUICtrl>();
		m_bossItemPrefab.SetActive(value: false);
		m_bossItemPool.Setup(m_bossItemPrefab, m_bossParent);
	}

	public IEnumerator UpdateView(List<int> p1, List<int> p2)
	{
		if (p1 == null || p1.Count == 0 || p2 == null || p2.Count == 0)
		{
			yield break;
		}
		m_bossItemPool.Deactive();
		int i = 0;
		int j = 0;
		while (i + 1 < p1.Count && j < p2.Count)
		{
			JiuRuProBossCollectionItemUICtrl jiuRuProBossCollectionItemUICtrl = m_bossItemPool.Allocate();
			jiuRuProBossCollectionItemUICtrl.EventOnBossBtnClick += OnBossBtnClick;
			jiuRuProBossCollectionItemUICtrl.EventOnBossDescBtnClick += OnBossDescBtnClick;
			jiuRuProBossCollectionItemUICtrl.UpdateCharInfo(p1.get_Item(i), p1.get_Item(i + 1), p2.get_Item(j));
			i += 2;
			int num = j + 1;
			j = num;
			if (j % 6 == 0)
			{
				yield return null;
			}
		}
	}

	private void OnBossBtnClick(int p1)
	{
		if (EventOnBossBtnClick != null)
		{
			EventOnBossBtnClick(p1);
		}
	}

	public void SetEventOnBossBtnClick(Action<int> p1)
	{
		EventOnBossBtnClick -= p1;
		EventOnBossBtnClick += p1;
	}

	private void OnBossDescBtnClick(int p1)
	{
		if (EventOnBossDescBtnClick != null)
		{
			EventOnBossDescBtnClick(p1);
		}
	}
}
