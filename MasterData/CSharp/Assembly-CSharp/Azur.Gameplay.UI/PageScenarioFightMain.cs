using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageScenarioFightMain")]
public class PageScenarioFightMain : Page
{
	protected const string TXT_GOAL_GRADE = "txtGoalGrade";

	protected const string TXT_CUR_GRADE = "txtCurGrade";

	protected const string STAR1 = "star1";

	protected const string STAR2 = "star2";

	protected const string STAR3 = "star3";

	protected const string GO_STARS = "go_stars";

	protected const string GO_TARGET_GRADE = "go_targetGrade";

	protected const string ON_CLICK_EXIT = "onClick_exit";

	protected const string TXT_RATE = "txt_rate";

	protected const string TXT_WAVE = "txt_wave";

	protected const string GO_MAIN_TARGET = "go_mainTarget";

	protected const string GO_STAR_FX = "go_star_fx";

	protected LTextMeshProUGUIBinderWrap<string> m_txtGoalGrade;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurGrade;

	protected GameObjectBinderWrapBool m_star1;

	protected GameObjectBinderWrapBool m_star2;

	protected GameObjectBinderWrapBool m_star3;

	protected GameObjectBinderWrapBool m_goStars;

	protected GameObjectBinderWrapBool m_goTargetGrade;

	protected LButtonBinderWrap<UnityAction> m_onClickExit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRate;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWave;

	protected GameObjectBinderWrapBool m_goMainTarget;

	protected GameObjectBinderWrapBool m_goStarFx;

	protected const string PANEL = "panel";

	protected const string ROOT_ANIMATION = "root_animation";

	protected const string TXT_ADDITION = "txt_addition";

	protected const string TARGET_LIST = "target_list";

	protected RectTransform m_panel;

	protected Animation m_rootAnimation;

	protected LTextMeshProUGUI m_txtAddition;

	protected LList m_targetList;

	private int currentGoal;

	private int star;

	private List<int> _challengeGoalScore;

	private readonly List<ChallengeItem> m_TargetListItems = new List<ChallengeItem>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_panel = bind.GetComponent<RectTransform>("panel");
		m_rootAnimation = bind.GetComponent<Animation>("root_animation");
		m_txtAddition = bind.GetComponent<LTextMeshProUGUI>("txt_addition");
		m_targetList = bind.GetComponent<LList>("target_list");
		m_txtGoalGrade = new LTextMeshProUGUIBinderWrap<string>("txtGoalGrade", bind);
		m_txtCurGrade = new LTextMeshProUGUIBinderWrap<string>("txtCurGrade", bind);
		m_star1 = new GameObjectBinderWrapBool("star1", bind);
		m_star2 = new GameObjectBinderWrapBool("star2", bind);
		m_star3 = new GameObjectBinderWrapBool("star3", bind);
		m_goStars = new GameObjectBinderWrapBool("go_stars", bind);
		m_goTargetGrade = new GameObjectBinderWrapBool("go_targetGrade", bind);
		m_onClickExit = new LButtonBinderWrap<UnityAction>("onClick_exit", bind);
		m_txtRate = new LTextMeshProUGUIBinderWrap<string>("txt_rate", bind);
		m_txtWave = new LTextMeshProUGUIBinderWrap<string>("txt_wave", bind);
		m_goMainTarget = new GameObjectBinderWrapBool("go_mainTarget", bind);
		m_goStarFx = new GameObjectBinderWrapBool("go_star_fx", bind);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshUI();
		RegisterEvents();
		RefreshTargetModule();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
			pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.FightGo;
			pageScenarioTipBarOptions.SaveID = AzurWorld.scenarioManager.EndlessTrial.SaveId;
			string tipBarPageName;
			switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
			{
			default:
				return;
			case 60001:
				tipBarPageName = "PageScenarioTipBar";
				break;
			case 60002:
				tipBarPageName = "PageScenarioTipBar_Qiandai";
				break;
			}
			UIManager.Open(tipBarPageName, pageScenarioTipBarOptions);
			TimerMgr.instance.Once((float t) =>
			{
				UIManager.Close(tipBarPageName);
			}, 3f);
		}
	}

	public override void OnClose()
	{
		ClearTargetList();
		UnRegisterEvents();
		base.OnClose();
	}

	public override void Destroy()
	{
		if (m_targetList != null)
		{
			m_targetList.onAddHandler = null;
		}
		m_TargetListItems.Clear();
		base.Destroy();
	}

	public override void Created()
	{
		m_targetList.onAddHandler = OnTargetListCreateFresh;
		InitUIEvents();
	}

	private void RegisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTargetRefresh, OnTargetRefresh);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnRuntimeDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.OnEndlessTrialWaveChange, OnWaveChange);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTargetRefresh, OnTargetRefresh);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnRuntimeDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.OnEndlessTrialWaveChange, OnWaveChange);
	}

	private void InitUIEvents()
	{
		m_onClickExit.Add = OnClickExit;
	}

	private void RefreshUI()
	{
		bool isInTrial = AzurWorld.scenarioManager.EndlessTrial.IsInTrial;
		m_goStars.Value = !isInTrial;
		m_goTargetGrade.Value = !isInTrial;
		m_txtWave.Value = "0";
		RefreshGrade();
		string format = "×{0}%";
		string empty = string.Empty;
		if (AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			int saveId = AzurWorld.scenarioManager.EndlessTrial.SaveId;
			empty = string.Format(format, AzurWorld.scenarioManager.DataHelper.GetPointsRate(runtime: false, saveId) * 100f);
		}
		else
		{
			empty = string.Format(format, AzurWorld.scenarioManager.RuntimeData.GetPointsRate() * 100f);
		}
		m_txtRate.Value = empty;
	}

	private void OnClickExit()
	{
		AzurWorld.culTrialMgr.EscExitCulTrial();
	}

	private void OnRuntimeDataChange(EScenarioEvent id, VarList args)
	{
		RefreshGrade();
	}

	private void OnWaveChange(EScenarioEvent id, VarList args)
	{
		int num = args.GetInt(0);
		m_txtWave.Value = num.ToString();
	}

	private void OnTargetRefresh(EWorldEvent et, VarList data)
	{
		RefreshTargetModule();
	}

	private void RefreshTargetModule()
	{
		if (AzurWorld.ChallengeMgr != null)
		{
			RefreshTargetList(AzurWorld.ChallengeMgr.GetCurrentViewData().Items);
		}
	}

	private void RefreshTargetList(IReadOnlyList<ChallengeItem> items)
	{
		m_TargetListItems.Clear();
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (items.get_Item(i).itemGroup == EItemGroup.Main)
				{
					m_TargetListItems.Add(items.get_Item(i));
				}
			}
		}
		m_targetList.totalCount = m_TargetListItems.Count;
		m_targetList.ReloadData();
	}

	private void ClearTargetList()
	{
		m_TargetListItems.Clear();
		if (!(m_targetList == null))
		{
			m_targetList.totalCount = 0;
			m_targetList.ReloadData();
		}
	}

	private void OnTargetListCreateFresh(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_TargetListItems.Count)
		{
			ShowTargetListItem(go, m_TargetListItems.get_Item(index));
		}
	}

	private void ShowTargetListItem(GameObject go, ChallengeItem item)
	{
		ChallengeTargetCell component = go.GetComponent<ChallengeTargetCell>();
		StringBuilder singleTextBuilder = item.singleTextBuilder;
		if (singleTextBuilder != null)
		{
			component.Text.SetText(singleTextBuilder);
		}
		else
		{
			component.Text.text = item.singleTextContent;
		}
		component.Text.color = component.textColors[1];
		if (item.IsComplete())
		{
			if (!item.skipCompleteUIAnim)
			{
				item.skipCompleteUIAnim = true;
				component.Animation.Play(ChallengeConst.ItemCompleteAnim);
			}
			component.TabGroup.SelectItemById(3);
			if (item.itemGroup == EItemGroup.Subordinate)
			{
				component.Text.color = component.textColors[0];
			}
		}
		else if (item.IsFail())
		{
			component.Animation.Play(ChallengeConst.ItemFailAnim);
			component.TabGroup.SelectItemById(2);
			if (item.itemGroup == EItemGroup.Subordinate)
			{
				component.Text.color = component.textColors[2];
			}
		}
		else
		{
			component.TabGroup.SelectItemById(1);
		}
	}

	private void RefreshGrade()
	{
		InitTargetData();
		int realTimeScore = AzurWorld.scenarioManager.RuntimeData.RealTimeScore;
		bind.SetString("txtCurGrade", realTimeScore.ToString());
		if (m_rootAnimation != null && !m_rootAnimation.isPlaying)
		{
			m_rootAnimation.Play("anim_scenario_fightmain_point_jump_01");
		}
		if (star >= 3 || realTimeScore < currentGoal)
		{
			return;
		}
		for (int i = 0; i < _challengeGoalScore.Count; i++)
		{
			currentGoal = _challengeGoalScore.get_Item(i);
			if (realTimeScore < currentGoal)
			{
				break;
			}
			star = i + 1;
		}
		bind.SetString("txtGoalGrade", "/" + currentGoal);
		for (int j = 1; j <= star; j++)
		{
			bind.SetBool("star" + j, val: true);
		}
		m_goStarFx.Value = star == 3;
	}

	private void InitTargetData()
	{
		if (_challengeGoalScore != null && _challengeGoalScore.Count > 0)
		{
			return;
		}
		_challengeGoalScore = new List<int>();
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(AzurWorld.scenarioManager.RuntimeData.GetCurTrialID());
		if (!(data != null))
		{
			return;
		}
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (!(data2 != null) || data2.challenge == null)
		{
			return;
		}
		string[] array = data2.challenge.Split("|");
		if (array == null || array.Length <= 2)
		{
			return;
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split("#");
			if (array3 != null && array3.Length > 1 && int.TryParse(array3[1], out var result))
			{
				_challengeGoalScore.Add(result);
			}
		}
	}
}
