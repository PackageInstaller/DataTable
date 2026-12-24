namespace VGame.UniScript.Impl
{
	public class AT_MoveWorldToBattleCenterHandler : ASimpleTaskHandler<AT_MoveWorldToBattleCenter>
	{
		protected override void OnExecute(AT_MoveWorldToBattleCenter task)
		{
			int num = 3;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				default:
					num = ((!task.useSkillOwnerAsCenter) ? 2 : 0);
					break;
				case 0:
					num4 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					goto IL_0067;
				case 2:
					num4 = null;
					goto IL_0067;
				case 1:
					{
						int? num2 = num3;
						TerrainViewComponentSystem.MoveWorldToBattleCenter((Scene)(BattleViewActor.Scene), (num2));
						return;
					}
					IL_0067:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}
	}
}
