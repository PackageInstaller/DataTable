using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiBattleStat")]
public class PageMultiBattleStat : Page
{
	private EBattleStatScope m_CurScope;

	private static readonly List<BattleStatPlayerData> s_EmptyList = new List<BattleStatPlayerData>();

	private float m_TotalHeroDamage;

	private float m_TotalHeroShield;

	private float m_TotalHeroHeal;

	private float m_TotalKiboDamage;

	private float m_TotalKiboShield;

	private float m_TotalKiboHeal;

	private LButton m_BtnClose;

	private LButton m_BtnScopeGlobal;

	private LButton m_BtnScopeBoss;

	private GameObject m_GoScopeGlobalOn;

	private GameObject m_GoScopeBossOn;

	private Animation m_AnimScopeGlobalOn;

	private Animation m_AnimScopeBossOn;

	private LTableView m_TableView;

	private TableComponent<CellMultiBattleStatPlayer> m_PlayerComp;

	private const string AnimScopeGlobalIn = "anim_btn_scope_global_in";

	private const string AnimScopeGlobalOut = "anim_btn_scope_global_out";

	private const string AnimScopeBossIn = "anim_btn_scope_global_in";

	private const string AnimScopeBossOut = "anim_btn_scope_global_out";

	private const float ScopeOutDelay = 0.167f;

	private List<BattleStatPlayerData> m_CurData
	{
		get
		{
			MultiDungeonStore store = StoreManager.GetStore<MultiDungeonStore>();
			List<BattleStatPlayerData> list;
			if (m_CurScope != EBattleStatScope.Boss)
			{
				list = store.GetGlobalStatData();
				if (list == null)
				{
					return s_EmptyList;
				}
			}
			else
			{
				list = store.GetBossStatData() ?? s_EmptyList;
			}
			return list;
		}
	}

	public override void Created()
	{
		InitUI();
		m_BtnClose?.onClick.AddListener(OnClickClose);
		m_BtnScopeGlobal?.onClick.AddListener(OnClickScopeGlobal);
		m_BtnScopeBoss?.onClick.AddListener(OnClickScopeBoss);
		if (m_TableView != null)
		{
			m_TableView.cellOnUseDelegate = OnCellUse;
			m_TableView.getCellSizeDelegate = OnGetCellSize;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_CurScope = EBattleStatScope.Global;
		StoreManager.GetStore<MultiDungeonStore>().req_DetailedStats(OnDetailedStatsReceived);
	}

	private void OnDetailedStatsReceived()
	{
		if (!(m_TableView == null))
		{
			RefreshAll(playAnim: false);
		}
	}

	public override void Destroy()
	{
		ClearTimer();
		StoreManager.GetStore<MultiDungeonStore>().ClearDetailedStatsCallback();
		m_BtnClose?.onClick.RemoveListener(OnClickClose);
		m_BtnScopeGlobal?.onClick.RemoveListener(OnClickScopeGlobal);
		m_BtnScopeBoss?.onClick.RemoveListener(OnClickScopeBoss);
		if (m_TableView != null)
		{
			m_TableView.cellOnUseDelegate = null;
			m_TableView.getCellSizeDelegate = null;
		}
		ClearUI();
		base.Destroy();
	}

	private void OnClickClose()
	{
		UIManager.Close("PageMultiBattleStat");
	}

	private void OnClickScopeGlobal()
	{
		SwitchScope(EBattleStatScope.Global);
	}

	private void OnClickScopeBoss()
	{
		SwitchScope(EBattleStatScope.Boss);
	}

	private void SwitchScope(EBattleStatScope scope)
	{
		if (m_CurScope != scope)
		{
			m_CurScope = scope;
			RefreshAll();
		}
	}

	private void RefreshAll(bool playAnim = true)
	{
		RefreshScopeSelected(m_CurScope, playAnim);
		m_TotalHeroDamage = 0f;
		m_TotalHeroShield = 0f;
		m_TotalHeroHeal = 0f;
		m_TotalKiboDamage = 0f;
		m_TotalKiboShield = 0f;
		m_TotalKiboHeal = 0f;
		foreach (BattleStatPlayerData curDatum in m_CurData)
		{
			foreach (BattleStatHeroData hero in curDatum.Heroes)
			{
				m_TotalHeroDamage += hero.HeroDamage;
				m_TotalHeroShield += hero.HeroShield;
				m_TotalHeroHeal += hero.HeroHeal;
				m_TotalKiboDamage += hero.KiboDamage;
				m_TotalKiboShield += hero.KiboShield;
				m_TotalKiboHeal += hero.KiboHeal;
			}
		}
		if (m_TableView != null)
		{
			m_TableView.totalCount = m_CurData.Count;
			m_TableView.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		}
	}

	private float OnGetCellSize(LScrollRect tableView, LTableViewCell cell)
	{
		RectTransform component = cell.gameObject.GetComponent<RectTransform>();
		if (component == null)
		{
			return 0f;
		}
		if (component.rect.height <= 0f)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		}
		return component.rect.height;
	}

	private void OnCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_CurData.Count)
		{
			m_PlayerComp.Spawn(cell.gameObject, id).SetData(m_CurData.get_Item(id), m_TotalHeroDamage, m_TotalHeroShield, m_TotalHeroHeal, m_TotalKiboDamage, m_TotalKiboShield, m_TotalKiboHeal);
		}
	}

	private void InitUI()
	{
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		m_BtnScopeGlobal = bind.GetComponent<LButton>("btn_scope_global");
		m_BtnScopeBoss = bind.GetComponent<LButton>("btn_scope_boss");
		m_GoScopeGlobalOn = bind.GetComponent<RectTransform>("scope_global_on")?.gameObject;
		m_GoScopeBossOn = bind.GetComponent<RectTransform>("scope_boss_on")?.gameObject;
		m_AnimScopeGlobalOn = ((m_GoScopeGlobalOn != null) ? m_GoScopeGlobalOn.GetComponent<Animation>() : null);
		m_AnimScopeBossOn = ((m_GoScopeBossOn != null) ? m_GoScopeBossOn.GetComponent<Animation>() : null);
		m_TableView = bind.GetComponent<LTableView>("table_view");
		m_PlayerComp = AddComponent<TableComponent<CellMultiBattleStatPlayer>>();
		if (m_BtnClose == null)
		{
			MJLog.LogError("PageMultiBattleStat miss btn_close");
		}
		if (m_BtnScopeGlobal == null)
		{
			MJLog.LogError("PageMultiBattleStat miss btn_scope_global");
		}
		if (m_BtnScopeBoss == null)
		{
			MJLog.LogError("PageMultiBattleStat miss btn_scope_boss");
		}
		if (m_TableView == null)
		{
			MJLog.LogError("PageMultiBattleStat miss table_view");
		}
	}

	private void ClearUI()
	{
		m_BtnClose = null;
		m_BtnScopeGlobal = null;
		m_BtnScopeBoss = null;
		m_GoScopeGlobalOn = null;
		m_GoScopeBossOn = null;
		m_AnimScopeGlobalOn = null;
		m_AnimScopeBossOn = null;
		m_TableView = null;
		m_PlayerComp = null;
	}

	private void RefreshScopeSelected(EBattleStatScope scope, bool playAnim = true)
	{
		SetScopeOn(m_GoScopeGlobalOn, m_AnimScopeGlobalOn, scope == EBattleStatScope.Global, "anim_btn_scope_global_in", "anim_btn_scope_global_out", "scope_global_out", playAnim);
		SetScopeOn(m_GoScopeBossOn, m_AnimScopeBossOn, scope == EBattleStatScope.Boss, "anim_btn_scope_global_in", "anim_btn_scope_global_out", "scope_boss_out", playAnim);
	}

	private void SetScopeOn(GameObject go, Animation anim, bool selected, string animIn, string animOut, string timerKey, bool playAnim)
	{
		if (go == null)
		{
			return;
		}
		if (selected)
		{
			StopTimer(timerKey);
			go.SetActive(value: true);
			if (playAnim && anim != null)
			{
				anim.Play(animIn);
			}
		}
		else if (playAnim && anim != null)
		{
			anim.Play(animOut);
			NewOrResetTimer(timerKey, (float _) =>
			{
				go.SetActive(value: false);
			}, 0.167f);
		}
		else
		{
			go.SetActive(value: false);
		}
	}
}
