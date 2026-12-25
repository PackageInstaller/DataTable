using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeSelectMapUIController : UIControllerBase
{
	private int m_selectBattleScene;

	private List<PracticeMapUIData> m_mapDatas;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./Detail/ItemScrollView/Viewport/Content/BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	public int selectBattleScene => m_selectBattleScene;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnItemCreate;
		m_objPool.CreatePools();
		m_itemPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_mapDatas = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<PracticeMapUIData> p1)
	{
		m_mapDatas = p1;
		if (p1 != null && p1.Count > 0)
		{
			m_selectBattleScene = p1.get_Item(0).battleSceneId;
		}
		else
		{
			m_selectBattleScene = 0;
		}
		RefreshListView();
	}

	private void RefreshListView(bool p1 = true)
	{
		m_scrollRect.totalCount = ((m_mapDatas != null) ? m_mapDatas.Count : 0);
		m_scrollRect.RefillCells((!p1) ? m_scrollRect.StartItemIndex : 0, p1);
	}

	private void OnItemCreate(string p1, GameObject p2)
	{
		BattlePracticeSelectMapItemUIController battlePracticeSelectMapItemUIController = GameObjectUtility.AddControllerToGameObject<BattlePracticeSelectMapItemUIController>(p2);
		battlePracticeSelectMapItemUIController.EventOnItemUpdate += OnItemUpdate;
		battlePracticeSelectMapItemUIController.EventOnItemClick += OnItemClick;
	}

	private void OnItemUpdate(BattlePracticeSelectMapItemUIController p1)
	{
		if ((bool)p1)
		{
			PracticeMapUIData valueSafely = m_mapDatas.GetValueSafely(p1.ItemIndex);
			p1.RefreshView(valueSafely);
			p1.SetSelect(valueSafely != null && valueSafely.battleSceneId == m_selectBattleScene);
		}
	}

	private void OnItemClick(BattlePracticeSelectMapItemUIController p1)
	{
		if (!(p1 == null))
		{
			m_selectBattleScene = m_mapDatas.GetValueSafely(p1.ItemIndex)?.battleSceneId ?? 0;
			RefreshListView(p1: false);
		}
	}
}
