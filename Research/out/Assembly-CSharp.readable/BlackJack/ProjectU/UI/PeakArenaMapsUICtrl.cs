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
		m_itemPrefab.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<PracticeMapUIData> p1)
	{
		m_mapDatas = p1;
		RefreshListView();
	}

	private void RefreshListView(bool p1 = true)
	{
		m_scrollRect.totalCount = ((m_mapDatas != null) ? m_mapDatas.Count : 0);
		m_scrollRect.RefillCells((!p1) ? m_scrollRect.StartItemIndex : 0, p1);
	}

	private void OnItemCreate(string p1, GameObject p2)
	{
		GameObjectUtility.AddControllerToGameObject<BattlePracticeSelectMapItemUIController>(p2).EventOnItemUpdate += OnItemUpdate;
	}

	private void OnItemUpdate(BattlePracticeSelectMapItemUIController p1)
	{
		if ((bool)p1)
		{
			PracticeMapUIData valueSafely = m_mapDatas.GetValueSafely(p1.ItemIndex);
			p1.RefreshView(valueSafely);
			p1.SetSelect(p1: false);
		}
	}
}
