namespace VGame.UniScript.Impl
{
	public class GS_GetEnemyHandler : AFlowNodeHandler<GS_GetEnemy>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_GetEnemy self;

			internal Unit <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return GS_GetEnemyHandler.GetEnemyMember((GS_GetEnemy)(self), (ExprUtility.Multiply((-1691519837), (0))));
				}
				TraceRt.E0((46652915));
				goto IL_0040;
			}

			internal Unit <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return GS_GetEnemyHandler.GetEnemyMember((GS_GetEnemy)(self), (ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				TraceRt.E0((0x2B121424 ^ 537139055));
				goto IL_0018;
			}

			internal Unit <RegisterPorts>b__2()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return GS_GetEnemyHandler.GetEnemyMember((GS_GetEnemy)(self), (2));
				}
				TraceRt.E0((204645722));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_GetEnemy self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Entity> valueInput = default;
			GS_GetEnemy gS_GetEnemy = default;
			while (true)
			{
				GS_GetEnemy gS_GetEnemy2;
				ValueInput<Entity> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_GetEnemy2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_GetEnemy = gS_GetEnemy2;
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 3:
					gS_GetEnemy2 = gS_GetEnemy;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (152808245));
					goto IL_00b7;
				case 2:
					{
						gS_GetEnemy.owner = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("EnemyMain"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("Enemy2"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("Enemy3"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_00b7:
					valueInput = valueInput2;
					gS_GetEnemy = gS_GetEnemy2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1856930269), (-559278208))));
			goto IL_0020;
		}

		private static Unit GetEnemyMember(GS_GetEnemy self, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00ac;
			IL_00ac:
			num = 6;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			object obj2 = default;
			Entity entity4 = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				Entity entity3;
				switch (num)
				{
				case 0:
					teamEntity = obj2 as TeamEntity;
					if (teamEntity != null)
					{
						num = ((idx != 0) ? 5 : 4);
						continue;
					}
					return null;
				case 7:
					obj = null;
					goto IL_0141;
				case 4:
					return ((TeamEntity)(teamEntity)).GetCurMainMember();
				case 3:
				{
					Entity entity5 = entity4;
					if (entity5 == null)
					{
						entity = entity5;
						num = 7;
					}
					else
					{
						entity = entity5;
						num = 8;
					}
					continue;
				}
				case 1:
					entity3 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_011b;
				case 6:
				{
					Entity entity2 = ((ValueInput<Entity>)(self.owner)).value;
					if (entity2 != null)
					{
						entity3 = entity2;
						goto IL_011b;
					}
					num = 1;
					continue;
				}
				case 8:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0141;
				case 5:
					{
						return ((TeamEntity)(teamEntity)).GetMemberByIdx((idx));
					}
					IL_011b:
					entity4 = entity3;
					num = 3;
					continue;
					IL_0141:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((227746510), (idx));
			goto IL_00ac;
		}
	}
}
