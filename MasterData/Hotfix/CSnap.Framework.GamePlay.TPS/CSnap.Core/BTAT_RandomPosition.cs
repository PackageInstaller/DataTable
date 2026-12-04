using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("蝴蝶结选点", 0)]
[Description("移动到目标点或者目标，如果目标为空则使用目标位置")]
[Category("行为树/移动")]
public class BTAT_RandomPosition : BT_ActionTask
{
	[Name("扇形角度(0-180°)", 0)]
	public BBParameter<float> sectorAngle;

	[Name("角度偏移（正前负后）", 0)]
	public BBParameter<float> angleOffset;

	[Name("内半径", 0)]
	public BBParameter<float> innerRadius;

	[Name("外半径", 0)]
	public BBParameter<float> outerRadius;

	[Name("目标位置", 0)]
	public BBParameter<Vector3> TargetPosition;

	public bool EnableDebug;

	protected override void OnExecute()
	{
		base.OnExecute();
		Vector3 position = Context.EntityActor.Position;
		float num = Mathf.Clamp(sectorAngle.value, 0f, 180f);
		float num2 = Random.Range(0f, 1f);
		float minInclusive = 90f - angleOffset.value - num / 2f;
		float maxInclusive = 90f - angleOffset.value + num / 2f;
		num = Random.Range(minInclusive, maxInclusive);
		num = ((num2 <= 0.5f) ? num : (0f - num));
		Vector3 vector = Quaternion.AngleAxis(num, Vector3.up) * Context.EntityActor.Forward;
		vector.Normalize();
		position += vector * Random.Range(innerRadius.value, outerRadius.value);
		TargetPosition.value = position;
		EndAction(success: true);
	}
}
