namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class InputKeyHandler : AActionTaskHandler<InputKey>
	{
		protected override void OnExecute(InputKey task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num4 = default;
			InputKey inputKey3 = default;
			int num2 = default;
			InputKey inputKey = default;
			while (true)
			{
				InputKey inputKey2;
				int num3;
				InputKey inputKey4;
				int num5;
				switch (num)
				{
				case 2:
					inputKey2 = task;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						inputKey3 = inputKey2;
						num = 1;
						continue;
					}
					goto IL_00d6;
				case 0:
					inputKey3.bAttackStart = (byte)num4 != 0;
					inputKey4 = task;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						inputKey = inputKey4;
						num = 3;
						continue;
					}
					goto IL_00f1;
				case 3:
					inputKey4 = inputKey;
					num5 = TraceRt.WI((num2), (ExprUtility.Multiply((-628727831), (1322658455))));
					goto IL_00f1;
				case 1:
					inputKey2 = inputKey3;
					num3 = TraceRt.WI((num4), (ExprUtility.Xor((-467960117), (-383588573))));
					goto IL_00d6;
				case 4:
					{
						inputKey.bInputing = (byte)num2 != 0;
						return;
					}
					IL_00d6:
					num4 = num3;
					inputKey3 = inputKey2;
					num = 0;
					continue;
					IL_00f1:
					num2 = num5;
					inputKey = inputKey4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((332183915));
			goto IL_0039;
		}

		protected override void OnUpdate(InputKey task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0235;
			IL_0235:
			num = 22;
			goto IL_000c;
			IL_000c:
			InputKey inputKey6 = default;
			int num9 = default;
			bool flag2 = default;
			bool flag3 = default;
			InputKey inputKey4 = default;
			int num6 = default;
			InputKey inputKey2 = default;
			int num4 = default;
			SkillComponent skillComponent = default;
			VirtualInputComponent virtualInputComponent = default;
			bool flag = default;
			FSMComponent fSMComponent = default;
			int num7 = default;
			while (true)
			{
				int num2;
				InputKey inputKey3;
				int num5;
				InputKey inputKey5;
				int num8;
				InputKey inputKey;
				int num3;
				switch (num)
				{
				case 13:
					num2 = 1;
					goto IL_0494;
				case 1:
					inputKey6.bInputing = (byte)num9 != 0;
					return;
				case 10:
					if (flag2 | flag3)
					{
						num = 7;
						continue;
					}
					goto IL_01c5;
				case 9:
					inputKey4.bAttackStart = (byte)num6 != 0;
					return;
				case 16:
					inputKey2.bInputing = (byte)num4 != 0;
					if (!task.bAttackStart)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					inputKey3 = task;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num6 = num5;
						inputKey4 = inputKey3;
						num = 14;
						continue;
					}
					goto IL_04f2;
				case 19:
					if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)((BBParameter<EInputKey>)(task.Key)).value)))
					{
						num = 2;
						continue;
					}
					return;
				case 14:
					inputKey3 = inputKey4;
					num5 = TraceRt.WI((num6), (334004982));
					goto IL_04f2;
				case 8:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 12:
					((VirtualInputComponent)(virtualInputComponent)).SetInputValue((EInputKey)((int)((BBParameter<EInputKey>)(task.Key)).value), (((byte)(1))) != 0, (((byte)(0))) != 0);
					inputKey5 = task;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num9 = num8;
						inputKey6 = inputKey5;
						num = 0;
						continue;
					}
					goto IL_04b2;
				case 5:
					if (!task.bAttackStart)
					{
						num = 12;
						continue;
					}
					goto IL_0431;
				case 7:
					if (((BBParameter<EInputKey>)(task.Key)).value != EInputKey.None)
					{
						num = 17;
						continue;
					}
					goto IL_0418;
				case 4:
					if (task.bInputing & flag)
					{
						num = 19;
						continue;
					}
					return;
				case 0:
					inputKey5 = inputKey6;
					num8 = TraceRt.WI((num9), (122528557));
					goto IL_04b2;
				case 11:
					inputKey = inputKey2;
					num3 = TraceRt.WI((num4), (395182705));
					goto IL_04d2;
				case 22:
				{
					Unit unit = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<Unit>();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					flag2 = ((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == ExprUtility.Xor((-2097817526), (-2097817525));
					flag3 = ((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 4;
					num = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 3) ? 13 : 18);
					continue;
				}
				case 15:
					flag = (byte)num7 != 0;
					if (task.bAttackStart)
					{
						num = 10;
						continue;
					}
					goto IL_01c5;
				case 2:
					((VirtualInputComponent)(virtualInputComponent)).SetInputValue((EInputKey)((int)((BBParameter<EInputKey>)(task.Key)).value), (((byte)(0))) != 0, (((byte)(0))) != 0);
					inputKey = task;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						inputKey2 = inputKey;
						num = 11;
						continue;
					}
					goto IL_04d2;
				case 20:
					if (((BBParameter<EInputKey>)(task.Key)).value != EInputKey.None)
					{
						num = 21;
						continue;
					}
					return;
				case 18:
					num2 = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 11) ? 1 : 0);
					goto IL_0494;
				case 21:
					if (!task.bInputing)
					{
						num = 5;
						continue;
					}
					goto IL_0431;
				case 17:
					{
						((VirtualInputComponent)(virtualInputComponent)).SetInputValue((EInputKey)((int)((BBParameter<EInputKey>)(task.Key)).value), (((byte)(0))) != 0, (((byte)(0))) != 0);
						goto IL_0418;
					}
					IL_01c5:
					if (virtualInputComponent != null)
					{
						num = 20;
						continue;
					}
					return;
					IL_0494:
					num7 = num2;
					num = 15;
					continue;
					IL_04f2:
					num6 = num5;
					inputKey4 = inputKey3;
					num = 9;
					continue;
					IL_04d2:
					num4 = num3;
					inputKey2 = inputKey;
					num = 16;
					continue;
					IL_0418:
					num = 8;
					continue;
					IL_0431:
					num = 4;
					continue;
					IL_04b2:
					num9 = num8;
					inputKey6 = inputKey5;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((455725247));
			goto IL_0235;
		}
	}
}
