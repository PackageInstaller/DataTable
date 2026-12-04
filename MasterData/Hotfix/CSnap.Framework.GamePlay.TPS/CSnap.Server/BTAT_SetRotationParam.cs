using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("设置旋转参数", 0)]
[Description("默认值0表示不设置")]
[Category("行为树/设置参数和状态")]
public class BTAT_SetRotationParam : BT_ActionTask
{
	[Name("正常旋转速度，0表示不设置", 0)]
	public BBParameter<float> NormalRotationSpeed;

	[Name("原地旋转速度，0表示不设置", 0)]
	public BBParameter<float> NotMovingRotationSpeed;

	[Name("上半身旋转速度，0表示不设置", 0)]
	public BBParameter<float> UpperBodyAimSpeed;

	[Name("使用初始转速", 0)]
	public bool ResetRotationSpeed;

	protected override void OnExecute()
	{
		base.OnExecute();
		float normalRotateSpeed = NormalRotationSpeed.value;
		float notMovingRotationSpeed = NotMovingRotationSpeed.value;
		float upperBodyAimSpeed = UpperBodyAimSpeed.value;
		if (ResetRotationSpeed)
		{
			MonsterInfoComponent component = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
			if (component == null)
			{
				EndAction(success: false);
				return;
			}
			normalRotateSpeed = component.BaseProperty.Rotation.RotationSpeed;
			notMovingRotationSpeed = component.BaseProperty.Rotation.NotMovingRotationSpeed;
			upperBodyAimSpeed = 0f;
		}
		SetRotateSpeed(normalRotateSpeed, notMovingRotationSpeed, upperBodyAimSpeed, ResetRotationSpeed);
		EndAction(success: true);
	}

	private void SetRotateSpeed(float normalRotateSpeed, float notMovingRotationSpeed, float upperBodyAimSpeed, bool isReset)
	{
		MonsterRotationDataComponent component = Context.OwnerEntity.GetComponent<MonsterRotationDataComponent, Game>();
		if ((normalRotateSpeed > 0f) | isReset)
		{
			component.RotationSpeed = normalRotateSpeed;
		}
		if ((notMovingRotationSpeed > 0f) | isReset)
		{
			component.NotMovingRotationSpeed = notMovingRotationSpeed;
		}
		if ((upperBodyAimSpeed > 0f) | isReset)
		{
			component.UpperBodyAimSpeed = upperBodyAimSpeed;
		}
	}
}
