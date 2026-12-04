using CSnap.Core;

namespace CustomGamePlay;

public class GuideDataComponent_FlowGraphName_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_FlowGraphName_WillModify(string oldValue, string newValue);

	public string OldValue;

	public string NewValue;

	public event ComponentFiled_FlowGraphName_WillModify FlowGraphNameModifyEvent;

	public void AddOnRepListener(ComponentFiled_FlowGraphName_WillModify listener)
	{
		FlowGraphNameModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_FlowGraphName_WillModify listener)
	{
		FlowGraphNameModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (FlowGraphNameModifyEvent != null)
		{
			FlowGraphNameModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(string oldValue)
	{
		OldValue = oldValue;
	}

	public string GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(string newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		FlowGraphNameModifyEvent = null;
	}
}
