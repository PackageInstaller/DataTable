using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

public class UI_ActivitySign : UIBase
{
	public static readonly int CROSS_DAY_HOUR = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);

	public UILabel label_time;

	public UINode_ActivitySign[] activitySignNodes = new UINode_ActivitySign[10];

	private int _activity_id;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivitySignIn_ShowPanel>(CallBack_ShowPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivitySignIn_ShowPanel>(CallBack_ShowPanel);
	}

	private void CallBack_ShowPanel(int activity_id)
	{
		_activity_id = activity_id;
		List<CSV_ActivitySignIn> list = ClientCsvCacheSystem.Get_activitySignList(_activity_id);
		if (list == null)
		{
			closeMe();
			return;
		}
		ProtoData_Activity_SignInfo activitySignInInfo = Singleton<ActivityManager>.Get().GetActivitySignInInfo(_activity_id);
		int count = activitySignInInfo.count;
		bool flag = Misc.CheckIsNextDay(activitySignInInfo.updatedAt);
		RefreshPanel(list, count, flag ? (count + 1) : 0);
		RefreshActiveityTime();
	}

	private void RefreshActiveityTime()
	{
		CSV_Activity cSV_Activity = ClientCsvCacheSystem.Get_activity(_activity_id);
		if (cSV_Activity != null)
		{
			string text = "yyyy/MM/dd";
			if (!string.IsNullOrEmpty(cSV_Activity.start_date) && !string.IsNullOrEmpty(cSV_Activity.end_date))
			{
				string text2 = Misc.Timestamp2DateTime(long.Parse(cSV_Activity.start_date) / 1000).ToString(text);
				string text3 = Misc.Timestamp2DateTime(long.Parse(cSV_Activity.end_date) / 1000).ToString(text);
				GLMisc.SetText(label_time, text2 + " - " + text3);
			}
			else
			{
				GLMisc.SetText(label_time, GLMisc.StringText("UI_ActivityEntranceNotTime"));
			}
		}
		else
		{
			GLMisc.SetText(label_time, "");
		}
	}

	private void RefreshPanel(List<CSV_ActivitySignIn> activitySignIns, int signed, int newDay)
	{
		for (int i = 0; i < activitySignNodes.Length; i++)
		{
			if (i < activitySignIns.Count)
			{
				GLMisc.SetActive(activitySignNodes[i], in_enable: true);
				bool isNewSign = newDay == i + 1;
				int signId = activitySignIns.get_Item(i).ID;
				List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(activitySignIns.get_Item(i).itemStr);
				if (list.Count > 0)
				{
					int x = list.get_Item(0).x;
					int y = list.get_Item(0).y;
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
					activitySignNodes[i].RefreshData(data, y, () =>
					{
						if (isNewSign)
						{
							Singleton<ActivityManager>.Get().proto_ActivitySignIn_SignInReward(signId, _activity_id);
						}
						else
						{
							CommonUI.ShowCommonItemTips(data);
						}
					});
				}
				activitySignNodes[i].RefreshState(signed >= i + 1, isNewSign);
			}
			else
			{
				GLMisc.SetActive(activitySignNodes[i], in_enable: false);
			}
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
