namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class AfterCreateCurrentScene_AddComponent : AEvent<Evt_AfterCreateCurrentScene>
	{
		protected override void Run(Scene scene, Evt_AfterCreateCurrentScene a)
		{
			int num = 0;
			TraceRt.ViewEnter((436252851));
			((Entity)(scene)).AddComponent<CameraComponent>((((byte)num)) != 0);
			TraceRt.ViewExit();
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((508713024));
			((Entity)(scene)).AddComponent<PreBattleViewComponent>((((byte)num2)) != 0);
			TraceRt.ViewExit();
			int num3 = 0;
			TraceRt.ViewEnter((488771005));
			((Entity)(scene)).AddComponent<BattleViewWorldComponent>((((byte)num3)) != 0);
			TraceRt.ViewExit();
			int num4 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((498624599));
			((Entity)(scene)).AddComponent<FakeViewComponent>((((byte)num4)) != 0);
			TraceRt.ViewExit();
			int num5 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((453360148));
			((Entity)(scene)).AddComponent<ChangeMatComponent>((((byte)num5)) != 0);
			TraceRt.ViewExit();
		}
	}
}
