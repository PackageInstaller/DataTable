using System;
using System.Collections.Generic;
using BProto.V;
using BProto.V.SDK;
using Framework.Helper;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;
using UnityEngine;

public class SDKManager : IDisposable
{
	private class CallBackPayData
	{
		public int type;

		public ProtoData_Item item_info;
	}

	private class CallBackPayReward
	{
		public ProtoData_Item[] rewards;
	}

	private int _antiAddi;

	public int Age;

	public int AntiAddi
	{
		get
		{
			return _antiAddi;
		}
		set
		{
			_antiAddi = value;
		}
	}

	public SDKManager()
	{
		Singleton<GameOnlineManager>.Get().SubscribeMsg<SDK_SC_NotifyAntiAddiMsg>(Cmd.GateScNotifyAntiaddi, Network_Ant);
	}

	public void Dispose()
	{
		Singleton<GameOnlineManager>.Get().UnsubscribeMsg<SDK_SC_NotifyAntiAddiMsg>(Cmd.GateScNotifyAntiaddi, Network_Ant);
	}

	public void Network_Ant(SDK_SC_NotifyAntiAddiMsg in_responseBody)
	{
		if (in_responseBody.Type == 2 || in_responseBody.Type == 1)
		{
			OpenAnt();
		}
	}

	private void OpenAnt()
	{
	}

	public void CallBack_Pay(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return;
		}
		CallBackPayData callBackPayData = null;
		CallBackPayReward callBackPayReward = null;
		try
		{
			callBackPayData = JsonUtility.FromJson<CallBackPayData>(data);
		}
		catch (Exception)
		{
		}
		try
		{
			callBackPayReward = JsonUtility.FromJson<CallBackPayReward>(data);
		}
		catch (Exception)
		{
		}
		ProtoData_Item item_info = callBackPayData.item_info;
		if (item_info.itemId == 0L)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease_force(item_info, callBackPayData.item_info.itemNum);
		}
		else
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(item_info, callBackPayData.item_info.itemNum);
		}
		if (callBackPayReward != null && callBackPayReward.rewards != null)
		{
			for (int i = 0; i < callBackPayReward.rewards.Length; i++)
			{
				if (item_info.itemId == 0L)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease_force(callBackPayReward.rewards[i], callBackPayReward.rewards[i].itemNum);
				}
				else
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(callBackPayReward.rewards[i], callBackPayReward.rewards[i].itemNum);
				}
			}
		}
		if (callBackPayData.type != 3 && callBackPayData.type != 2 && callBackPayData.type != 4)
		{
			_ = callBackPayData.type;
			_ = 999;
		}
	}

	private ProtoData_Item[] mergeItem(ProtoData_Item[] items1, ProtoData_Item[] items2)
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		if (items1 != null)
		{
			for (int i = 0; i < items1.Length; i++)
			{
				list.Add(items1[i]);
			}
		}
		if (items2 != null)
		{
			for (int j = 0; j < items2.Length; j++)
			{
				list.Add(items2[j]);
			}
		}
		return list.ToArray();
	}
}
