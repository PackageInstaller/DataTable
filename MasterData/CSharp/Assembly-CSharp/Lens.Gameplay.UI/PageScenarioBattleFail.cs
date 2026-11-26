using System;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioBattleFail")]
public class PageScenarioBattleFail : Page, IEscSystem, IUISystem
{
	protected const string TXT_SCOURE = "txt_scoure";

	protected const string LIST_CONDITION = "list_condition";

	protected const string MODULE_HERO = "module_hero";

	protected const string BTN_QUIT = "btn_quit";

	protected const string BTN_RESTART = "btn_restart";

	protected LTextMeshProUGUIBinderWrap<string> m_txtScoure;

	protected LListBinderModuleWrap<CellEntrustDungeonCondition> m_listCondition;

	protected UIBindingBinderWrap<ModuleHeroShow> m_moduleHero;

	protected UIBindingBinderWrap<ModuleBtn> m_btnQuit;

	protected UIBindingBinderWrap<ModuleBtn> m_btnRestart;

	private const int m_finish_condition_count = 3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtScoure = new LTextMeshProUGUIBinderWrap<string>("txt_scoure", bind);
		m_listCondition = new LListBinderModuleWrap<CellEntrustDungeonCondition>("list_condition", bind, this);
		m_moduleHero = new UIBindingBinderWrap<ModuleHeroShow>("module_hero", bind, this);
		m_btnQuit = new UIBindingBinderWrap<ModuleBtn>("btn_quit", bind, this);
		m_btnRestart = new UIBindingBinderWrap<ModuleBtn>("btn_restart", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCondition.Dispose();
		m_moduleHero.Dispose();
		m_btnQuit.Dispose();
		m_btnRestart.Dispose();
	}

	public override void Created()
	{
		m_listCondition.SetOnAddAction(OnConditionListAddCell);
	}

	public override void OnOpen()
	{
		if (options is ScenarioBattleFailData scenarioBattleFailData)
		{
			string value = TDWordsTable.GetValue("ui_period_15");
			SetQuitAction(value, scenarioBattleFailData.QuitAction);
			string value2 = TDWordsTable.GetValue("notice_challenge_again_title");
			SetRestartAction(value2, scenarioBattleFailData.RestartAction);
			SetScore(scenarioBattleFailData.Score.ToString());
		}
		m_listCondition.Count = 3;
	}

	public override void OnClose()
	{
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim, CellEntrustDungeonCondition cell)
	{
		if (index >= 0 && options is ScenarioBattleFailData scenarioBattleFailData)
		{
			string value = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(scenarioBattleFailData.DungeonId).challengeDes.SafeGetDataSlient(index).value;
			cell.Refresh(value, (scenarioBattleFailData.Star & (1 << index)) != 0, index);
		}
	}

	private void SetQuitAction(string name, Action action)
	{
		m_btnQuit.Value?.Init(name, action);
	}

	private void SetRestartAction(string name, Action action)
	{
		m_btnRestart.Value?.Init(name, action);
	}

	private void SetScore(string score)
	{
		if (string.IsNullOrEmpty(score))
		{
			MJLog.LogError("PageScenarioBattleFail : 通关分数为空", ELogModule.Scenario);
		}
		else
		{
			m_txtScoure.Value = score;
		}
	}

	private void SetHeroShow(int id)
	{
		HeroShowData data = new HeroShowData
		{
			Id = id,
			ClothingId = id
		};
		m_moduleHero.Value?.InitData(data);
	}

	public void OnEsc()
	{
	}
}
