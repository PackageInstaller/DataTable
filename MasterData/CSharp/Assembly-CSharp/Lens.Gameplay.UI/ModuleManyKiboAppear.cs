using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleManyKiboAppear : UIModule
{
	protected const string TIME_DOWN_COUNT = "timeDownCount";

	protected const string LEVEL = "level";

	protected const string UP_DESC = "upDesc";

	protected const string UP_ARROW = "upArrow";

	protected const string M_SLIDER = "m_slider";

	protected const string TXT_PROCESS = "txt_process";

	protected const string TIME_DOWN_COUNT_ROOT = "timeDownCountRoot";

	protected const string GO_UP1 = "go_up1";

	protected const string GO_UP2 = "go_up2";

	protected const string GO_UP3 = "go_up3";

	protected const string LEVEL_ROT_SCALE = "levelRotScale";

	protected LTextMeshProUGUIBinderWrap<string> m_timeDownCount;

	protected LTextMeshProUGUIBinderWrap<string> m_level;

	protected LTextMeshProUGUIBinderWrap<string> m_upDesc;

	protected GameObjectBinderWrapBool m_upArrow;

	protected LSliderBinderWrapFloat m_mSlider;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProcess;

	protected GameObjectBinderWrapBool m_timeDownCountRoot;

	protected GameObjectBinderWrapBool m_goUp1;

	protected GameObjectBinderWrapBool m_goUp2;

	protected GameObjectBinderWrapBool m_goUp3;

	protected RectTransformBinderWrapVector3 m_levelRotScale;

	protected const string MODULE_ANIMATION = "moduleAnimation";

	protected Animation m_moduleAnimation;

	private const string AnimIn = "anim_moduleManyKiboAppear_in";

	private const string AnimUp = "anim_moduleManyKiboAppear_up";

	private const string AnimOut = "anim_moduleManyKiboAppear_out";

	private const string SFX_APPEAR = "Play_SFX_System_UI_QiboMassSpawn_Prob_Display";

	private const string SFX_LEVEL_UP = "Play_SFX_System_UI_QiboMassSpawn_Prob_Up";

	private const float TickInterval = 0.2f;

	private const float LevelRefreshDelay = 0.1f;

	private const float OutCloseDelay = 0.167f;

	private const float LowLevelScale = 0.8f;

	private const float HighLevelScale = 1f;

	private const int InfiniteStepNum = -1;

	private static readonly string[] RomanLevels = new string[10] { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

	private MapStore m_mapStore;

	private int m_tickTimerId = -1;

	private int m_hideTimerId = -1;

	private int m_levelRefreshTimerId = -1;

	private int m_shownLevel;

	private bool m_isShowing;

	private bool m_isLevelUpPending;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleAnimation = bind.GetComponent<RectTransform>("moduleAnimation").GetComponent<Animation>();
		m_timeDownCount = new LTextMeshProUGUIBinderWrap<string>("timeDownCount", bind);
		m_level = new LTextMeshProUGUIBinderWrap<string>("level", bind);
		m_upDesc = new LTextMeshProUGUIBinderWrap<string>("upDesc", bind);
		m_upArrow = new GameObjectBinderWrapBool("upArrow", bind);
		m_mSlider = new LSliderBinderWrapFloat("m_slider", bind);
		m_txtProcess = new LTextMeshProUGUIBinderWrap<string>("txt_process", bind);
		m_timeDownCountRoot = new GameObjectBinderWrapBool("timeDownCountRoot", bind);
		m_goUp1 = new GameObjectBinderWrapBool("go_up1", bind);
		m_goUp2 = new GameObjectBinderWrapBool("go_up2", bind);
		m_goUp3 = new GameObjectBinderWrapBool("go_up3", bind);
		m_levelRotScale = new RectTransformBinderWrapVector3("levelRotScale", bind);
	}

	public override void Created()
	{
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_upArrow.Value = true;
		gameObject.SetActive(value: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshManyKiboAppear, OnManyKiboAppearChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshManyKiboAppearProgress, OnManyKiboAppearChanged);
		StartTick();
		RefreshAll();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppear, OnManyKiboAppearChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppearProgress, OnManyKiboAppearChanged);
		StopTick();
		StopHideTimer();
		StopLevelRefreshTimer();
		m_isShowing = false;
		m_shownLevel = 0;
		m_isLevelUpPending = false;
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppear, OnManyKiboAppearChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppearProgress, OnManyKiboAppearChanged);
		StopTick();
		StopHideTimer();
		StopLevelRefreshTimer();
		m_isShowing = false;
		m_shownLevel = 0;
		m_isLevelUpPending = false;
		base.Destroy();
	}

	private void OnManyKiboAppearChanged(EMapStoreEvent id, VarList args)
	{
		RefreshAll();
	}

	private void StartTick()
	{
		StopTick();
		m_tickTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			RefreshAll();
		}, 0.2f);
	}

	private void StopTick()
	{
		if (m_tickTimerId > 0)
		{
			TimerMgr.instance.Stop(m_tickTimerId);
			m_tickTimerId = -1;
		}
	}

	private void RefreshAll()
	{
		ManyKiboAppearData inRangeActiveData = GetInRangeActiveData();
		if (inRangeActiveData == null)
		{
			SetVisible(visible: false);
			return;
		}
		SetVisible(visible: true);
		RefreshCountdown(inRangeActiveData);
		RefreshProgress(inRangeActiveData);
	}

	private ManyKiboAppearData GetInRangeActiveData()
	{
		if (m_mapStore == null)
		{
			return null;
		}
		m_mapStore.RemoveExpiredManyKiboAppears();
		PlayerMapInfo playerMapInfo = AzurWorld.playerMgr?.myPlayerData?.mapData;
		if (playerMapInfo == null)
		{
			return null;
		}
		return m_mapStore.GetInRangeActiveManyKiboAppear(AzurWorld.Instance.CurWorldId, playerMapInfo.GetPlayerPosition());
	}

	private void RefreshCountdown(ManyKiboAppearData data)
	{
		if (data.IsPermanent())
		{
			m_timeDownCountRoot.Value = false;
			return;
		}
		m_timeDownCountRoot.Value = true;
		int num = Mathf.CeilToInt(data.GetRemainSeconds());
		m_timeDownCount.Value = TimeUtility.SecondToString(num);
	}

	private void RefreshProgress(ManyKiboAppearData data)
	{
		if (m_isLevelUpPending)
		{
			return;
		}
		ResolveProgress(data, out var level, out var current, out var nextThreshold);
		if (m_shownLevel > 0 && level > m_shownLevel)
		{
			m_isLevelUpPending = true;
			GameAudioManager.PlaySound("Play_SFX_System_UI_QiboMassSpawn_Prob_Up");
			PlayAnim("anim_moduleManyKiboAppear_up");
			StopLevelRefreshTimer();
			m_levelRefreshTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_levelRefreshTimerId = -1;
				m_isLevelUpPending = false;
				ApplyProgressDisplay(level, current, nextThreshold);
				m_shownLevel = level;
			}, 0.1f);
		}
		else
		{
			ApplyProgressDisplay(level, current, nextThreshold);
			m_shownLevel = level;
		}
	}

	private void ApplyProgressDisplay(int level, int current, int nextThreshold)
	{
		ApplyLevel(level);
		if (nextThreshold == -1)
		{
			m_txtProcess.Value = TDWordsTable.Get("ui_kibo_area_tips_13", current);
			m_mSlider.Value = 1f;
		}
		else
		{
			m_txtProcess.Value = TDWordsTable.Get("ui_kibo_area_tips_02", current, nextThreshold);
			m_mSlider.Value = Mathf.Clamp01((float)current / (float)nextThreshold);
		}
	}

	private void ApplyLevel(int level)
	{
		m_level.Value = ToRoman(level);
		RefreshLevelState(level);
	}

	private void RefreshLevelState(int level)
	{
		float num = ((level >= 3) ? 1f : 0.8f);
		m_levelRotScale.Value = Vector3.one * num;
		m_goUp1.Value = level >= 1;
		m_goUp2.Value = level >= 2;
		m_goUp3.Value = level >= 3;
		if (level >= 3)
		{
			m_upDesc.Value = TDWordsTable.Get("ui_kibo_area_tips_11");
		}
		else if (level >= 2)
		{
			m_upDesc.Value = TDWordsTable.Get("ui_kibo_area_tips_10");
		}
		else
		{
			m_upDesc.Value = TDWordsTable.Get("ui_kibo_area_tips_09");
		}
	}

	private static void ResolveProgress(ManyKiboAppearData data, out int level, out int current, out int nextThreshold)
	{
		current = data.starCatchCount;
		level = 1;
		nextThreshold = 1;
		TDKiboAreaProb data2 = TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetData(data.mainKiboProbKey, showErrorTips: false);
		List<int> list = ((data2.rowOffset != 0) ? data2.kiboAreaProbStepNum : null);
		if (list == null || list.Count == 0)
		{
			return;
		}
		int num = list.Count - 1;
		for (int i = 0; i < num; i++)
		{
			if (current < list.get_Item(i))
			{
				level = i + 1;
				nextThreshold = list.get_Item(i);
				return;
			}
		}
		level = list.Count;
		nextThreshold = -1;
	}

	private static string ToRoman(int level)
	{
		if (level <= 0)
		{
			return RomanLevels[0];
		}
		if (level > RomanLevels.Length)
		{
			return level.ToString();
		}
		return RomanLevels[level - 1];
	}

	private void SetVisible(bool visible)
	{
		if (visible)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	private void Show()
	{
		if (!m_isShowing)
		{
			StopHideTimer();
			m_isShowing = true;
			gameObject.SetActive(value: true);
			GameAudioManager.PlaySound("Play_SFX_System_UI_QiboMassSpawn_Prob_Display");
			PlayAnim("anim_moduleManyKiboAppear_in");
			AzurWorld.guideMgr.TryTriggerGuideByParams(1010, 1);
		}
	}

	private void Hide()
	{
		if (!m_isShowing)
		{
			gameObject.SetActive(value: false);
			return;
		}
		m_isShowing = false;
		m_shownLevel = 0;
		m_isLevelUpPending = false;
		StopLevelRefreshTimer();
		PlayAnim("anim_moduleManyKiboAppear_out");
		StopHideTimer();
		m_hideTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_hideTimerId = -1;
			gameObject.SetActive(value: false);
		}, 0.167f);
	}

	private void PlayAnim(string clipName)
	{
		m_moduleAnimation.Stop();
		m_moduleAnimation.Rewind(clipName);
		m_moduleAnimation.Play(clipName);
	}

	private void StopHideTimer()
	{
		if (m_hideTimerId > 0)
		{
			TimerMgr.instance.Stop(m_hideTimerId);
			m_hideTimerId = -1;
		}
	}

	private void StopLevelRefreshTimer()
	{
		if (m_levelRefreshTimerId > 0)
		{
			TimerMgr.instance.Stop(m_levelRefreshTimerId);
			m_levelRefreshTimerId = -1;
			m_isLevelUpPending = false;
		}
	}
}
