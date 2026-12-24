namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class ConditionTask : Task
	{
		[FormerlySerializedAs("__invert")]
		[FormerlySerializedAs("_invert")]
		[fsSerializeAs("_invert")]
		[MemoryPackOrder(-10)]
		public bool Invert;

		private bool isRuntimeEnabled;

		public bool IsRuntimeEnabled => isRuntimeEnabled;

		public void Enable(IUniAgent agent, IBlackboard bb)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_010b;
			IL_010b:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			ConditionTask conditionTask = default;
			while (true)
			{
				ConditionTask conditionTask2;
				int num3;
				switch (num)
				{
				case 6:
					conditionTask2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						conditionTask = conditionTask2;
						num = 2;
						continue;
					}
					goto IL_0123;
				case 2:
					conditionTask2 = conditionTask;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-410204141), (828580797))));
					goto IL_0123;
				case 3:
					if (((Task)(this)).isUserEnabled)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					if (!isRuntimeEnabled)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					if (((Task)(this)).Set((IUniAgent)(agent)))
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					{
						conditionTask.isRuntimeEnabled = (byte)num2 != 0;
						((ConditionTask)(this)).OnEnable();
						return;
					}
					IL_0123:
					num2 = num3;
					conditionTask = conditionTask2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-923509085), (-1639633408))));
			goto IL_010b;
		}

		public void Disable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00c2;
			IL_00c2:
			num = 0;
			goto IL_0008;
			IL_0008:
			ConditionTask conditionTask2 = default;
			int num3 = default;
			while (true)
			{
				ConditionTask conditionTask;
				int num2;
				switch (num)
				{
				case 4:
					conditionTask2.isRuntimeEnabled = (byte)num3 != 0;
					((ConditionTask)(this)).OnDisable();
					return;
				case 3:
					if (((Task)(this)).isUserEnabled)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					conditionTask = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						conditionTask2 = conditionTask;
						num = 2;
						continue;
					}
					goto IL_00da;
				case 0:
					if (isRuntimeEnabled)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					{
						conditionTask = conditionTask2;
						num2 = TraceRt.WI((num3), (84461042));
						goto IL_00da;
					}
					IL_00da:
					num3 = num2;
					conditionTask2 = conditionTask;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((417968394));
			goto IL_00c2;
		}

		public unsafe bool Check(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 7;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			int num2 = default;
			AConditionTaskHandler aConditionTaskHandler = default;
			int result = default;
			while (true)
			{
				int num3;
				bool flag2;
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_0194;
				case 3:
					flag = (byte)num2 != 0;
					goto IL_005d;
				case 0:
					flag2 = (flag ? 1 : 0) == 0;
					goto IL_01a0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					if (!Invert)
					{
						flag2 = flag;
						goto IL_01a0;
					}
					num = 0;
					continue;
				case 10:
					num = (((Task)(this)).Set((IUniAgent)(agent)) ? 1 : 6);
					continue;
				case 7:
					num = ((!((Task)(this)).isUserEnabled) ? 4 : 10);
					continue;
				case 8:
					num3 = (((AConditionTaskHandler)(aConditionTaskHandler)).OnCheck((ConditionTask)(this)) ? 1 : 0);
					goto IL_0194;
				case 1:
					Log.Assert(((isRuntimeEnabled ? ((byte)1) : ((byte)0))) != 0, (string)("Condition.Check when enabled = false"));
					flag = ((ConditionTask)(this)).OnCheck();
					if (((Task)(this)).TryGetHandler(out *(AConditionTaskHandler*)((UIntPtr)(&aConditionTaskHandler))))
					{
						num = (flag ? 8 : 5);
						continue;
					}
					goto IL_005d;
				case 9:
					{
						return (byte)result != 0;
					}
					IL_0194:
					num2 = num3;
					num = 3;
					continue;
					IL_01a0:
					result = (flag2 ? 1 : 0);
					num = 9;
					continue;
					IL_005d:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((386607353));
			goto IL_0081;
		}

		public unsafe bool SimpleCheck(IUniAgent agent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00c5;
			IL_00c5:
			num = 5;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			AConditionTaskHandler aConditionTaskHandler = default;
			int num2 = default;
			int result = default;
			while (true)
			{
				int num3;
				bool flag2;
				switch (num)
				{
				case 5:
					((Task)(this)).Set((IUniAgent)(agent));
					flag = ((ConditionTask)(this)).OnCheck();
					if (((Task)(this)).TryGetHandler(out *(AConditionTaskHandler*)((UIntPtr)(&aConditionTaskHandler))))
					{
						num = ((!flag) ? 2 : 4);
						continue;
					}
					goto IL_0102;
				case 4:
					num3 = (((AConditionTaskHandler)(aConditionTaskHandler)).OnCheck((ConditionTask)(this)) ? 1 : 0);
					goto IL_010d;
				case 7:
					flag2 = (flag ? 1 : 0) == 0;
					goto IL_0119;
				case 2:
					num3 = 0;
					goto IL_010d;
				case 0:
					if (Invert)
					{
						num = 7;
						continue;
					}
					flag2 = flag;
					goto IL_0119;
				case 3:
					flag = (byte)num2 != 0;
					goto IL_0102;
				case 1:
					{
						return (byte)result != 0;
					}
					IL_0102:
					num = 0;
					continue;
					IL_0119:
					result = (flag2 ? 1 : 0);
					num = 1;
					continue;
					IL_010d:
					num2 = num3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1869081917), (2056689245))));
			goto IL_00c5;
		}

		public bool CheckOnce(IUniAgent agent, IBlackboard blackboard)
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
			{
				((ConditionTask)(this)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
				bool result = ((ConditionTask)(this)).Check((IUniAgent)(agent), (IBlackboard)(blackboard));
				((ConditionTask)(this)).Disable();
				return result;
			}
			}
			TraceRt.E0((468373014));
			goto IL_0021;
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual bool OnCheck()
		{
			return (byte)(1) != 0;
		}

		public virtual void OnCheckTrue()
		{
		}

		public string GetDescription()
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
			switch (num)
			{
			case 0:
				return ((AConditionTaskHandler)(((Task)(this)).GetHandler<AConditionTaskHandler>())).GetDescription((ConditionTask)(this));
			}
			TraceRt.E0((1009606562 ^ 0x2772E73B));
			goto IL_0020;
		}
	}
}
