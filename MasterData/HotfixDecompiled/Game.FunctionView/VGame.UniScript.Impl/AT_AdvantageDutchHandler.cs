namespace VGame.UniScript.Impl
{
	public class AT_AdvantageDutchHandler : ASimpleTaskHandler<AT_AdvantageDutch>
	{
		protected override void OnExecute(AT_AdvantageDutch task)
		{
			int num = 2;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_006d;
				case 4:
					cameraComponent = (CameraComponent)obj2;
					if (cameraComponent == null)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					obj = null;
					goto IL_006d;
				case 3:
					{
						((CameraComponent)(cameraComponent)).AdvantageDutch((BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent))));
						return;
					}
					IL_006d:
					obj2 = obj;
					num = 4;
					continue;
				}
				Scene scene2 = BattleViewActor.Scene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 1;
				}
				else
				{
					scene = scene2;
					num = 0;
				}
			}
		}
	}
}
