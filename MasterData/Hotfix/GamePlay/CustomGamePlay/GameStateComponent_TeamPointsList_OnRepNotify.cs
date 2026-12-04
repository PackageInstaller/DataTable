using CSnap.Core;

namespace CustomGamePlay;

public class GameStateComponent_TeamPointsList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_TeamPointsList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_TeamPointsList_WillModify TeamPointsListModifyEvent;

	public GameStateComponent_TeamPointsList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_TeamPointsList_WillModify listener)
	{
		TeamPointsListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_TeamPointsList_WillModify listener)
	{
		TeamPointsListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (TeamPointsListModifyEvent != null)
		{
			TeamPointsListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<int> oldValue)
	{
		OldValue.Clear();
		foreach (int item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<int> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<int> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		TeamPointsListModifyEvent = null;
	}
}
