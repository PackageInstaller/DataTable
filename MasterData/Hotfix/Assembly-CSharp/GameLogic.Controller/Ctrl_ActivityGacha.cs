using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_ActivityGacha : UIController<ActivityGachaModel>
{
	private ProtoData_Item[] _reward;

	private bool _netWait;

	private bool _animWait;

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		GameData_ActivityGachaPool currentPool = Model.GetCurrentPool();
		if (currentPool != null)
		{
			Singleton<ActivityCharacterManager>.Get().Proto_ActivityGacha_Info(currentPool.ID, (ProtoData_ActivityGacha_PoolInfo[] history) =>
			{
				Model.UpdateGachaStock(history);
				FlushData_RefreshPool();
				FlushData_RefreshCoin();
			}, () =>
			{
				FlushData_RefreshPool();
				FlushData_RefreshCoin();
			});
		}
	}

	public void RP_Gacha(int count, Action start)
	{
		GameData_ActivityGachaPool currentPool = Model.GetCurrentPool();
		if (currentPool == null)
		{
			return;
		}
		string[] array = currentPool.itemCost.Split(';');
		if (array.Length < 2)
		{
			return;
		}
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		if (Singleton<DataHub>.Get().GetData<GameData_Item>(result) == null)
		{
			return;
		}
		int num = count * result2;
		if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(result) < num)
		{
			CommonUI.ShowFloatText(Localization.Get("Code_UI_FloatText__NotEnoughItem"));
			return;
		}
		_netWait = false;
		_animWait = false;
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityGacha_RefreshMask>()?.Invoke(enabled: true);
		start?.Invoke();
		GameTimer.Create(4f, null, () =>
		{
			_animWait = true;
			if (_netWait && _animWait && _reward != null)
			{
				CommonUI.ShowRewardList(_reward);
				FlushData_RefreshPool();
				_reward = null;
				_netWait = false;
				_animWait = false;
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityGacha_RefreshMask>()?.Invoke(enabled: false);
			}
		});
		Singleton<ActivityCharacterManager>.Get().Proto_ActivityGacha_Start(currentPool.ID, count, (ProtoData_Item[] array2, ProtoData_ActivityGacha_PoolInfo history) =>
		{
			Model.UpdateGachaStock(history);
			if (array2 != null)
			{
				_netWait = true;
				if (_netWait && _animWait)
				{
					CommonUI.ShowRewardList(array2);
					FlushData_RefreshPool();
					_reward = null;
					_netWait = false;
					_animWait = false;
					Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityGacha_RefreshMask>()?.Invoke(enabled: false);
				}
				else
				{
					_reward = array2;
				}
			}
		}, () =>
		{
			FlushData_RefreshPool();
		});
	}

	private void FlushData_RefreshPool()
	{
		Dictionary<int, List<(GameData_ActivityGachaItem, int)>> currentItemDict = Model.GetCurrentItemDict();
		if (currentItemDict == null)
		{
			return;
		}
		List<int> list = new List<int>(currentItemDict.Keys);
		list.Sort((int x, int y) => y - x);
		int num = 0;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (currentItemDict.ContainsKey(list.get_Item(num2)))
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityGacha_RefreshPool>()?.Invoke(num, currentItemDict.get_Item(list.get_Item(num2)));
				num++;
			}
		}
	}

	private void FlushData_RefreshCoin()
	{
		GameData_ActivityGachaPool currentPool = Model.GetCurrentPool();
		if (currentPool == null)
		{
			return;
		}
		string[] array = currentPool.itemCost.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
			if (data != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityGacha_RefreshCoin>()?.Invoke(data, result2);
			}
		}
	}
}
