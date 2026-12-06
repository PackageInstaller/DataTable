using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerDataContainer : ContainerBase
{
	public const string KEY = "refresh_player_data";

	private const string CHILD_KEY_STRENGTH = "refresh_strength";

	private const string CHILD_KEY_LEVEL = "refresh_level";

	private const string CHILD_KEY_NICKNAME = "refresh_nickname";

	private const string CHILD_KEY_MONTH_CARD_INFO = "refresh_month_card_info";

	private const string CHILD_KEY_XYD_USE_TIME = "refresh_xyd_use_time";

	private const string CHILD_KEY_DRAW_CARD_TIME = "refresh_draw_card_time";

	private const string CHILD_KEY_NO_FIVE = "refresh_pool_no_5star_count";

	private const string CHILD_KEY_UNLOCK_FUNCTION = "refresh_unlock_function";

	private const string CHILD_KEY_FWZ_RECHARGE_STATE = "refresh_fwz_recharge_state";

	private const string CHILD_KEY_FWZ_NUM_CHANGE = "refresh_fwz_num_change";

	private const string CHILD_KEY_DRAW_CARD_COUNT = "refresh_draw_card_count";

	public override string Key
	{
		[CompilerGenerated]
		get
		{
			return "refresh_player_data";
		}
	}

	public event Action<int, int> OnStrengthChanged;

	public event Action<PlayerModel> OnLevelChanged;

	public event Action<string> OnNickNameChanged;

	public event Action OnMonthInfoChanged;

	public event Action<int, int> OnPowerAndOilChanged;

	public event Action<int> OnXydUseTimeChanged;

	public event Action<int> OnDrawCardTimeChanged;

	public event Action<Dictionary<string, object>> OnFiveCardNo;

	public event Action<Dictionary<FeatureType, bool>> OnUnLockFunctionChanged;

	public event Action<List<object>> OnFWZRechargeStateChanged;

	public event Action OnFWZNumGhanged;

	public event Action<int> OnDrawCardCountChanged;

	public override void RefreshModel(object obj)
	{
		if (LocalPlayer.inst.model == null)
		{
			Debug.LogWarning("此时玩家自身的数据还未初始化!");
			return;
		}
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		if (dictionary.ContainsKey("refresh_level"))
		{
			LocalPlayer.inst.model.RefreshLevelInfo(dictionary.get_Item("refresh_level"));
			if (OnLevelChanged != null)
			{
				OnLevelChanged(LocalPlayer.inst.model);
			}
		}
		if (dictionary.ContainsKey("refresh_strength"))
		{
			PlayerModel model = LocalPlayer.inst.model;
			model.RefreshSelfStrength(dictionary.get_Item("refresh_strength"));
			if (OnStrengthChanged != null)
			{
				OnStrengthChanged(model.strength, model.max_strength);
			}
		}
		if (dictionary.ContainsKey("refresh_nickname"))
		{
			LocalPlayer.inst.model.RefreshNickname(dictionary.get_Item("refresh_nickname").ToString());
			if (OnNickNameChanged != null)
			{
				OnNickNameChanged(LocalPlayer.inst.model.nickname);
			}
			LocalPlayer.inst.model.RefreshLastChangeNameTime(RpcClient.inst.ServerTime);
		}
		if (dictionary.ContainsKey("refresh_month_card_info"))
		{
			LocalPlayer.inst.model.RefreshMonthInfo(dictionary.get_Item("refresh_month_card_info"));
			if (OnMonthInfoChanged != null)
			{
				OnMonthInfoChanged();
			}
		}
		if (dictionary.ContainsKey("refresh_xyd_use_time"))
		{
			LocalPlayer.inst.model.RefreshXydUseTime(dictionary.get_Item("refresh_xyd_use_time"));
			if (OnXydUseTimeChanged != null)
			{
				OnXydUseTimeChanged(LocalPlayer.inst.model.use_xyd_time);
			}
		}
		if (dictionary.ContainsKey("refresh_draw_card_time"))
		{
			LocalPlayer.inst.model.RefreshCommonDrawCardTime(dictionary.get_Item("refresh_draw_card_time"));
			if (OnDrawCardTimeChanged != null)
			{
				OnDrawCardTimeChanged(LocalPlayer.inst.model.common_cardTimes);
			}
		}
		if (dictionary.ContainsKey("refresh_pool_no_5star_count"))
		{
			LocalPlayer.inst.model.Refreshpool_no_5star_count(dictionary.get_Item("refresh_pool_no_5star_count"));
			if (OnFiveCardNo != null)
			{
				OnFiveCardNo(LocalPlayer.inst.model.pool_no_5star_count);
			}
		}
		if (dictionary.ContainsKey("refresh_unlock_function"))
		{
			LocalPlayer.inst.model.RefreshUnlockFeatrue(dictionary.get_Item("refresh_unlock_function"));
			if (OnUnLockFunctionChanged != null)
			{
				OnUnLockFunctionChanged(LocalPlayer.inst.model.unlock_featrue);
			}
		}
		if (dictionary.ContainsKey("refresh_fwz_recharge_state"))
		{
			LocalPlayer.inst.model.RefreshFWZRechargeState(dictionary.get_Item("refresh_fwz_recharge_state"));
			if (OnFWZRechargeStateChanged != null)
			{
				OnFWZRechargeStateChanged(LocalPlayer.inst.model.fwz_has_recharge_list);
			}
		}
		if (dictionary.ContainsKey("refresh_fwz_num_change"))
		{
			LocalPlayer.inst.model.RefreshFWZNum(dictionary.get_Item("refresh_fwz_num_change"));
			if (OnFWZNumGhanged != null)
			{
				OnFWZNumGhanged();
			}
		}
		if (dictionary.ContainsKey("refresh_draw_card_count") && OnDrawCardCountChanged != null)
		{
			OnDrawCardCountChanged(int.Parse(dictionary.get_Item("refresh_draw_card_count").ToString()));
		}
	}

	public void DispatchStrengthChangedEvent(int strength, int maxStrength)
	{
		if (OnStrengthChanged != null)
		{
			OnStrengthChanged(strength, maxStrength);
		}
	}

	public void DispatchPowerAndOilChangedEvent(int power, int oil)
	{
		if (OnPowerAndOilChanged != null)
		{
			OnPowerAndOilChanged(power, oil);
		}
	}
}
