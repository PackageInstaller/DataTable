using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMapsUICtrl : UIControllerBase
{
	private List<PracticeMapUIData> m_mapDatas;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./Detail/ItemScrollView/Viewport/Content/BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnItemCreate;
		m_objPool.CreatePools();
		m_itemPrefab.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<PracticeMapUIData> _1)
	{
		m_mapDatas = _1;
		RefreshListView();
	}

	private void RefreshListView(bool _1 = true)
	{
		m_scrollRect.totalCount = ((m_mapDatas != null) ? m_mapDatas.Count : 0);
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
	}

	private void OnItemCreate(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<BattlePracticeSelectMapItemUIController>(_1).EventOnItemUpdate += OnItemUpdate;
	}

	private void OnItemUpdate(BattlePracticeSelectMapItemUIController _1)
	{
		if ((bool)_1)
		{
			PracticeMapUIData valueSafely = m_mapDatas.GetValueSafely(_1.ItemIndex);
			_1.RefreshView(valueSafely);
			_1.SetSelect(_1: false);
		}
	}
}
