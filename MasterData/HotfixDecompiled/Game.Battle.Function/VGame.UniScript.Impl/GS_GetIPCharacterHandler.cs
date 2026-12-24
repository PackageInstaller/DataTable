namespace VGame.UniScript.Impl
{
	public class GS_GetIPCharacterHandler : AFlowNodeHandler<GS_GetIPCharacter>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_GetIPCharacter self;

			internal int <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0032;
				IL_0032:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return GS_GetIPCharacterHandler.GetPosition((GS_GetIPCharacter)(self));
				}
				TraceRt.E0((476205858));
				goto IL_0032;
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
					return GS_GetIPCharacterHandler.GetUnit((GS_GetIPCharacter)(self));
				}
				TraceRt.E0((168845067 ^ 0x37F9823));
				goto IL_0018;
			}
		}

		public override void RegisterPorts(GS_GetIPCharacter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 2;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<IPCharacterEnum> valueInput = default;
			GS_GetIPCharacter gS_GetIPCharacter = default;
			while (true)
			{
				GS_GetIPCharacter gS_GetIPCharacter2;
				ValueInput<IPCharacterEnum> valueInput2;
				switch (num)
				{
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_GetIPCharacter2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<IPCharacterEnum>((string)("IPCharacterEnum Input"), (string)("IPCharacterEnum Input"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_GetIPCharacter = gS_GetIPCharacter2;
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 0:
					gS_GetIPCharacter2 = gS_GetIPCharacter;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (528674833));
					goto IL_00ae;
				case 1:
					{
						gS_GetIPCharacter.ipCharacterEnumInput = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("存在位置（0=不存在，1=前台，2=后台）"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("角色"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_00ae:
					valueInput = valueInput2;
					gS_GetIPCharacter = gS_GetIPCharacter2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((415253204));
			goto IL_0068;
		}

		private static IPCharacterEnum GetIpId(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 3;
			goto IL_0008;
			IL_0008:
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((unit != null) ? 1 : 4);
					continue;
				case 1:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((Unit)(unit)).ConfigId)) as CCharacter;
					num = ((cCharacter == null) ? 0 : 2);
					continue;
				case 4:
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((CCharacter)(cCharacter)).IpId;
				case 0:
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				}
				break;
			}
			TraceRt.E0((67969759));
			goto IL_0028;
		}

		private static int GetPosition(GS_GetIPCharacter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0127;
			IL_0127:
			num = 4;
			goto IL_000c;
			IL_000c:
			Unit unit3 = default;
			TeamEntity teamEntity = default;
			object obj2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			Unit unit2 = default;
			Entity entity = default;
			Unit unit = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					unit3 = ((TeamEntity)(teamEntity)).GetMemberByIdx((2));
					if (unit3 != null)
					{
						num = 8;
						continue;
					}
					goto IL_0096;
				case 1:
					teamEntity = obj2 as TeamEntity;
					num = ((teamEntity == null) ? 3 : 9);
					continue;
				case 8:
					if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit3)) == iPCharacterEnum)
					{
						return 2;
					}
					goto IL_0096;
				case 11:
					return 1;
				case 10:
					unit2 = ((TeamEntity)(teamEntity)).GetMemberByIdx((ExprUtility.Xor((-2097817526), (-2097817525))));
					if (unit2 != null)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 0:
					obj = null;
					goto IL_0245;
				case 4:
				{
					iPCharacterEnum = ((ValueInput<IPCharacterEnum>)(self.ipCharacterEnumInput)).value;
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 0;
					}
					else
					{
						entity = entity2;
						num = 13;
					}
					continue;
				}
				case 9:
					unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit != null)
					{
						num = 6;
						continue;
					}
					goto IL_0195;
				case 13:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0245;
				case 3:
					return 0;
				case 5:
					if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit2)) == iPCharacterEnum)
					{
						return 2;
					}
					goto IL_0074;
				case 6:
					if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit)) == iPCharacterEnum)
					{
						num = 11;
						continue;
					}
					goto IL_0195;
				case 7:
					{
						return 0;
					}
					IL_0074:
					num = 2;
					continue;
					IL_0195:
					num = 10;
					continue;
					IL_0096:
					num = 7;
					continue;
					IL_0245:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((14349557 ^ 0x16860F17));
			goto IL_0127;
		}

		private static Unit GetUnit(GS_GetIPCharacter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_01a2;
			IL_01a2:
			num = 3;
			goto IL_0009;
			IL_0009:
			IPCharacterEnum iPCharacterEnum = default;
			Entity entity = default;
			Unit unit3 = default;
			TeamEntity teamEntity = default;
			Unit unit2 = default;
			Unit unit = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					iPCharacterEnum = ((ValueInput<IPCharacterEnum>)(self.ipCharacterEnumInput)).value;
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 7;
					}
					else
					{
						entity = entity2;
						num = 2;
					}
					continue;
				}
				case 0:
					unit3 = ((TeamEntity)(teamEntity)).GetMemberByIdx((1));
					if (unit3 != null)
					{
						num = 9;
						continue;
					}
					goto IL_00fb;
				case 6:
					unit2 = ((TeamEntity)(teamEntity)).GetMemberByIdx((2));
					if (unit2 != null)
					{
						num = 5;
						continue;
					}
					goto IL_01e4;
				case 8:
					unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit != null)
					{
						num = 10;
						continue;
					}
					goto IL_0097;
				case 9:
					if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit3)) == iPCharacterEnum)
					{
						return unit3;
					}
					goto IL_00fb;
				case 5:
					if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit2)) == iPCharacterEnum)
					{
						return unit2;
					}
					goto IL_01e4;
				case 2:
					obj2 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_01d6;
				case 7:
					obj2 = null;
					goto IL_01d6;
				case 1:
					teamEntity = obj as TeamEntity;
					if (teamEntity != null)
					{
						num = 8;
						continue;
					}
					return null;
				case 10:
					{
						if (GS_GetIPCharacterHandler.GetIpId((Unit)(unit)) == iPCharacterEnum)
						{
							return unit;
						}
						goto IL_0097;
					}
					IL_0097:
					num = 0;
					continue;
					IL_00fb:
					num = 6;
					continue;
					IL_01d6:
					obj = obj2;
					num = 1;
					continue;
					IL_01e4:
					return null;
				}
				break;
			}
			TraceRt.E0((122288315));
			goto IL_01a2;
		}
	}
}
