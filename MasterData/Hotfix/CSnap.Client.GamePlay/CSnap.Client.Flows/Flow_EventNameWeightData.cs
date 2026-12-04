using System;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Serializable]
public class Flow_EventNameWeightData
{
	[Header("EventName")]
	public string EventName = string.Empty;

	[Header("权重")]
	public int Weight = 1;
}
