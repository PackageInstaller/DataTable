namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class TurnEndHandler : ABTActionTaskHandler<TurnEnd>
	{
		protected override void OnExecute(TurnEnd task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00ba;
			IL_00ba:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Task)(task)).agent != null)
					{
						goto IL_00d0;
					}
					return;
				case 1:
				{
					TeamEntity teamEntity = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					((TeamEntity)(teamEntity)).bLogicEnd = (((byte)(1))) != 0;
					((BattleScriptComponent)(battleScriptComponent)).AttackEnd((TeamEntity)(teamEntity));
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				}
				}
				break;
				IL_00d0:
				num = 1;
			}
			TraceRt.E0((395603266));
			goto IL_00ba;
		}
	}
}
