using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_LikeReward : UIBase
{
	public UIGrid uiGrid_reward;

	private List<UIComponent_likeReward> _listComponent = new List<UIComponent_likeReward>();

	private Ctrl_Like _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeReward_RefreshData>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeReward_RefreshProg>(CallBack_RefreshProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeReward_FinishReward>(CallBack_FinishReward);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Like>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestRewardData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeReward_RefreshData>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeReward_RefreshProg>(CallBack_RefreshProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeReward_FinishReward>(CallBack_FinishReward);
	}

	private void CallBack_RefreshReward(List<GameData_CharacterLike> listLike)
	{
		ResetPanelPosition();
		ClearComponent();
		UpdateUI(listLike);
	}

	private void CallBack_RefreshProg(int current, List<int> listGot)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			bool got = listGot?.Contains(_listComponent.get_Item(i).Like) ?? false;
			_listComponent.get_Item(i).RefreshProg(current, got);
		}
		uiGrid_reward.Reposition();
	}

	private void CallBack_FinishReward(int[] listLike)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			for (int j = 0; j < listLike.Length; j++)
			{
				if (listLike[j] == _listComponent.get_Item(i).Like)
				{
					_listComponent.get_Item(i).SetFinishState();
					break;
				}
			}
		}
		uiGrid_reward.Reposition();
	}

	private void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_vert(component);
		}
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	private void UpdateUI(List<GameData_CharacterLike> listLike)
	{
		if (listLike == null)
		{
			return;
		}
		int num = 1;
		for (int i = 0; i < listLike.Count; i++)
		{
			if (string.IsNullOrEmpty(listLike.get_Item(i).item))
			{
				continue;
			}
			string[] array = listLike.get_Item(i).item.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(';');
				if (array2.Length >= 2)
				{
					int.TryParse(array2[0], out var result);
					int.TryParse(array2[1], out var result2);
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
					if (data != null)
					{
						CreateComponent(i, data, result2, listLike.get_Item(i).sms, num++);
						break;
					}
				}
			}
		}
	}

	private void CreateComponent(int like, GameData_Item rewardData, int count, int message, int index)
	{
		if (rewardData != null)
		{
			UIComponent_likeReward uIComponent = GLMisc.GetUIComponent<UIComponent_likeReward>(Name_UIComponent.UIComponent_likeReward, uiGrid_reward.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(like, rewardData, count, message, index);
				_listComponent.Add(uIComponent);
			}
		}
	}
}
