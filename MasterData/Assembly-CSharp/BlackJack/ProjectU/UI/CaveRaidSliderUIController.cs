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

	public void UpdateView(CaveRaidChapterInfo _1, int _1)
	{
		m_chapterInfo = _1;
		m_bossItemPool.ReleaseAll();
		m_eventItemPool.ReleaseAll();
		m_battleItemPool.ReleaseAll();
		m_itemCtrlList.Clear();
		int count = m_chapterInfo.nodeInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			CaveRaidNodeInfo caveRaidNodeInfo = m_chapterInfo.nodeInfoList.get_Item(i);
			CaveRaidSliderItemUIController itemCtrl = GetItemCtrl(caveRaidNodeInfo);
			float horzRatePos = (float)(i + 1) / (float)count;
			itemCtrl.SetHorzRatePos(horzRatePos);
			m_itemCtrlList.Add(itemCtrl);
		}
		SetFillAmmount(_1, 0f);
		SetItemState(_1, CaveRaidSliderItemUIController.EState.NotArrived);
	}

	public CaveRaidSliderItemUIController GetItemCtrl(CaveRaidNodeInfo _1)
	{
		switch (_1.nodeType)
		{
		case MountainNodeType.MountainNodeType_Battle:
			if (_1 is CaveRaidBattleNodeInfo caveRaidBattleNodeInfo && caveRaidBattleNodeInfo.config.Type == MountainBattleNodeType.MountainBattleNodeType_Boss)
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

	public void SetFillAmmount(int _1, float _1)
	{
		SetFillAmmount(((float)_1 + _1) / (float)m_chapterInfo.nodeInfoList.Count);
	}

	public void SetFillAmmount(CaveRaidNodeInfo _1, float _1)
	{
		int num = m_chapterInfo.nodeInfoList.IndexOf(_1);
		SetFillAmmount(((float)num + _1) / (float)m_chapterInfo.nodeInfoList.Count);
	}

	public void SetItemState(int _1, CaveRaidSliderItemUIController.EState _1)
	{
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			CaveRaidSliderItemUIController caveRaidSliderItemUIController = m_itemCtrlList.get_Item(i);
			if (i < _1)
			{
				caveRaidSliderItemUIController.SetState(CaveRaidSliderItemUIController.EState.Completed);
			}
			else if (i > _1)
			{
				caveRaidSliderItemUIController.SetState(CaveRaidSliderItemUIController.EState.NotArrived);
			}
			else
			{
				caveRaidSliderItemUIController.SetState(_1);
			}
		}
	}

	public void SetPos(float _1)
	{
		float t = Mathf.InverseLerp(m_curNodeInfo.startPos, m_curNodeInfo.endPos, _1);
		t = Mathf.Lerp(m_curNodeInfo.startRate, m_curNodeInfo.endRate, t);
		SetFillAmmount(m_curNodeInfo.index, t);
	}

	public void AddSliderNode(int _1, float _1, float _1, float _1, float _1)
	{
		m_curNodeInfo.index = _1;
		m_curNodeInfo.startPos = _1;
		m_curNodeInfo.endPos = _1;
		m_curNodeInfo.startRate = _1;
		m_curNodeInfo.endRate = _1;
	}

	private void SetFillAmmount(float _1)
	{
		if ((double)Mathf.Abs(m_fillImage.fillAmount - _1) > 0.0001)
		{
			m_fillImage.fillAmount = _1;
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CaveRaidSliderItemUIController caveRaidSliderItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidSliderItemUIController>(_1.obj);
		_1.AddComponent(caveRaidSliderItemUIController);
	}
}
