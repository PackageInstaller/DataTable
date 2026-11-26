using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_Commit : GameEventData
{
	private const string GoViewedLocalKeyFormat = "GameEventCommit_GoViewed_{0}";

	public List<SubmitItemDatas> Datas;

	public int order = 1;

	public bool finished;

	private readonly Dictionary<int, bool> _hasViewedRedDotCache = new Dictionary<int, bool>();

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		SubmitItemTask submitItemTask = protoData.data.submitItemTask;
		if (submitItemTask == null)
		{
			return;
		}
		order = (int)submitItemTask.curOrder;
		finished = submitItemTask.finish;
		if (submitItemTask.dataLists != null && submitItemTask.dataLists.Count > 0)
		{
			Datas = new List<SubmitItemDatas>();
			for (int i = 0; i < submitItemTask.dataLists.Count; i++)
			{
				SubmitItemDatas submitItemDatas = ClassManager.Get<SubmitItemDatas>();
				submitItemDatas.Id = (int)submitItemTask.dataLists.get_Item(i).id;
				submitItemDatas.State = (SubmitActState)submitItemTask.dataLists.get_Item(i).state;
				Datas.Add(submitItemDatas);
			}
		}
		RefreshSubmitItemRedDots();
	}

	public override void OnReset()
	{
		base.OnReset();
		order = 0;
		finished = false;
		if (Datas != null)
		{
			foreach (SubmitItemDatas data in Datas)
			{
				ClassManager.Free(data);
			}
		}
		Datas = null;
		_hasViewedRedDotCache.Clear();
	}

	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		if (Datas == null || Datas.Count == 0)
		{
			return false;
		}
		if (Datas.Count < TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().count)
		{
			return false;
		}
		bool result = true;
		foreach (SubmitItemDatas data in Datas)
		{
			if (data.State != SubmitActState.Finished)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		if (!IsGuideTaskFinished() && !HasClickedGo())
		{
			return true;
		}
		foreach (KeyValuePair<int, TDGameEventsSubitem> item in TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance())
		{
			int id = item.Value.id;
			if (CheckSubmitItemRedDotNew(id) || CheckSubmitItemRedDotNormal(id))
			{
				return true;
			}
		}
		return false;
	}

	private string GetGoViewedLocalKey()
	{
		return $"GameEventCommit_GoViewed_{ID}";
	}

	public bool HasClickedGo()
	{
		string goViewedLocalKey = GetGoViewedLocalKey();
		if (!string.IsNullOrEmpty(goViewedLocalKey))
		{
			return GameUtil.GetLocalIntVal(goViewedLocalKey) == 1;
		}
		return false;
	}

	public bool GetGoRedDotState()
	{
		if (IsUnlock() && !IsGuideTaskFinished())
		{
			return !HasClickedGo();
		}
		return false;
	}

	public void RegisterSubmitItemRedDots()
	{
		foreach (KeyValuePair<int, TDGameEventsSubitem> item in TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance())
		{
			HasViewedRedDot(item.Value.id);
		}
		foreach (KeyValuePair<int, TDGameEventsSubitem> item2 in TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance())
		{
			int id = item2.Value.id;
			AzurWorld.RedDotMgr.RegistRedDot(GetSubmitItemRedDotKey(id, isNew: false, isSelect: false), (RedDotNode _) => CheckSubmitItemRedDotNormal(id), isRefresh: true);
			AzurWorld.RedDotMgr.RegistRedDot(GetSubmitItemRedDotKey(id, isNew: true, isSelect: false), (RedDotNode _) => CheckSubmitItemRedDotNew(id), isRefresh: true);
			AzurWorld.RedDotMgr.RegistRedDot(GetSubmitItemRedDotKey(id, isNew: false, isSelect: true), (RedDotNode _) => CheckSubmitItemRedDotNormal(id), isRefresh: true);
			AzurWorld.RedDotMgr.RegistRedDot(GetSubmitItemRedDotKey(id, isNew: true, isSelect: true), (RedDotNode _) => CheckSubmitItemRedDotNew(id), isRefresh: true);
		}
	}

	public void UnRegisterSubmitItemRedDots()
	{
		foreach (KeyValuePair<int, TDGameEventsSubitem> item in TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance())
		{
			int id = item.Value.id;
			AzurWorld.RedDotMgr.UnRegistRedDot(GetSubmitItemRedDotKey(id, isNew: false, isSelect: false));
			AzurWorld.RedDotMgr.UnRegistRedDot(GetSubmitItemRedDotKey(id, isNew: true, isSelect: false));
			AzurWorld.RedDotMgr.UnRegistRedDot(GetSubmitItemRedDotKey(id, isNew: false, isSelect: true));
			AzurWorld.RedDotMgr.UnRegistRedDot(GetSubmitItemRedDotKey(id, isNew: true, isSelect: true));
		}
	}

	public void RefreshSubmitItemRedDots()
	{
		foreach (KeyValuePair<int, TDGameEventsSubitem> item in TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance())
		{
			int id = item.Value.id;
			AzurWorld.RedDotMgr.MarkDirty(GetSubmitItemRedDotKey(id, isNew: false, isSelect: false));
			AzurWorld.RedDotMgr.MarkDirty(GetSubmitItemRedDotKey(id, isNew: true, isSelect: false));
			AzurWorld.RedDotMgr.MarkDirty(GetSubmitItemRedDotKey(id, isNew: false, isSelect: true));
			AzurWorld.RedDotMgr.MarkDirty(GetSubmitItemRedDotKey(id, isNew: true, isSelect: true));
		}
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{ID}");
	}

	public static string GetSubmitItemRedDotKey(int taskId, bool isNew, bool isSelect)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (isNew)
		{
			if (!isSelect)
			{
				return string.Format("{0}_{1}_{2}_new", "GameActivitySubmitItem", taskId, myPlayerId);
			}
			return string.Format("{0}_{1}_{2}_new_select", "GameActivitySubmitItem", taskId, myPlayerId);
		}
		if (!isSelect)
		{
			return string.Format("{0}_{1}_{2}_normal", "GameActivitySubmitItem", taskId, myPlayerId);
		}
		return string.Format("{0}_{1}_{2}_normal_select", "GameActivitySubmitItem", taskId, myPlayerId);
	}

	private bool CheckSubmitItemRedDotNew(int id)
	{
		if (!HasViewedRedDot(id))
		{
			return GetIsActiveById(id);
		}
		return false;
	}

	private bool CheckSubmitItemRedDotNormal(int id)
	{
		if (HasViewedRedDot(id))
		{
			return CheckCanSubmitById(id);
		}
		return false;
	}

	private bool HasViewedRedDot(int id)
	{
		if (_hasViewedRedDotCache.TryGetValue(id, out var value))
		{
			return value;
		}
		value = PlayerPrefsUtility.HasKey(GetSubmitItemRedDotKey(id, isNew: true, isSelect: false));
		_hasViewedRedDotCache.set_Item(id, value);
		return value;
	}

	public void SetSubmitItemRedDotViewed(int id)
	{
		_hasViewedRedDotCache.set_Item(id, true);
	}

	public SubmitItemDatas GetSubmitItemData(int id)
	{
		if (Datas != null)
		{
			foreach (SubmitItemDatas data in Datas)
			{
				if (data.Id == id)
				{
					return data;
				}
			}
		}
		return null;
	}

	public bool GetIsActiveById(int id)
	{
		SubmitItemDatas submitItemData = GetSubmitItemData(id);
		if (submitItemData != null && submitItemData.State == SubmitActState.Active)
		{
			return true;
		}
		return false;
	}

	public bool CheckCanSubmitById(int id)
	{
		SubmitItemDatas submitItemData = GetSubmitItemData(id);
		if (submitItemData == null || submitItemData.State != SubmitActState.Active)
		{
			return false;
		}
		TDGameEventsSubitem data = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(id);
		if (data == null || string.IsNullOrEmpty(data.subItem))
		{
			return false;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.subItem);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (RewardData item in list)
		{
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(item.itemId);
			if (item.itemNum > itemNumByItemId)
			{
				return false;
			}
		}
		return true;
	}
}
