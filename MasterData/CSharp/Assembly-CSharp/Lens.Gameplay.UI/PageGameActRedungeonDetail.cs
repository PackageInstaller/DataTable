using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonDetail")]
public class PageGameActRedungeonDetail : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_MACHINE = "active_machine";

	protected const string TXT_MACHINE = "txt_machine";

	protected const string ACTIVE_NORMAL = "active_normal";

	protected const string ACTIVE_HARD = "active_hard";

	protected const string ACTIVE_LEFT = "active_left";

	protected const string OFFSET_CONTENT = "offset_content";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeMachine;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMachine;

	protected GameObjectBinderWrapBool m_activeNormal;

	protected GameObjectBinderWrapBool m_activeHard;

	protected GameObjectBinderWrapBool m_activeLeft;

	protected RectTransformBinderWrapVector2 m_offsetContent;

	protected const string LIST_FINISH_CONDITION = "list_finishCondition";

	protected const string RECT_MODULE_TEAM = "rect_module_team";

	protected LList m_listFinishCondition;

	protected RectTransform m_rectModuleTeam;

	private readonly Vector2 hasDescPosition = new Vector2(301.5f, 38f);

	private readonly Vector2 noDescPosition = new Vector2(301.5f, 50.9f);

	private TableComponent<CellDungeonMaterialStarInfo> m_DungeonConditionTable;

	private DungeonEntrustSetTroopShow m_moduleTeam;

	private int m_levelId;

	private RepeatEventLevelMode m_levelModel;

	private TDRepeatEventLevel m_tdLevel;

	private TDDungeon m_tdDungeon;

	private TDStaminaChestDrop tdChestDrop;

	private uint m_starNum;

	private List<uint> dungeonStarCompleteList;

	private int m_countdownTimerId = -1;

	private double m_endTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFinishCondition = bind.GetComponent<LList>("list_finishCondition");
		m_rectModuleTeam = bind.GetComponent<RectTransform>("rect_module_team");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeMachine = new GameObjectBinderWrapBool("active_machine", bind);
		m_txtMachine = new LTextMeshProUGUIBinderWrap<string>("txt_machine", bind);
		m_activeNormal = new GameObjectBinderWrapBool("active_normal", bind);
		m_activeHard = new GameObjectBinderWrapBool("active_hard", bind);
		m_activeLeft = new GameObjectBinderWrapBool("active_left", bind);
		m_offsetContent = new RectTransformBinderWrapVector2("offset_content", bind);
	}

	public override void Created()
	{
		m_moduleTeam = AddModule<DungeonEntrustSetTroopShow, GameObject>(this, m_rectModuleTeam.gameObject);
		m_moduleTeam.EditMode(OnStartEnterDungeon, null, null, 1, 0uL);
		DungeonEntrustSetTroopShow moduleTeam = m_moduleTeam;
		moduleTeam.OnOpenEditorPage = (Action<DungeonEntrustSetTroop.EEditType>)Delegate.Combine(moduleTeam.OnOpenEditorPage, new Action<DungeonEntrustSetTroop.EEditType>(OnEditorPageOpen));
		DungeonEntrustSetTroopShow moduleTeam2 = m_moduleTeam;
		moduleTeam2.OnCloseEditorPage = (Action)Delegate.Combine(moduleTeam2.OnCloseEditorPage, new Action(OnEditorTeamPageClose));
		m_DungeonConditionTable = AddComponent<TableComponent<CellDungeonMaterialStarInfo>>();
		m_listFinishCondition.onAddHandler = OnConditionListAddCell;
	}

	public override void OnClose()
	{
		StopCountdown();
		ClearAllModules();
		DungeonEntrustSetTroopShow moduleTeam = m_moduleTeam;
		moduleTeam.OnOpenEditorPage = (Action<DungeonEntrustSetTroop.EEditType>)Delegate.Remove(moduleTeam.OnOpenEditorPage, new Action<DungeonEntrustSetTroop.EEditType>(OnEditorPageOpen));
		DungeonEntrustSetTroopShow moduleTeam2 = m_moduleTeam;
		moduleTeam2.OnCloseEditorPage = (Action)Delegate.Remove(moduleTeam2.OnCloseEditorPage, new Action(OnEditorTeamPageClose));
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		RefreshLevelUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		StopCountdown();
		m_countdownTimerId = TimerMgr.instance.Repeat(RepeatUpdateActTime, 1f);
		RepeatUpdateActTime(0f);
	}

	public void OnRefreshTopBar()
	{
		m_moduleTeam?.UpdateTopBar();
	}

	private void InitData()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		m_endTime = 0.0;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(store.GetEventId());
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			m_endTime = endTime;
		}
		if (options is PageGameActRedungeonDetailParams pageGameActRedungeonDetailParams)
		{
			m_levelId = pageGameActRedungeonDetailParams.levelId;
			m_tdLevel = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		}
		m_levelModel = store.GetLevelModel(m_levelId);
		int num = ((m_levelModel != RepeatEventLevelMode.Normal) ? m_tdLevel.hardDungeonId : m_tdLevel.normalDungeonId);
		m_tdDungeon = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(num);
		m_starNum = (uint)store.GetLevelStarNumByMode(m_levelId, m_levelModel);
		dungeonStarCompleteList = AzurWorld.DungeonEntrustManager.GetMainEntrustStarCompleteList(num);
	}

	private void RepeatUpdateActTime(float _)
	{
		if (m_endTime <= TimeUtility.NowServer)
		{
			StopCountdown();
			UIManager.Close(name);
		}
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private void RefreshLevelUI()
	{
		bool flag = false;
		if (m_levelModel == RepeatEventLevelMode.Normal)
		{
			m_txtName.Value = m_tdLevel.normalName.value;
			if (m_tdLevel.normalDesc != null && !string.IsNullOrEmpty(m_tdLevel.normalDesc.value))
			{
				flag = true;
				m_activeMachine.Value = true;
				m_txtMachine.Value = m_tdLevel.normalDesc.value;
			}
			else
			{
				m_activeMachine.Value = false;
			}
			m_activeNormal.Value = true;
			m_activeHard.Value = false;
		}
		else
		{
			m_txtName.Value = m_tdLevel.hardName.value;
			if (m_tdLevel.hardDesc != null && !string.IsNullOrEmpty(m_tdLevel.hardDesc.value))
			{
				flag = true;
				m_activeMachine.Value = true;
				m_txtMachine.Value = m_tdLevel.hardDesc.value;
			}
			else
			{
				m_activeMachine.Value = false;
			}
			m_activeNormal.Value = false;
			m_activeHard.Value = true;
		}
		m_offsetContent.Value = (flag ? hasDescPosition : noDescPosition);
		RefreshDungeonCondition();
	}

	private void RefreshDungeonCondition()
	{
		m_listFinishCondition.totalCount = 3;
		m_listFinishCondition.ReloadData();
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim)
	{
		CellDungeonMaterialStarInfo cellDungeonMaterialStarInfo = m_DungeonConditionTable.Spawn(go, index);
		if (index < 0)
		{
			return;
		}
		List<string> challengeConditionList = m_tdDungeon.GetChallengeConditionList();
		LangString langString = m_tdDungeon.challengeDes.SafeGetDataSlient(index);
		_ = challengeConditionList?.Count;
		if (challengeConditionList != null)
		{
			string desc = "";
			if (index < challengeConditionList.Count)
			{
				desc = langString.value;
			}
			int num = 1 << index;
			bool complete = (m_starNum & num) == num;
			CellDungeonMaterialStarInfoParam param = new CellDungeonMaterialStarInfoParam
			{
				complete = complete,
				desc = desc,
				rewardIcon = "",
				rewardCountStr = string.Empty,
				useUIStateController = true
			};
			cellDungeonMaterialStarInfo.Refresh(param);
		}
		else
		{
			CellDungeonMaterialStarInfoParam param2 = new CellDungeonMaterialStarInfoParam
			{
				complete = false,
				desc = string.Empty,
				rewardIcon = "",
				rewardCountStr = string.Empty,
				useUIStateController = true
			};
			cellDungeonMaterialStarInfo.Refresh(param2);
		}
	}

	private void OnStartEnterDungeon()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		store.ReqCSProtoEnterLevelDungeon(chapterId: (uint)store.GetChapterByLevelId(m_levelId), activityId: (uint)store.GetEventId(), levelId: (uint)m_levelId, model: (uint)m_levelModel);
		PageGameActRedungeonLevelParam pageGameActRedungeonLevelParam = ClassManager.Get<PageGameActRedungeonLevelParam>();
		pageGameActRedungeonLevelParam.OnReset();
		pageGameActRedungeonLevelParam.levelId = m_levelId;
		pageGameActRedungeonLevelParam.isRestorePageAct = true;
		AzurWorld.UIRestoreMgr.TagUIRestoreData("PageGameActRedungeonLevel", pageGameActRedungeonLevelParam);
	}

	public void OnEditorPageOpen(DungeonEntrustSetTroop.EEditType editType)
	{
		m_activeLeft.Value = false;
	}

	public void OnEditorTeamPageClose()
	{
		m_activeLeft.Value = true;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		m_moduleTeam.RequestClosePage(name);
	}
}
