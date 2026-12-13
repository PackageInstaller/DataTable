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
		m_itemPrefabObj.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_recordList.Clear();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView()
	{
		UpdateRecord();
		m_scrollView.totalCount = m_recordList.Count;
		m_scrollView.RefillCells();
	}

	private void OnRecordItemCreate(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<RotaryTableRewardRecordItemController>(_1).EventOnUIItemUpdate = OnRecordItemUpdate;
	}

	private void OnRecordItemUpdate(RotaryTableRewardRecordItemController _1)
	{
		if ((bool)_1)
		{
			_1.UpdateView(m_recordList.GetValueSafely(_1.ItemIndex));
		}
	}

	private void UpdateRecord()
	{
		List<DiceHistoryInfo> collection = GameStaticVar.gamePlayer._0024GQD();
		m_recordList.Clear();
		m_recordList.AddRange(collection);
		m_recordList.Sort(recordSortor);
	}

	private int recordSortor(DiceHistoryInfo _1, DiceHistoryInfo _1)
	{
		if (_1.RewardTime > _1.RewardTime)
		{
			return -1;
		}
		if (_1.RewardTime == _1.RewardTime)
		{
			return 0;
		}
		return 1;
	}
}
