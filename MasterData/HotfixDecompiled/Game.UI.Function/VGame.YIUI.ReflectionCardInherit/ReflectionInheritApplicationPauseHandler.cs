namespace VGame.YIUI.ReflectionCardInherit
{
	[Event(SceneType.Client)]
	public sealed class ReflectionInheritApplicationPauseHandler : AEvent<Evt_ApplicationPause>
	{
		protected override void Run(Scene scene, Evt_ApplicationPause evt)
		{
			int num = 0;
			PlayerComponent playerComponent = default;
			long num2 = default;
			while (true)
			{
				long num3;
				switch (num)
				{
				case 3:
				{
					PlayerComponent playerComponent2 = ((Entity)(scene)).PlayerComp();
					if (playerComponent2 == null)
					{
						playerComponent = playerComponent2;
						num = 1;
					}
					else
					{
						playerComponent = playerComponent2;
						num = 4;
					}
					break;
				}
				default:
					if (!evt.Paused)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					num3 = (long)((PlayerComponent)(playerComponent)).GID;
					goto IL_007c;
				case 1:
					num3 = 0;
					goto IL_007c;
				case 2:
					{
						ReflectionCardInheritService.SaveOnApplicationPause(((ulong)num2));
						return;
					}
					IL_007c:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}
	}
}
