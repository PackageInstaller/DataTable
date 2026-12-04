using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("计算Vector3距离", 0)]
[Category("行为树/实用节点")]
public class BTAT_V3Distance : BT_ActionTask
{
	[Name("向量A", 0)]
	public BBParameter<Vector3> VectorA;

	[Name("向量B", 0)]
	public BBParameter<Vector3> VectorB;

	[Name("保存到黑板", 0)]
	public BBParameter<float> Save;

	protected override void OnExecute()
	{
		Save.value = Vector3.Distance(VectorA.value, VectorB.value);
		EndAction(success: true);
	}
}
