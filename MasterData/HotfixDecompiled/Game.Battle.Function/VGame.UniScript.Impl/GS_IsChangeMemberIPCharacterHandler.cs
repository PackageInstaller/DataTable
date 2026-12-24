namespace VGame.UniScript.Impl
{
	public class GS_IsChangeMemberIPCharacterHandler : AFlowNodeHandler<GS_IsChangeMemberIPCharacter>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_IsChangeMemberIPCharacter self;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return GS_IsChangeMemberIPCharacterHandler.GetResult((GS_IsChangeMemberIPCharacter)(self));
				}
				TraceRt.E0((461473550));
				goto IL_0021;
			}
		}

		public override void RegisterPorts(GS_IsChangeMemberIPCharacter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_009e;
			IL_009e:
			num = 5;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<IPCharacterEnum> valueInput2 = default;
			GS_IsChangeMemberIPCharacter gS_IsChangeMemberIPCharacter2 = default;
			GS_IsChangeMemberIPCharacter gS_IsChangeMemberIPCharacter = default;
			ValueInput<IPCharacterEnum> valueInput = default;
			while (true)
			{
				GS_IsChangeMemberIPCharacter gS_IsChangeMemberIPCharacter4;
				ValueInput<IPCharacterEnum> valueInput4;
				GS_IsChangeMemberIPCharacter gS_IsChangeMemberIPCharacter3;
				ValueInput<IPCharacterEnum> valueInput3;
				switch (num)
				{
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_IsChangeMemberIPCharacter4 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<IPCharacterEnum>((string)("IPCharacterEnum Input1"), (string)("IPCharacterEnum Input1"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput4;
						gS_IsChangeMemberIPCharacter2 = gS_IsChangeMemberIPCharacter4;
						num = 2;
						continue;
					}
					goto IL_010b;
				case 2:
					gS_IsChangeMemberIPCharacter4 = gS_IsChangeMemberIPCharacter2;
					valueInput4 = valueInput2;
					TraceRt.WO((valueInput4), (409581193));
					goto IL_010b;
				case 3:
					gS_IsChangeMemberIPCharacter3 = gS_IsChangeMemberIPCharacter;
					valueInput3 = valueInput;
					TraceRt.WO((valueInput3), (331976195));
					goto IL_0127;
				case 4:
					gS_IsChangeMemberIPCharacter2.ipEnum1 = valueInput2;
					gS_IsChangeMemberIPCharacter3 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<IPCharacterEnum>((string)("IPCharacterEnum Input2"), (string)("IPCharacterEnum Input2"));
					if (TraceRt.On)
					{
						valueInput = valueInput3;
						gS_IsChangeMemberIPCharacter = gS_IsChangeMemberIPCharacter3;
						num = 3;
						continue;
					}
					goto IL_0127;
				case 0:
					{
						gS_IsChangeMemberIPCharacter.ipEnum2 = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Boolean Output"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_010b:
					valueInput2 = valueInput4;
					gS_IsChangeMemberIPCharacter2 = gS_IsChangeMemberIPCharacter4;
					num = 4;
					continue;
					IL_0127:
					valueInput = valueInput3;
					gS_IsChangeMemberIPCharacter = gS_IsChangeMemberIPCharacter3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((238196066));
			goto IL_009e;
		}

		private static IPCharacterEnum GetIpId(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0063;
			IL_0063:
			num = 4;
			goto IL_000b;
			IL_000b:
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((Unit)(unit)).ConfigId)) as CCharacter;
					num = ((cCharacter != null) ? 1 : 0);
					continue;
				case 1:
					return ((CCharacter)(cCharacter)).IpId;
				case 4:
					num = ((unit == null) ? 2 : 3);
					continue;
				case 0:
					return (IPCharacterEnum)(0);
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-496342987), (1140925487))));
			goto IL_0063;
		}

		private static bool GetResult(GS_IsChangeMemberIPCharacter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_004c;
			IL_004c:
			num = 0;
			goto IL_000c;
			IL_000c:
			bool flag2 = default;
			int num5 = default;
			IPCharacterEnum iPCharacterEnum3 = default;
			IPCharacterEnum iPCharacterEnum2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			IPCharacterEnum iPCharacterEnum4 = default;
			TeamEntity teamEntity = default;
			object obj2 = default;
			Entity entity = default;
			int num2 = default;
			while (true)
			{
				int num3;
				int num4;
				object obj;
				switch (num)
				{
				case 1:
					flag2 = (byte)num5 != 0;
					num = ((iPCharacterEnum3 != iPCharacterEnum2) ? 10 : 4);
					continue;
				case 4:
					num3 = ((iPCharacterEnum == iPCharacterEnum4) ? 1 : 0);
					goto IL_01f3;
				case 3:
					teamEntity = obj2 as TeamEntity;
					num = ((teamEntity == null) ? 5 : 9);
					continue;
				case 9:
				{
					Unit unit = ((TeamEntity)(teamEntity)).changeSkillOldMember;
					Unit unit2 = ((TeamEntity)(teamEntity)).changeSkillNewMember;
					iPCharacterEnum3 = GS_IsChangeMemberIPCharacterHandler.GetIpId((Unit)(unit));
					iPCharacterEnum = GS_IsChangeMemberIPCharacterHandler.GetIpId((Unit)(unit2));
					iPCharacterEnum4 = ((ValueInput<IPCharacterEnum>)(self.ipEnum1)).value;
					iPCharacterEnum2 = ((ValueInput<IPCharacterEnum>)(self.ipEnum2)).value;
					num = ((iPCharacterEnum3 == iPCharacterEnum4) ? 8 : 2);
					continue;
				}
				case 5:
					return (byte)(0) != 0;
				case 8:
					num4 = ((iPCharacterEnum == iPCharacterEnum2) ? 1 : 0);
					goto IL_01e5;
				case 7:
					obj = null;
					goto IL_01d7;
				case 2:
					num4 = 0;
					goto IL_01e5;
				case 0:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 7;
					}
					else
					{
						entity = entity2;
						num = 12;
					}
					continue;
				}
				case 12:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_01d7;
				case 10:
					num3 = 0;
					goto IL_01f3;
				case 11:
					{
						bool flag = (byte)num2 != 0;
						return flag2 | flag;
					}
					IL_01f3:
					num2 = num3;
					num = 11;
					continue;
					IL_01d7:
					obj2 = obj;
					num = 3;
					continue;
					IL_01e5:
					num5 = num4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((336413390));
			goto IL_004c;
		}
	}
}
