using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioBattleSuccess")]
public class PageScenarioBattleSuccess : Page, IEscSystem, IUISystem
{
	protected const string BTN_QUIT = "btn_quit";

	protected const string TXT_SCORE = "txt_score";

	protected const string MODULE_HERO = "module_hero";

	protected const string LIST_CONDITION = "list_condition";

	protected const string LIST_ATTR = "list_attr";

	protected const string BTN_RESTART = "btn_restart";

	protected const string GO_RESATART = "go_resatart";

	protected UIBindingBinderWrap<ModuleBtn> m_btnQuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScore;

	protected UIBindingBinderWrap<ModuleHeroShow> m_moduleHero;

	protected LListBinderModuleWrap<CellEntrustDungeonCondition> m_listCondition;

	protected LListBinderModuleWrap<CellBattleSuccessAttr> m_listAttr;

	protected UIBindingBinderWrap<ModuleBtn> m_btnRestart;

	protected GameObjectBinderWrapBool m_goBtnRestart;

	private const int m_finish_condition_count = 3;

	private const float TIME_SHOW_DELAY = 0.4f;

	private Tween m_scoreTween;

	protected TimerComponent m_timer;

	private Action _onQuitAction;

	protected float m_ScoureDuration = 1.9f;

	protected float m_ScoureDelay = 0.5f;

	private float m_EntrustOpenDelay = 0.333f;

	private float m_EntrustDuration = 0.066f;

	private float m_AttrOpenDelay = 1.65f;

	private float m_AttrDuration = 0.033f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnQuit = new UIBindingBinderWrap<ModuleBtn>("btn_quit", bind, this);
		m_txtScore = new LTextMeshProUGUIBinderWrap<string>("txt_score", bind);
		m_moduleHero = new UIBindingBinderWrap<ModuleHeroShow>("module_hero", bind, this);
		m_listCondition = new LListBinderModuleWrap<CellEntrustDungeonCondition>("list_condition", bind, this);
		m_listAttr = new LListBinderModuleWrap<CellBattleSuccessAttr>("list_attr", bind, this);
		m_btnRestart = new UIBindingBinderWrap<ModuleBtn>("btn_restart", bind, this);
		m_goBtnRestart = new GameObjectBinderWrapBool("go_resatart", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleHero.Dispose();
		m_listCondition.Dispose();
		m_listAttr.Dispose();
		m_btnQuit.Dispose();
		m_btnRestart.Dispose();
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
	}

	public override void Created()
	{
		m_listCondition.SetOnAddAction(OnConditionListAddCell);
		m_listAttr.SetOnAddAction(OnAttrListAddCell);
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		if (!(options is ScenarioBattleSuccessData scenarioBattleSuccessData))
		{
			MJLog.LogError("pageScenarioBattleSuccess: 打开界面时数据类型错误", ELogModule.Scenario);
			return;
		}
		scenarioBattleSuccessData.HeroId = AzurWorld.scenarioManager.RuntimeData.RoleID;
		string value = TDWordsTable.GetValue("ui_period_15");
		SetQuitAction(value, scenarioBattleSuccessData.QuitAction);
		_onQuitAction = scenarioBattleSuccessData.QuitAction;
		string value2 = TDWordsTable.GetValue("notice_challenge_again_title");
		SetRestartAction(value2, scenarioBattleSuccessData.RestartAction);
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
		SetHeroShow(scenarioBattleSuccessData.HeroId);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UIOptions uIOptions = options;
		ScenarioBattleSuccessData data = uIOptions as ScenarioBattleSuccessData;
		if (data == null)
		{
			MJLog.LogError("pageScenarioBattleSuccess: 打开界面时数据类型错误", ELogModule.Scenario);
			return;
		}
		SetScore("0");
		m_timer.AddTimerOnce("ScenerioUpdateScore", (float t) =>
		{
			SetTweenScore(data.Score);
		}, m_ScoureDelay);
		m_timer.AddTimerOnce("ScenarioBattleSuccessDelay", (float t) =>
		{
			m_listCondition.Count = 3;
		}, m_EntrustOpenDelay);
		m_timer.AddTimerOnce("ScenarioBattleSuccessDelayAttr", (float t) =>
		{
			m_listAttr.Count = data.AttrList.Count;
		}, m_AttrOpenDelay);
		m_goBtnRestart.Value = data.ShowRestart;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			AudioManager.Play("Play_Music_GamePlay_Cul_101010_InGame_Win");
		}
		else
		{
			AudioManager.Play("Play_Music_Gameplay_Cul_104001_Win");
		}
	}

	public override void OnClose()
	{
		m_timer.ClearTimer();
		if (m_scoreTween != null && m_scoreTween.IsActive())
		{
			m_scoreTween.Kill();
			m_scoreTween = null;
		}
		AudioManager.Play("Stop_Music_GamePlay_Cul_101010_InGame_Win");
		AudioManager.Play("Stop_Music_Gameplay_Cul_104001_Win");
	}

	public void OnEsc()
	{
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim, CellEntrustDungeonCondition cell)
	{
		if (index >= 0 && options is ScenarioBattleSuccessData scenarioBattleSuccessData)
		{
			string value = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(scenarioBattleSuccessData.DungeonId).challengeDes.SafeGetDataSlient(index).value;
			cell.RefreshWithAnimTime(value, (scenarioBattleSuccessData.Star & (1 << index)) != 0, index, m_EntrustDuration);
		}
	}

	private void OnAttrListAddCell(GameObject go, int index, bool isAnim, CellBattleSuccessAttr cell)
	{
		if (index >= 0 && options is ScenarioBattleSuccessData scenarioBattleSuccessData && index < scenarioBattleSuccessData.AttrList.Count)
		{
			ScenarioBattleSuccessAttrData scenarioBattleSuccessAttrData = scenarioBattleSuccessData.AttrList.get_Item(index);
			cell.Init(scenarioBattleSuccessAttrData.BeforeAttr.ToString(), scenarioBattleSuccessAttrData.AfterAttr.ToString(), scenarioBattleSuccessAttrData.Name, scenarioBattleSuccessAttrData.icon);
			cell.PlayOpenAnimationWithTime(index, scenarioBattleSuccessAttrData.AfterAttr > scenarioBattleSuccessAttrData.BeforeAttr, m_AttrDuration);
			cell.InitAttr(index, scenarioBattleSuccessAttrData.BeforeRank, scenarioBattleSuccessAttrData.AfterRank, m_AttrDuration);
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

	private void SetTweenScore(int score)
	{
		if (m_scoreTween != null && m_scoreTween.IsActive())
		{
			m_scoreTween.Kill();
			m_scoreTween = null;
		}
		int currentScore = 0;
		AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_Results_Pt");
		m_scoreTween = DOTween.To(() => currentScore, (int value) =>
		{
			currentScore = value;
			m_txtScore.Value = currentScore.ToString();
		}, score, m_ScoureDuration).SetEase(Ease.InOutQuad).SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true)
			.OnKill(() =>
			{
				m_scoreTween = null;
				AudioManager.Play("Stop_SFX_System_HUD_PamiAdventure_Results_Pt");
			});
	}

	private void SetScore(string score)
	{
		if (string.IsNullOrEmpty(score))
		{
			MJLog.LogError("pageScenarioBattleSuccess: 通关分数为空", ELogModule.Scenario);
		}
		else
		{
			m_txtScore.Value = score;
		}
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
				PlayAnimation("anim_scenario_battle_success_in");
				AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement");
				m_timer.AddTimerOnce("ScenarioBattleSuccessTimeAudio", (float _) =>
				{
					AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Time");
				}, 0.4f);
			}
		};
		m_moduleHero.Value?.InitData(data);
	}
}
