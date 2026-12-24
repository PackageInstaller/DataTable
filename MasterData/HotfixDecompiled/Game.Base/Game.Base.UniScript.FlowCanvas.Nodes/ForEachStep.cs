namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Enumerate a value (usualy a list or array) for each of it's elements. Remember that you can also enumerate a Transform for it's children.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[ContextDefinedInputs(new Type[] { typeof(IEnumerable) })]
	[ContextDefinedOutputs(new Type[] { typeof(object) })]
	[MemoryPackable(GenerateType.Object)]
	public class ForEachStep : FlowControlNode, IMemoryPackable<ForEachStep>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForEachStepFormatter : MemoryPackFormatter<ForEachStep>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEachStep value)
			{
				ForEachStep.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ForEachStep value)
			{
				ForEachStep.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ForEachStep?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Step>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ForEachStep <>4__this;

			public Flow f;

			private IEnumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ForEachStep forEachStep = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_018c;
					}
					int num2 = 3;
					ForEachStep forEachStep3 = default;
					int num4 = default;
					IEnumerable enumerable = default;
					ForEachStep forEachStep5 = default;
					int num6 = default;
					while (true)
					{
						ForEachStep forEachStep2;
						int num3;
						ForEachStep forEachStep4;
						int num5;
						switch (num2)
						{
						case 1:
							forEachStep3.currentIndex = num4;
							enumerable = ((ValueInput<IEnumerable>)(forEachStep._list)).value;
							num2 = ((enumerable != null) ? 4 : 2);
							continue;
						case 0:
							forEachStep2 = forEachStep3;
							num3 = TraceRt.WI((num4), (ExprUtility.Xor((-1142459680), (-1157233081))));
							goto IL_015b;
						case 5:
							forEachStep5._continue = (byte)num6 != 0;
							<>7__wrap1 = enumerable.GetEnumerator();
							break;
						case 4:
							forEachStep4 = forEachStep;
							num5 = 0;
							if (TraceRt.On)
							{
								num6 = num5;
								forEachStep5 = forEachStep4;
								num2 = 6;
								continue;
							}
							goto IL_017b;
						case 2:
							((FlowOutput)(forEachStep._fFinish)).Call((f));
							goto end_IL_0037;
						case 6:
							forEachStep4 = forEachStep5;
							num5 = TraceRt.WI((num6), (222444972));
							goto IL_017b;
						default:
							{
								forEachStep2 = forEachStep;
								num3 = -1;
								if (TraceRt.On)
								{
									num4 = num3;
									forEachStep3 = forEachStep2;
									num2 = 0;
									continue;
								}
								goto IL_015b;
							}
							IL_015b:
							num4 = num3;
							forEachStep3 = forEachStep2;
							num2 = 1;
							continue;
							IL_017b:
							num6 = num5;
							forEachStep5 = forEachStep4;
							num2 = 5;
							continue;
						}
						goto IL_018c;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_018c:
					try
					{
						if (num != 0)
						{
							goto IL_0202;
						}
						num2 = 3;
						goto IL_0198;
						IL_0198:
						ForEachStep forEachStep9 = default;
						int num10 = default;
						ETTask<bool> eTTask = default;
						object current = default;
						int num7 = default;
						ForEachStep forEachStep6 = default;
						ForEachStep forEachStep11 = default;
						object obj2 = default;
						while (true)
						{
							ForEachStep forEachStep7;
							int num8;
							ForEachStep forEachStep8;
							int num9;
							ForEachStep forEachStep10;
							object obj;
							switch (num2)
							{
							case 0:
								forEachStep9.currentIndex = num10;
								((FlowOutput)(forEachStep._fCurrent)).Call((f));
								goto IL_0366;
							case 10:
								eTTask = ((ETTask<bool>)(((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(((Node)(forEachStep)).graph.cancellationToken)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_02e0;
							default:
								current = <>7__wrap1.Current;
								forEachStep7 = forEachStep;
								num8 = 0;
								if (TraceRt.On)
								{
									num7 = num8;
									forEachStep6 = forEachStep7;
									num2 = 1;
									continue;
								}
								goto IL_0401;
							case 8:
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									goto IL_0366;
								}
								goto end_IL_002b;
							case 12:
								forEachStep11.currentObject = obj2;
								forEachStep8 = forEachStep;
								num9 = forEachStep.currentIndex + (1);
								if (TraceRt.On)
								{
									num10 = num9;
									forEachStep9 = forEachStep8;
									num2 = 5;
									continue;
								}
								goto IL_0441;
							case 11:
								forEachStep10 = forEachStep11;
								obj = obj2;
								TraceRt.WO((obj), (51549658));
								goto IL_0421;
							case 4:
								forEachStep6._continue = (byte)num7 != 0;
								forEachStep10 = forEachStep;
								obj = current;
								if (TraceRt.On)
								{
									obj2 = obj;
									forEachStep11 = forEachStep10;
									num2 = 11;
									continue;
								}
								goto IL_0421;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(ForEachStep.<Step>d__7*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 6:
								if (!forEachStep._continue)
								{
									num2 = 10;
									continue;
								}
								break;
							case 5:
								forEachStep8 = forEachStep9;
								num9 = TraceRt.WI((num10), (522142904));
								goto IL_0441;
							case 1:
								forEachStep7 = forEachStep6;
								num8 = TraceRt.WI((num7), (156728023));
								goto IL_0401;
							case 7:
								if (<>7__wrap1.MoveNext())
								{
									num2 = 9;
									continue;
								}
								goto end_IL_0198;
							case 3:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02e0;
								}
								IL_0401:
								num7 = num8;
								forEachStep6 = forEachStep7;
								num2 = 4;
								continue;
								IL_0366:
								num2 = 6;
								continue;
								IL_0421:
								obj2 = obj;
								forEachStep11 = forEachStep10;
								num2 = 12;
								continue;
								IL_02e0:
								num2 = 8;
								continue;
								IL_0441:
								num10 = num9;
								forEachStep9 = forEachStep8;
								num2 = 0;
								continue;
							}
							goto IL_0202;
							continue;
							end_IL_0198:
							break;
						}
						goto end_IL_018c;
						IL_0202:
						num2 = 7;
						goto IL_0198;
						end_IL_018c:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_04a9;
								}
								break;
							case 0:
								if (<>7__wrap1 is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
							break;
							IL_04a9:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = null;
						((FlowOutput)(forEachStep._fFinish)).Call((f));
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private object currentObject;

		private int currentIndex;

		private bool _continue;

		private ValueInput<IEnumerable> _list;

		private FlowOutput _fFinish;

		private FlowOutput _fCurrent;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0096;
			IL_0096:
			num = 7;
			goto IL_0008;
			IL_0008:
			ForEachStep forEachStep4 = default;
			ValueInput<IEnumerable> valueInput = default;
			ForEachStep forEachStep = default;
			FlowOutput flowOutput = default;
			ForEachStep forEachStep2 = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				ForEachStep forEachStep6;
				ValueInput<IEnumerable> valueInput2;
				ForEachStep forEachStep3;
				FlowOutput flowOutput3;
				ForEachStep forEachStep5;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 4:
					forEachStep6 = forEachStep4;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (459777221));
					goto IL_018a;
				case 5:
					forEachStep3 = forEachStep;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (76529048));
					goto IL_01c2;
				case 6:
					forEachStep5 = forEachStep2;
					flowOutput4 = flowOutput2;
					TraceRt.WO((flowOutput4), (301828325));
					goto IL_01a5;
				case 7:
					forEachStep6 = this;
					valueInput2 = ((FlowNode)(this)).AddValueInput<IEnumerable>((string)("Value"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						forEachStep4 = forEachStep6;
						num = 4;
						continue;
					}
					goto IL_018a;
				case 1:
					forEachStep4._list = valueInput;
					((FlowNode)(this)).AddValueOutput((string)("Current"), (ValueHandler<object>)((ValueHandler<object>)(() => currentObject)), (string)(""));
					((FlowNode)(this)).AddValueOutput((string)("Index"), (ValueHandler<int>)((ValueHandler<int>)(() => currentIndex)), (string)(""));
					forEachStep5 = this;
					flowOutput4 = ((FlowNode)(this)).AddFlowOutput((string)("Do"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						forEachStep2 = forEachStep5;
						num = 6;
						continue;
					}
					goto IL_01a5;
				case 2:
					forEachStep2._fCurrent = flowOutput2;
					forEachStep3 = this;
					flowOutput3 = ((FlowNode)(this)).AddFlowOutput((string)("Done"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						forEachStep = forEachStep3;
						num = 5;
						continue;
					}
					goto IL_01c2;
				case 3:
					{
						forEachStep._fFinish = flowOutput;
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
						{
							int num2;
							if (TraceRt.On)
							{
								num2 = 1;
								goto IL_0008;
							}
							goto IL_0037;
							IL_0037:
							num2 = 0;
							goto IL_0008;
							IL_0008:
							switch (num2)
							{
							case 0:
								((ETTask)(((ForEachStep)(this)).Step((f)))).Coroutine();
								return;
							}
							TraceRt.E0((479372413));
							goto IL_0037;
						})), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("Next"), (FlowHandler)((FlowHandler)((Flow f) =>
						{
							int num2;
							if (TraceRt.On)
							{
								num2 = 3;
								goto IL_0008;
							}
							goto IL_0058;
							IL_0058:
							num2 = 2;
							goto IL_0008;
							IL_0008:
							int num3 = default;
							ForEachStep forEachStep7 = default;
							while (true)
							{
								ForEachStep forEachStep8;
								int num4;
								switch (num2)
								{
								case 2:
									forEachStep8 = this;
									num4 = 1;
									if (TraceRt.On)
									{
										num3 = num4;
										forEachStep7 = forEachStep8;
										num2 = 0;
										continue;
									}
									goto IL_008c;
								case 0:
									forEachStep8 = forEachStep7;
									num4 = TraceRt.WI((num3), (132908698));
									goto IL_008c;
								case 1:
									{
										forEachStep7._continue = (byte)num3 != 0;
										return;
									}
									IL_008c:
									num3 = num4;
									forEachStep7 = forEachStep8;
									num2 = 1;
									continue;
								}
								break;
							}
							TraceRt.E0((400750087));
							goto IL_0058;
						})), (string)(""));
						return;
					}
					IL_01c2:
					flowOutput = flowOutput3;
					forEachStep = forEachStep3;
					num = 3;
					continue;
					IL_018a:
					valueInput = valueInput2;
					forEachStep4 = forEachStep6;
					num = 1;
					continue;
					IL_01a5:
					flowOutput2 = flowOutput4;
					forEachStep2 = forEachStep5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((213292019));
			goto IL_0096;
		}

		[AsyncStateMachine(typeof(<Step>d__7))]
		private unsafe ETTask Step(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<Step>d__7 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.f = f;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ForEachStep.<Step>d__7*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((2064720533), (27621370))));
			goto IL_0038;
		}

		public override Type GetNodeWildDefinitionType()
		{
			return typeof(IEnumerable);
		}

		static ForEachStep()
		{
			ForEachStep.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_90_default;
			__obf_state_90_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ForEachStep[]>())
				{
					goto __obf_state_90_3;
				}
				goto IL_0063;
			__obf_state_90_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForEachStep[]>)(new ArrayFormatter<ForEachStep>()));
				goto IL_0063;
			__obf_state_90_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_90_0;
				}
				return;
			__obf_state_90_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_90_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ForEachStep>())
				{
					goto __obf_state_90_1;
				}
				goto IL_009b;
			__obf_state_90_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForEachStep>)(new ForEachStepFormatter()));
					goto IL_009b;
				}
			IL_009b:
				goto __obf_state_90_4;
			IL_0063:
				goto __obf_state_90_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEachStep? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForEachStep? value)
		{
			int num = 27;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					num = ((value == null) ? 16 : 43);
					break;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_036f;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_01b0;
				case 41:
					value._UID = uID;
					goto IL_063b;
				case 30:
					num = ((value != null) ? 28 : 40);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 15;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 13;
					break;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_058c;
				case 6:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05bf;
				case 36:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_06ea;
				case 15:
					value = null;
					return;
				case 22:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0540;
				case 53:
					value._grouptag = grouptag;
					goto IL_073e;
				case 12:
					value.nodeIndex = num2;
					return;
				case 38:
					value._UID = uID;
					goto IL_0702;
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_01b0;
				case 35:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 1:
					value._ID = iD;
					goto IL_0332;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_01b0;
				case 10:
					value._tag = text2;
					goto IL_06f6;
				case 47:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 13:
					b2 = (byte)num3;
					num = ((b != b2) ? 45 : 30);
					break;
				case 16:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_058c;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_01b0;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_01b0;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_01b0;
				case 50:
					value._tag = text2;
					goto IL_06ea;
				case 31:
					value = new ForEachStep();
					num = (MemoryPackSerializer.release ? 20 : 4);
					break;
				case 55:
					value._grouptag = grouptag;
					goto IL_033e;
				case 42:
					value.nodeIndex = num2;
					return;
				case 19:
					if (value != null)
					{
						goto IL_036f;
					}
					goto IL_07a3;
				case 32:
					value._name = text;
					goto IL_05bf;
				case 25:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0773;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_01b0;
				case 18:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_033e;
				case 45:
					num = ((b <= b2) ? 24 : 0);
					break;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0475;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_01b0;
				case 49:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0475;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_01b0;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_01b0;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0773;
				case 34:
					value._ID = iD;
					goto IL_0825;
				case 26:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_01b0;
				case 7:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0332;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForEachStep)), ((b2)), ((b)));
					return;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_063b;
				case 20:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0702;
				case 21:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_01b0;
				case 39:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0825;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_01b0;
				case 23:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_073e;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07a3;
				case 8:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_06f6;
				case 11:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_01b0;
				case 17:
					{
						value._name = text;
						goto IL_0540;
					}
					IL_01b0:
					num = 19;
					break;
					IL_0702:
					num = 6;
					break;
					IL_073e:
					num = 36;
					break;
					IL_0825:
					num = 25;
					break;
					IL_0540:
					num = 18;
					break;
					IL_0475:
					num = 35;
					break;
					IL_06ea:
					num = 39;
					break;
					IL_05bf:
					num = 23;
					break;
					IL_0773:
					num = 47;
					break;
					IL_07a3:
					num = 31;
					break;
					IL_033e:
					num = 8;
					break;
					IL_058c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 52 : 26);
						break;
					}
					goto IL_01b0;
					IL_036f:
					num = 44;
					break;
					IL_063b:
					num = 22;
					break;
					IL_06f6:
					num = 7;
					break;
					IL_0332:
					num = 49;
					break;
				}
			}
		}
	}
}
