namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeOperateTargetEvent : AEvent<Evt_ChangeOperateTarget>
	{
		protected override void Run(Scene scene, Evt_ChangeOperateTarget argv)
		{
			((InputComponent)(InputComponent.Instance)).ChangeOperateTarget((argv.TeamId), (EPlayerInputOperateType)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
