using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageWorldMapLv")]
public class PageWorldMapLv : Page
{
	private const string ON_CLICK_ENABLE = "onClick_Enable";

	private const string ON_MAP_LV_CONTENT_ROOT = "onMapLvContent_Root";

	private const string ON_MAP_LV_TAB_ROOT = "onMapLvTab_Root";

	private const string GO_TIP = "go_tip";

	private const string GO_BTN = "go_btn";

	private const string GO_CurLvTIP = "go_curLvtip";

	private const string GO_LeftBtn = "go_LeftBtn";

	private const string GO_RightBtn = "go_RightBtn";

	private const string ON_CLICK_Left = "onClick_Left";

	private const string ON_CLICK_Right = "onClick_Right";

	private const string ON_CLICK_Close = "onClick_Close";

	private LButtonBinderWrap<UnityAction> m_onClickEnable;

	private ModuleMapLvContent m_mapLvContentRoot;

	private MapLvTabGroup_New m_mapLvTabGroupRoot;

	private GameObjectBinderWrapBool m_goTip;

	private GameObjectBinderWrapBool m_goBtn;

	private GameObjectBinderWrapBool m_goCurLvTip;

	private GameObjectBinderWrapBool m_goLeftBtn;

	private GameObjectBinderWrapBool m_goRightBtn;

	private LButtonBinderWrap<UnityAction> m_onClickLeft;

	private LButtonBinderWrap<UnityAction> m_onClickRight;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private const string AnimOut = "anim_worldlevel_out";

	private const string AnimOutSwitch = "anim_worldlevel_out_1";

	private const string TimerClose = "page_worldmaplv_close";

	private const float CloseDelaySec = 0.234f;

	private const float SwitchCloseDelaySec = 1.166f;

	private int m_worldMapId;

	private TimerComponent m_timer;

	private bool m_isClosing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickEnable = new LButtonBinderWrap<UnityAction>("onClick_Enable", bind);
		m_mapLvContentRoot = AddModule<ModuleMapLvContent, GameObject>(this, bind.Get<UIBinding>("onMapLvContent_Root")?.gameObject);
		m_mapLvTabGroupRoot = AddModule<MapLvTabGroup_New, GameObject>(this, bind.Get<UIBinding>("onMapLvTab_Root")?.gameObject);
		m_goTip = new GameObjectBinderWrapBool("go_tip", bind);
		m_goBtn = new GameObjectBinderWrapBool("go_btn", bind);
		m_goCurLvTip = new GameObjectBinderWrapBool("go_curLvtip", bind);
		m_goLeftBtn = new GameObjectBinderWrapBool("go_LeftBtn", bind);
		m_goRightBtn = new GameObjectBinderWrapBool("go_RightBtn", bind);
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClick_Left", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClick_Right", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_Close", bind);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_isClosing = false;
		m_timer?.RemoveTimer("page_worldmaplv_close");
		m_worldMapId = 0;
		int mapId = 0;
		if (options is WorldMapLvUIOptions { mapId: >0 } worldMapLvUIOptions)
		{
			mapId = worldMapLvUIOptions.mapId;
		}
		else if (!MapLvTabDataBuilder.TryGetFirstMapId(out mapId))
		{
			return;
		}
		m_worldMapId = mapId;
		int worldNowLevelByMapId = WorldAdapter.GetWorldNowLevelByMapId(mapId);
		List<MapLvTabData> list = MapLvTabDataBuilder.FromWorldDifficultyCityTable(mapId, worldNowLevelByMapId);
		if (list.Count > 0)
		{
			int num = MapLvTabDataBuilder.SelectListIndexForDifficultLv(list, worldNowLevelByMapId);
			m_mapLvTabGroupRoot.SetData(list, num, centerSelectedWithoutTween: true);
			RefreshUnlockGoByDifficultLv(list.get_Item(num).difficultLv);
			RefreshTabNavButtons();
		}
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickEnable.Add = OnClickEnable;
		m_onClickLeft.Add = OnClickTabPrev;
		m_onClickRight.Add = OnClickTabNext;
		m_onClickClose.Add = OnClickClose;
		if (m_mapLvTabGroupRoot != null)
		{
			m_mapLvTabGroupRoot.OnSelectedTabIdChanged += OnWorldMapDifficultyTabChanged;
		}
		InputManager.AddKeyListener(EInputKeyType.EPageWorldMapLvCurrentLevel, HandleCurrentLevel);
	}

	public override void OnClose()
	{
		m_timer?.RemoveTimer("page_worldmaplv_close");
		if (m_mapLvTabGroupRoot != null)
		{
			m_mapLvTabGroupRoot.OnSelectedTabIdChanged -= OnWorldMapDifficultyTabChanged;
		}
		m_onClickEnable.Remove = OnClickEnable;
		m_onClickLeft.Remove = OnClickTabPrev;
		m_onClickRight.Remove = OnClickTabNext;
		m_onClickClose.Remove = OnClickClose;
		InputManager.RemoveKeyListener(EInputKeyType.EPageWorldMapLvCurrentLevel, HandleCurrentLevel);
		if (options is WorldMapLvUIOptions { pageBigMap: not null } worldMapLvUIOptions)
		{
			worldMapLvUIOptions.pageBigMap.RefreshBottomInfo();
		}
		base.OnClose();
	}

	private void OnWorldMapDifficultyTabChanged(int difficultLv)
	{
		if (m_worldMapId != 0)
		{
			m_mapLvContentRoot?.RefreshFromTables(m_worldMapId, difficultLv);
			RefreshUnlockGoByDifficultLv(difficultLv);
			RefreshTabNavButtons();
		}
	}

	private void OnClickTabPrev()
	{
		m_mapLvTabGroupRoot?.TrySelectPreviousTab();
	}

	private void OnClickTabNext()
	{
		m_mapLvTabGroupRoot?.TrySelectNextTab();
	}

	private void OnClickClose()
	{
		PlayCloseOutAndClose(0.234f);
	}

	private void PlayCloseOutAndClose(float delaySec)
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			m_timer?.RemoveTimer("page_worldmaplv_close");
			PlayAnimation("anim_worldlevel_out");
			m_timer.AddTimerOnce("page_worldmaplv_close", (float _) =>
			{
				UIManager.Close("PageWorldMapLv", null, null, igNoreAnim: true);
			}, delaySec);
		}
	}

	private void PlayCloseOutSwitchAndOpenChangePage(int toLv)
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			m_timer?.RemoveTimer("page_worldmaplv_close");
			PlayAnimation("anim_worldlevel_out_1");
			UIManager.Open("PageWorldLevelChange", new WorldLevelChangeUIOptions
			{
				mapId = m_worldMapId,
				difficultLv = toLv,
				txtLevel = MapLvTabDataBuilder.RomanNumeralForDifficultLv(toLv)
			});
			m_timer.AddTimerOnce("page_worldmaplv_close", (float _) =>
			{
				UIManager.Close("PageWorldMapLv", null, null, igNoreAnim: true);
			}, 1.166f);
		}
	}

	private void RefreshTabNavButtons()
	{
		if (m_mapLvTabGroupRoot == null)
		{
			m_goLeftBtn.Value = false;
			m_goRightBtn.Value = false;
			return;
		}
		int tabCount = m_mapLvTabGroupRoot.TabCount;
		if (tabCount <= 1)
		{
			m_goLeftBtn.Value = false;
			m_goRightBtn.Value = false;
		}
		else
		{
			int currentListIndex = m_mapLvTabGroupRoot.GetCurrentListIndex();
			m_goLeftBtn.Value = currentListIndex > 0;
			m_goRightBtn.Value = currentListIndex < tabCount - 1;
		}
	}

	private void RefreshUnlockGoByDifficultLv(int difficultLv)
	{
		if (m_worldMapId == 0 || !WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(m_worldMapId, difficultLv, out var row))
		{
			m_goBtn.Value = false;
			m_goTip.Value = true;
			return;
		}
		bool flag = difficultLv == WorldAdapter.GetWorldNowLevelByMapId(m_worldMapId);
		m_goCurLvTip.Value = flag;
		string condition = row.condition;
		bool flag2 = string.IsNullOrEmpty(condition) || WorldAdapter.CheckConditionIsComplete(condition, isGroup: true);
		m_goBtn.Value = flag2 && !flag;
		m_goTip.Value = !flag2 && !flag;
	}

	private void OnClickEnable()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) || AzurWorld.EnemyGroupMgr.IsAnyEnemyGroupExitBattleGoingHome())
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1024).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		else
		{
			if (m_worldMapId == 0 || m_mapLvTabGroupRoot == null || m_isClosing)
			{
				return;
			}
			int toLv = m_mapLvTabGroupRoot.SelectedDifficultLv;
			if (toLv < 0 || WorldAdapter.GetWorldNowLevelByMapId(m_worldMapId) == toLv)
			{
				return;
			}
			WorldDifficultyInfo worldDifficultyInfo = ProtoFactory.Get<WorldDifficultyInfo>();
			worldDifficultyInfo.mapId = (uint)m_worldMapId;
			worldDifficultyInfo.difficulty = (uint)toLv;
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldDifficultySwitch, worldDifficultyInfo, (int errorCode, object rspData) =>
			{
				if (errorCode == 0)
				{
					WorldAdapter.ShowFlyMsg("world_difficulty_change_complete", isWordsKey: true);
					PlayCloseOutSwitchAndOpenChangePage(toLv);
				}
			});
		}
	}

	private void HandleCurrentLevel(bool isPress)
	{
		if (isPress)
		{
			int worldNowLevelByMapId = WorldAdapter.GetWorldNowLevelByMapId(m_worldMapId);
			worldNowLevelByMapId--;
			worldNowLevelByMapId = ((worldNowLevelByMapId >= 0) ? worldNowLevelByMapId : 0);
			m_mapLvTabGroupRoot.TrySelectListIndex(worldNowLevelByMapId);
		}
	}
}
