namespace VGame.UniScript.Impl
{
	public class AT_ModifyNumericHandler : ASimpleTaskHandler<AT_ModifyNumeric>
	{
		protected override void OnExecute(AT_ModifyNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00dd;
			IL_00dd:
			num = 2;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent5 = default;
			FP fP3 = default;
			int num8 = default;
			int num6 = default;
			NumericComponent numericComponent3 = default;
			NumericComponent numericComponent = default;
			int num2 = default;
			int num3 = default;
			FP fP = default;
			int num4 = default;
			while (true)
			{
				NumericComponent numericComponent2;
				int num5;
				int num7;
				FP fP2;
				int num9;
				switch (num)
				{
				case 4:
				{
					NumericComponent numericComponent6 = numericComponent5;
					ENumericId numericId = task.numericId;
					ENumericPart numericPart = task.numericPart;
					FP value = task.value;
					if (!task.minus)
					{
						fP3 = value;
						num8 = (int)numericPart;
						num6 = (int)numericId;
						numericComponent3 = numericComponent6;
						num = 0;
					}
					else
					{
						fP3 = value;
						num8 = (int)numericPart;
						num6 = (int)numericId;
						numericComponent3 = numericComponent6;
						num = 6;
					}
					continue;
				}
				case 1:
					return;
				case 0:
					numericComponent2 = numericComponent3;
					num5 = num6;
					num7 = num8;
					fP2 = fP3;
					num9 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0122;
				case 2:
				{
					NumericComponent numericComponent4 = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity(((task.isTeam ? ((byte)1) : ((byte)0))) != 0, ((task.isEnemy ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>();
					if (numericComponent4 == null)
					{
						numericComponent5 = numericComponent4;
						num = 1;
					}
					else
					{
						numericComponent5 = numericComponent4;
						num = 4;
					}
					continue;
				}
				case 6:
					numericComponent2 = numericComponent3;
					num5 = num6;
					num7 = num8;
					fP2 = fP3;
					num9 = -1;
					goto IL_0122;
				case 5:
					{
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(num2), (ENumericPart)(num3), ((fP) * ((num4))), (null));
						return;
					}
					IL_0122:
					num4 = num9;
					fP = fP2;
					num3 = num7;
					num2 = num5;
					numericComponent = numericComponent2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((525850531));
			goto IL_00dd;
		}
	}
}
