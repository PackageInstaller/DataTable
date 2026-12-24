namespace VGame.Function
{
	[Event(SceneType.Process)]
	public class ClientEntryFinishEvent : AEvent<Evt_ClientEntryFinish>
	{
		protected override void Run(Scene scene, Evt_ClientEntryFinish args)
		{
			ET.Game.AddSingleton<MessageDispatcher>();
			TraceRt.ViewEnter((356526579));
			BattleBootstrap.InitClientFinish();
			TraceRt.ViewExit();
		}
	}
}
