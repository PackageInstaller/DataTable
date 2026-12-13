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
		m_itemPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_mapDatas = null;
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<PracticeMapUIData> _1)
	{
		m_mapDatas = _1;
		if (_1 != null && _1.Count > 0)
		{
			m_selectBattleScene = _1.get_Item(0).battleSceneId;
		}
		else
		{
			m_selectBattleScene = 0;
		}
		RefreshListView();
	}

	private void RefreshListView(bool _1 = true)
	{
		m_scrollRect.totalCount = ((m_mapDatas != null) ? m_mapDatas.Count : 0);
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
	}

	private void OnItemCreate(string _1, GameObject _1)
	{
		BattlePracticeSelectMapItemUIController battlePracticeSelectMapItemUIController = GameObjectUtility.AddControllerToGameObject<BattlePracticeSelectMapItemUIController>(_1);
		battlePracticeSelectMapItemUIController.EventOnItemUpdate += OnItemUpdate;
		battlePracticeSelectMapItemUIController.EventOnItemClick += OnItemClick;
	}

	private void OnItemUpdate(BattlePracticeSelectMapItemUIController _1)
	{
		if ((bool)_1)
		{
			PracticeMapUIData valueSafely = m_mapDatas.GetValueSafely(_1.ItemIndex);
			_1.RefreshView(valueSafely);
			_1.SetSelect(valueSafely != null && valueSafely.battleSceneId == m_selectBattleScene);
		}
	}

	private void OnItemClick(BattlePracticeSelectMapItemUIController _1)
	{
		if (!(_1 == null))
		{
			m_selectBattleScene = m_mapDatas.GetValueSafely(_1.ItemIndex)?.battleSceneId ?? 0;
			RefreshListView(_1: false);
		}
	}
}
