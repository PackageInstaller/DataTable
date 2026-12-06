using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_ActivityRecharge : UIController<ActivityRechargeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_RechargeChange);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_RechargeChange);
	}

	public void RP_RequestData()
	{
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(Model.ActivityId);
		Model.InitData(activatedData);
		Proto_GetRewardState();
		FlushData_RefreshDeadline();
		FlushData_RefreshMaxPage();
		FlushData_RefreshData();
		FlushData_RefreshState();
	}

	public void RP_GetReward(int stageIndex)
	{
		GameData_ActivityShopPayExt stageData = Model.GetStageData(stageIndex);
		if (stageData == null)
		{
			return;
		}
		int id = stageData.ID;
		string text = "amount_cny";
		string url = Proto_Activity_PayExtReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Activity_PayExtReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				}
				Model.SetState(id, 2);
				FlushData_RefreshState();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id, text);
	}

	public void RP_SwitchPage(int dir)
	{
		int pageIndex = Model.PageIndex;
		Model.PageIndex += dir;
		if (pageIndex != Model.PageIndex)
		{
			FlushData_RefreshData();
			FlushData_RefreshState();
		}
	}

	private void CallBack_RechargeChange()
	{
		if (Model.Activity != null && Model.Activity.IsOpen)
		{
			Proto_GetRewardState();
		}
	}

	private void FlushData_RefreshData()
	{
		List<GameData_ActivityShopPayExt> currentData = Model.GetCurrentData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityRecharge_RefreshData>()?.Invoke(currentData, Model.Recharge, Model.PageIndex);
	}

	private void FlushData_RefreshMaxPage()
	{
		int maxPage = Model.MaxPage;
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityRecharge_RefreshPageMax>()?.Invoke(maxPage);
	}

	private void FlushData_RefreshState()
	{
		List<int> currentState = Model.GetCurrentState();
		List<GameData_ActivityShopPayExt> currentData = Model.GetCurrentData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityRecharge_RefreshState>()?.Invoke(currentData, currentState, Model.Recharge);
	}

	private void FlushData_RefreshDeadline()
	{
		CommonActivityData activity = Model.Activity;
		if (activity != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityRecharge_RefreshDeadline>()?.Invoke(activity.EndTimestamp);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityRecharge_RefreshDeadline>()?.Invoke(0L);
		}
	}

	private void Proto_GetRewardState()
	{
		CommonActivityData activity = Model.Activity;
		if (activity != null)
		{
			if (activity.IsOpen)
			{
				string url = Proto_Activity_PayExtInfo.GetUrl();
				Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Activity_PayExtInfo proto, string errorOrText) =>
				{
					if (proto != null && proto.RESULT == 1)
					{
						if (proto.DATA != null)
						{
							for (int i = 0; i < proto.DATA.Length; i++)
							{
								ProtoData_activityPayInfo protoData_activityPayInfo = proto.DATA[i];
								if (protoData_activityPayInfo.activityId == Model.ActivityId)
								{
									Model.Recharge = protoData_activityPayInfo.amount_cny;
									Model.SetAllState(protoData_activityPayInfo.payRewards);
									break;
								}
							}
						}
						FlushData_RefreshState();
					}
					else
					{
						Debug.LogError("Response error: " + errorOrText);
					}
				});
			}
			else if (activity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(activity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}
}
