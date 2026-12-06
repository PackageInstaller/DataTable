using System;
using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class UINode_RotateRewardDungeon : MonoBehaviour
{
	public GameObject uiObj_locked;

	public UI2DSprite sprite_lockBg;

	public GameObject uiObj_unlocked;

	public UI2DSprite sprite_unlockBg;

	public UI2DSprite sprite_unlockIcon;

	public GameObject uiObj_passed;

	public UILabel label_score;

	public UILabel label_noChallenge;

	public GameObject uiObj_select;

	public UI2DSprite sprite_selectBg;

	public UI2DSprite sprite_selectIcon;

	private Action _clickAction;

	private int _id;

	public void RefreshBg(int mode)
	{
		if (mode == 0)
		{
			GLMisc.SetUI2DSprite_RotateActivity(sprite_lockBg, "btn_浅海唱片未解锁");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockBg, "btn_浅海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockIcon, "btn_浅海唱片选中");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_selectBg, "btn_浅海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_selectIcon, "btn_浅海唱片选中");
		}
		else
		{
			GLMisc.SetUI2DSprite_RotateActivity(sprite_lockBg, "btn_深海唱片未解锁");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockBg, "btn_深海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockIcon, "btn_深海唱片选中");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_selectBg, "btn_深海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_selectIcon, "btn_深海唱片选中");
		}
	}

	public void RefreshData(CommonRotateActivityData data, Action clickAction)
	{
		_clickAction = clickAction;
		RefreshPassedInfo(data.scoreInfo);
		RefreshState(data.state);
	}

	public void RefreshState(int state)
	{
		switch (state)
		{
		case 1:
			GLMisc.SetActive(uiObj_locked, in_enable: false);
			GLMisc.SetActive(uiObj_passed, in_enable: false);
			GLMisc.SetActive(uiObj_unlocked, in_enable: true);
			GLMisc.SetActive(uiObj_select, in_enable: false);
			break;
		case 2:
			GLMisc.SetActive(uiObj_locked, in_enable: false);
			GLMisc.SetActive(uiObj_passed, in_enable: true);
			GLMisc.SetActive(uiObj_unlocked, in_enable: true);
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(label_score, in_enable: false);
			break;
		default:
			GLMisc.SetActive(uiObj_locked, in_enable: true);
			GLMisc.SetActive(uiObj_passed, in_enable: false);
			GLMisc.SetActive(uiObj_unlocked, in_enable: false);
			GLMisc.SetActive(uiObj_select, in_enable: false);
			break;
		}
	}

	public void RefreshSelect(bool select)
	{
		if (uiObj_locked.activeSelf)
		{
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(uiObj_unlocked, in_enable: false);
			return;
		}
		bool activeSelf = uiObj_select.activeSelf;
		GLMisc.SetActive(uiObj_select, select);
		GLMisc.SetActive(uiObj_unlocked, !select);
		if (select)
		{
			GLMisc.PlayAnimations(transform, new List<string> { "UI_RotateActivtyReward_DungeonList_selected", "UI_RotateActivtyReward_DungeonList_Loop" });
		}
		else if (activeSelf)
		{
			GLMisc.PlayAnimations(transform, new List<string> { "UI_RotateActivtyReward_DungeonList_unselected" });
		}
	}

	public void RefreshPassedInfo(ProtoData_RotationActivity_ScoreInfo scoreInfo)
	{
		if (scoreInfo != null)
		{
			int totalScore = scoreInfo.totalScore;
			GLMisc.SetText(label_score, scoreInfo.totalScore.ToString());
			GLMisc.SetActive(label_noChallenge, totalScore == 0);
			GLMisc.SetActive(label_score, totalScore != 0);
		}
		else
		{
			GLMisc.SetActive(label_noChallenge, in_enable: true);
			GLMisc.SetActive(label_score, in_enable: false);
			GLMisc.SetText(label_score, "0");
		}
	}

	public void CB_Click()
	{
		if (_clickAction != null)
		{
			_clickAction();
		}
	}
}
