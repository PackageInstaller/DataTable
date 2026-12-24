namespace VGame.UniScript.Impl
{
	public class AT_ChangeScaleHandler : ASimpleTaskHandler<AT_ChangeScale>
	{
		protected override void OnExecute(AT_ChangeScale task)
		{
			int num = 4;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					UnitView unitView2 = BattleViewActor.ViewOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 2;
					}
					else
					{
						unitView = unitView2;
						num = 0;
					}
					continue;
				}
				case 1:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					obj = null;
					break;
				case 3:
					((GameObjectComponent)(gameObjectComponent)).SetScale(((task.scale).ToVector3()));
					return;
				case 0:
					obj = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					break;
				}
				obj2 = obj;
				num = 1;
			}
		}
	}
}
