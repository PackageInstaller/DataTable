using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainAbbys : UIModule
{
	private const string GO_EXIT = "go_exit";

	private const string ON_CLICK_EXIT = "onClick_exit";

	private const string TXT_LEVEL_ROAD = "txt_levelRoad";

	private GameObjectBinderWrapBool m_go_exit;

	private LButtonBinderWrap<UnityAction> m_onClickExit;

	private LTextMeshProUGUIBinderWrap<string> m_levelRoadText;

	private AbbysStore m_abbysStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_go_exit = new GameObjectBinderWrapBool("go_exit", bind);
		m_onClickExit = new LButtonBinderWrap<UnityAction>("onClick_exit", bind);
		m_levelRoadText = new LTextMeshProUGUIBinderWrap<string>("txt_levelRoad", bind);
	}

	public override void Created()
	{
		m_onClickExit.Add = OnClickExit;
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AbyssProgressState abyssProgressState = m_abbysStore.AbyssProgressState;
		m_levelRoadText.Value = string.Format("{0} {1}", m_abbysStore.curFightLevelCfg.name, string.Format(TDWordsTable.GetData("ui_notice_abbys_levelsub_name").words.value, abyssProgressState.roadIndex + 1));
	}

	private void OnClickExit()
	{
		UIManager.Open<pageAbbysInsideSinglePause>();
	}
}
