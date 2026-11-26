using System.Collections.Generic;
using Azur.Gameplay.Timeline;

namespace Azur.Core.MMap;

[SOData(typeof(TimelineStateMachineAsset))]
public class TimelineStateMachineAssetSOData : ISOData
{
	public List<StateNodeSOData> states;

	public List<StateTransitionSOData> transitions;

	public void FromSource(object sourceObj)
	{
		TimelineStateMachineAsset src = (TimelineStateMachineAsset)sourceObj;
		FromSource(src);
	}

	public void FromSource(TimelineStateMachineAsset src)
	{
		if (src.states != null)
		{
			states = new List<StateNodeSOData>(src.states.Count);
			for (int i = 0; i < src.states.Count; i++)
			{
				StateNodeSOData stateNodeSOData = null;
				if (src.states.get_Item(i) != null)
				{
					stateNodeSOData = new StateNodeSOData();
					stateNodeSOData.FromSource(src.states.get_Item(i));
				}
				states.Add(stateNodeSOData);
			}
		}
		if (src.transitions == null)
		{
			return;
		}
		transitions = new List<StateTransitionSOData>(src.transitions.Count);
		for (int j = 0; j < src.transitions.Count; j++)
		{
			StateTransitionSOData stateTransitionSOData = null;
			if (src.transitions.get_Item(j) != null)
			{
				stateTransitionSOData = new StateTransitionSOData();
				stateTransitionSOData.FromSource(src.transitions.get_Item(j));
			}
			transitions.Add(stateTransitionSOData);
		}
	}

	public void ToBytes(IMemoryWriter writer)
	{
		if (states != null)
		{
			writer.Write(states.Count);
			for (int i = 0; i < states.Count; i++)
			{
				StateNodeSOData stateNodeSOData = states.get_Item(i);
				if (stateNodeSOData != null)
				{
					writer.Write(value: true);
					stateNodeSOData.ToBytes(writer);
				}
				else
				{
					writer.Write(value: false);
				}
			}
		}
		else
		{
			writer.Write(0);
		}
		if (transitions != null)
		{
			writer.Write(transitions.Count);
			for (int j = 0; j < transitions.Count; j++)
			{
				StateTransitionSOData stateTransitionSOData = transitions.get_Item(j);
				if (stateTransitionSOData != null)
				{
					writer.Write(value: true);
					stateTransitionSOData.ToBytes(writer);
				}
				else
				{
					writer.Write(value: false);
				}
			}
		}
		else
		{
			writer.Write(0);
		}
	}

	public void FromBytes(IMemoryReader reader)
	{
		int num = reader.ReadInt32();
		if (num > 0)
		{
			states = new List<StateNodeSOData>(num);
			for (int i = 0; i < num; i++)
			{
				StateNodeSOData stateNodeSOData = null;
				if (reader.ReadBoolean())
				{
					stateNodeSOData = new StateNodeSOData();
					stateNodeSOData.FromBytes(reader);
				}
				else
				{
					stateNodeSOData = null;
				}
				states.Add(stateNodeSOData);
			}
		}
		int num2 = reader.ReadInt32();
		if (num2 <= 0)
		{
			return;
		}
		transitions = new List<StateTransitionSOData>(num2);
		for (int j = 0; j < num2; j++)
		{
			StateTransitionSOData stateTransitionSOData = null;
			if (reader.ReadBoolean())
			{
				stateTransitionSOData = new StateTransitionSOData();
				stateTransitionSOData.FromBytes(reader);
			}
			else
			{
				stateTransitionSOData = null;
			}
			transitions.Add(stateTransitionSOData);
		}
	}
}
