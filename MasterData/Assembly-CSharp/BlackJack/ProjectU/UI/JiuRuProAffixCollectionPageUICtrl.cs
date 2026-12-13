using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProAffixCollectionPageUICtrl : UIControllerBase
{
	[AutoBind("./ScrollView/Viewport/Content/PartGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixItemPrefab;

	[AutoBind("./ScrollView/Viewport/Content/PartGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixNormalParent;

	[AutoBind("./ScrollView/Viewport/Content/PartGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixChallengeParent;

	private GameObjectPool<JiuRuProAffixCollectionItemUICtrl> m_affixNormalPool = new GameObjectPool<JiuRuProAffixCollectionItemUICtrl>();

	private GameObjectPool<JiuRuProAffixCollectionItemUICtrl> m_affixChallengePool = new GameObjectPool<JiuRuProAffixCollectionItemUICtrl>();

	public event Action<int> EventOnAffixDescBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_affixItemPrefab.AddPrefabController<JiuRuProAffixCollectionItemUICtrl>();
		m_affixItemPrefab.SetActiveSafely(_1: false);
		m_affixNormalPool.Setup(m_affixItemPrefab, m_affixNormalParent);
		m_affixChallengePool.Setup(m_affixItemPrefab, m_affixChallengeParent);
	}

	public void UpdateView(List<int> _1, List<int> _1)
	{
		m_affixNormalPool.Deactive();
		m_affixChallengePool.Deactive();
		_1.Sort();
		_1.Sort();
		foreach (int item in _1)
		{
			ConfigDataJiuRuProAffixGroupInfo configDataJiuRuProAffixGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixGroupInfo(item);
			if (configDataJiuRuProAffixGroupInfo != null && configDataJiuRuProAffixGroupInfo.LevelRange != null && configDataJiuRuProAffixGroupInfo.LevelRange.Count == 2)
			{
				JiuRuProAffixCollectionItemUICtrl jiuRuProAffixCollectionItemUICtrl = m_affixNormalPool.Allocate();
				jiuRuProAffixCollectionItemUICtrl.UpdateAffixItem(configDataJiuRuProAffixGroupInfo.AffixIds, configDataJiuRuProAffixGroupInfo.LevelRange);
				jiuRuProAffixCollectionItemUICtrl.EventOnAffixDecsBtnClick += OnAffixDescPanelBtnClick;
			}
		}
		foreach (int item2 in _1)
		{
			ConfigDataJiuRuProAffixGroupInfo configDataJiuRuProAffixGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixGroupInfo(item2);
			if (configDataJiuRuProAffixGroupInfo2 != null && configDataJiuRuProAffixGroupInfo2.LevelRange != null && configDataJiuRuProAffixGroupInfo2.LevelRange.Count != 0)
			{
				JiuRuProAffixCollectionItemUICtrl jiuRuProAffixCollectionItemUICtrl2 = m_affixChallengePool.Allocate();
				jiuRuProAffixCollectionItemUICtrl2.UpdateAffixItem(configDataJiuRuProAffixGroupInfo2.AffixIds, configDataJiuRuProAffixGroupInfo2.LevelRange);
				jiuRuProAffixCollectionItemUICtrl2.EventOnAffixDecsBtnClick += OnAffixDescPanelBtnClick;
			}
		}
	}

	private void OnAffixDescPanelBtnClick(int _1)
	{
		if (EventOnAffixDescBtnClick != null)
		{
			EventOnAffixDescBtnClick(_1);
		}
	}
}
