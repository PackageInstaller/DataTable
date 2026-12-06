using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

public class UI_AbyssDungeonResult : UIBase
{
	public UILabel label_dungeonName;

	public UILabel label_area;

	public UILabel label_score;

	public UILabel label_pt_text;

	public UILabel label_historyScore;

	public Transform trans_newRecord;

	public GameObject obj_title_score;

	public GameObject obj_title_win;

	public GameObject obj_title_fail;

	public GameObject obj_target;

	public GameObject obj_noTarget;

	public GameObject obj_star;

	public GameObject obj_rewards;

	public GameObject obj_btnCheck;

	public GameObject obj_btnNextOrAgain;

	public UILabel label_nextOrAgain;

	public UIGrid grid_btns;

	public GameObject uiObj_consume;

	[Header("目标1")]
	public UILabel label_target1_score;

	public UILabel label_target1_title;

	public UILabel label_target1_desc;

	public UILabel label_target1_progress;

	[Header("目标2")]
	public UILabel label_target2_score;

	public UILabel label_target2_title;

	public UILabel label_target2_desc;

	public UILabel label_target2_progress;

	[Header("目标3")]
	public UILabel label_target3_score;

	public UILabel label_target3_title;

	public UILabel label_target3_desc;

	public UILabel label_target3_progress;

	[Header("星级")]
	public GameObject[] arrObj_star;

	public GameObject[] arrObj_starGray;

	[Header("奖励")]
	public UILabel uiLabel_reward;

	[Header("剩余次数")]
	public UILabel uiLabel_freeCount;

	public GameObject uiObj_free;

	[Header("门票")]
	public UILabel uiLabel_ticketCount;

	public UI2DSprite uiSprite_ticket;

	public GameObject uiObj_ticket;

	private Ctrl_DungeonResult _ctrl_result;

	private Action _endAction;

	public override void Init()
	{
		base.Init();
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		_endAction = _ctrl_result.RP_Retry;
		RefreshPanel();
	}

	public override void Term()
	{
		base.Term();
	}

	private void RefreshPanel()
	{
		GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
		if (abyssStageData == null)
		{
			return;
		}
		GLMisc.SetText(label_dungeonName, GLMisc.StringText("UI_AbyssMapText" + abyssStageData.ChapterId));
		GLMisc.SetText(label_area, GLMisc.StringText("UI_AbyssAreaText" + abyssStageData.Area));
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				RefreshTitle(abyssStageData.IsScoreDungeon != 1, dungeonContext.IsWin);
				int abyssScore = dungeonContext.GetAbyssScore();
				int abyssStageScore = Singleton<AbyssManager>.Get().GetAbyssStageScore(abyssStageData.ID);
				RefreshScore(abyssScore, abyssStageScore, abyssStageData.IsScoreDungeon != 1);
				AbyssScoreData abyssScoreData = dungeonContext.GetAbyssScoreData();
				RefreshTarget(abyssScoreData);
				RefreshDungeonInfo(abyssStageData.ID, abyssScore);
				RefreshStars();
				RefreshRewards();
				RefreshBtnNextOrAgain(abyssStageData.IsScoreDungeon != 1, dungeonContext.IsWin, dungeonContext.DungeonGameData.canNext == 1);
			}
		}
		RefreshConsume();
	}

	private void RefreshTitle(bool noScore, bool win)
	{
		GLMisc.SetActive(obj_title_score, !noScore);
		GLMisc.SetActive(obj_title_win, noScore & win);
		GLMisc.SetActive(obj_title_fail, noScore && !win);
	}

	private void RefreshBtnNextOrAgain(bool noScore, bool isWin, bool canNext)
	{
		if (noScore)
		{
			if (isWin)
			{
				GLMisc.SetActive(obj_btnNextOrAgain, canNext);
				GLMisc.SetText(label_nextOrAgain, GLMisc.StringText("UI_ChallengeNext"));
				_endAction = (canNext ? new Action(_ctrl_result.RP_AbyssNext) : null);
			}
			else
			{
				GLMisc.SetActive(obj_btnNextOrAgain, in_enable: false);
				GLMisc.SetText(label_nextOrAgain, GLMisc.StringText("UI_ChallengeAgain"));
				_endAction = null;
			}
		}
		else
		{
			GLMisc.SetActive(obj_btnNextOrAgain, in_enable: false);
			GLMisc.SetText(label_nextOrAgain, GLMisc.StringText("UI_ChallengeAgain"));
			_endAction = null;
		}
		grid_btns.Reposition();
	}

	private void RefreshTarget(AbyssScoreData abyssScoreData)
	{
		if (abyssScoreData.dataStage == null)
		{
			return;
		}
		if (abyssScoreData.dataStage.IsScoreDungeon != 1)
		{
			GLMisc.SetActive(obj_target, in_enable: false);
			GLMisc.SetActive(obj_noTarget, in_enable: true);
			return;
		}
		GLMisc.SetActive(obj_target, in_enable: true);
		GLMisc.SetActive(obj_noTarget, in_enable: false);
		if (abyssScoreData.dataStage.DungeonType == 1 || abyssScoreData.dataStage.DungeonType == 2)
		{
			string desc = GLMisc.StringText("UI_AbyssDungeonResultText1", abyssScoreData.dataStage.ScorePlayerHp.ToString());
			string progress = GetProgress(abyssScoreData.scorePlayerHp, abyssScoreData.dataStage.ScorePlayerHp) + "%";
			RefreshTarget1(abyssScoreData.scorePlayerHp, abyssScoreData.dataStage.ScorePlayerHp, GLMisc.StringText("UI_AbyssDungeonResultText4"), desc, progress);
			string desc2 = GLMisc.StringText("UI_AbyssDungeonResultText1", abyssScoreData.dataStage.ScoreBossHp.ToString());
			string progress2 = GetProgress(abyssScoreData.scoreBossHp, abyssScoreData.dataStage.ScoreBossHp) + "%";
			RefreshTarget2(abyssScoreData.scoreBossHp, abyssScoreData.dataStage.ScoreBossHp, GLMisc.StringText("UI_AbyssDungeonResultText6"), desc2, progress2);
			string desc3 = GLMisc.StringText("UI_AbyssDungeonResultText3", abyssScoreData.dataStage.ScoreNormalWave.ToString());
			string progress3 = GLMisc.StringText("UI_AbyssDungeonResultText11", abyssScoreData.normalWave.ToString());
			RefreshTarget3(abyssScoreData.scoreNormalWave, abyssScoreData.dataStage.ScoreNormalWave, GLMisc.StringText("UI_AbyssDungeonResultText8"), desc3, progress3);
		}
		else
		{
			string desc4 = GLMisc.StringText("UI_AbyssDungeonResultText1", abyssScoreData.dataStage.ScorePlayerHp.ToString());
			string progress4 = GetProgress(abyssScoreData.scorePlayerHp, abyssScoreData.dataStage.ScorePlayerHp) + "%";
			RefreshTarget1(abyssScoreData.scorePlayerHp, abyssScoreData.dataStage.ScorePlayerHp, GLMisc.StringText("UI_AbyssDungeonResultText4"), desc4, progress4);
			string desc5 = GLMisc.StringText("UI_AbyssDungeonResultText2", abyssScoreData.dataStage.ScoreNormalEnemy.ToString());
			string progress5 = GLMisc.StringText("UI_AbyssDungeonResultText10", abyssScoreData.normalEnemyNum.ToString());
			RefreshTarget2(abyssScoreData.scoreNormalEnemy, abyssScoreData.dataStage.ScoreNormalEnemy, GLMisc.StringText("UI_AbyssDungeonResultText7"), desc5, progress5);
			string desc6 = GLMisc.StringText("UI_AbyssDungeonResultText3", abyssScoreData.dataStage.ScoreNormalWave.ToString());
			string progress6 = GLMisc.StringText("UI_AbyssDungeonResultText11", abyssScoreData.normalWave.ToString());
			RefreshTarget3(abyssScoreData.scoreNormalWave, abyssScoreData.dataStage.ScoreNormalWave, GLMisc.StringText("UI_AbyssDungeonResultText8"), desc6, progress6);
		}
	}

	public void RefreshTarget1(int score, int scoreMax, string title, string desc, string progress)
	{
		GLMisc.SetText(label_target1_score, score.ToString());
		GLMisc.SetText(label_target1_title, title);
		GLMisc.SetText(label_target1_desc, desc);
		GLMisc.SetText(label_target1_progress, progress);
	}

	public void RefreshTarget2(int score, int scoreMax, string title, string desc, string progress)
	{
		GLMisc.SetText(label_target2_score, score.ToString());
		GLMisc.SetText(label_target2_title, title);
		GLMisc.SetText(label_target2_desc, desc);
		GLMisc.SetText(label_target2_progress, progress);
	}

	public void RefreshTarget3(int score, int scoreMax, string title, string desc, string progress)
	{
		GLMisc.SetText(label_target3_score, score.ToString());
		GLMisc.SetText(label_target3_title, title);
		GLMisc.SetText(label_target3_desc, desc);
		GLMisc.SetText(label_target3_progress, progress);
	}

	public void RefreshScore(int in_score, int in_historyScore, bool noScore)
	{
		if (noScore)
		{
			GLMisc.SetText(label_score, "--/--");
			GLMisc.SetText(label_historyScore, GLMisc.StringText("UI_Abyss_noScore"));
			GLMisc.SetActive(trans_newRecord, in_enable: false);
			GLMisc.SetActive(label_pt_text, in_enable: false);
		}
		else
		{
			GLMisc.SetText(label_score, in_score.ToString());
			GLMisc.SetText(label_historyScore, GLMisc.StringText("UI_AbyssDungeonResultText9", in_historyScore.ToString()));
			GLMisc.SetActive(trans_newRecord, in_score > in_historyScore);
			GLMisc.SetActive(label_pt_text, in_enable: true);
		}
	}

	public void RefreshStars()
	{
		GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
		if (abyssStageData == null)
		{
			return;
		}
		if (abyssStageData.IsScoreDungeon == 1)
		{
			GLMisc.SetActive(obj_star, in_enable: true);
			GLMisc.SetActive(obj_btnCheck, in_enable: true);
			GLMisc.SetActive(obj_rewards, in_enable: true);
			int[] abyssStageStar = Singleton<AbyssManager>.Get().GetAbyssStageStar(abyssStageData.ID);
			if (abyssStageStar == null)
			{
				for (int i = 0; i < arrObj_star.Length; i++)
				{
					GLMisc.SetActive(arrObj_star[i], in_enable: false);
					GLMisc.SetActive(arrObj_starGray[i], in_enable: true);
				}
				return;
			}
			for (int j = 0; j < arrObj_star.Length; j++)
			{
				if (j < abyssStageStar.Length && abyssStageStar[j] == 1)
				{
					GLMisc.SetActive(arrObj_star[j], in_enable: true);
					GLMisc.SetActive(arrObj_starGray[j], in_enable: false);
				}
				else
				{
					GLMisc.SetActive(arrObj_star[j], in_enable: false);
					GLMisc.SetActive(arrObj_starGray[j], in_enable: true);
				}
			}
		}
		else
		{
			GLMisc.SetActive(obj_star, in_enable: false);
			GLMisc.SetActive(obj_btnCheck, in_enable: false);
			GLMisc.SetActive(obj_rewards, in_enable: false);
		}
	}

	public void RefreshRewards()
	{
		int num = 0;
		List<ProtoData_Item> currentRewardItems = Singleton<AbyssManager>.Get().CurrentRewardItems;
		if (currentRewardItems == null)
		{
			return;
		}
		for (int i = 0; i < currentRewardItems.Count; i++)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(currentRewardItems.get_Item(i).cItemId);
			if (data != null && data.itemType == 703)
			{
				num = currentRewardItems.get_Item(i).itemNum;
				break;
			}
		}
		uiLabel_reward.text = num.ToString();
	}

	public void RefreshConsume()
	{
		if (GLMisc.GetActive(obj_btnNextOrAgain))
		{
			GLMisc.SetActive(uiObj_consume, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_consume, in_enable: false);
		}
		if (Singleton<AbyssManager>.Get().Times > 0)
		{
			GLMisc.SetActive(uiObj_free, in_enable: true);
			GLMisc.SetActive(uiObj_ticket, in_enable: false);
			uiLabel_freeCount.text = Singleton<AbyssManager>.Get().Times.ToString();
			return;
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
		if (data != null)
		{
			GLMisc.SetActive(uiObj_free, in_enable: false);
			GLMisc.SetActive(uiObj_ticket, in_enable: true);
			uiSprite_ticket.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num);
			if (itemNumber <= 0)
			{
				uiLabel_ticketCount.text = $"[D53B3B]{itemNumber}[-]";
			}
			else
			{
				uiLabel_ticketCount.text = itemNumber.ToString();
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_free, in_enable: true);
			GLMisc.SetActive(uiObj_ticket, in_enable: false);
			uiLabel_freeCount.text = Singleton<AbyssManager>.Get().Times.ToString();
		}
	}

	private void RefreshDungeonInfo(int id, int score)
	{
		List<int> list = new List<int>();
		DCombatTeam combatTeamByID = Singleton<DCombatManager>.Get().GetCombatTeamByID(Singleton<PlayerManager>.Get().Master.UserID);
		if (combatTeamByID == null || combatTeamByID.Members == null)
		{
			return;
		}
		for (int i = 0; i < combatTeamByID.Members.Count; i++)
		{
			Member member = combatTeamByID.Members.get_Item(i);
			if (member != null && member.bindChar != null)
			{
				list.Add(member.bindChar.Data.ID);
			}
		}
	}

	private int GetProgress(int score, int scoreMax)
	{
		if (scoreMax == 0)
		{
			return 0;
		}
		if (score >= scoreMax)
		{
			return 100;
		}
		return (int)Math.Round((float)score / (float)scoreMax * 100f, 2);
	}

	public void CB_CheckStars()
	{
		StringBuilder stringBuilder = new StringBuilder();
		GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
		if (abyssStageData == null)
		{
			return;
		}
		List<int> list = abyssStageData.StarCondition.ParseIntFromStr_noCache();
		int num = 1;
		for (int i = 0; i < list.Count; i++)
		{
			int id = list.get_Item(i);
			GameData_DungeonStar data = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(id);
			if (data != null)
			{
				stringBuilder.Append(GLMisc.StringText("UI_Abyss_Star", num.ToString()));
				stringBuilder.AppendLine(GLMisc.GetLevelStarDesc(data));
				num++;
			}
		}
		CommonUI.ShowConfirmTips(stringBuilder.ToString(), Localization.Get("UI_DungeonPause_AutoExportText302"), null, clickSpace: false);
	}

	public void CB_BuyTickets()
	{
		CommonUI.ShowConfirmTips(Localization.Get("UI_Abyss_BuyTicket"), Localization.Get("Item_name_11"), null, clickSpace: false);
	}

	public void CB_ClickAgainBtn()
	{
		_endAction?.Invoke();
	}

	public void CB_ClickQuitBtn()
	{
		_ctrl_result.RP_QuitLevel();
	}

	public void CB_CheckStatistics()
	{
		List<DCombater> list = new List<DCombater>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			for (int i = 0; i < manualCombatTeam.Members.Count; i++)
			{
				list.Add(manualCombatTeam.Members.get_Item(i).combater);
			}
		}
		CommonUI.ShowStatistics(list);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
