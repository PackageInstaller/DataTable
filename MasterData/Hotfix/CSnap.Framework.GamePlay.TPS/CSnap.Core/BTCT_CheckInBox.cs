using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("检查坐标是否在Box里", 0)]
[Category("行为树/Bot")]
[Description("获取指定坐标是否在方形区域内")]
public class BTCT_CheckInBox : BT_ConditionTask
{
	[ParadoxNotion.Design.Header("玩家坐标")]
	public BBParameter<Vector3> Position;

	[ParadoxNotion.Design.Header("Box中心坐标")]
	public BBParameter<Vector3> BoxPosition;

	[ParadoxNotion.Design.Header("方形长宽高")]
	public BBParameter<Vector3> RectData;

	[ParadoxNotion.Design.Header("方形朝向四元数")]
	public BBParameter<Quaternion> QuaternionData;

	protected override bool OnCheck()
	{
		return IsPointInsideCube(Position.value);
	}

	private bool IsPointInsideCube(in Vector3 playerPos)
	{
		Vector3 vector = Quaternion.Inverse(QuaternionData.value) * (playerPos - BoxPosition.value);
		if (Mathf.Abs(vector.x / RectData.value.x) <= 0.5f && Mathf.Abs(vector.y / RectData.value.y) <= 0.5f)
		{
			return Mathf.Abs(vector.z / RectData.value.z) <= 0.5f;
		}
		return false;
	}
}
