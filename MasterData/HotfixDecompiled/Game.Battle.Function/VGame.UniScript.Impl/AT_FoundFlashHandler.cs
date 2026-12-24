namespace VGame.UniScript.Impl
{
	public class AT_FoundFlashHandler : ASimpleTaskHandler<AT_FoundFlash>
	{
		protected override void OnExecute(AT_FoundFlash task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0119;
			IL_0119:
			num = 12;
			goto IL_000c;
			IL_000c:
			Unit unit2 = default;
			Unit unit = default;
			Unit unit3 = default;
			Unit unit4 = default;
			TSVector tSVector = default;
			TeamEntity teamEntity = default;
			object obj = default;
			TSQuaternion tSQuaternion7 = default;
			TSQuaternion tSQuaternion3 = default;
			TSQuaternion tSQuaternion2 = default;
			while (true)
			{
				TSQuaternion tSQuaternion4;
				TSQuaternion tSQuaternion5;
				object obj2;
				switch (num)
				{
				case 9:
					tSQuaternion4 = TSQuaternion.LookRotation(((((Unit)(unit2)).Position) - (((Unit)(unit)).Position)));
					goto IL_028c;
				case 0:
					unit2 = unit3;
					unit = unit4;
					goto IL_00c0;
				case 6:
					unit2 = unit4;
					unit = unit3;
					goto IL_00c0;
				case 3:
					tSQuaternion5 = TSQuaternion.LookRotation(((((Unit)(unit)).Position) - (tSVector)));
					goto IL_029a;
				case 1:
					num = ((!task.ignoreTargetRotation) ? 4 : 9);
					continue;
				case 8:
					obj2 = null;
					goto IL_027e;
				case 12:
				{
					unit4 = ((Task)(task)).Agent<Unit>();
					TeamEntity teamEntity2 = ((BattleScriptComponent)(((Entity)(((Entity)(unit4)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit4));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 8;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 10;
					}
					continue;
				}
				case 4:
					tSQuaternion4 = ((Unit)(unit)).Rotation;
					goto IL_028c;
				case 10:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_027e;
				case 7:
					unit3 = (Unit)obj;
					unit2 = null;
					unit = null;
					num = ((task.flashTargetType == AT_FoundFlash.EFlashTarget.Self) ? 6 : 0);
					continue;
				case 5:
				{
					TSQuaternion tSQuaternion6 = (tSQuaternion7) * (tSQuaternion3);
					((PhysicsComponent)(((Entity)(unit2)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((tSVector), (tSQuaternion6), (((byte)(1))) != 0);
					return;
				}
				case 11:
					tSQuaternion5 = ((Unit)(unit)).Rotation;
					goto IL_029a;
				case 13:
					{
						TSQuaternion tSQuaternion = tSQuaternion2;
						tSVector = (((Unit)(unit)).Position) + ((tSQuaternion) * (task.offsetPos));
						tSQuaternion3 = TSQuaternion.Euler((task.offsetEuler));
						num = (task.ignoreTargetRotation ? 3 : 11);
						continue;
					}
					IL_028c:
					tSQuaternion2 = tSQuaternion4;
					num = 13;
					continue;
					IL_029a:
					tSQuaternion7 = tSQuaternion5;
					num = 5;
					continue;
					IL_00c0:
					if (unit2 != null && unit != null)
					{
						num = 1;
						continue;
					}
					return;
					IL_027e:
					obj = obj2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((524199173));
			goto IL_0119;
		}
	}
}
