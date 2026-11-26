using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioStoryItem : UIModule
{
	private const string BTN_ITEM_BG = "btnItemBg";

	private const string TXT_STORY_NAME = "txtStoryName";

	private const string IMG_COMPLETE = "imgComplete";

	private const string IMG_MASK = "imgMask";

	private const string IMG_LOCK_TYPE_QUEST = "imgLockTypeQuest";

	private const string IMG_LOCK_TYPE_COUNT_DOWN = "imgLockTypeCountDown";

	private const string TXT_LOCK_DESC_QUEST = "txtLockDescQuest";

	private const string TXT_LOCK_DESC_COUNT_DOWN = "txtLockDescCountDown";

	private const string IMG_ITEM_BG = "imgItemBg";

	private LButtonBinderWrap<UnityAction> m_btnItemBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtStoryName;

	private GameObjectBinderWrapBool m_imgComplete;

	private GameObjectBinderWrapBool m_imgMask;

	private GameObjectBinderWrapBool m_imgLockTypeQuest;

	private GameObjectBinderWrapBool m_imgLockTypeCountDown;

	private LTextMeshProUGUIBinderWrap<string> m_txtLockDescQuest;

	private LTextMeshProUGUIBinderWrap<string> m_txtLockDescCountDown;

	private LImageBinderWrap<string> m_imgItemBg;

	private TimerComponent m_timerCom;

	private CellScenarioStoryItemOpts m_uiData;

	private const string CELL_SCENARIO_STORYITEM_COUNTDOWN_TIMER = "Cell_Scenario_Story_Item_CountDown_Timer";

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItemBg = new LButtonBinderWrap<UnityAction>("btnItemBg", bind);
		m_txtStoryName = new LTextMeshProUGUIBinderWrap<string>("txtStoryName", bind);
		m_imgComplete = new GameObjectBinderWrapBool("imgComplete", bind);
		m_imgMask = new GameObjectBinderWrapBool("imgMask", bind);
		m_imgLockTypeQuest = new GameObjectBinderWrapBool("imgLockTypeQuest", bind);
		m_imgLockTypeCountDown = new GameObjectBinderWrapBool("imgLockTypeCountDown", bind);
		m_txtLockDescQuest = new LTextMeshProUGUIBinderWrap<string>("txtLockDescQuest", bind);
		m_txtLockDescCountDown = new LTextMeshProUGUIBinderWrap<string>("txtLockDescCountDown", bind);
		m_imgItemBg = new LImageBinderWrap<string>("imgItemBg", bind);
	}

	public override void Created()
	{
		m_btnItemBg.Add = OnBtnItemBg;
		m_timerCom = AddComponent<TimerComponent>();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_timerCom.AddTimer("Cell_Scenario_Story_Item_CountDown_Timer", OnTimerTick, 1f);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_timerCom.RemoveTimer("Cell_Scenario_Story_Item_CountDown_Timer");
	}

	public void SetData(CellScenarioStoryItemOpts opts)
	{
		m_uiData = opts;
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(m_uiData.startingId);
		m_imgItemBg.Value = ((data != null && data.startingPic.Length != 0) ? data.startingPic[0] : string.Empty);
		m_txtStoryName.Value = ((data != null) ? data.startingName.value : string.Empty);
		m_imgComplete.Value = m_uiData.isComplted;
		m_txtLockDescQuest.Value = m_uiData.GetUnLockStr();
		m_txtLockDescCountDown.Value = m_uiData.GetUnLockStr();
		m_imgMask.Value = m_uiData.unLockType != EModuleScenarioStoryUnLockType.Opened;
		m_imgLockTypeQuest.Value = m_uiData.unLockType == EModuleScenarioStoryUnLockType.Condition;
		m_imgLockTypeCountDown.Value = m_uiData.unLockType == EModuleScenarioStoryUnLockType.TimeCD;
	}

	private void OnBtnItemBg()
	{
		if (m_uiData.unLockType == EModuleScenarioStoryUnLockType.Opened)
		{
			VarList.Get().AddInt(m_uiData.startingId);
		}
	}

	private void OnTimerTick(float deltaTime)
	{
		if (m_uiData != null)
		{
			m_txtLockDescCountDown.Value = m_uiData.GetUnLockStr();
		}
	}
}
