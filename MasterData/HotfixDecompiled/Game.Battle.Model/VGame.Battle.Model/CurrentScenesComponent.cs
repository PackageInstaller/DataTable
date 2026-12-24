namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	[OutsideBattleWorld]
	public class CurrentScenesComponent : Entity, IAwake
	{
		public Scene Scene
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Scene scene = default;
				CurrentScenesComponent currentScenesComponent = default;
				while (true)
				{
					CurrentScenesComponent currentScenesComponent2;
					Scene scene2;
					switch (num)
					{
					default:
						currentScenesComponent2 = this;
						scene2 = value;
						if (TraceRt.On)
						{
							scene = scene2;
							currentScenesComponent = currentScenesComponent2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						currentScenesComponent2 = currentScenesComponent;
						scene2 = scene;
						TraceRt.WO((scene2), (68047343));
						goto IL_004b;
					case 2:
						{
							currentScenesComponent.<Scene>k__BackingField = scene;
							return;
						}
						IL_004b:
						scene = scene2;
						currentScenesComponent = currentScenesComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
