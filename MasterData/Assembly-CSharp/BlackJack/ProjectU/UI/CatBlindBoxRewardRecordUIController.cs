using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatBlindBoxRewardRecordUIController : UIControllerBase
{
	private readonly List<PrizeHistoryInfo> m_recordList = new List<PrizeHistoryInfo>();

	public Action ActionOnRewardRecordClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_itemPool;

	[AutoBind("./Detail/DescScrollView/Viewport/Part1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefabObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.EventOnPoolObjectCreated -= OnRecordItemCreate;
		m_itemPool.EventOnPoolObjectCreated += OnRecordItemCreate;
		m_itemPool.CreatePools();
		m_itemPrefabObj.SetActiveSafely(p2: false);
		m_closeBtn.AddClickListener(OnClose);
		m_blackBGBtn.AddClickListener(OnClose);
	}

	public override void Clear()
	{
		base.Clear();
		m_recordList.Clear();
	}

	public void Show(PrizePoolInfo p1)
	{
		FillContent(p1);
		m_rootStateCtrl.SetToUIStateExtra("Show");
	}

	public void Switch(PrizePoolInfo p1)
	{
		FillContent(p1);
	}

	public void Close(Action p1)
	{
		m_rootStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void FillContent(PrizePoolInfo p1)
	{
		m_recordList.Clear();
		m_recordList.AddRange(p1.PoolRewardRecords);
		m_recordList.Sort(recordSortor);
		m_scrollView.totalCount = m_recordList.Count;
		m_scrollView.RefillCells();
	}

	private void OnRecordItemCreate(string p1, GameObject p2)
	{
		GameObjectUtility.AddControllerToGameObject<CatBlindBoxRewardRecordItemController>(p2).EventOnUIItemUpdate = OnRecordItemUpdate;
	}

	private void OnRecordItemUpdate(CatBlindBoxRewardRecordItemController p1)
	{
		if ((bool)p1)
		{
			p1.UpdateView(m_recordList.GetValueSafely(p1.ItemIndex));
		}
	}

	private int recordSortor(PrizeHistoryInfo p1, PrizeHistoryInfo p2)
	{
		if (p1.RewardTime > p2.RewardTime)
		{
			return -1;
		}
		if (p1.RewardTime == p2.RewardTime)
		{
			return 0;
		}
		return 1;
	}

	private void OnClose()
	{
		if (ActionOnRewardRecordClose != null)
		{
			ActionOnRewardRecordClose();
		}
	}
}
