using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_AbyssRankUp : UIBase
{
	public UIController uIController;

	public UILabel label_score;

	public UILabel label_title;

	[Header("当前段位")]
	public UITexture texture_current;

	public UILabel label_current;

	private Action _closeAction;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssRankUp_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssRankUp_RefreshPanel>(CallBack_RefreshPanel);
	}

	public void CallBack_RefreshPanel(ProtoData_NewAbyss_SeasonReward info, Action closeAction)
	{
		_closeAction = closeAction;
		RefreshRankChange(info);
	}

	private void RefreshRankChange(ProtoData_NewAbyss_SeasonReward info)
	{
		if (info != null && info.new_rank != 0)
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_AbyssOpenText1"));
			if (info.new_rank > info.old_rank)
			{
				uIController.Switch(2);
				RefreshCurrent(info.new_rank);
			}
			else
			{
				uIController.Switch(3);
				RefreshCurrent(info.new_rank);
			}
		}
	}

	private void RefreshCurrent(int rank)
	{
		GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(rank);
		if (data != null)
		{
			GLMisc.SetUITexture(texture_current, GLMisc.LoadUITexture(data.Icon, "Abyss"));
			GLMisc.SetText(label_current, data.Name);
		}
	}

	public override void CB_BottomBack()
	{
		if (_closeAction != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_AbyssRankUp });
			_closeAction?.Invoke();
		}
		else
		{
			closeMe();
		}
	}

	public void CB_ShowRank()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssTopRank });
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
