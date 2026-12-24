namespace VGame.UniScript.Impl
{
	public class AT_SetFakeViewStateHandler : ASimpleTaskHandler<AT_SetFakeViewState>
	{
		protected override void OnExecute(AT_SetFakeViewState task)
		{
			int num = 1;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene = BattleViewActor.Scene;
					if (scene == null)
					{
						return;
					}
					break;
				case 0:
					FakeViewComponentSystem.SetFakeViewState((Scene)(scene), ((task.value ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
