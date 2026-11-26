using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioBattleSuccessEndless")]
public class PageScenarioBattleSuccessEndless : Page, IEscSystem, IUISystem
{
	protected const string BTN_QUIT = "btn_quit";

	protected const string TXT_SCORE = "txt_score";

	protected const string MODULE_HERO = "module_hero";

	protected const string BTN_RESTART = "btn_restart";

	protected const string GO_MAX_SCORE_TIP = "go_maxScoreTip";

	protected const string TXT_FIGHT_SCORE = "txt_fightScore";

	protected const string TXT_RAISING_SCORE = "txt_raisingScore";

	protected const string TXT_RANK = "txt_rank";

	protected const string M_TXT_RESTART = "m_txtRestart";

	protected const string M_TXT_QUIT = "m_txtQuit";

	protected const string TXT_FIGHT_DESC = "txt_fightDesc";

	protected const string TXT_RAISING_DESC = "txt_raisingDesc";

	protected const string GO_RANK = "go_rank";

	protected const string GO_RANK_DESC = "go_rankDesc";

	protected LButtonBinderWrap<UnityAction> m_btnQuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScore;

	protected UIBindingBinderWrap<ModuleHeroShow> m_moduleHero;

	protected LButtonBinderWrap<UnityAction> m_btnRestart;

	protected GameObjectBinderWrapBool m_goMaxScoreTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFightScore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRaisingScore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRank;

	protected LTextMeshProUGUIBinderWrap<string> m_mTxtRestart;

	protected LTextMeshProUGUIBinderWrap<string> m_mTxtQuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFightDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRaisingDesc;

	protected GameObjectBinderWrapBool m_goRank;

	protected GameObjectBinderWrapBool m_goRankDesc;

	private Action _onQuitAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnQuit = new LButtonBinderWrap<UnityAction>("btn_quit", bind);
		m_txtScore = new LTextMeshProUGUIBinderWrap<string>("txt_score", bind);
		m_moduleHero = new UIBindingBinderWrap<ModuleHeroShow>("module_hero", bind, this);
		m_btnRestart = new LButtonBinderWrap<UnityAction>("btn_restart", bind);
		m_goMaxScoreTip = new GameObjectBinderWrapBool("go_maxScoreTip", bind);
		m_txtFightScore = new LTextMeshProUGUIBinderWrap<string>("txt_fightScore", bind);
		m_txtRaisingScore = new LTextMeshProUGUIBinderWrap<string>("txt_raisingScore", bind);
		m_txtRank = new LTextMeshProUGUIBinderWrap<string>("txt_rank", bind);
		m_mTxtRestart = new LTextMeshProUGUIBinderWrap<string>("m_txtRestart", bind);
		m_mTxtQuit = new LTextMeshProUGUIBinderWrap<string>("m_txtQuit", bind);
		m_txtFightDesc = new LTextMeshProUGUIBinderWrap<string>("txt_fightDesc", bind);
		m_txtRaisingDesc = new LTextMeshProUGUIBinderWrap<string>("txt_raisingDesc", bind);
		m_goRank = new GameObjectBinderWrapBool("go_rank", bind);
		m_goRankDesc = new GameObjectBinderWrapBool("go_rankDesc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleHero.Dispose();
	}

	public override void Created()
	{
		m_mTxtRestart.Value = TDWordsTable.GetValue("notice_challenge_again_title");
		m_mTxtQuit.Value = TDWordsTable.GetValue("ui_cul_event_out");
		m_txtFightDesc.Value = TDWordsTable.GetValue("ui_cul_101010_trail_results_desc_02");
		m_txtRaisingDesc.Value = TDWordsTable.GetValue("ui_cul_101010_trail_results_desc_03");
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataEndlessSave, OnDataSave);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVRankRequestCompleted, OnRankRequestCompleted);
	}

	public override void OnPreOpen()
	{
		if (!(options is ScenarioBattleSuccessDataEndless scenarioBattleSuccessDataEndless))
		{
			MJLog.LogError("pageScenarioBattleSuccess: 打开界面时数据类型错误", ELogModule.Scenario);
			return;
		}
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.GlobalData.CurSelectionID);
		if (data == null)
		{
			MJLog.LogError("pageScenarioBattleSuccess: 活动ID找不到配置，{0}", AzurWorld.scenarioManager.GlobalData.CurSelectionID, ELogModule.Scenario);
			return;
		}
		scenarioBattleSuccessDataEndless.HeroId = data.defaulthero;
		string value = TDWordsTable.GetValue("ui_period_15");
		SetQuitAction(value, scenarioBattleSuccessDataEndless.QuitAction);
		_onQuitAction = scenarioBattleSuccessDataEndless.QuitAction;
		string value2 = TDWordsTable.GetValue("notice_challenge_again_title");
		SetRestartAction(value2, scenarioBattleSuccessDataEndless.RestartAction);
		m_goMaxScoreTip.Value = scenarioBattleSuccessDataEndless.IsMaxScore;
		AzurWorld.scenarioManager.EndlessTrial.Data.RequestRank();
		RefreshRank();
		SetScore(scenarioBattleSuccessDataEndless.Score);
		SetFightScore(scenarioBattleSuccessDataEndless.FightScore.ToString());
		SetRaisingScore(scenarioBattleSuccessDataEndless.RaisingScore.ToString());
		SetHeroShow(scenarioBattleSuccessDataEndless.HeroId);
	}

	public override void OnClose()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataEndlessSave, OnDataSave);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVRankRequestCompleted, OnRankRequestCompleted);
	}

	public void OnEsc()
	{
		_onQuitAction?.Invoke();
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim, CellEntrustDungeonCondition cell)
	{
		if (index >= 0 && options is ScenarioBattleSuccessData scenarioBattleSuccessData)
		{
			string value = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(scenarioBattleSuccessData.DungeonId).challengeDes.SafeGetDataSlient(index).value;
			cell.Refresh(value, (scenarioBattleSuccessData.Star & (1 << index)) != 0, index);
		}
	}

	private void OnAttrListAddCell(GameObject go, int index, bool isAnim, CellBattleSuccessAttr cell)
	{
		if (index >= 0 && options is ScenarioBattleSuccessData scenarioBattleSuccessData && index < scenarioBattleSuccessData.AttrList.Count)
		{
			ScenarioBattleSuccessAttrData scenarioBattleSuccessAttrData = scenarioBattleSuccessData.AttrList.get_Item(index);
			cell.Init(scenarioBattleSuccessAttrData.Name, scenarioBattleSuccessAttrData.BeforeAttr.ToString(), scenarioBattleSuccessAttrData.AfterAttr.ToString(), scenarioBattleSuccessAttrData.icon);
			cell.PlayOpenAnimationWithTime(index, scenarioBattleSuccessAttrData.AfterAttr > scenarioBattleSuccessAttrData.BeforeAttr, 0.033f);
			cell.InitAttr(index, scenarioBattleSuccessAttrData.BeforeRank, scenarioBattleSuccessAttrData.AfterRank, 0.033f);
		}
	}

	private void OnDataSave(EScenarioEvent id, VarList args)
	{
		RefreshRank();
	}

	private void OnRankRequestCompleted(EScenarioEvent id, VarList args)
	{
		RefreshRank();
	}

	private void RefreshRank()
	{
		int highestGlobalRank = AzurWorld.scenarioManager.EndlessTrial.Data.GetHighestGlobalRank();
		m_goRank.Value = true;
		bool flag = highestGlobalRank > 0;
		m_txtRank.Value = (flag ? StringTool.Format("{0}%", highestGlobalRank) : TDWordsTable.GetValue("gameevents_cul_endless_out"));
		m_goRankDesc.Value = flag;
	}

	private void SetQuitAction(string name, Action action)
	{
		m_btnQuit.Add = () =>
		{
			action?.Invoke();
		};
	}

	private void SetRestartAction(string name, Action action)
	{
		m_btnRestart.Add = () =>
		{
			action?.Invoke();
		};
	}

	private void SetScore(int score)
	{
		int currentScore = 0;
		DOTween.To(() => currentScore, (int x) =>
		{
			currentScore = x;
			m_txtScore.Value = currentScore.ToString();
		}, score, 1f).SetEase(Ease.OutQuad);
	}

	private void SetFightScore(string score)
	{
		m_txtFightScore.Value = score;
	}

	private void SetRaisingScore(string score)
	{
		m_txtRaisingScore.Value = score;
	}

	private void SetHeroShow(int id)
	{
		HeroShowData data = new HeroShowData
		{
			Id = id,
			ClothingId = id,
			FinishCallback = () =>
			{
				UIManager.CloseCutin();
				PlayAnimation("anim_scenario_battle_endless_settle");
			}
		};
		m_moduleHero.Value?.InitData(data);
	}
}
