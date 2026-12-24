namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class UnitApplyStateEvent : AEvent<Evt_UnitApplyState>
	{
		protected override void Run(Scene scene, Evt_UnitApplyState argv)
		{
			int num = 4;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			UnitView unitView = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					num = ((!((UnitView)(unitView)).Hidden) ? 2 : 0);
					break;
				case 3:
					obj = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					goto IL_00ae;
				default:
					unitView = UnitViewRegistry.ViewOf((argv.UnitId));
					if (unitView == null)
					{
						obj = null;
						goto IL_00ae;
					}
					num = 3;
					break;
				case 0:
					((GameObjectComponent)(gameObjectComponent)).ApplyViewActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					{
						((GameObjectComponent)(gameObjectComponent)).ApplyLogicActive();
						return;
					}
					IL_00ae:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}
	}
}
