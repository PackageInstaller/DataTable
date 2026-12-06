using System;
using GameLogic.Helper;
using UnityEngine;

public class AbyssAreaItem : MonoBehaviour
{
	public GameObject uiObj_unlock;

	public GameObject uiObj_lock;

	public UILabel label_lockState;

	public GameObject uiObj_new;

	public GameObject uiObj_finish;

	public GameObject uiObj_Score;

	public UILabel label_score;

	private Action _clickAction;

	public void RefreshData(AbyssAreaState state, int score, int chapterId, Action clickAction)
	{
		_clickAction = clickAction;
		switch (state)
		{
		case AbyssAreaState.Lock:
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetActive(uiObj_unlock, in_enable: false);
			GLMisc.SetActive(uiObj_new, in_enable: false);
			GLMisc.SetActive(uiObj_finish, in_enable: false);
			GLMisc.SetActive(uiObj_Score, in_enable: false);
			GLMisc.SetText(label_lockState, GLMisc.StringText("UI_AbyssMapText6", GLMisc.ConvertRomanNumber(chapterId - 1)));
			break;
		case AbyssAreaState.GoOn:
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_unlock, in_enable: true);
			GLMisc.SetActive(uiObj_new, in_enable: true);
			GLMisc.SetActive(uiObj_finish, in_enable: false);
			GLMisc.SetActive(uiObj_Score, in_enable: true);
			GLMisc.SetText(label_score, $"{score}pt");
			break;
		case AbyssAreaState.Pass:
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_unlock, in_enable: true);
			GLMisc.SetActive(uiObj_new, in_enable: false);
			GLMisc.SetActive(uiObj_finish, in_enable: true);
			GLMisc.SetActive(uiObj_Score, in_enable: true);
			GLMisc.SetText(label_score, $"{score}pt");
			break;
		}
	}

	public void PlayOpenAnim()
	{
		GLMisc.PlayAnimation(transform, "UI_AbyssMap_Area_Open");
	}

	public void CB_ClickArea()
	{
		_clickAction?.Invoke();
	}
}
