using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("等待旋转朝向目标", 0)]
[Description("等AI瞄准到目标的时候结束")]
[Category("行为树/旋转")]
public class BTAT_WaitControlRotationAlign : BT_ActionTask
{
	[Name("目标Id", 0)]
	public BBParameter<int> targetId;

	[Name("可选目标(默认空)", 0)]
	public BBParameter<GameObject> OptionalTarget;

	[Name("允许角度误差", 0)]
	public BBParameter<float> Tolerance = 5f;

	[Name("等待旋转模式", 0)]
	public EBTWaitRotationType RotationType;

	protected override void OnUpdate()
	{
		Vector3 zero = Vector3.zero;
		if (targetId.value <= 0)
		{
			zero = ((!(OptionalTarget.value != null)) ? Context.Controller.GetFocalPoint().ToVector3() : OptionalTarget.value.transform.position);
		}
		else
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetId.value);
			if (entity == null)
			{
				EndAction(success: false);
				return;
			}
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component == null)
			{
				EndAction(success: false);
				return;
			}
			zero = component.LogicPosition.ToVector3();
		}
		if (AIUtility.IsValidLocation(zero.ToFloat3()))
		{
			Quaternion quaternion2 = Quaternion.LookRotation(zero - Context.CharacterControllerProxy.GetPosition().ToVector3());
			float num = 0f;
			if (RotationType == EBTWaitRotationType.ControlRotation)
			{
				num = Context.Controller.GetControlRotation().ToQuaternion().eulerAngles.y;
			}
			else if (RotationType == EBTWaitRotationType.TransformRotation)
			{
				num = Context.CharacterControllerProxy.GetRotation().ToQuaternion().eulerAngles.y;
			}
			if (Mathf.Abs(quaternion2.eulerAngles.y - num) <= Tolerance.value)
			{
				EndAction(success: true);
			}
			else if (!Context.Controller.HasFocus)
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
		}
	}
}
