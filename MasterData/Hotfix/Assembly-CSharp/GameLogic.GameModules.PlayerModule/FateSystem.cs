using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class FateSystem
{
	public static int MAX_STAGE = GlobalConfig.CHARACTER_AWAKE_LEVEL_MAX + 1;

	private List<CompFate> _listFateData = new List<CompFate>();

	private CharacterAttribute _attrBonus = new CharacterAttribute();

	private Player _ownerPlayer;

	public List<CompFate> FateDataList => _listFateData;

	public CharacterAttribute AttrBonus => _attrBonus;

	public FateSystem(Player owner)
	{
		_ownerPlayer = owner;
		Init();
	}

	public void Init()
	{
		_listFateData.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Fate> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			CompFate item = new CompFate(dataList.get_Item(i));
			_listFateData.Add(item);
		}
		_attrBonus.Reset();
	}

	public void Dispose()
	{
		_ownerPlayer = null;
		for (int i = 0; i < _listFateData.Count; i++)
		{
			_listFateData.get_Item(i).Dispose();
		}
		_listFateData.Clear();
		_listFateData = null;
	}

	public void Proto_GetFateInfo(Action<ProtoData_Fate_detail[]> finish = null)
	{
		string url = Proto_Fate_getInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Fate_getInfo proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				SetUnlockedFate(proto.DATA.unlocked);
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Fate>()?.Invoke();
				finish?.Invoke(proto.DATA.unlocked);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_UnlockFate(int id, Action finish = null)
	{
		string url = Proto_Fate_unlock.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Fate_unlock proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				AddUnlockedFate(id);
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Fate>()?.Invoke();
				if (proto.DATA.rewards != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.rewards);
					CommonUI.ShowRewardList(proto.DATA.rewards);
				}
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id);
	}

	public void SetUnlockedFate(ProtoData_Fate_detail[] unlocked)
	{
		for (int i = 0; i < _listFateData.Count; i++)
		{
			foreach (ProtoData_Fate_detail protoData_Fate_detail in unlocked)
			{
				if (protoData_Fate_detail.id == _listFateData.get_Item(i).ID)
				{
					_listFateData.get_Item(i).SetStage(protoData_Fate_detail.stage);
					break;
				}
			}
		}
		RefreshFateAttribute();
	}

	public void AddUnlockedFate(int id)
	{
		for (int i = 0; i < _listFateData.Count; i++)
		{
			if (id == _listFateData.get_Item(i).ID)
			{
				_listFateData.get_Item(i).SetStage(_listFateData.get_Item(i).stage + 1);
				break;
			}
		}
		RefreshFateAttribute();
	}

	public bool CheckIfUnlock()
	{
		bool result = false;
		for (int i = 0; i < _listFateData.Count; i++)
		{
			CompFate compFate = _listFateData.get_Item(i);
			int num = -1;
			for (int j = 0; j < compFate.listBuddy.Count; j++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(compFate.listBuddy.get_Item(j));
				if (buddy == null)
				{
					num = 0;
					break;
				}
				num = ((num < 0) ? (buddy.Awaken + 1) : Mathf.Min(num, buddy.Awaken + 1));
			}
			if (num < MAX_STAGE && compFate.stage < num)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void RefreshFateAttribute()
	{
		_attrBonus.Reset();
		for (int i = 0; i < _listFateData.Count; i++)
		{
			CompFate compFate = _listFateData.get_Item(i);
			int attrType = compFate.attrType;
			int num = ((compFate.stage > 0) ? ((compFate.stage - 1) * compFate.factor + compFate.attrVal) : 0);
			if (num > 0)
			{
				_attrBonus.Sum(attrType, num);
			}
		}
	}
}
