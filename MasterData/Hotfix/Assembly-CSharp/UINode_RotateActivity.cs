using System;
using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class UINode_RotateActivity : MonoBehaviour
{
	public UIWidget uiWidget_content;

	[Header("锁定")]
	public GameObject uiObj_locked;

	public UI2DSprite sprite_lockedBg;

	[Header("已解锁")]
	public GameObject uiObj_unlocked;

	public UI2DSprite sprite_unlockedBg;

	public UI2DSprite sprite_unlockedRecord;

	[Header("boss关卡")]
	public GameObject uiObj_boss;

	public UI2DSprite sprite_bossBg;

	public GameObject uiObj_bossLock;

	[Header("已通关")]
	public GameObject uiObj_passed;

	public UI2DSprite sprite_passedBg;

	public UI2DSprite sprite_passedRecord;

	public UILabel label_score;

	public UI2DSprite[] sprites_notes;

	private Action _clickAction;

	public void SetClickAction(Action clickAction)
	{
		_clickAction = clickAction;
	}

	public void RefreshBg(int mode)
	{
		if (mode == 0)
		{
			GLMisc.SetUI2DSprite_RotateActivity(sprite_lockedBg, "btn_浅海唱片未解锁");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockedBg, "btn_浅海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockedRecord, "btn_浅海唱片选中");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_passedBg, "btn_浅海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_passedRecord, "btn_浅海唱片");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_bossBg, "btn_浅海唱片boss");
		}
		else
		{
			GLMisc.SetUI2DSprite_RotateActivity(sprite_lockedBg, "btn_深海唱片未解锁");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockedBg, "btn_深海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_unlockedRecord, "btn_深海唱片选中");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_passedBg, "btn_深海唱片封面");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_passedRecord, "btn_深海唱片");
			GLMisc.SetUI2DSprite_RotateActivity(sprite_bossBg, "btn_深海唱片boss");
		}
	}

	public void RefreshState(int state)
	{
		switch (state)
		{
		case 1:
			GLMisc.SetActive(uiObj_locked, in_enable: false);
			GLMisc.SetActive(uiObj_passed, in_enable: false);
			GLMisc.SetActive(uiObj_unlocked, in_enable: true);
			GLMisc.SetActive(uiObj_bossLock, in_enable: false);
			break;
		case 2:
			GLMisc.SetActive(uiObj_locked, in_enable: false);
			GLMisc.SetActive(uiObj_passed, in_enable: true);
			GLMisc.SetActive(uiObj_unlocked, in_enable: false);
			GLMisc.SetActive(uiObj_bossLock, in_enable: false);
			break;
		default:
			GLMisc.SetActive(uiObj_locked, in_enable: true);
			GLMisc.SetActive(uiObj_passed, in_enable: false);
			GLMisc.SetActive(uiObj_unlocked, in_enable: false);
			GLMisc.SetActive(uiObj_bossLock, in_enable: true);
			break;
		}
	}

	public void RefreshPassedInfo(ProtoData_RotationActivity_ScoreInfo scoreInfo)
	{
		if (scoreInfo != null)
		{
			GLMisc.SetText(label_score, scoreInfo.totalScore.ToString());
		}
	}

	public void RefreshGrade(int grade)
	{
		for (int i = 0; i < sprites_notes.Length; i++)
		{
			if (grade > i)
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprites_notes[i], "pic_评分橘");
			}
			else
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprites_notes[i], "pic_评分灰");
			}
		}
	}

	public void ShowContent(bool showContent)
	{
		if (showContent)
		{
			uiWidget_content.alpha = 1f;
		}
		else
		{
			uiWidget_content.alpha = 0f;
		}
	}

	public void PlayOpenAnim()
	{
		if (uiObj_passed.activeSelf)
		{
			GLMisc.PlayAnimations(transform, new List<string> { "UI_RotateActivity_Passed_Open", "UI_RotateActivity_Passed_Loop" });
		}
		else
		{
			GLMisc.PlayAnimations(transform, new List<string> { "UI_RotateActivity_Unlock_Open", "UI_RotateActivity_Unlock_Loop" });
		}
	}

	public void CB_Click()
	{
		_clickAction?.Invoke();
	}
}
