using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_StageReward : UIComponentBase
{
	private static readonly int _FULL_PROG_LENGTH = 460;

	private static readonly string _STAGE_REWARD_TITLE = "UI_Chapter_StageRewardTarget";

	public UIComponent_RewardItem uiComponent_reward;

	public UI2DSprite[] arrSprite_bg;

	public UI2DSprite uiSprite_prog;

	public UILabel uiLabel_prog;

	public UILabel uiLabel_title;

	public GameObject uiObj_goto;

	public GameObject uiObj_canGet;

	public GameObject uiObj_got;

	private int _stage = -1;

	private int _cond;

	private int _chapterId;

	public int Stage => _stage;

	public override void Reset()
	{
		_stage = -1;
		_cond = 0;
		_chapterId = 0;
	}

	public void CB_Goto()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_GotoDungeon>()?.Invoke(_chapterId);
	}

	public void CB_GetReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_GetStageReward>()?.Invoke(_stage, _chapterId);
	}

	public void RefreshData(int stage, int chapterId, GameData_Item itemData, int count, int cond)
	{
		_stage = stage;
		_cond = cond;
		_chapterId = chapterId;
		if (itemData != null)
		{
			uiComponent_reward.RefreshData(itemData, count, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			uiLabel_title.text = string.Format(Localization.Get(_STAGE_REWARD_TITLE), _cond);
		}
	}

	public void RefreshProg(int current, bool got)
	{
		current = Mathf.Min(current, _cond);
		uiLabel_prog.text = current + "/" + _cond;
		if (current <= 0)
		{
			uiSprite_prog.alpha = 0f;
		}
		else
		{
			uiSprite_prog.alpha = 1f;
			uiSprite_prog.width = (int)((float)current / (float)_cond * (float)_FULL_PROG_LENGTH);
		}
		int state = 0;
		if (_cond > 0 && current >= _cond)
		{
			state = ((!got) ? 1 : 2);
		}
		SwitchRewardState(state);
		SwitchStateColor(state);
	}

	public void SetFinishState()
	{
		SwitchRewardState(2);
		SwitchStateColor(2);
	}

	private void SwitchRewardState(int state)
	{
		GLMisc.SetActive(uiObj_goto, state == 0);
		GLMisc.SetActive(uiObj_canGet, state == 1);
		GLMisc.SetActive(uiObj_got, state == 2);
	}

	private void SwitchStateColor(int state)
	{
		Color color = state switch
		{
			1 => CommonColor.C_FF8560, 
			2 => CommonColor.C_85D7E5, 
			_ => CommonColor.C_959595, 
		};
		if (arrSprite_bg != null)
		{
			for (int i = 0; i < arrSprite_bg.Length; i++)
			{
				arrSprite_bg[i].color = color;
			}
		}
	}
}
