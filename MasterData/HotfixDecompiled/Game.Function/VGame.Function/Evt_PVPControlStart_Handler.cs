namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class Evt_PVPControlStart_Handler : AEvent<Evt_PVPControlStart>
	{
		protected override void Run(Scene scene, Evt_PVPControlStart args)
		{
			Log.Info((string)("ControlStart, RealStartBattle"));
		}
	}
}
