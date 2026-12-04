#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelDecoration : ModelBase
{
	private Dictionary<int, DecorationData> _dicOwned;

	private Dictionary<int, List<int>> _ownedByType;

	private Dictionary<int, List<int>> _newDecrationMap;

	private List<uint> _listLikeUser;

	private bool subpackageDownloadReward;

	private HashSet<int> ignoreType = new HashSet<int>();

	private HashSet<int> ignoreRedDotType = new HashSet<int> { 9 };

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_SyncUserDecoration), On_SC_UserDecoration);
		BindServerMessage(typeof(SC_DecorationNotify), On_SC_NewDecoration);
		BindServerMessage(typeof(SC_NotifyExpireDecoration), On_SC_NotifyExpireDecoration);
		_dicOwned = CollectionPool<Dictionary<int, DecorationData>, KeyValuePair<int, DecorationData>>.Get();
		_ownedByType = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		_newDecrationMap = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		_listLikeUser = CollectionPool<List<uint>, uint>.Get();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_SyncUserDecoration), On_SC_UserDecoration);
		UnbindServerMessage(typeof(SC_DecorationNotify), On_SC_NewDecoration);
		if (_dicOwned != null)
		{
			CollectionPool<Dictionary<int, DecorationData>, KeyValuePair<int, DecorationData>>.Release(_dicOwned);
			_dicOwned = null;
		}
		if (_ownedByType != null)
		{
			CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(_ownedByType);
			_ownedByType = null;
		}
		if (_newDecrationMap != null)
		{
			CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(_newDecrationMap);
			_newDecrationMap = null;
		}
		if (_listLikeUser != null)
		{
			CollectionPool<List<uint>, uint>.Release(_listLikeUser);
			_listLikeUser = null;
		}
	}

	protected override void OnReset()
	{
		ClearDecorationData();
	}

	private void AddDecoration(DecorationInfo decoInfo, bool isNew = false)
	{
		int id = decoInfo.Id;
		DecorationData decorationData = new DecorationData();
		decorationData.m_id = id;
		decorationData.SetTrialData(decoInfo.ExperienceCardId, decoInfo.ExpireTime, decoInfo.LastAddTime);
		AddDecoration(decorationData, isNew);
	}

	private void AddDecoration(DecorationData decoData, bool isNew)
	{
		int id = decoData.m_id;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig == null)
		{
			CSnapLogInstance.Error($"[ModelDecoration] 配置异常 Decoration：{id} is null!");
			return;
		}
		if (!_dicOwned.ContainsKey(id))
		{
			if (!_ownedByType.ContainsKey(decorationConfig.Type))
			{
				_ownedByType.Add(decorationConfig.Type, CollectionPool<List<int>, int>.Get());
			}
			_ownedByType.get_Item(decorationConfig.Type).Add(id);
		}
		_dicOwned.set_Item(id, decoData);
		if (!ignoreType.Contains(decorationConfig.Type) && isNew && !ignoreRedDotType.Contains(decorationConfig.Type))
		{
			if (!_newDecrationMap.ContainsKey(decorationConfig.Type))
			{
				_newDecrationMap.Add(decorationConfig.Type, CollectionPool<List<int>, int>.Get());
			}
			_newDecrationMap.get_Item(decorationConfig.Type).Add(id);
		}
	}

	private void RemoveDecoration(int id)
	{
		_dicOwned.Remove(id);
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig == null)
		{
			CSnapLogInstance.Error($"[ModelDecoration] 配置异常 Decoration：{id} is null!");
			return;
		}
		if (_ownedByType.ContainsKey(decorationConfig.Type) && _ownedByType.get_Item(decorationConfig.Type).Contains(id))
		{
			_ownedByType.get_Item(decorationConfig.Type).Remove(id);
		}
		RemoveNewDecoration(id, decorationConfig.Type);
	}

	private void ClearDecorationData()
	{
		_dicOwned.Clear();
		foreach (List<int> value in _ownedByType.Values)
		{
			value.Clear();
		}
		foreach (List<int> value2 in _newDecrationMap.Values)
		{
			value2.Clear();
		}
		_listLikeUser.Clear();
	}

	private void AddNewDecoration(int id)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig == null)
		{
			CSnapLogInstance.Error($"[ModelDecoration] 配置异常 Decoration：{id} is null!");
		}
		else if (!ignoreType.Contains(decorationConfig.Type) && !ignoreRedDotType.Contains(decorationConfig.Type))
		{
			if (!_newDecrationMap.ContainsKey(decorationConfig.Type))
			{
				_newDecrationMap.Add(decorationConfig.Type, CollectionPool<List<int>, int>.Get());
			}
			_newDecrationMap.get_Item(decorationConfig.Type).Add(id);
		}
	}

	private bool RemoveNewDecoration(int id, int type)
	{
		if (_newDecrationMap.ContainsKey(type) && _newDecrationMap.get_Item(type).Contains(id))
		{
			_newDecrationMap.get_Item(type).Remove(id);
			return true;
		}
		return false;
	}

	public bool IsOnwed(int id)
	{
		return _dicOwned.ContainsKey(id);
	}

	public bool IsDecoration(EItemType id)
	{
		if (id != EItemType.DecorationHead && id != EItemType.DecorationFrame && id != EItemType.AvatarDecoration && id != EItemType.PersonalizedCard && id != EItemType.LoadingBorder && id != EItemType.Nameplate && id != EItemType.PersonalizedGestures && id != EItemType.TrailingEffect && id != EItemType.ChatEmoji && id != EItemType.Honorific)
		{
			return id == EItemType.Bubble;
		}
		return true;
	}

	public DecorationData GetOwnedDecoration(int id)
	{
		if (_dicOwned.ContainsKey(id))
		{
			return _dicOwned.get_Item(id);
		}
		return null;
	}

	public List<int> GetOwnedDecorationByType(int type)
	{
		if (_ownedByType.ContainsKey(type))
		{
			return _ownedByType.get_Item(type);
		}
		return null;
	}

	public bool IsNew(int id, int type)
	{
		if (_newDecrationMap.ContainsKey(type))
		{
			return _newDecrationMap.get_Item(type).Contains(id);
		}
		return false;
	}

	public int GetNewDecorationNum()
	{
		foreach (KeyValuePair<int, List<int>> item in _newDecrationMap)
		{
			if (item.Value.Count > 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public int GetNewDecorationNum(int type)
	{
		if (_newDecrationMap.ContainsKey(type))
		{
			return _newDecrationMap.get_Item(type).Count;
		}
		return 0;
	}

	public bool CheckSubpackageReward()
	{
		return subpackageDownloadReward;
	}

	public void SetSubpackageReward()
	{
		subpackageDownloadReward = true;
	}

	public void AddLiedUser(uint userId)
	{
		if (_listLikeUser != null && !_listLikeUser.Contains(userId))
		{
			_listLikeUser.Add(userId);
		}
	}

	public bool IsUserLiked(uint userId)
	{
		if (_listLikeUser != null)
		{
			return _listLikeUser.Contains(userId);
		}
		return false;
	}

	public void LookDecoration(int id, int type)
	{
		if (_newDecrationMap.ContainsKey(type) && _newDecrationMap.get_Item(type).Contains(id))
		{
			RemoveNewDecoration(id, type);
			CS_LookDecoration cS_LookDecoration = new CS_LookDecoration();
			cS_LookDecoration.DecorationId = id;
			NetManager.Instance.Send(cS_LookDecoration);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewDecorationNum_Mul, type);
		}
	}

	private void On_SC_UserDecoration(IMessage iMsg)
	{
		if (!(iMsg is SC_SyncUserDecoration sC_SyncUserDecoration))
		{
			Log.Error("SC_SyncUserDecoration Error");
			return;
		}
		ClearDecorationData();
		subpackageDownloadReward = sC_SyncUserDecoration.Data.GainedDownloadReward;
		foreach (DecorationInfo item in sC_SyncUserDecoration.Data.Owned)
		{
			AddDecoration(item);
		}
		foreach (int decorationRed in sC_SyncUserDecoration.Data.DecorationReds)
		{
			AddNewDecoration(decorationRed);
		}
		foreach (int key in _newDecrationMap.Keys)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewDecorationNum_Mul, key);
		}
		_listLikeUser.AddRange(sC_SyncUserDecoration.Data.LikeUser);
	}

	private void On_SC_NewDecoration(IMessage iMsg)
	{
		if (!(iMsg is SC_DecorationNotify sC_DecorationNotify))
		{
			Log.Error("SC_DecorationNotify Error");
			return;
		}
		foreach (DecorationInfo decoration in sC_DecorationNotify.Decorations)
		{
			DecorationData decorationData = new DecorationData();
			decorationData.m_id = decoration.Id;
			decorationData.SetTrialData(decoration.ExperienceCardId, decoration.ExpireTime, decoration.LastAddTime);
			bool isNew = true;
			if (_dicOwned.ContainsKey(decoration.Id))
			{
				if (_dicOwned.get_Item(decoration.Id).IsInTrial() && decorationData.IsInTrial())
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(decorationData.GetAddedTimeTips());
					isNew = false;
				}
			}
			else if (decorationData.IsInTrial())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(decorationData.GetObtainTips());
			}
			AddDecoration(decorationData, isNew);
			Signals.Get<DecorationExpiredSignal>().Dispatch(decorationData.m_id);
		}
		foreach (int key in _newDecrationMap.Keys)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewDecorationNum_Mul, key);
		}
	}

	private void On_SC_NotifyExpireDecoration(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyExpireDecoration sC_NotifyExpireDecoration))
		{
			Log.Error("SC_DecorationNotify Error");
			return;
		}
		for (int i = 0; i < sC_NotifyExpireDecoration.DecorationIds.Count; i++)
		{
			if (_dicOwned.ContainsKey(sC_NotifyExpireDecoration.DecorationIds.get_Item(i)))
			{
				_dicOwned.get_Item(sC_NotifyExpireDecoration.DecorationIds.get_Item(i)).SetTrialExpired();
				RemoveDecoration(sC_NotifyExpireDecoration.DecorationIds.get_Item(i));
				Signals.Get<DecorationExpiredSignal>().Dispatch(sC_NotifyExpireDecoration.DecorationIds.get_Item(i));
			}
		}
	}
}
