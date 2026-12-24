namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Enumerate a value (usualy a list or array) for each of it's elements", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class ForEachStep<T> : FlowControlNode, IMemoryPackable<ForEachStep<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForEachStepFormatter : MemoryPackFormatter<ForEachStep<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEachStep<T> value)
			{
				ForEachStep<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ForEachStep<T> value)
			{
				ForEachStep<T>.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Step>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ForEachStep<T> <>4__this;

			public Flow f;

			private List<T>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				ForEachStep<T> forEachStep = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00a8;
					}
					int num2 = -1;
					if (TraceRt.On)
					{
						num2 = TraceRt.WI((num2), (ExprUtility.Add((1441964300), (-1294817561))));
					}
					forEachStep.currentIndex = num2;
					List<T> value = forEachStep._list.value;
					if (value != null)
					{
						int num3 = 0;
						if (TraceRt.On)
						{
							num3 = TraceRt.WI((num3), (141783418));
						}
						forEachStep._continue = (byte)num3 != 0;
						<>7__wrap1 = value.GetEnumerator();
						goto IL_00a8;
					}
					((FlowOutput)(forEachStep._fFinish)).Call((f));
					goto end_IL_000e;
					IL_00a8:
					try
					{
						if (num != 0)
						{
							goto IL_01fd;
						}
						ETTask<bool> awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01df;
						IL_01df:
						if (((ETTask<bool>)(awaiter)).GetResult())
						{
							goto IL_01f2;
						}
						goto end_IL_000e;
						IL_01fd:
						if (<>7__wrap1.MoveNext())
						{
							T current = <>7__wrap1.Current;
							int num4 = 0;
							if (TraceRt.On)
							{
								num4 = TraceRt.WI((num4), (170529707));
							}
							forEachStep._continue = (byte)num4 != 0;
							if (TraceRt.On)
							{
								TraceRt.WS((284506067));
							}
							forEachStep.currentObject = current;
							int num5 = forEachStep.currentIndex + (1);
							if (TraceRt.On)
							{
								num5 = TraceRt.WI((num5), (210862226));
							}
							forEachStep.currentIndex = num5;
							((FlowOutput)(forEachStep._fCurrent)).Call((f));
							goto IL_01f2;
						}
						goto end_IL_00a8;
						IL_01f2:
						if (!forEachStep._continue)
						{
							awaiter = ((ETTask<bool>)(((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(((Node)(forEachStep)).graph.cancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01df;
						}
						goto IL_01fd;
						end_IL_00a8:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
						}
					}
					<>7__wrap1 = default;
					((FlowOutput)(forEachStep._fFinish)).Call((f));
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		private T currentObject;

		private int currentIndex;

		private bool _continue;

		private ValueInput<List<T>> _list;

		private FlowOutput _fFinish;

		private FlowOutput _fCurrent;

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((47885126));
			}
			ValueInput<List<T>> valueInput = AddValueInput<List<T>>("Value");
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (0x2C671A3 ^ 114277027));
			}
			_list = valueInput;
			AddValueOutput("Current", () => currentObject);
			((FlowNode)(this)).AddValueOutput((string)("Index"), (ValueHandler<int>)((ValueHandler<int>)(() => currentIndex)), (string)(""));
			FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Do"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (ExprUtility.Multiply((1406976649), (31938374))));
			}
			_fCurrent = flowOutput;
			FlowOutput flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Done"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput2), (371669739));
			}
			_fFinish = flowOutput2;
			((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((418243515));
				}
				((ETTask)(Step(f))).Coroutine();
			})), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("Next"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((286433548));
				}
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (ExprUtility.Multiply((1319128835), (2096741920))));
				}
				_continue = (byte)num != 0;
			})), (string)(""));
		}

		[AsyncStateMachine(typeof(ForEachStep<>.<Step>d__7))]
		private unsafe ETTask Step(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((665962328), (-620675865))));
			}
			<Step>d__7 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.f = f;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		static ForEachStep()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ForEachStep<T>>())
			{
				MemoryPackFormatterProvider.Register(new ForEachStepFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ForEachStep<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ForEachStep<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEachStep<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForEachStep<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 7 : 7);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			int num = default;
			string uID;
			string text;
			string grouptag;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_0319;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForEachStep<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num = 0;
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num = value.nodeIndex;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
												if (b != 7)
												{
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
												_ = 7;
											}
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_0319;
				}
			}
			value = new ForEachStep<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value.nodeIndex = num;
				}
			}
			else
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_0319:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value.nodeIndex = num;
		}
	}
}
