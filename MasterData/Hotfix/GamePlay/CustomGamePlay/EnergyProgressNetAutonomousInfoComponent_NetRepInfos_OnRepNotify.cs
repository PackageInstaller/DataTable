using CSnap.Core;

namespace CustomGamePlay;

public class EnergyProgressNetAutonomousInfoComponent_NetRepInfos_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_NetRepInfos_WillModify(VersionList<FEnergyProgressNetRepInfo> oldValue, VersionList<FEnergyProgressNetRepInfo> newValue);

	public VersionList<FEnergyProgressNetRepInfo> OldValue;

	public VersionList<FEnergyProgressNetRepInfo> NewValue;

	public event ComponentFiled_NetRepInfos_WillModify NetRepInfosModifyEvent;

	public EnergyProgressNetAutonomousInfoComponent_NetRepInfos_OnRepNotify()
	{
		OldValue = new VersionList<FEnergyProgressNetRepInfo>();
	}

	public void AddOnRepListener(ComponentFiled_NetRepInfos_WillModify listener)
	{
		NetRepInfosModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_NetRepInfos_WillModify listener)
	{
		NetRepInfosModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (NetRepInfosModifyEvent != null)
		{
			NetRepInfosModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<FEnergyProgressNetRepInfo> oldValue)
	{
		OldValue.Clear();
		foreach (FEnergyProgressNetRepInfo item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<FEnergyProgressNetRepInfo> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<FEnergyProgressNetRepInfo> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		NetRepInfosModifyEvent = null;
	}
}
