namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Stops and cease execution of the FlowSript", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Finish : FlowControlNode, IFinishNode, IMemoryPackable<Finish>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FinishFormatter : MemoryPackFormatter<Finish>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Finish value)
			{
				Finish.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Finish value)
			{
				Finish.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Finish?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public Flow f;

			public Finish <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Finish finish = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask<bool> awaiter = default;
					FlowNode flowNode = default;
					Variable<int> variable = default;
					Graph graph = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							awaiter = ((ETTask<bool>)(((FlowNode)(flowNode)).PrepareNode((f)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_026a;
						case 7:
							if (((Variable<int>)(variable)).value > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_010d;
						case 3:
							num2 = ((!(graph is Macro)) ? 4 : 15);
							continue;
						case 0:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026a;
						case 9:
							variable = ((IBlackboard)(((Node)(finish)).graphBlackboard)).GetVariable<int>((string)("DELAY_FINISH_IN_SECONDS"));
							if (variable != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_010d;
						case 11:
							awaiter = ((ETTask<bool>)(((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitAsync(((FP)(((Variable<int>)(variable)).value)), (ETCancellationToken)(((Node)(finish)).graph.cancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0125;
						case 14:
							graph = ((Node)(finish)).graph;
							goto IL_008b;
						case 12:
							((ETTask<bool>)(awaiter)).GetResult();
							break;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 6:
							if (!((ETTask<bool>)(awaiter)).GetResult())
							{
								break;
							}
							goto IL_010d;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 16:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						default:
							num2 = ((num == (1)) ? 16 : 17);
							continue;
						case 13:
							if (((FlowNode)(flowNode)).isPreparing)
							{
								num2 = 5;
								continue;
							}
							goto IL_032d;
						case 17:
							flowNode = ((Flow*)((nint)Unsafe.AsPointer(ref f)))->node as FlowNode;
							if (flowNode != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_032d;
						case 15:
							graph = ((Graph)(graph)).parentGraph;
							goto IL_008b;
						case 2:
							if (Singleton<LogicTimerComponent>.Instance != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_010d;
						case 4:
							{
								((Graph)(graph)).Stop(((((ValueInput<bool>)(finish.success)).value ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_026a:
							num2 = 12;
							continue;
							IL_032d:
							num2 = 9;
							continue;
							IL_010d:
							num2 = 14;
							continue;
							IL_008b:
							num2 = 3;
							continue;
							IL_0125:
							num2 = 6;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public ValueInput<bool> success;

		public FlowInput input;

		public override bool blockOnPrepare => (byte)(1) != 0;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 2;
			goto IL_000b;
			IL_000b:
			Finish finish4 = default;
			ValueInput<bool> valueInput2 = default;
			FlowInput flowInput = default;
			Finish finish = default;
			while (true)
			{
				Finish finish2;
				FlowInput flowInput2;
				Finish finish3;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 1:
					finish4.success = valueInput2;
					finish2 = this;
					flowInput2 = ((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput2;
						finish = finish2;
						num = 3;
						continue;
					}
					goto IL_011f;
				case 4:
					finish3 = finish4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (130346679));
					goto IL_0104;
				case 2:
					finish3 = this;
					valueInput = ((ValueInput<bool>)(((FlowNode)(this)).AddValueInput<bool>((string)("Success"), (string)("")))).SetDefaultAndSerializedValue((((byte)(1))) != 0);
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						finish4 = finish3;
						num = 4;
						continue;
					}
					goto IL_0104;
				case 3:
					finish2 = finish;
					flowInput2 = flowInput;
					TraceRt.WO((flowInput2), (363492369));
					goto IL_011f;
				case 0:
					{
						finish.input = flowInput;
						return;
					}
					IL_011f:
					flowInput = flowInput2;
					finish = finish2;
					num = 0;
					continue;
					IL_0104:
					valueInput2 = valueInput;
					finish4 = finish3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((438380772));
			goto IL_002b;
		}

		private void Exec(Flow f)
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
				((Finish)(this)).ExecAsync((f));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((366379553), (-1195330162))));
			goto IL_0029;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		private void ExecAsync(Flow f)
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
			{
				<ExecAsync>d__6 stateMachine = default;
				stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.f = f;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return;
			}
			}
			TraceRt.E0((9428992));
			goto IL_0020;
		}

		static Finish()
		{
			Finish.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_94_default;
			__obf_state_94_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_94_2;
				}
				return;
			__obf_state_94_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Finish>)(new FinishFormatter()));
				goto IL_0076;
			__obf_state_94_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Finish[]>())
				{
					goto __obf_state_94_5;
				}
				goto IL_0029;
			__obf_state_94_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_94_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Finish[]>)(new ArrayFormatter<Finish>()));
				goto IL_0029;
			__obf_state_94_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Finish>())
					{
						goto __obf_state_94_0;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_94_1;
			IL_0029:
				goto __obf_state_94_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Finish? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Finish? value)
		{
			int num = 55;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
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
					goto IL_0589;
				case 50:
					num = ((b <= b2) ? 7 : 24);
					break;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_07fb;
				case 33:
					value._name = text;
					goto IL_07ef;
				case 4:
					value._name = text;
					goto IL_00f3;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06b0;
				case 23:
					value._grouptag = grouptag;
					goto IL_086d;
				case 35:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_07fb;
				case 51:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01b1;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07fb;
				case 48:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_07fb;
				case 17:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_00ff;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_07fb;
				case 26:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 9:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_07ef;
				case 28:
					value = new Finish();
					num = (MemoryPackSerializer.release ? 17 : 20);
					break;
				case 39:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 7:
					num = ((value != null) ? 16 : 47);
					break;
				case 44:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 22;
						break;
					}
					goto IL_07fb;
				case 0:
					value._grouptag = grouptag;
					goto IL_031a;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0382;
				case 46:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_086d;
				case 54:
					value._tag = text2;
					goto IL_0613;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_07fb;
				case 12:
					value._ID = iD;
					goto IL_04b1;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_07fb;
				case 25:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_077c;
				case 15:
					value.nodeIndex = num2;
					return;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_07fb;
				case 18:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0613;
				case 14:
					value._tag = text2;
					goto IL_0382;
				case 43:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_07fb;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_07fb;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_07fb;
				case 5:
					if (value == null)
					{
						goto IL_0270;
					}
					goto IL_0589;
				case 29:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_090d;
				case 32:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0270;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 52;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 19;
					break;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_01b1;
				case 52:
					value = null;
					return;
				case 36:
					value.nodeIndex = num2;
					return;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 50);
					break;
				case 3:
					num = ((value != null) ? 42 : 32);
					break;
				case 6:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_00f3;
				case 31:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_04b1;
				case 37:
					value._UID = uID;
					goto IL_03c3;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 49;
						break;
					}
					goto IL_07fb;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 10:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_031a;
				case 8:
					value._UID = uID;
					goto IL_00ff;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Finish)), ((b2)), ((b)));
					return;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_090d;
				case 27:
					value._ID = iD;
					goto IL_077c;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_03c3;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_07fb;
				case 16:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_06b0;
					}
					IL_086d:
					num = 18;
					break;
					IL_03c3:
					num = 9;
					break;
					IL_06b0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 44 : 43);
						break;
					}
					goto IL_07fb;
					IL_07fb:
					num = 5;
					break;
					IL_00f3:
					num = 46;
					break;
					IL_090d:
					num = 39;
					break;
					IL_0270:
					num = 28;
					break;
					IL_00ff:
					num = 6;
					break;
					IL_07ef:
					num = 10;
					break;
					IL_077c:
					num = 51;
					break;
					IL_04b1:
					num = 29;
					break;
					IL_01b1:
					num = 26;
					break;
					IL_0613:
					num = 25;
					break;
					IL_0589:
					num = 41;
					break;
					IL_0382:
					num = 31;
					break;
					IL_031a:
					num = 21;
					break;
				}
			}
		}
	}
}
