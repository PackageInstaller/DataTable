namespace Game.Base.UniScript.FlowCanvas
{
	[MemoryPackable(GenerateType.Object)]
	public class FSMConnection : Connection, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<FSMConnection>, IMemoryPackFormatterRegister
	{
		public enum TransitionEvaluationMode
		{
			CheckContinuously,
			CheckAfterStateFinished
		}

		[Preserve]
		private sealed class FSMConnectionFormatter : MemoryPackFormatter<FSMConnection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FSMConnection value)
			{
				FSMConnection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FSMConnection value)
			{
				FSMConnection.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FSMConnection?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("_transitionEvaluation")]
		internal TransitionEvaluationMode _transitionEvaluation;

		[MemoryPackOrder(1)]
		[fsSerializeAs("_transitionCallMode")]
		internal FSM.TransitionCallMode _transitionCallMode;

		[MemoryPackOrder(2)]
		[fsSerializeAs("_condition")]
		internal ConditionTask _condition;

		public TransitionEvaluationMode transitionEvaluation
		{
			get
			{
				return _transitionEvaluation;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0059;
				IL_0059:
				num = 0;
				goto IL_0008;
				IL_0008:
				FSMConnection fSMConnection = default;
				int num2 = default;
				while (true)
				{
					FSMConnection fSMConnection2;
					int num3;
					switch (num)
					{
					case 2:
						fSMConnection2 = fSMConnection;
						num3 = TraceRt.WI((num2), (220934052));
						goto IL_0073;
					case 0:
						fSMConnection2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							fSMConnection = fSMConnection2;
							num = 2;
							continue;
						}
						goto IL_0073;
					case 1:
						{
							fSMConnection._transitionEvaluation = (TransitionEvaluationMode)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						fSMConnection = fSMConnection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((133067130));
				goto IL_0059;
			}
		}

		public ConditionTask condition
		{
			get
			{
				return _condition;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				FSMConnection fSMConnection = default;
				ConditionTask conditionTask = default;
				while (true)
				{
					FSMConnection fSMConnection2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 0:
						fSMConnection2 = fSMConnection;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (ExprUtility.Xor((-1094742104), (-1268663929))));
						goto IL_008c;
					case 1:
						fSMConnection2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							fSMConnection = fSMConnection2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 3:
						{
							fSMConnection._condition = conditionTask;
							return;
						}
						IL_008c:
						conditionTask = conditionTask2;
						fSMConnection = fSMConnection2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((133319788));
				goto IL_0020;
			}
		}

		public Task task
		{
			get
			{
				return ((FSMConnection)(this)).condition;
			}
			set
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
					((FSMConnection)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((305182483));
				goto IL_0018;
			}
		}

		public FSM.TransitionCallMode transitionCallMode
		{
			get
			{
				return _transitionCallMode;
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0061;
				IL_0061:
				num = 0;
				goto IL_0008;
				IL_0008:
				FSMConnection fSMConnection = default;
				int num2 = default;
				while (true)
				{
					FSMConnection fSMConnection2;
					int num3;
					switch (num)
					{
					case 3:
						fSMConnection2 = fSMConnection;
						num3 = TraceRt.WI((num2), (121618358));
						goto IL_0073;
					case 0:
						fSMConnection2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							fSMConnection = fSMConnection2;
							num = 3;
							continue;
						}
						goto IL_0073;
					case 2:
						{
							fSMConnection._transitionCallMode = (FSM.TransitionCallMode)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						fSMConnection = fSMConnection2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((55609759));
				goto IL_0061;
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal void ShowEvaluation(Status value)
		{
		}

		public void EnableCondition(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ConditionTask)(((FSMConnection)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					return;
				case 2:
					if (((FSMConnection)(this)).condition != null)
					{
						goto IL_004d;
					}
					return;
				}
				break;
				IL_004d:
				num = 0;
			}
			TraceRt.E0((337431212));
			goto IL_001c;
		}

		public void DisableCondition()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSMConnection)(this)).condition != null)
					{
						goto IL_004c;
					}
					return;
				case 1:
					((ConditionTask)(((FSMConnection)(this)).condition)).Disable();
					return;
				}
				break;
				IL_004c:
				num = 1;
			}
			TraceRt.E0((422405942));
			goto IL_005c;
		}

		public void PerformTransition()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSM)(((Connection)(this)).graph as FSM)).EnterState((FSMState)((FSMState)((Connection)(this)).targetNode), (FSM.TransitionCallMode)((int)((FSMConnection)(this)).transitionCallMode));
				return;
			}
			TraceRt.E0((97658549));
			goto IL_0037;
		}

		static FSMConnection()
		{
			FSMConnection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_75_default;
			__obf_state_75_7:
				if (!MemoryPackFormatterProvider.IsRegistered<FSMConnection.TransitionEvaluationMode>())
				{
					goto __obf_state_75_5;
				}
				goto IL_002e;
			__obf_state_75_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FSM.TransitionCallMode>)(new UnmanagedFormatter<FSM.TransitionCallMode>()));
				return;
			__obf_state_75_6:
				if (!MemoryPackFormatterProvider.IsRegistered<FSMConnection[]>())
				{
					goto __obf_state_75_1;
				}
				goto IL_00a0;
			__obf_state_75_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FSMConnection>)(new FSMConnectionFormatter()));
				goto IL_00b9;
			__obf_state_75_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FSMConnection[]>)(new ArrayFormatter<FSMConnection>()));
				goto IL_00a0;
			__obf_state_75_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FSMConnection>())
				{
					goto __obf_state_75_0;
				}
				goto IL_00b9;
			__obf_state_75_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FSMConnection.TransitionEvaluationMode>)(new UnmanagedFormatter<TransitionEvaluationMode>()));
				goto IL_002e;
			__obf_state_75_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FSM.TransitionCallMode>())
					{
						goto __obf_state_75_3;
					}
					return;
				}
			IL_00b9:
				goto __obf_state_75_6;
			IL_002e:
				goto __obf_state_75_2;
			IL_00a0:
				goto __obf_state_75_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FSMConnection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			FSMConnection? obj = value;
			if (obj != null)
			{
				((Connection)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.sourceNodeID, in value._transitionEvaluation, in value._transitionCallMode);
			writer.WriteValue(in value._condition);
			writer.WriteUnmanaged(in value.targetNodeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FSMConnection? value)
		{
			int num = 17;
			byte b = default;
			int num2 = default;
			TransitionEvaluationMode transitionEvaluationMode = default;
			FSM.TransitionCallMode transitionCallMode = default;
			ConditionTask conditionTask = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_022a;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FSMConnection.TransitionEvaluationMode, FSM.TransitionCallMode>(out *(int*)((UIntPtr)(&num2)), out *(FSMConnection.TransitionEvaluationMode*)((UIntPtr)(&transitionEvaluationMode)), out *(FSM.TransitionCallMode*)((UIntPtr)(&transitionCallMode)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0133;
				case 42:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04bf;
				case 41:
					num = ((value != null) ? 10 : 26);
					break;
				case 13:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_01e5;
				case 4:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSMConnection.TransitionEvaluationMode>(out *(FSMConnection.TransitionEvaluationMode*)((UIntPtr)(&transitionEvaluationMode)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_048f;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
					}
					goto IL_048f;
				case 22:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06aa;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSMConnection.TransitionEvaluationMode>(out *(FSMConnection.TransitionEvaluationMode*)((UIntPtr)(&transitionEvaluationMode)));
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_048f;
				case 21:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSM.TransitionCallMode>(out *(FSM.TransitionCallMode*)((UIntPtr)(&transitionCallMode)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_048f;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_048f;
				case 40:
					b2 = (byte)num4;
					num = ((b != b2) ? 28 : 41);
					break;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSM.TransitionCallMode>(out *(FSM.TransitionCallMode*)((UIntPtr)(&transitionCallMode)));
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_048f;
				case 39:
					num = ((value != null) ? 8 : 12);
					break;
				case 38:
					value.sourceNodeID = num2;
					goto IL_05eb;
				case 16:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_05eb;
				case 36:
					value = null;
					return;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 19;
						break;
					}
					goto IL_048f;
				case 43:
					value.targetNodeID = num3;
					return;
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					transitionEvaluationMode = (TransitionEvaluationMode)(0);
					transitionCallMode = (FSM.TransitionCallMode)ExprUtility.Multiply((-1691519837), (0));
					conditionTask = null;
					num3 = 0;
					goto IL_040f;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 5;
					goto IL_048f;
				case 34:
					value._transitionCallMode = transitionCallMode;
					goto IL_04bf;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_048f;
				case 31:
					value = new FSMConnection();
					num = ((!MemoryPackSerializer.release) ? 30 : 16);
					break;
				case 9:
					if (value == null)
					{
						goto IL_0133;
					}
					goto IL_056d;
				case 28:
					num = ((b <= b2) ? 39 : 6);
					break;
				case 23:
					value._transitionEvaluation = transitionEvaluationMode;
					goto IL_01e5;
				case 8:
					num2 = value.sourceNodeID;
					transitionEvaluationMode = value._transitionEvaluation;
					transitionCallMode = value._transitionCallMode;
					conditionTask = value._condition;
					num3 = value.targetNodeID;
					goto IL_040f;
				case 3:
					value.sourceNodeID = num2;
					value._transitionEvaluation = transitionEvaluationMode;
					value._transitionCallMode = transitionCallMode;
					value._condition = conditionTask;
					value.targetNodeID = num3;
					return;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_048f;
				case 15:
					value.targetNodeID = num3;
					return;
				case 30:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_044f;
				case 7:
					value._transitionCallMode = transitionCallMode;
					goto IL_06aa;
				case 25:
					value._condition = conditionTask;
					goto IL_022a;
				case 1:
					value._transitionEvaluation = transitionEvaluationMode;
					goto IL_0201;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 36;
						break;
					}
					num4 = (MemoryPackSerializer.release ? 5 : 5);
					num = 40;
					break;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FSMConnection)), ((b2)), ((b)));
					return;
				case 33:
					value.sourceNodeID = num2;
					goto IL_044f;
				case 18:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01ca;
				case 11:
					value._condition = conditionTask;
					goto IL_01ca;
				case 10:
					num2 = value.sourceNodeID;
					transitionEvaluationMode = value._transitionEvaluation;
					transitionCallMode = value._transitionCallMode;
					conditionTask = value._condition;
					num3 = value.targetNodeID;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSMConnection.TransitionEvaluationMode>(out *(FSMConnection.TransitionEvaluationMode*)((UIntPtr)(&transitionEvaluationMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FSM.TransitionCallMode>(out *(FSM.TransitionCallMode*)((UIntPtr)(&transitionCallMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_056d;
				case 5:
					{
						if (2 <= b)
						{
							num = 1;
							break;
						}
						goto IL_0201;
					}
					IL_04bf:
					num = 14;
					break;
					IL_01ca:
					num = 4;
					break;
					IL_01e5:
					num = 42;
					break;
					IL_0201:
					num = 22;
					break;
					IL_044f:
					num = 5;
					break;
					IL_0133:
					num = 31;
					break;
					IL_056d:
					num = 3;
					break;
					IL_040f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 27);
						break;
					}
					goto IL_048f;
					IL_06aa:
					num = 18;
					break;
					IL_022a:
					num = 21;
					break;
					IL_05eb:
					num = 13;
					break;
					IL_048f:
					num = 9;
					break;
				}
			}
		}
	}
}
