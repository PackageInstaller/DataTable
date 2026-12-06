using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_likeReward : UIComponentBase
{
	private static readonly string _STAGE_REWARD_TITLE = "UI_Like_RewardStage";

	public UIComponent_RewardItem uiComponent_reward;

	public UI2DSprite[] arrSprite_bg;

	public UILabel uiLabel_prog;

	public UILabel uiLabel_index;

	public GameObject uiObj_single;

	public GameObject uiObj_multi;

	public UILabel uiLabel_singleCond;

	public UILabel uiLabel_multiCond;

	public GameObject uiObj_goto;

	public GameObject uiObj_canGet;

	public GameObject uiObj_got;

	private int _like;

	public int Like => _like;

	public override void Reset()
	{
		_like = 0;
	}

	public void CB_GetReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_LikeReward_GetReward>()?.Invoke(_like);
	}

	public void RefreshData(int like, GameData_Item itemData, int count, int message, int index)
	{
		_like = like;
		if (itemData != null)
		{
			uiLabel_index.text = index.ToString("00");
			uiComponent_reward.RefreshData(itemData, count, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			uiLabel_singleCond.text = string.Format(Localization.Get(_STAGE_REWARD_TITLE), _like);
			uiLabel_multiCond.text = string.Format(Localization.Get(_STAGE_REWARD_TITLE), _like);
			if (message > 0)
			{
				GLMisc.SetActive(uiObj_single, in_enable: false);
				GLMisc.SetActive(uiObj_multi, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_single, in_enable: true);
				GLMisc.SetActive(uiObj_multi, in_enable: false);
			}
		}
	}

	public void RefreshProg(int current, bool got)
	{
		current = Mathf.Min(current, _like);
		uiLabel_prog.text = current + "/" + _like;
		int state = 0;
		if (_like > 0 && current >= _like)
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
				float alpha = arrSprite_bg[i].alpha;
				arrSprite_bg[i].color = color;
				arrSprite_bg[i].alpha = alpha;
			}
		}
	}
}
