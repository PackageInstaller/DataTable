using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("到目标寻路距离判断", 0)]
[Category("行为树/实用节点")]
public class BTAT_Distance : BT_ActionTask
{
	[Name("最小距离", 0)]
	public BBParameter<float> MinDistance;

	[Name("最大距离", 0)]
	public BBParameter<float> MaxDistance;

	[Name("目标位置", 0)]
	public BBParameter<Vector3> Target;

	[Name("保存距离", 0)]
	public BBParameter<float> SaveDistance;

	protected override void OnExecute()
	{
		if (Target != null)
		{
			_ = Target.value;
			Context.Agent.GetPathDistance(Context.EntityActor.transform.position.ToFloat3(), Target.value.ToFloat3(), out var distance);
			if (SaveDistance != null)
			{
				SaveDistance.value = distance;
			}
			EndAction(distance >= MinDistance.value && distance <= MaxDistance.value);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
