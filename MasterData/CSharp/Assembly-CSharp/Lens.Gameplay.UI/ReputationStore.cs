using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ReputationStore : BaseStore
{
	private Dictionary<int, ReputationItem> _forceDict;

	public override void Initialize()
	{
		if (_forceDict == null)
		{
			_forceDict = new Dictionary<int, ReputationItem>();
		}
	}

	public override void Clear()
	{
		_forceDict?.Clear();
	}

	public ReputationItem GetReputationItemById(int forceId)
	{
		if (_forceDict == null)
		{
			return null;
		}
		if (_forceDict.TryGetValue(forceId, out var value))
		{
			return value;
		}
		return null;
	}

	public void RemoveReputationItem(int forceId)
	{
		if (_forceDict != null)
		{
			_forceDict.set_Item(forceId, (ReputationItem)null);
		}
	}

	public static ReputationStore GetStore()
	{
		return StoreManager.GetStore<ReputationStore>();
	}

	public void RspSyncReputationInfo(int errorCode, SCReputationInfoSync data)
	{
		if (errorCode != 0 || data == null || data.infos == null)
		{
			return;
		}
		foreach (ReputationInfo info in data.infos)
		{
			int repId = (int)info.repId;
			ReputationItem reputationItem = null;
			reputationItem = (_forceDict.ContainsKey(repId) ? _forceDict.get_Item(repId) : new ReputationItem());
			reputationItem.Populate(info);
			_forceDict.set_Item(repId, reputationItem);
		}
		EventAdapter<EReputationStoreEvent>.instance?.Dispatch(EReputationStoreEvent.reputationChange);
	}
}
