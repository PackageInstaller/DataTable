using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceTipsDataComponent_TipsList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_TipsList_WillModify(VersionList<uint> oldValue, VersionList<uint> newValue);

	public VersionList<uint> OldValue;

	public VersionList<uint> NewValue;

	public event ComponentFiled_TipsList_WillModify TipsListModifyEvent;

	public GameFaceTipsDataComponent_TipsList_OnRepNotify()
	{
		OldValue = new VersionList<uint>();
	}

	public void AddOnRepListener(ComponentFiled_TipsList_WillModify listener)
	{
		TipsListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_TipsList_WillModify listener)
	{
		TipsListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (TipsListModifyEvent != null)
		{
			TipsListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<uint> oldValue)
	{
		OldValue.Clear();
		foreach (uint item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<uint> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<uint> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		TipsListModifyEvent = null;
	}
}
