using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;

public class UI_CharacterActivitySupResult : UIBase
{
	public UILabel label_dungeonName;

	public UILabel label_area;

	public UILabel label_score;

	public UILabel label_historyScore;

	public Transform trans_newRecord;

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

	private Ctrl_DungeonResult _ctrl_result;

	public override void Init()
	{
		base.Init();
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		RefreshPanel();
	}

	public override void Term()
	{
		base.Term();
	}

	private void RefreshPanel()
	{
		string text = "";
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				ActivityCharacterScoreData activityCharacterScoreData = dungeonContext.GetActivityCharacterScoreData();
				int totalScore = activityCharacterScoreData.TotalScore;
				if (dungeonContext.DungeonResult != null)
				{
					RefreshScore(totalScore, dungeonContext.DungeonResult.scoreHistoryMax);
				}
				if (dungeonContext.DungeonGameData != null)
				{
					RefreshTarget(activityCharacterScoreData, dungeonContext.DungeonGameData.ID);
					GLMisc.SetText(label_area, dungeonContext.DungeonGameData.name);
					GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(dungeonContext.DungeonGameData.ID);
					if (data != null)
					{
						GameData_Activity data2 = Singleton<DataHub>.Get().GetData<GameData_Activity>(data.activityId);
						if (data2 != null)
						{
							text = data2.activity_name;
						}
					}
				}
			}
		}
		GLMisc.SetText(label_dungeonName, text);
	}

	private void RefreshTarget(ActivityCharacterScoreData characterScoreData, int dungeonId)
	{
		GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(dungeonId);
		if (data != null)
		{
			string desc = GLMisc.StringText("UI_AbyssDungeonResultText1", data.scorePlayerHp.ToString());
			string progress = GetProgress(characterScoreData.scorePlayerHp, data.scorePlayerHp) + "%";
			RefreshTarget1(characterScoreData.scorePlayerHp, data.scorePlayerHp, GLMisc.StringText("UI_AbyssDungeonResultText4"), desc, progress);
			string desc2 = GLMisc.StringText("UI_AbyssDungeonResultText1", data.scoreBossTime.ToString());
			string progress2 = TimeSpan.FromSeconds(characterScoreData.dungeonPassTime).ToString("mm\\:ss");
			RefreshTarget2(characterScoreData.scoreBossTime, data.scoreBossTime, GLMisc.StringText("UI_AbyssDungeonResultText5"), desc2, progress2);
			string desc3 = GLMisc.StringText("UI_AbyssDungeonResultText1", data.scoreBossHp.ToString());
			string progress3 = GetProgress(characterScoreData.scoreBossHp, data.scoreBossHp) + "%";
			RefreshTarget3(characterScoreData.scoreBossHp, data.scoreBossHp, GLMisc.StringText("UI_AbyssDungeonResultText6"), desc3, progress3);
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

	public void RefreshScore(int in_score, int in_historyScore)
	{
		GLMisc.SetText(label_score, in_score.ToString());
		GLMisc.SetText(label_historyScore, GLMisc.StringText("UI_AbyssDungeonResultText12", in_historyScore.ToString()));
		GLMisc.SetActive(trans_newRecord, in_score >= in_historyScore);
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

	public void CB_ClickAgainBtn()
	{
		_ctrl_result.RP_Retry();
	}

	public void CB_ClickQuitBtn()
	{
		_ctrl_result.RP_QuitLevel();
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
