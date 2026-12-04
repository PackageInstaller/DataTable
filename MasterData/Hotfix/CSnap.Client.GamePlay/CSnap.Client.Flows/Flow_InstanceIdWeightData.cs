using System;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Serializable]
public class Flow_InstanceIdWeightData
{
	[Header("InstanceId")]
	public int InstanceId = -1;

	[Header("权重")]
	public int Weight = 1;
}
