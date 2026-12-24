namespace VGame.UniScript.Impl
{
	[Name("Sub FlowScript", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Adds a FlowCanvas FlowScript as a nested State of the FSM. The FlowScript State is never finished by itself, unless a 'Finish' node is used in the FlowScript. Success/Failure events can optionlay be used alongside with a CheckEvent on state transitions to catch whether the FlowScript Finished in success or failure.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FlowScriptState : FSMStateNested<SkillGraph>, IfsSerializationCallbackReceiver, IMemoryPackable<FlowScriptState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlowScriptStateFormatter : MemoryPackFormatter<FlowScriptState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowScriptState value)
			{
				FlowScriptState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlowScriptState value)
			{
				FlowScriptState.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitForFinish>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FlowScriptState <>4__this;

			public bool success;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FlowScriptState flowScriptState = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					FlowScriptState flowScriptState2 = default;
					object obj = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						FlowScriptState flowScriptState3;
						object obj2;
						switch (num2)
						{
						case 6:
							flowScriptState3 = flowScriptState2;
							obj2 = obj;
							TraceRt.WO((obj2), (14066364));
							goto IL_01af;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask<bool>)(eTTask)).GetResult();
							if (!((ETTask)(flowScriptState._waitFinishCancelTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0063;
						case 4:
							((FSMState)(flowScriptState)).Finish(((success ? ((byte)1) : ((byte)0))) != 0);
							((FSMState)(flowScriptState)).CheckTransitions();
							goto IL_0063;
						case 2:
							flowScriptState3 = flowScriptState;
							obj2 = null;
							if (TraceRt.On)
							{
								obj = obj2;
								flowScriptState2 = flowScriptState3;
								num2 = 6;
								continue;
							}
							goto IL_01af;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						default:
							eTTask = ((ETTask<bool>)(((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0161;
						case 1:
							{
								flowScriptState2._waitFinishCancelTask = (ETTask)obj;
								break;
							}
							IL_0161:
							num2 = 5;
							continue;
							IL_01af:
							obj = obj2;
							flowScriptState2 = flowScriptState3;
							num2 = 1;
							continue;
							IL_0063:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private FP _enterTime;

		private ETTask _waitFinishCancelTask;

		private bool _exiting;

		[fsSerializeAs("_subGraph")]
		[MemoryPackOrder(-29)]
		[MemoryPackInclude]
		internal SkillGraph _flowScript;

		[DimIfDefault]
		public string successEvent;

		[DimIfDefault]
		public string failureEvent;

		public override SkillGraph subGraph
		{
			get
			{
				return _flowScript;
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
				num = 0;
				goto IL_0008;
				IL_0008:
				SkillGraph skillGraph = default;
				FlowScriptState flowScriptState = default;
				while (true)
				{
					FlowScriptState flowScriptState2;
					SkillGraph skillGraph2;
					switch (num)
					{
					case 0:
						flowScriptState2 = this;
						skillGraph2 = value;
						if (TraceRt.On)
						{
							skillGraph = skillGraph2;
							flowScriptState = flowScriptState2;
							num = 3;
							continue;
						}
						goto IL_0083;
					case 3:
						flowScriptState2 = flowScriptState;
						skillGraph2 = skillGraph;
						TraceRt.WO((skillGraph2), (86729891));
						goto IL_0083;
					case 1:
						{
							flowScriptState._flowScript = skillGraph;
							return;
						}
						IL_0083:
						skillGraph = skillGraph2;
						flowScriptState = flowScriptState2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((-1826183864), (-1806561657))));
				goto IL_0020;
			}
		}

		public override BBParameter subGraphParameter => null;

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0044;
			IL_0044:
			num = 9;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			FlowScriptState flowScriptState = default;
			FlowScriptState flowScriptState4 = default;
			int num3 = default;
			while (true)
			{
				FlowScriptState flowScriptState2;
				FP fP2;
				FlowScriptState flowScriptState3;
				int num2;
				switch (num)
				{
				case 0:
					flowScriptState2 = this;
					fP2 = ((Graph)(((Node)(this)).graph)).elapsedTime;
					if (TraceRt.On)
					{
						fP = fP2;
						flowScriptState = flowScriptState2;
						num = 5;
						continue;
					}
					goto IL_0179;
				case 7:
					((FSMState)(this)).Finish((((byte)(0))) != 0);
					return;
				case 6:
					flowScriptState4._exiting = (byte)num3 != 0;
					num = ((((FSMStateNested<SkillGraph>)(this)).subGraph != null) ? 8 : 7);
					continue;
				case 3:
					((ETTask)(_waitFinishCancelTask)).SetResult();
					goto IL_013c;
				case 5:
					flowScriptState2 = flowScriptState;
					fP2 = __TraceHelpers.W_FP((fP), (225760783));
					goto IL_0179;
				case 4:
					flowScriptState3 = flowScriptState4;
					num2 = TraceRt.WI((num3), (87554328));
					goto IL_015e;
				case 9:
					flowScriptState3 = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						flowScriptState4 = flowScriptState3;
						num = 4;
						continue;
					}
					goto IL_015e;
				case 8:
					if (_waitFinishCancelTask != null)
					{
						num = 3;
						continue;
					}
					goto IL_013c;
				case 2:
					{
						flowScriptState._enterTime = fP;
						((IGraphAssignable)(this)).TryStartSubGraph((IUniAgent)(((Node)(this)).graphAgent), (Action<bool>)(new Action<bool>(OnFlowScriptFinished)));
						return;
					}
					IL_0179:
					fP = fP2;
					flowScriptState = flowScriptState2;
					num = 2;
					continue;
					IL_015e:
					num3 = num2;
					flowScriptState4 = flowScriptState3;
					num = 6;
					continue;
					IL_013c:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((385268247));
			goto IL_0044;
		}

		protected override void OnUpdate()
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
				((Graph)(((FSMStateNested<SkillGraph>)(this)).currentInstance)).UpdateGraph((((Graph)(((Node)(this)).graph)).deltaTime));
				return;
			}
			TraceRt.E0((493726416));
			goto IL_0040;
		}

		private void OnFlowScriptFinished(bool success)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0150;
			IL_0150:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((string.IsNullOrEmpty(successEvent) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & success)
					{
						num = 5;
						continue;
					}
					goto IL_0145;
				case 2:
					if (((Node)(this)).status == (Status)2)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					((FSMState)(this)).Finish(((success ? ((byte)1) : ((byte)0))) != 0);
					((FSMState)(this)).CheckTransitions();
					return;
				case 4:
					if (!_exiting)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					if (!string.IsNullOrEmpty(failureEvent) && !success)
					{
						num = 3;
						continue;
					}
					goto IL_00c9;
				case 5:
					((Node)(this)).SendEvent((string)(successEvent));
					goto IL_0145;
				case 3:
					{
						((Node)(this)).SendEvent((string)(failureEvent));
						goto IL_00c9;
					}
					IL_0145:
					num = 1;
					continue;
					IL_00c9:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((2062160514), (2096945403))), (success ? 1 : 0));
			goto IL_0150;
		}

		[AsyncStateMachine(typeof(<WaitForFinish>d__14))]
		private unsafe ETTask WaitForFinish(bool success)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<WaitForFinish>d__14 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.success = success;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((76896038), (success ? 1 : 0));
			goto IL_0029;
		}

		protected override void OnExit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a9;
			IL_00a9:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			FlowScriptState flowScriptState = default;
			while (true)
			{
				FlowScriptState flowScriptState2;
				int num3;
				switch (num)
				{
				case 4:
					flowScriptState2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						flowScriptState = flowScriptState2;
						num = 5;
						continue;
					}
					goto IL_012a;
				case 2:
					((IGraphAssignable)(this)).TryReadAndUnbindMappedVariables();
					goto IL_00ed;
				case 3:
					if (((FSMStateNested<SkillGraph>)(this)).currentInstance != null)
					{
						num = 4;
						continue;
					}
					return;
				case 6:
					((Graph)(((FSMStateNested<SkillGraph>)(this)).currentInstance)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 5:
					flowScriptState2 = flowScriptState;
					num3 = TraceRt.WI((num2), (15659506));
					goto IL_012a;
				case 0:
					{
						flowScriptState._exiting = (byte)num2 != 0;
						if (((Node)(this)).status == (Status)2)
						{
							num = 2;
							continue;
						}
						goto IL_00ed;
					}
					IL_012a:
					num2 = num3;
					flowScriptState = flowScriptState2;
					num = 0;
					continue;
					IL_00ed:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((420197597));
			goto IL_00a9;
		}

		public override void OnPreGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00f1;
			IL_00f1:
			num = 5;
			goto IL_0008;
			IL_0008:
			FlowScriptState flowScriptState2 = default;
			int num3 = default;
			while (true)
			{
				FlowScriptState flowScriptState;
				int num2;
				switch (num)
				{
				case 5:
					if (((FSMStateNested<SkillGraph>)(this)).currentInstance != null)
					{
						num = 3;
						continue;
					}
					goto IL_006e;
				case 2:
					((Graph)(((FSMStateNested<SkillGraph>)(this)).currentInstance)).Stop((((byte)(1))) != 0);
					goto IL_006e;
				case 1:
					((IGraphAssignable)(this)).TryReadAndUnbindMappedVariables();
					goto IL_0095;
				case 6:
					flowScriptState = flowScriptState2;
					num2 = TraceRt.WI((num3), (480678961));
					goto IL_011e;
				case 4:
					flowScriptState2._exiting = (byte)num3 != 0;
					if (((Node)(this)).status == (Status)2)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				case 3:
					flowScriptState = this;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						flowScriptState2 = flowScriptState;
						num = 6;
						continue;
					}
					goto IL_011e;
				case 7:
					{
						((Node)(this)).OnPreGraphStoped();
						return;
					}
					IL_006e:
					num = 7;
					continue;
					IL_011e:
					num3 = num2;
					flowScriptState2 = flowScriptState;
					num = 4;
					continue;
					IL_0095:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((125349811));
			goto IL_00f1;
		}

		private void BindNested(SkillGraph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 3;
			goto IL_0008;
			IL_0008:
			FlowScriptState flowScriptState = default;
			SkillGraph skillGraph = default;
			while (true)
			{
				SkillGraph skillGraph2;
				FlowScriptState flowScriptState2;
				switch (num)
				{
				case 2:
					((Graph)(graph)).graphId = (((Node)(this)).ID);
					skillGraph2 = graph;
					flowScriptState2 = this;
					if (TraceRt.On)
					{
						flowScriptState = flowScriptState2;
						skillGraph = skillGraph2;
						num = 0;
						continue;
					}
					goto IL_00a5;
				case 3:
					if (graph == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					skillGraph2 = skillGraph;
					flowScriptState2 = flowScriptState;
					TraceRt.WO((flowScriptState2), (198667349));
					goto IL_00a5;
				case 4:
					{
						skillGraph.ParentAssignable = flowScriptState;
						((Graph)(graph)).parentGraph = (Graph)(((Node)(this)).graph);
						return;
					}
					IL_00a5:
					flowScriptState = flowScriptState2;
					skillGraph = skillGraph2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((196531398));
			goto IL_0056;
		}

		public override void OnValidate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSMStateNested<SkillGraph>)(this)).subGraph != null)
					{
						goto IL_0089;
					}
					return;
				case 1:
					((FlowScriptState)(this)).BindNested((SkillGraph)(((FSMStateNested<SkillGraph>)(this)).subGraph));
					((Graph)(((FSMStateNested<SkillGraph>)(this)).subGraph)).Validate();
					return;
				}
				break;
				IL_0089:
				num = 1;
			}
			TraceRt.E0((114997046));
			goto IL_004c;
		}

		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_0008;
			IL_0008:
			SkillGraph skillGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					SkillGraph flowScript = _flowScript;
					if (flowScript == null)
					{
						skillGraph = flowScript;
						num = 1;
					}
					else
					{
						skillGraph = flowScript;
						num = 2;
					}
					continue;
				}
				case 1:
					return;
				case 2:
					((Graph)(skillGraph)).Serialize((((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-726367087), (-1394636482))));
			goto IL_0054;
		}

		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_flowScript != null)
					{
						goto IL_0061;
					}
					return;
				case 0:
					((FlowScriptState)(this)).BindNested((SkillGraph)(_flowScript));
					return;
				}
				break;
				IL_0061:
				num = 0;
			}
			TraceRt.E0((361671988));
			goto IL_0051;
		}

		static FlowScriptState()
		{
			FlowScriptState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2062_default;
			__obf_state_2062_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowScriptState>)(new FlowScriptStateFormatter()));
				goto IL_0095;
			__obf_state_2062_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
				{
					goto __obf_state_2062_4;
				}
				return;
			__obf_state_2062_5:
				if (!MemoryPackFormatterProvider.IsRegistered<FlowScriptState[]>())
				{
					goto __obf_state_2062_1;
				}
				goto IL_006b;
			__obf_state_2062_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowScriptState[]>)(new ArrayFormatter<FlowScriptState>()));
				goto IL_006b;
			__obf_state_2062_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
				return;
			__obf_state_2062_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FlowScriptState>())
					{
						goto __obf_state_2062_3;
					}
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_2062_5;
			IL_006b:
				goto __obf_state_2062_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowScriptState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.tag);
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WritePackable(in value._flowScript);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlowScriptState? value)
		{
			int num = 53;
			SkillGraph flowScript = default;
			byte b2 = default;
			byte b = default;
			int iD = default;
			int num3 = default;
			int num2 = default;
			List<BBMappingParameter> list = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					value._flowScript = flowScript;
					return;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FlowScriptState)), ((b2)), ((b)));
					return;
				case 19:
					value._ID = iD;
					goto IL_049f;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0a18;
				case 35:
					value._ID = iD;
					goto IL_0786;
				case 21:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 54);
					break;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0a18;
				case 41:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_02d7;
				case 3:
					num = ((value == null) ? 20 : 8);
					break;
				case 34:
					value._grouptag = grouptag;
					goto IL_0115;
				case 6:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_067b;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 60;
						break;
					}
					goto IL_0a18;
				case 32:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0513;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					if (b != 8)
					{
					}
					goto IL_0a18;
				case 43:
					value._tag = text2;
					goto IL_0195;
				case 42:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0613;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_0a18;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0a18;
				case 36:
					value._name = text;
					goto IL_02f2;
				case 61:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0254;
				case 46:
					value._variablesMap = list;
					goto IL_0254;
				case 7:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0a33;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0a18;
				case 57:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num2;
					value._variablesMap = list;
					value._flowScript = flowScript;
					return;
				case 44:
					value._variablesMap = list;
					goto IL_02d7;
				case 38:
					value = new FlowScriptState();
					num = (MemoryPackSerializer.release ? 6 : 7);
					break;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0a18;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0a18;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0195;
				case 4:
					value.tag = num2;
					goto IL_0749;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 50;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 21;
					break;
				case 40:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 48:
					value._flowScript = flowScript;
					return;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out iD, out num2);
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref reader);
					flowScript = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<SkillGraph>();
					goto IL_0493;
				case 54:
					num = ((b <= b2) ? 26 : 13);
					break;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					_ = 8;
					goto IL_0a18;
				case 12:
					value._UID = uID;
					goto IL_0a33;
				case 22:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_0a18;
				case 37:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_0a18;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					flowScript = value._flowScript;
					goto IL_0318;
				case 30:
					value.tag = num2;
					goto IL_04b7;
				case 50:
					value = null;
					return;
				case 59:
					value._tag = text2;
					goto IL_0513;
				case 58:
					value._UID = uID;
					goto IL_067b;
				case 0:
					value._grouptag = grouptag;
					goto IL_0613;
				case 27:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					flowScript = value._flowScript;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					goto IL_0248;
				case 25:
					value._name = text;
					goto IL_0890;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0a18;
				case 56:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0890;
				case 29:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0115;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0a18;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0a18;
				case 33:
					if (value != null)
					{
						goto IL_0248;
					}
					goto IL_0493;
				case 9:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0749;
				case 24:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04b7;
				case 23:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02f2;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0a18;
				case 26:
					num = ((value == null) ? 17 : 5);
					break;
				case 45:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0786;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					flowScript = null;
					goto IL_0318;
				case 15:
					{
						if (5 <= b)
						{
							num = 19;
							break;
						}
						goto IL_049f;
					}
					IL_02d7:
					num = 27;
					break;
					IL_0a33:
					num = 56;
					break;
					IL_0254:
					num = 40;
					break;
					IL_02f2:
					num = 29;
					break;
					IL_0890:
					num = 42;
					break;
					IL_0248:
					num = 57;
					break;
					IL_049f:
					num = 24;
					break;
					IL_04b7:
					num = 61;
					break;
					IL_0318:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 18);
						break;
					}
					goto IL_0a18;
					IL_0613:
					num = 52;
					break;
					IL_0195:
					num = 45;
					break;
					IL_0513:
					num = 15;
					break;
					IL_0493:
					num = 38;
					break;
					IL_067b:
					num = 23;
					break;
					IL_0786:
					num = 9;
					break;
					IL_0749:
					num = 41;
					break;
					IL_0115:
					num = 32;
					break;
					IL_0a18:
					num = 33;
					break;
				}
			}
		}
	}
}
