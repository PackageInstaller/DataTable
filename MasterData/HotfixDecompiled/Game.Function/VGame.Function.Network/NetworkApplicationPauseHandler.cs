namespace VGame.Function.Network
{
	[Event(SceneType.Client)]
	public class NetworkApplicationPauseHandler : AEvent<Evt_ApplicationPause>
	{
		protected override void Run(Scene scene, Evt_ApplicationPause evt)
		{
			int num = 1;
			NetworkComponent networkComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((NetworkComponent)(networkComponent)).HandleApplicationPause(((evt.Paused ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				NetworkComponent networkComponent2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
				if (networkComponent2 == null)
				{
					networkComponent = networkComponent2;
					num = 0;
				}
				else
				{
					networkComponent = networkComponent2;
					num = 2;
				}
			}
		}
	}
}
