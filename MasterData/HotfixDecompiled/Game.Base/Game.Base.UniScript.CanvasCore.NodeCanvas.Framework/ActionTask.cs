namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class ActionTask : Task
	{
		private Status status = (Status)3;

		private FP timeStarted;

		private bool latch;

		public FP elapsedTime
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (FP)(0);
					case 1:
						return (((ITaskSystem)(((Task)(this)).ownerSystem)).elapsedTime) - (timeStarted);
					}
					num = (((ActionTask)(this)).isRunning ? 1 : 2);
				}
			}
		}

		public bool isRunning => status == (Status)2;

		public bool isPaused
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				int num2 = default;
				ActionTask actionTask = default;
				while (true)
				{
					ActionTask actionTask2;
					int num3;
					switch (num)
					{
					default:
						actionTask2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actionTask = actionTask2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						actionTask2 = actionTask;
						num3 = TraceRt.WI((num2), (1092405579 ^ 0x52862623));
						goto IL_0050;
					case 2:
						{
							actionTask.<isPaused>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						actionTask = actionTask2;
						num = 2;
						break;
					}
				}
			}
		}

		public unsafe Status Execute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_02d9;
			IL_02d9:
			num = 4;
			goto IL_000b;
			IL_000b:
			ActionTask actionTask9 = default;
			int num10 = default;
			AActionTaskHandler aActionTaskHandler2 = default;
			AActionTaskHandler aActionTaskHandler3 = default;
			ActionTask actionTask10 = default;
			FP fP = default;
			ActionTask actionTask = default;
			int num2 = default;
			int num4 = default;
			ActionTask actionTask3 = default;
			ActionTask actionTask5 = default;
			int num6 = default;
			ActionTask actionTask7 = default;
			int num8 = default;
			AActionTaskHandler aActionTaskHandler = default;
			while (true)
			{
				ActionTask actionTask8;
				int num9;
				ActionTask actionTask12;
				FP fP2;
				ActionTask actionTask11;
				int num11;
				ActionTask actionTask2;
				int num3;
				ActionTask actionTask6;
				int num7;
				ActionTask actionTask4;
				int num5;
				switch (num)
				{
				case 28:
					num = ((!((Task)(this)).Set((IUniAgent)(agent))) ? 22 : 18);
					continue;
				case 6:
					actionTask8 = actionTask9;
					num9 = TraceRt.WI((num10), (192148782));
					goto IL_04cd;
				case 8:
					((AActionTaskHandler)(aActionTaskHandler2)).OnExecute((ActionTask)(this));
					goto IL_00af;
				case 2:
					if (status == (Status)2)
					{
						num = 12;
						continue;
					}
					goto IL_008e;
				case 0:
					if (((ActionTask)(this)).isPaused)
					{
						num = 1;
						continue;
					}
					goto IL_02ef;
				case 14:
					((ActionTask)(this)).OnUpdate();
					if (((Task)(this)).TryGetHandler(out *(AActionTaskHandler*)((UIntPtr)(&aActionTaskHandler3))))
					{
						num = 13;
						continue;
					}
					goto IL_0420;
				case 17:
					num = (latch ? 21 : 28);
					continue;
				case 23:
					actionTask12 = actionTask10;
					fP2 = __TraceHelpers.W_FP((fP), (257079401));
					goto IL_04af;
				case 15:
					actionTask11 = actionTask;
					num11 = TraceRt.WI((num2), (218158584));
					goto IL_04eb;
				case 11:
					actionTask2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						actionTask3 = actionTask2;
						num = 20;
						continue;
					}
					goto IL_0455;
				case 25:
					actionTask5.latch = (byte)num6 != 0;
					return (Status)(0);
				case 29:
					actionTask6 = actionTask7;
					num7 = TraceRt.WI((num8), (10267245));
					goto IL_0473;
				case 18:
					actionTask12 = this;
					fP2 = ((ITaskSystem)(((Task)(this)).ownerSystem)).elapsedTime;
					if (TraceRt.On)
					{
						fP = fP2;
						actionTask10 = actionTask12;
						num = 23;
						continue;
					}
					goto IL_04af;
				case 27:
					actionTask7.latch = (byte)num8 != 0;
					return status;
				case 9:
					actionTask9.status = (Status)num10;
					((ActionTask)(this)).OnExecute();
					if (((Task)(this)).TryGetHandler(out *(AActionTaskHandler*)((UIntPtr)(&aActionTaskHandler2))))
					{
						num = 8;
						continue;
					}
					goto IL_00af;
				case 7:
					actionTask11 = this;
					num11 = 0;
					if (TraceRt.On)
					{
						num2 = num11;
						actionTask = actionTask11;
						num = 15;
						continue;
					}
					goto IL_04eb;
				case 13:
					((AActionTaskHandler)(aActionTaskHandler3)).OnUpdate((ActionTask)(this));
					goto IL_0420;
				case 1:
					((ActionTask)(this)).OnResume();
					goto IL_02ef;
				case 5:
					actionTask10.timeStarted = fP;
					actionTask8 = this;
					num9 = 2;
					if (TraceRt.On)
					{
						num10 = num9;
						actionTask9 = actionTask8;
						num = 6;
						continue;
					}
					goto IL_04cd;
				case 3:
					((AActionTaskHandler)(aActionTaskHandler)).OnUpdate((ActionTask)(this));
					goto IL_008e;
				case 4:
					if (!((Task)(this)).isUserEnabled)
					{
						return (Status)5;
					}
					num = 0;
					continue;
				case 16:
					actionTask3.latch = (byte)num4 != 0;
					return status;
				case 21:
					actionTask6 = this;
					num7 = 0;
					if (TraceRt.On)
					{
						num8 = num7;
						actionTask7 = actionTask6;
						num = 29;
						continue;
					}
					goto IL_0473;
				case 26:
					((ActionTask)(this)).isPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					num = ((status == (Status)2) ? 14 : 17);
					continue;
				case 12:
					((ActionTask)(this)).OnUpdate();
					if (((Task)(this)).TryGetHandler(out *(AActionTaskHandler*)((UIntPtr)(&aActionTaskHandler))))
					{
						num = 3;
						continue;
					}
					goto IL_008e;
				case 22:
					actionTask4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						actionTask5 = actionTask4;
						num = 19;
						continue;
					}
					goto IL_0491;
				case 19:
					actionTask4 = actionTask5;
					num5 = TraceRt.WI((num6), (53688393));
					goto IL_0491;
				case 20:
					actionTask2 = actionTask3;
					num3 = TraceRt.WI((num4), (329344251));
					goto IL_0455;
				case 24:
					{
						actionTask.latch = (byte)num2 != 0;
						return status;
					}
					IL_0491:
					num6 = num5;
					actionTask5 = actionTask4;
					num = 25;
					continue;
					IL_00af:
					num = 2;
					continue;
					IL_0420:
					num = 11;
					continue;
					IL_04cd:
					num10 = num9;
					actionTask9 = actionTask8;
					num = 9;
					continue;
					IL_02ef:
					num = 26;
					continue;
					IL_0473:
					num8 = num7;
					actionTask7 = actionTask6;
					num = 27;
					continue;
					IL_008e:
					num = 7;
					continue;
					IL_0455:
					num4 = num3;
					actionTask3 = actionTask2;
					num = 16;
					continue;
					IL_04eb:
					num2 = num11;
					actionTask = actionTask11;
					num = 24;
					continue;
					IL_04af:
					fP = fP2;
					actionTask10 = actionTask12;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((386304333));
			goto IL_02d9;
		}

		public unsafe void ExecuteInEditor()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 0;
			goto IL_0008;
			IL_0008:
			AActionTaskHandler aActionTaskHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AActionTaskHandler)(aActionTaskHandler)).OnExecuteInEditor((ActionTask)(this));
					return;
				case 0:
					((ActionTask)(this)).OnExecuteInEditor();
					if (((Task)(this)).TryGetHandler(out *(AActionTaskHandler*)((UIntPtr)(&aActionTaskHandler))))
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((462966448));
			goto IL_0069;
		}

		public void EndAction()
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
				((ActionTask)(this)).EndAction((((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((231653010));
			goto IL_0029;
		}

		public void EndAction(bool success)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ActionTask)(this)).EndAction((success));
				return;
			}
			TraceRt.E1((430787983), (success ? 1 : 0));
			goto IL_0030;
		}

		public unsafe void EndAction(bool? success)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0228;
			IL_0228:
			num = 13;
			goto IL_000b;
			IL_000b:
			ActionTask actionTask12 = default;
			int num10 = default;
			ActionTask actionTask9 = default;
			int num2 = default;
			ActionTask actionTask = default;
			ActionTask actionTask8 = default;
			ActionTask actionTask6 = default;
			ActionTask actionTask10 = default;
			int num8 = default;
			ActionTask actionTask4 = default;
			int num5 = default;
			AActionTaskHandler aActionTaskHandler = default;
			ActionTask actionTask3 = default;
			int num4 = default;
			while (true)
			{
				ActionTask actionTask11;
				int num9;
				ActionTask actionTask13;
				int num11;
				ActionTask actionTask5;
				int num6;
				ActionTask actionTask2;
				int num3;
				ActionTask actionTask7;
				int num7;
				switch (num)
				{
				case 10:
					actionTask12.latch = (byte)num10 != 0;
					((ActionTask)(this)).isPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					if (success.HasValue)
					{
						actionTask9 = this;
						num = 6;
					}
					else
					{
						actionTask9 = this;
						num = 17;
					}
					continue;
				case 8:
					actionTask11 = this;
					num9 = 0;
					if (TraceRt.On)
					{
						num2 = num9;
						actionTask = actionTask11;
						num = 12;
						continue;
					}
					goto IL_02c9;
				case 3:
					actionTask13 = actionTask12;
					num11 = TraceRt.WI((num10), (276921023));
					goto IL_0310;
				case 7:
					if (!success.HasValue)
					{
						actionTask8 = this;
						num = 11;
					}
					else
					{
						actionTask8 = this;
						num = 16;
					}
					continue;
				case 4:
					actionTask5 = actionTask6;
					num6 = 0;
					goto IL_0353;
				case 6:
				{
					ActionTask actionTask14 = actionTask9;
					if ((int?)success != (1))
					{
						actionTask6 = actionTask14;
						num = 4;
					}
					else
					{
						actionTask6 = actionTask14;
						num = 9;
					}
					continue;
				}
				case 0:
					actionTask13 = actionTask10;
					num11 = num8;
					if (TraceRt.On)
					{
						num10 = num11;
						actionTask12 = actionTask13;
						num = 3;
						continue;
					}
					goto IL_0310;
				case 18:
					actionTask2 = actionTask4;
					num3 = TraceRt.WI((num5), (319458554));
					goto IL_0371;
				case 5:
					((AActionTaskHandler)(aActionTaskHandler)).OnStop((ActionTask)(this), ((((success.HasValue ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 14:
					actionTask4.status = (Status)num5;
					((ActionTask)(this)).OnStop(((((success.HasValue ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (((Task)(this)).TryGetHandler(out *(AActionTaskHandler*)((UIntPtr)(&aActionTaskHandler))))
					{
						num = 5;
						continue;
					}
					return;
				case 13:
					num = ((status == (Status)2) ? 7 : 15);
					continue;
				case 9:
					actionTask5 = actionTask6;
					num6 = 1;
					goto IL_0353;
				case 12:
					actionTask11 = actionTask;
					num9 = TraceRt.WI((num2), (ExprUtility.Add((-1067684309), (1478268189))));
					goto IL_02c9;
				case 16:
					actionTask7 = actionTask8;
					num7 = 1;
					goto IL_02f2;
				case 17:
					actionTask5 = actionTask9;
					num6 = 3;
					goto IL_0353;
				case 15:
					if (success.HasValue)
					{
						return;
					}
					num = 8;
					continue;
				case 11:
					actionTask7 = actionTask8;
					num7 = 0;
					goto IL_02f2;
				case 2:
					actionTask2 = actionTask3;
					num3 = num4;
					if (TraceRt.On)
					{
						num5 = num3;
						actionTask4 = actionTask2;
						num = 18;
						continue;
					}
					goto IL_0371;
				case 19:
					{
						actionTask.latch = (byte)num2 != 0;
						return;
					}
					IL_0353:
					num4 = num6;
					actionTask3 = actionTask5;
					num = 2;
					continue;
					IL_02f2:
					num8 = num7;
					actionTask10 = actionTask7;
					num = 0;
					continue;
					IL_02c9:
					num2 = num9;
					actionTask = actionTask11;
					num = 19;
					continue;
					IL_0371:
					num5 = num3;
					actionTask4 = actionTask2;
					num = 14;
					continue;
					IL_0310:
					num10 = num11;
					actionTask12 = actionTask13;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((190232968));
			goto IL_0228;
		}

		public void Pause()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (status == (Status)2)
					{
						goto IL_0046;
					}
					return;
				case 1:
					((ActionTask)(this)).isPaused = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((ActionTask)(this)).OnPause();
					return;
				}
				break;
				IL_0046:
				num = 1;
			}
			TraceRt.E0((230795583));
			goto IL_002d;
		}

		protected virtual void OnExecute()
		{
		}

		protected virtual void OnExecuteInEditor()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnStop(bool interrupted)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ActionTask)(this)).OnStop();
				return;
			}
			TraceRt.E1((53791289), (interrupted ? 1 : 0));
			goto IL_002a;
		}

		protected virtual void OnStop()
		{
		}

		protected virtual void OnPause()
		{
		}

		protected virtual void OnResume()
		{
		}
	}
}
