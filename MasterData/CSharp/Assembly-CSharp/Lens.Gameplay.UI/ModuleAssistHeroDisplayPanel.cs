using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAssistHeroDisplayPanel : UIModule
{
	protected const string BTN_HIDE_RIGHT = "btn_hide_right";

	protected const string BTN_CLOSE_COMMON = "btn_close_common";

	protected const string TABLE_HERO = "table_hero";

	protected const string GO_MAIN = "go_main";

	protected LButtonBinderWrap<UnityAction> m_btnHideRight;

	protected LButtonBinderWrap<UnityAction> m_btnCloseCommon;

	protected LTableViewBinderWrapTable m_tableHero;

	protected GameObjectBinderWrapBool m_goMain;

	protected TableComponent<ModuleScenarioSelectAssistCell> m_heroModuleTable;

	protected const string ANIM_ROOT = "anim_root";

	protected Animation m_animRoot;

	private const string SHOW_ANIMATION = "anim_scenario_trialInfo_show";

	private const string HIDE_ANIMATION = "anim_scenario_trialInfo_hide";

	private const float PANEL_ANIMATION_FALLBACK_DURATION = 0.5f;

	private List<int> m_assistCharList = new List<int>();

	private LTableView m_assistCellSizeTable;

	private readonly Dictionary<LTableViewCell, ScenarioAssistCellLayout> m_assistCellLayouts = new Dictionary<LTableViewCell, ScenarioAssistCellLayout>();

	private int _panelAnimationTimerId;

	private bool _isPanelAnimationPlaying;

	private bool _hidePanelAfterAnimation;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animRoot = bind.GetComponent<Animation>("anim_root");
		m_btnHideRight = new LButtonBinderWrap<UnityAction>("btn_hide_right", bind);
		m_btnCloseCommon = new LButtonBinderWrap<UnityAction>("btn_close_common", bind);
		m_tableHero = new LTableViewBinderWrapTable("table_hero", bind);
		m_goMain = new GameObjectBinderWrapBool("go_main", bind);
		m_heroModuleTable = AddComponent<TableComponent<ModuleScenarioSelectAssistCell>>();
	}

	public override void Created()
	{
		m_goMain.Value = false;
		m_btnHideRight.Add = HidePanel;
		m_btnCloseCommon.Add = HidePanel;
		m_tableHero.SetOnAddAction(OnAddAssistCell);
		ConfigureAssistCellSizing();
		RefreshAssistData();
	}

	public override void Destroy()
	{
		StopPanelAnimationTimer();
		m_btnHideRight.Remove = HidePanel;
		m_btnCloseCommon.Remove = HidePanel;
		if (m_assistCellSizeTable != null)
		{
			LTableView assistCellSizeTable = m_assistCellSizeTable;
			assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(assistCellSizeTable.getCellSizeDelegate, new GetSizeForCellDelegate(GetAssistCellLayoutHeight));
			m_assistCellSizeTable = null;
		}
		m_assistCellLayouts.Clear();
		m_tableHero.Dispose();
		base.Destroy();
	}

	public void ShowPanel()
	{
		if (!_isPanelAnimationPlaying)
		{
			m_goMain.Value = true;
			EnsureAssistCellSizeCallback();
			RefreshAssistData();
			RefreshTableView();
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_SidePanel_Open");
			PlayPanelAnimation("anim_scenario_trialInfo_show", hidePanelAfterAnimation: false);
		}
	}

	public void HidePanel()
	{
		if (!_isPanelAnimationPlaying)
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_SidePanel_Close");
			PlayPanelAnimation("anim_scenario_trialInfo_hide", hidePanelAfterAnimation: true);
		}
	}

	private void PlayPanelAnimation(string animationName, bool hidePanelAfterAnimation)
	{
		if (m_animRoot == null || !m_animRoot.Play(animationName))
		{
			if (hidePanelAfterAnimation)
			{
				m_goMain.Value = false;
			}
			return;
		}
		AnimationState animationState = m_animRoot.get_Item(animationName);
		float interval = 0.5f;
		if (animationState != null && animationState.length > 0f)
		{
			float num = Mathf.Abs(animationState.speed);
			interval = ((num > 0f) ? (animationState.length / num) : animationState.length);
		}
		_isPanelAnimationPlaying = true;
		_hidePanelAfterAnimation = hidePanelAfterAnimation;
		_panelAnimationTimerId = TimerMgr.instance.Once(OnPanelAnimationEnd, interval);
	}

	private void OnPanelAnimationEnd(float _)
	{
		_panelAnimationTimerId = 0;
		_isPanelAnimationPlaying = false;
		if (_hidePanelAfterAnimation)
		{
			m_goMain.Value = false;
		}
		_hidePanelAfterAnimation = false;
	}

	private void StopPanelAnimationTimer()
	{
		if (_panelAnimationTimerId != 0)
		{
			TimerMgr.instance.Stop(_panelAnimationTimerId);
			_panelAnimationTimerId = 0;
		}
		_isPanelAnimationPlaying = false;
		_hidePanelAfterAnimation = false;
	}

	private void ConfigureAssistCellSizing()
	{
		LTableView value = m_tableHero.Value;
		if (value == null || m_assistCellSizeTable != null)
		{
			return;
		}
		LTableViewCell[] tableViewCellList = value.TableViewCellList;
		foreach (LTableViewCell lTableViewCell in tableViewCellList)
		{
			if (!(lTableViewCell == null) && !(lTableViewCell.name != "ModuleScenarioSelectAssistCell_cul104001"))
			{
				m_assistCellSizeTable = value;
				break;
			}
		}
	}

	private void EnsureAssistCellSizeCallback()
	{
		LTableView assistCellSizeTable = m_assistCellSizeTable;
		if (!(assistCellSizeTable == null))
		{
			GetSizeForCellDelegate getSizeForCellDelegate = GetAssistCellLayoutHeight;
			Delegate[] array = assistCellSizeTable.getCellSizeDelegate?.GetInvocationList();
			if (array == null || array.Length == 0 || !array[^1].Equals(getSizeForCellDelegate))
			{
				assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(assistCellSizeTable.getCellSizeDelegate, getSizeForCellDelegate);
				assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Combine(assistCellSizeTable.getCellSizeDelegate, getSizeForCellDelegate);
			}
		}
	}

	private float GetAssistCellLayoutHeight(LScrollRect table, LTableViewCell cell)
	{
		if (!m_assistCellLayouts.TryGetValue(cell, out var value))
		{
			value = new ScenarioAssistCellLayout(cell.rectTransform);
			m_assistCellLayouts.Add(cell, value);
		}
		return value.GetHeight();
	}

	private void OnAddAssistCell(GameObject go, int index, bool flag, string type)
	{
		if (index >= 0 && index < m_assistCharList.Count)
		{
			ModuleScenarioSelectAssistCell moduleScenarioSelectAssistCell = m_heroModuleTable.Spawn(go, index);
			moduleScenarioSelectAssistCell.RefreshAssistInfo("", "", m_assistCharList.get_Item(index), ModuleScenarioSelectAssistCell.AssistCellState.DisplayOnly);
			moduleScenarioSelectAssistCell.SetAllAction(null, null);
		}
	}

	private void RefreshAssistData()
	{
		m_assistCharList.Clear();
		foreach (var (num2, _) in AzurWorld.scenarioManager.RuntimeData.assistCharData)
		{
			if (!(TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(num2) == null))
			{
				m_assistCharList.Add(num2);
			}
		}
	}

	private void RefreshTableView()
	{
		m_tableHero.Count = m_assistCharList.Count;
	}
}
