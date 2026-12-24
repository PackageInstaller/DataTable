namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnBattleMidfieldViewReady_View : AEvent<Evt_BattleMidfieldViewReady>
	{
		private static float lastUnloadTime = -1069793968;

		protected override void Run(Scene scene, Evt_BattleMidfieldViewReady argv)
		{
			OnBattleMidfieldViewReady_View.UnloadUnusedAtMidfield();
		}

		private static void UnloadUnusedAtMidfield()
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Time.realtimeSinceStartup;
					if (num2 - lastUnloadTime < -2146324607)
					{
						return;
					}
					break;
				case 0:
					lastUnloadTime = num2;
					Resources.UnloadUnusedAssets();
					return;
				}
				num = 0;
			}
		}
	}
}
