using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("设置移动参数", 0)]
[Description("默认值0表示不设置")]
[Category("行为树/设置参数和状态")]
public class BTAT_SetMovementParam : BT_ActionTask
{
	[Name("行走速度", 0)]
	public BBParameter<float> WalkSpeed;

	[Name("跑步速度", 0)]
	public BBParameter<float> RunSpeed;

	[Name("冲刺速度", 0)]
	public BBParameter<float> SprintSpeed;

	[Name("[未启用]加速度", 0)]
	public BBParameter<float> Acceleration;

	[Name("[未启用]减速度", 0)]
	public BBParameter<float> Deceleration;

	[Name("[未启用]重量", 0)]
	public BBParameter<float> Weight;

	protected override void OnExecute()
	{
		base.OnExecute();
		MonsterMovementDataComponent component = Context.OwnerEntity.GetComponent<MonsterMovementDataComponent, Game>();
		if (WalkSpeed.value > 0f)
		{
			component.WalkSpeed = WalkSpeed.value;
		}
		if (RunSpeed.value > 0f)
		{
			component.RunSpeed = RunSpeed.value;
		}
		if (SprintSpeed.value > 0f)
		{
			component.SprintSpeed = SprintSpeed.value;
		}
		if (Acceleration.value > 0f)
		{
			component.Acceleration = Acceleration.value;
		}
		if (Deceleration.value > 0f)
		{
			component.Deceleration = Deceleration.value;
		}
		if (Weight.value > 0f)
		{
			component.Weight = Weight.value;
		}
		EndAction(success: true);
	}
}
