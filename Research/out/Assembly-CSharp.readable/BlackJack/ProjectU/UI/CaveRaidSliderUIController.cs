using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSliderUIController : UIControllerBase
{
	[AutoBind("./BarRoot/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_fillImage;

	[AutoBind("./BossGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_bossItemPool;

	[AutoBind("./BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_battleItemPool;

	[AutoBind("./EventGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_eventItemPool;

	private CaveRaidChapterInfo m_chapterInfo;

	private List<CaveRaidSliderItemUIController> m_itemCtrlList = new List<CaveRaidSliderItemUIController>();

	private CaveRaidSliderNodeInfo m_curNodeInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bossItemPool.Init(OnItemInit);
		m_eventItemPool.Init(OnItemInit);
		m_battleItemPool.Init(OnItemInit);
	}

	public void UpdateView(CaveRaidChapterInfo p1, int p2)
	{
		m_chapterInfo = p1;
		m_bossItemPool.ReleaseAll();
		m_eventItemPool.ReleaseAll();
		m_battleItemPool.ReleaseAll();
		m_itemCtrlList.Clear();
		int count = m_chapterInfo.nodeInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			CaveRaidNodeInfo p3 = m_chapterInfo.nodeInfoList.get_Item(i);
			CaveRaidSliderItemUIController itemCtrl = GetItemCtrl(p3);
			float horzRatePos = (float)(i + 1) / (float)count;
			itemCtrl.SetHorzRatePos(horzRatePos);
			m_itemCtrlList.Add(itemCtrl);
		}
		SetFillAmmount(p2, 0f);
		SetItemState(p2, CaveRaidSliderItemUIController.EState.NotArrived);
	}

	public CaveRaidSliderItemUIController GetItemCtrl(CaveRaidNodeInfo p1)
	{
		switch (p1.nodeType)
		{
		case MountainNodeType.MountainNodeType_Battle:
			if (p1 is CaveRaidBattleNodeInfo caveRaidBattleNodeInfo && caveRaidBattleNodeInfo.config.Type == MountainBattleNodeType.MountainBattleNodeType_Boss)
			{
				return m_bossItemPool.FetchComponent<CaveRaidSliderItemUIController>();
			}
			return m_battleItemPool.FetchComponent<CaveRaidSliderItemUIController>();
		case MountainNodeType.MountainNodeType_Event:
			return m_eventItemPool.FetchComponent<CaveRaidSliderItemUIController>();
		default:
			return null;
		}
	}

	public void SetFillAmmount(int p1, float p2)
	{
		SetFillAmmount(((float)p1 + p2) / (float)m_chapterInfo.nodeInfoList.Count);
	}

	public void SetFillAmmount(CaveRaidNodeInfo p1, float p2)
	{
		int num = m_chapterInfo.nodeInfoList.IndexOf(p1);
		SetFillAmmount(((float)num + p2) / (float)m_chapterInfo.nodeInfoList.Count);
	}

	public void SetItemState(int p1, CaveRaidSliderItemUIController.EState p2)
	{
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			CaveRaidSliderItemUIController caveRaidSliderItemUIController = m_itemCtrlList.get_Item(i);
			if (i < p1)
			{
				caveRaidSliderItemUIController.SetState(CaveRaidSliderItemUIController.EState.Completed);
			}
			else if (i > p1)
			{
				caveRaidSliderItemUIController.SetState(CaveRaidSliderItemUIController.EState.NotArrived);
			}
			else
			{
				caveRaidSliderItemUIController.SetState(p2);
			}
		}
	}

	public void SetPos(float p1)
	{
		float t = Mathf.InverseLerp(m_curNodeInfo.startPos, m_curNodeInfo.endPos, p1);
		t = Mathf.Lerp(m_curNodeInfo.startRate, m_curNodeInfo.endRate, t);
		SetFillAmmount(m_curNodeInfo.index, t);
	}

	public void AddSliderNode(int p1, float p2, float p3, float p4, float p5)
	{
		m_curNodeInfo.index = p1;
		m_curNodeInfo.startPos = p2;
		m_curNodeInfo.endPos = p3;
		m_curNodeInfo.startRate = p4;
		m_curNodeInfo.endRate = p5;
	}

	private void SetFillAmmount(float p1)
	{
		if ((double)Mathf.Abs(m_fillImage.fillAmount - p1) > 0.0001)
		{
			m_fillImage.fillAmount = p1;
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CaveRaidSliderItemUIController p2 = GameObjectUtility.AddControllerToGameObject<CaveRaidSliderItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}
}
