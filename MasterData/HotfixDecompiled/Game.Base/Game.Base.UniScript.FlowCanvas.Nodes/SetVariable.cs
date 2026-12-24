namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Set Of Type", 10)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Variables/Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a Blackboard variable value", "")]
	[ContextDefinedInputs(new Type[] { typeof(Wild) })]
	[MemoryPackable(GenerateType.Object)]
	public class SetVariable<T> : ParameterVariableNode, IGenericScript, IMemoryPackable<SetVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetVariableFormatter : MemoryPackFormatter<SetVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetVariable<T> value)
			{
				SetVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SetVariable<T> value)
			{
				SetVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("targetVariable")]
		[MemoryPackOrder(0)]
		public BBParameter<T> targetVariable;

		[fsHideInInspector]
		[fsSerializeAs("operation")]
		[MemoryPackOrder(1)]
		public OperationMethod operation;

		public ValueInput<T> v;

		public FlowOutput outPort;

		public override BBParameter parameter => targetVariable;

		public override string name => ZString.Format((string)("{0}{1}{2}"), (string)(targetVariable.ToString()), (string)(OperationTools.GetOperationString((OperationMethod)((int)operation))), (string)("Value"));

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((379679126));
			}
			FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (414589080));
			}
			outPort = flowOutput;
			ValueInput<T> valueInput = AddValueInput<T>("Value");
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (473710408));
			}
			v = valueInput;
			AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((134192126));
				}
				return targetVariable.value;
			});
			((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((242933198));
				}
				DoSet(v.value);
				((FlowOutput)(outPort)).Call((f));
			})), (string)(""));
		}

		public void DoSet(T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((435869748));
			}
			if (operation != OperationMethod.Set)
			{
				if (typeof(T) == typeof(float))
				{
					targetVariable.value = (T)(object)OperationTools.Operate(((FP)((float)(object)targetVariable.value)), ((FP)((float)(object)value)), (OperationMethod)((int)operation), ((FP)(1908845755)));
				}
				else if (typeof(T) == typeof(int))
				{
					targetVariable.value = (T)(object)OperationTools.Operate(((int)(object)targetVariable.value), ((int)(object)value), (OperationMethod)((int)operation));
				}
				else if (typeof(T) == typeof(FP))
				{
					targetVariable.value = (T)(object)OperationTools.Operate(((FP)(object)targetVariable.value), ((FP)(object)value), (OperationMethod)((int)operation));
				}
				else if (typeof(T) == typeof(TSVector))
				{
					targetVariable.value = (T)(object)OperationTools.Operate(((TSVector)(object)targetVariable.value), ((TSVector)(object)value), (OperationMethod)((int)operation), (1908845755));
				}
				else
				{
					targetVariable.value = value;
				}
			}
			else
			{
				targetVariable.value = value;
			}
		}

		static SetVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SetVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new SetVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SetVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SetVariable<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
			if (!MemoryPackFormatterProvider.IsRegistered<OperationMethod>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OperationMethod>)(new UnmanagedFormatter<OperationMethod>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WritePackable(in value.targetVariable);
			writer.WriteUnmanaged(in value.operation, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetVariable<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 9 : 9);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			BBParameter<T> value2;
			OperationMethod operationMethod = default;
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
					value2 = value.targetVariable;
					operationMethod = value.operation;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					reader.ReadPackable(ref value2);
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_03c8;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				value2 = reader.ReadPackable<BBParameter<T>>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod, int>(out *(OperationMethod*)((UIntPtr)(&operationMethod)), out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetVariable<T>)), ((b2)), ((b)));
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
					value2 = null;
					operationMethod = (OperationMethod)(0);
					num = ExprUtility.Multiply((-1691519837), (0));
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					value2 = value.targetVariable;
					operationMethod = value.operation;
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
												reader.ReadPackable(ref value2);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
													if (b != 8)
													{
														((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
														if (b != 9)
														{
														}
													}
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
												reader.ReadPackable(ref value2);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<OperationMethod>(out *(OperationMethod*)((UIntPtr)(&operationMethod)));
													if (b != 8)
													{
														((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
														_ = 9;
													}
												}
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
					goto IL_03c8;
				}
			}
			value = new SetVariable<T>();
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
					value.targetVariable = value2;
				}
				if (8 <= b)
				{
					value.operation = operationMethod;
				}
				if (9 <= b)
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
					value.targetVariable = value2;
				}
				if (8 <= b)
				{
					value.operation = operationMethod;
				}
				if (9 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_03c8:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value.targetVariable = value2;
			value.operation = operationMethod;
			value.nodeIndex = num;
		}
	}
}
