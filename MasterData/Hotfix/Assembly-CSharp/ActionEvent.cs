using System;
using UnityEngine;

[Serializable]
public class ActionEvent : ScriptableObject
{
	public ActionEventType EventType;

	protected ActionEvent()
	{
	}

	public virtual bool Exec(ActionData in_data)
	{
		return false;
	}

	public virtual void CopyFrom(ActionEvent in_src)
	{
		EventType = in_src.EventType;
	}
}
