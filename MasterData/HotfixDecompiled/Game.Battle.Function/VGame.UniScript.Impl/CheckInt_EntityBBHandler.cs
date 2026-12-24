namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	public class CheckInt_EntityBBHandler : AConditionTaskHandler<CheckInt_EntityBB>
	{
		protected override bool OnCheck(CheckInt_EntityBB task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00a2;
			IL_00a2:
			num = 5;
			goto IL_000c;
			IL_000c:
			Entity entity2 = default;
			Entity entity = default;
			IUniAgent uniAgent = default;
			BlackboardComponent blackboardComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					entity2 = ((Task)(task)).Agent<Entity>();
					entity = null;
					uniAgent = ((Task)(task)).agent;
					if (!(uniAgent is Unit))
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 1:
					entity = ((Entity)(entity2)).GetRelativeEntity(((task.isTeam ? ((byte)1) : ((byte)0))) != 0, ((task.isEnemy ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0142;
				case 8:
					blackboardComponent = ((Entity)(entity)).GetComponent<BlackboardComponent>();
					if (blackboardComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_0096;
				case 7:
					if (((BlackboardComponent)(blackboardComponent)).HasInt((string)(task.blackBoardKey)))
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 4:
					if (uniAgent is TeamEntity)
					{
						goto IL_0081;
					}
					num = 0;
					continue;
				case 0:
					entity = ((Entity)(entity2)).GetParent<Entity>();
					goto IL_0142;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					{
						return OperationTools.Compare((((BlackboardComponent)(blackboardComponent)).GetInt((string)(task.blackBoardKey))), (task.value), (CompareMethod)((int)task.checkType));
					}
					IL_0142:
					num = 8;
					continue;
					IL_0081:
					num = 1;
					continue;
					IL_0096:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((141018568));
			goto IL_00a2;
		}
	}
}
