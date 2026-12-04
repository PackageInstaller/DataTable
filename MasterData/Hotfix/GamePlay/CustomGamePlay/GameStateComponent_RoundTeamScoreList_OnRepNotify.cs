using CSnap.Core;

namespace CustomGamePlay;

public class GameStateComponent_RoundTeamScoreList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_RoundTeamScoreList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_RoundTeamScoreList_WillModify RoundTeamScoreListModifyEvent;

	public GameStateComponent_RoundTeamScoreList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_RoundTeamScoreList_WillModify listener)
	{
		RoundTeamScoreListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_RoundTeamScoreList_WillModify listener)
	{
		RoundTeamScoreListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (RoundTeamScoreListModifyEvent != null)
		{
			RoundTeamScoreListModifyEvent(OldValue, NewValue);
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
		RoundTeamScoreListModifyEvent = null;
	}
}
