namespace VGame.UniScript.Impl
{
	public class CT_CheckVKeyTemplateHandler : AConditionTaskHandler<CT_CheckVKeyTemplate>
	{
		protected unsafe override bool OnCheck(CT_CheckVKeyTemplate task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_011e;
			IL_011e:
			num = 22;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			EInputKey[] array = default;
			int num5 = default;
			SInputValue sInputValue = default;
			CVKeyTemplate cVKeyTemplate = default;
			Unit unit = default;
			SInputValue sInputValue2 = default;
			VirtualInputComponent virtualInputComponent = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 18:
					num = ((num3 < array.Length) ? 20 : 12);
					continue;
				case 13:
					num = ((num3 >= array.Length) ? 1 : 6);
					continue;
				case 24:
					num = ((num5 == 0) ? 4 : 11);
					continue;
				case 19:
					num2 = ((((TSVector*)((nint)(&sInputValue.Vector3Value)))->magnitude) > (FP.EN4) ? 1 : 0);
					goto IL_03e7;
				case 17:
					array = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements;
					num3 = 0;
					goto IL_015a;
				case 10:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((task.templateID));
					num = ((cVKeyTemplate == null) ? 7 : 9);
					continue;
				case 22:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 2 : 10);
					continue;
				case 14:
					num = (sInputValue.BoolValue ? 26 : 19);
					continue;
				case 5:
					num4 = ((((TSVector*)((nint)(&sInputValue2.Vector3Value)))->magnitude) > (FP.EN4) ? 1 : 0);
					goto IL_03f5;
				case 1:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
				{
					EInputKey eInputKey2 = array[num3];
					if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)eInputKey2), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
					{
						num = 3;
						continue;
					}
					goto IL_0355;
				}
				case 15:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03cf;
				case 11:
					num3 += 1;
					goto IL_015a;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = (sInputValue2.BoolValue ? 25 : 5);
					continue;
				case 21:
					if (num6 != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0355;
				case 6:
				{
					EInputKey eInputKey = array[num3];
					num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)eInputKey), out *(SInputValue*)((UIntPtr)(&sInputValue)))) ? 8 : 14);
					continue;
				}
				case 25:
					num4 = 1;
					goto IL_03f5;
				case 16:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 23:
					array = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements;
					num3 = 0;
					goto IL_03cf;
				case 9:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = (((CVKeyTemplate)(cVKeyTemplate)).And ? 17 : 23);
					continue;
				case 26:
					num2 = 1;
					goto IL_03e7;
				case 12:
					{
						return (byte)(0) != 0;
					}
					IL_03e7:
					num5 = num2;
					num = 24;
					continue;
					IL_03cf:
					num = 18;
					continue;
					IL_0355:
					num = 15;
					continue;
					IL_03f5:
					num6 = num4;
					num = 21;
					continue;
					IL_015a:
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((530164872));
			goto IL_011e;
		}
	}
}
