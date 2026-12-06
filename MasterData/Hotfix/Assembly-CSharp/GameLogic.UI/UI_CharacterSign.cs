using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UI_CharacterSign : UIBase
{
	public UILabel uiLabel_signTotal;

	public DList_CharacterSign dList_sign;

	public UINode_stageReward[] arrNode_stage = new UINode_stageReward[4];

	private Ctrl_CharacterSign _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CharacterSign_RefreshStageReward>(CallBack_RefreshStageReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CharacterSign_RefreshStageState>(CallBack_RefreshStageState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CharacterSign_RefreshSignReward>(CallBack_RefreshRewardSignList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CharacterSign_RefreshSignState>(CallBack_RefreshSignState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CharacterSign>();
		dList_sign.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CharacterSign_RefreshStageReward>(CallBack_RefreshStageReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CharacterSign_RefreshStageState>(CallBack_RefreshStageState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CharacterSign_RefreshSignReward>(CallBack_RefreshRewardSignList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CharacterSign_RefreshSignState>(CallBack_RefreshSignState);
	}

	private void CallBack_RefreshRewardSignList()
	{
		dList_sign.InitList();
		dList_sign.ResetDList();
	}

	private void CallBack_RefreshSignState(int day)
	{
		dList_sign.RefreshRewardState(day);
	}

	private void CallBack_RefreshStageReward(List<GameData_DailySignExtra> listReward)
	{
		for (int i = 0; i < arrNode_stage.Length; i++)
		{
			if (i < listReward.Count)
			{
				GLMisc.SetActive(arrNode_stage[i].gameObject, in_enable: true);
				GameData_DailySignExtra gameData_DailySignExtra = listReward.get_Item(i);
				string[] array = gameData_DailySignExtra.extra.Split(';');
				if (array.Length >= 2)
				{
					int.TryParse(array[0], out var result);
					int.TryParse(array[1], out var result2);
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
					if (data != null)
					{
						arrNode_stage[i].RefreshData(data, result2, gameData_DailySignExtra.ID, _ctrl.Proto_RequestStageReward);
					}
				}
			}
			else
			{
				GLMisc.SetActive(arrNode_stage[i].gameObject, in_enable: false);
			}
		}
	}

	private void CallBack_RefreshStageState(int total, List<int> listGot)
	{
		uiLabel_signTotal.text = total.ToString();
		for (int i = 0; i < arrNode_stage.Length; i++)
		{
			if (arrNode_stage[i].Day > total)
			{
				arrNode_stage[i].RefreshState(RewardGet.None);
			}
			else if (listGot.Contains(arrNode_stage[i].Day))
			{
				arrNode_stage[i].RefreshState(RewardGet.Got);
			}
			else
			{
				arrNode_stage[i].RefreshState(RewardGet.CanGet);
			}
		}
	}
}
