using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RotateDungeonResult : UIBase
{
	[Header("切换按钮")]
	public DEffect_Toggle dEffect_Toggle;

	public UILabel label_upperScore_select;

	public UILabel label_upperScore_unselect;

	public UILabel label_lowerScore_select;

	public UILabel label_lowerScore_unselect;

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

	public UI2DSprite[] sprites_notes;

	private Ctrl_DungeonResult _ctrl_result;

	private bool _showUpper = true;

	public override void Init()
	{
		base.Init();
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		RefreshBaseInfo();
		CB_ClickUpperBtn();
	}

	public override void Term()
	{
		base.Term();
	}

	private void RefreshBaseInfo()
	{
		GameData_RotationDungeon rotationDungeon = Singleton<RotateActivityManager>.Get().RotationDungeon;
		if (rotationDungeon == null)
		{
			return;
		}
		RotationScoreData rotationScoreData = Singleton<RotateActivityManager>.Get().GetRotationScoreData(isUpper: true);
		RotationScoreData rotationScoreData2 = Singleton<RotateActivityManager>.Get().GetRotationScoreData(isUpper: false);
		int totalScore = rotationScoreData.totalScore;
		int totalScore2 = rotationScoreData2.totalScore;
		GLMisc.SetText(label_upperScore_select, GLMisc.StringText("上半：{0}", totalScore.ToString()));
		GLMisc.SetText(label_upperScore_unselect, GLMisc.StringText("上半：{0}", totalScore.ToString()));
		GLMisc.SetText(label_lowerScore_select, GLMisc.StringText("下半：{0}", totalScore2.ToString()));
		GLMisc.SetText(label_lowerScore_unselect, GLMisc.StringText("下半：{0}", totalScore2.ToString()));
		int num = totalScore + totalScore2;
		int in_historyScore = 0;
		ProtoData_RotationActivity_ScoreInfo scoreInfo = Singleton<RotateActivityManager>.Get().GetScoreInfo(rotationDungeon.ID);
		if (scoreInfo != null)
		{
			in_historyScore = scoreInfo.historyScore;
		}
		RefreshScore(num, in_historyScore);
		GLMisc.SetText(label_area, rotationDungeon.Name);
		GameData_Rotation data = Singleton<DataHub>.Get().GetData<GameData_Rotation>(rotationDungeon.RotationId);
		if (data != null)
		{
			GLMisc.SetText(label_dungeonName, data.Name);
		}
		int rotationDungeonGrade = Singleton<RotateActivityManager>.Get().GetRotationDungeonGrade(rotationDungeon.ID, num);
		for (int i = 0; i < sprites_notes.Length; i++)
		{
			if (rotationDungeonGrade > i)
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprites_notes[i], "pic_评分橘");
			}
			else
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprites_notes[i], "pic_评分灰");
			}
		}
	}

	private void RefreshScoreInfo()
	{
		RotationScoreData rotationScoreData = Singleton<RotateActivityManager>.Get().GetRotationScoreData(_showUpper);
		RefreshTarget(rotationScoreData);
	}

	private void RefreshTarget(RotationScoreData rotationScoreData)
	{
		if (rotationScoreData.rotationDungeon != null)
		{
			if (rotationScoreData.rotationDungeon.Dungeon_type == 1)
			{
				string desc = GLMisc.StringText("UI_AbyssDungeonResultText1", rotationScoreData.rotationDungeon.Score_player_hp.ToString());
				string progress = GetProgress(rotationScoreData.scorePlayerHp, rotationScoreData.rotationDungeon.Score_player_hp) + "%";
				RefreshTarget1(rotationScoreData.scorePlayerHp, rotationScoreData.rotationDungeon.Score_player_hp, GLMisc.StringText("UI_AbyssDungeonResultText4"), desc, progress);
				string desc2 = GLMisc.StringText("UI_AbyssDungeonResultText1", rotationScoreData.rotationDungeon.Score_boss_time.ToString());
				string progress2 = TimeSpan.FromSeconds(rotationScoreData.dungeonPassTime).ToString("mm\\:ss");
				RefreshTarget2(rotationScoreData.scoreBossTime, rotationScoreData.rotationDungeon.Score_boss_time, GLMisc.StringText("UI_AbyssDungeonResultText5"), desc2, progress2);
				string desc3 = GLMisc.StringText("UI_AbyssDungeonResultText1", rotationScoreData.rotationDungeon.Score_boss_hp.ToString());
				string progress3 = GetProgress(rotationScoreData.scoreBossHp, rotationScoreData.rotationDungeon.Score_boss_hp) + "%";
				RefreshTarget3(rotationScoreData.scoreBossHp, rotationScoreData.rotationDungeon.Score_boss_hp, GLMisc.StringText("UI_AbyssDungeonResultText6"), desc3, progress3);
			}
			else
			{
				string desc4 = GLMisc.StringText("UI_AbyssDungeonResultText1", rotationScoreData.rotationDungeon.Score_player_hp.ToString());
				string progress4 = GetProgress(rotationScoreData.scorePlayerHp, rotationScoreData.rotationDungeon.Score_player_hp) + "%";
				RefreshTarget1(rotationScoreData.scorePlayerHp, rotationScoreData.rotationDungeon.Score_player_hp, GLMisc.StringText("UI_AbyssDungeonResultText4"), desc4, progress4);
				string desc5 = GLMisc.StringText("UI_AbyssDungeonResultText1", rotationScoreData.rotationDungeon.Score_boss_time.ToString());
				string progress5 = TimeSpan.FromSeconds(rotationScoreData.dungeonPassTime).ToString("mm\\:ss");
				RefreshTarget2(rotationScoreData.scoreBossTime, rotationScoreData.rotationDungeon.Score_boss_time, GLMisc.StringText("UI_AbyssDungeonResultText5"), desc5, progress5);
				RefreshTarget3(rotationScoreData.scoreNormalEnemy, 0, GLMisc.StringText("UI_RotateDungeonResultText1"), "", "");
			}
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
		GLMisc.SetText(label_historyScore, GLMisc.StringText("UI_AbyssDungeonResultText9", in_historyScore.ToString()));
		GLMisc.SetActive(trans_newRecord, in_score > in_historyScore);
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

	public void CB_ClickUpperBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			_showUpper = true;
			RefreshScoreInfo();
		});
	}

	public void CB_ClickLowerBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			_showUpper = false;
			RefreshScoreInfo();
		});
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
