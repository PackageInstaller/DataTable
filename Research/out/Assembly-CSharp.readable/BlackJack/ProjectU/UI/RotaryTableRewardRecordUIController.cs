using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableRewardRecordUIController : UIControllerBase
{
	private List<DiceHistoryInfo> m_recordList = new List<DiceHistoryInfo>();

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
		m_itemPool.EventOnPoolObjectCreated += OnRecordItemCreate;
		m_itemPool.CreatePools();
		m_itemPrefabObj.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_recordList.Clear();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView()
	{
		UpdateRecord();
		m_scrollView.totalCount = m_recordList.Count;
		m_scrollView.RefillCells();
	}

	private void OnRecordItemCreate(string p1, GameObject p2)
	{
		GameObjectUtility.AddControllerToGameObject<RotaryTableRewardRecordItemController>(p2).EventOnUIItemUpdate = OnRecordItemUpdate;
	}

	private void OnRecordItemUpdate(RotaryTableRewardRecordItemController p1)
	{
		if ((bool)p1)
		{
			p1.UpdateView(m_recordList.GetValueSafely(p1.ItemIndex));
		}
	}

	private void UpdateRecord()
	{
		List<DiceHistoryInfo> collection = GameStaticVar.gamePlayer._0024IRD();
		m_recordList.Clear();
		m_recordList.AddRange(collection);
		m_recordList.Sort(recordSortor);
	}

	private int recordSortor(DiceHistoryInfo p1, DiceHistoryInfo p2)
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
}
