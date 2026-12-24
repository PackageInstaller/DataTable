namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("On Variable Change", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Other")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Called when the target variable change. (Not whenever it is set).", "")]
	[MemoryPackable(GenerateType.Object)]
	public class VariableChangedEvent : EventNode, IMemoryPackable<VariableChangedEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class VariableChangedEventFormatter : MemoryPackFormatter<VariableChangedEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VariableChangedEvent value)
			{
				VariableChangedEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref VariableChangedEvent value)
			{
				VariableChangedEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(VariableChangedEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("targetVariable")]
		[MemoryPackOrder(0)]
		public BBObjectParameter targetVariable;

		private FlowOutput fOut;

		private object newValue;

		public override string name => ZString.Format((string)("{0} [{1}]"), (string)(((EventNode)(this)).name), (BBObjectParameter)(targetVariable));

		public override void OnGraphStarted()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Variable)(((BBParameter)(targetVariable)).varRef)).onValueChanged -= (Action<object>)(new Action<object>(OnValueChanged));
					((Variable)(((BBParameter)(targetVariable)).varRef)).onValueChanged += (Action<object>)(new Action<object>(OnValueChanged));
					return;
				}
				if (((BBParameter)(targetVariable)).varRef != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 3;
			goto IL_000b;
			IL_000b:
			object obj = default;
			VariableChangedEvent variableChangedEvent = default;
			while (true)
			{
				VariableChangedEvent variableChangedEvent2;
				object obj2;
				switch (num)
				{
				case 2:
					variableChangedEvent2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						variableChangedEvent = variableChangedEvent2;
						num = 5;
						continue;
					}
					goto IL_00f5;
				case 3:
					if (((BBParameter)(targetVariable)).varRef != null)
					{
						num = 0;
						continue;
					}
					goto IL_00dd;
				case 0:
					((Variable)(((BBParameter)(targetVariable)).varRef)).onValueChanged -= (Action<object>)(new Action<object>(OnValueChanged));
					goto IL_00dd;
				case 5:
					variableChangedEvent2 = variableChangedEvent;
					obj2 = obj;
					TraceRt.WO((obj2), (127438556));
					goto IL_00f5;
				case 4:
					{
						variableChangedEvent.newValue = obj;
						return;
					}
					IL_00f5:
					obj = obj2;
					variableChangedEvent = variableChangedEvent2;
					num = 4;
					continue;
					IL_00dd:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-799322065), (991566717))));
			goto IL_00c7;
		}

		protected override void RegisterPorts()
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
			VariableChangedEvent variableChangedEvent = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				VariableChangedEvent variableChangedEvent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					variableChangedEvent2 = variableChangedEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (266192627));
					goto IL_0091;
				case 1:
					variableChangedEvent2 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						variableChangedEvent = variableChangedEvent2;
						num = 2;
						continue;
					}
					goto IL_0091;
				case 3:
					{
						variableChangedEvent.fOut = flowOutput;
						((FlowNode)(this)).AddValueOutput((string)("Value"), (Type)(((BBParameter)(targetVariable)).varType), (ValueHandlerObject)((ValueHandlerObject)(() => newValue)), (string)(""));
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					variableChangedEvent = variableChangedEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((400397969));
			goto IL_0029;
		}

		private void OnValueChanged(object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 2;
			goto IL_0008;
			IL_0008:
			VariableChangedEvent variableChangedEvent = default;
			object obj = default;
			while (true)
			{
				VariableChangedEvent variableChangedEvent2;
				object obj2;
				switch (num)
				{
				case 1:
					variableChangedEvent2 = variableChangedEvent;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Add((-2045854309), (-1895206531))));
					goto IL_0083;
				case 2:
					variableChangedEvent2 = this;
					obj2 = value;
					if (TraceRt.On)
					{
						obj = obj2;
						variableChangedEvent = variableChangedEvent2;
						num = 1;
						continue;
					}
					goto IL_0083;
				case 3:
					{
						variableChangedEvent.newValue = obj;
						((FlowOutput)(fOut)).Call((default));
						return;
					}
					IL_0083:
					obj = obj2;
					variableChangedEvent = variableChangedEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((365221138));
			goto IL_0043;
		}

		private void OnVariableRefChange(Variable newVarRef)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (newVarRef != null)
					{
						goto IL_0074;
					}
					return;
				case 1:
					((BBObjectParameter)(targetVariable)).SetType((Type)(((Variable)(newVarRef)).varType));
					((FlowNode)(this)).GatherPorts();
					return;
				}
				break;
				IL_0074:
				num = 1;
			}
			TraceRt.E0((166282595));
			goto IL_006c;
		}

		static VariableChangedEvent()
		{
			VariableChangedEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<VariableChangedEvent[]>())
					{
						num = 3;
						continue;
					}
					goto IL_0037;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<VariableChangedEvent>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VariableChangedEvent>)(new VariableChangedEventFormatter()));
					break;
				case 3:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<VariableChangedEvent[]>)(new ArrayFormatter<VariableChangedEvent>()));
						goto IL_0037;
					}
					IL_0037:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VariableChangedEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WritePackable(in value.targetVariable);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref VariableChangedEvent? value)
		{
			int num = 31;
			BBObjectParameter bBObjectParameter = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					value._tag = text2;
					goto IL_09ae;
				case 34:
					value.targetVariable = bBObjectParameter;
					goto IL_08b5;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bBObjectParameter = value.targetVariable;
					num2 = value.nodeIndex;
					goto IL_0377;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_08fb;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 9;
					}
					else
					{
						num = 27;
					}
					break;
				case 33:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_08fb;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_08fb;
				case 27:
					value = null;
					return;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_08fb;
				case 60:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08a9;
				case 11:
					value._tag = text2;
					goto IL_06c6;
				case 1:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_089d;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_08fb;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0891;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_08fb;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_0815;
				case 38:
					value._grouptag = grouptag;
					goto IL_08a9;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_08fb;
				case 51:
					num = ((b <= b2) ? 30 : 6);
					break;
				case 40:
					value._grouptag = grouptag;
					goto IL_089d;
				case 20:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 42:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_08fb;
				case 36:
					value.nodeIndex = num2;
					return;
				case 29:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_072e;
				case 58:
					value._UID = uID;
					goto IL_0891;
				case 55:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_08fb;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 51);
					break;
				case 8:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_043e;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_08fb;
				case 21:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_08fb;
				case 57:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_07ad;
				case 44:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07e2;
				case 43:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0560;
				case 49:
					value._name = text;
					goto IL_07e2;
				case 35:
					value._ID = iD;
					goto IL_03fd;
				case 59:
					value = new VariableChangedEvent();
					num = (MemoryPackSerializer.release ? 32 : 8);
					break;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.targetVariable = bBObjectParameter;
					value.nodeIndex = num2;
					return;
				case 54:
					value._name = text;
					goto IL_072e;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bBObjectParameter = value.targetVariable;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07a1;
				case 13:
					if (value == null)
					{
						goto IL_038e;
					}
					goto IL_07a1;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_08fb;
				case 18:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_08fb;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_06c6;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					bBObjectParameter = null;
					num2 = 0;
					goto IL_0377;
				case 30:
					num = ((value != null) ? 41 : 7);
					break;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_08fb;
				case 17:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_036b;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_08fb;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_07ad;
				case 0:
					value._ID = iD;
					goto IL_0560;
				case 48:
					value.targetVariable = bBObjectParameter;
					goto IL_036b;
				case 24:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_08fb;
				case 16:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_09ae;
				case 5:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_08b5;
				case 3:
					num = ((value == null) ? 23 : 25);
					break;
				case 23:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					bBObjectParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_038e;
				case 4:
					value.nodeIndex = num2;
					return;
				case 61:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03fd;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(VariableChangedEvent)), ((b2)), ((b)));
					return;
				case 10:
					value._UID = uID;
					goto IL_043e;
				case 19:
					{
						if (6 <= b)
						{
							num = 46;
							break;
						}
						goto IL_0815;
					}
					IL_0377:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 22);
						break;
					}
					goto IL_08fb;
					IL_0815:
					num = 5;
					break;
					IL_036b:
					num = 55;
					break;
					IL_08b5:
					num = 20;
					break;
					IL_09ae:
					num = 43;
					break;
					IL_0891:
					num = 29;
					break;
					IL_038e:
					num = 59;
					break;
					IL_07a1:
					num = 47;
					break;
					IL_08fb:
					num = 13;
					break;
					IL_03fd:
					num = 19;
					break;
					IL_0560:
					num = 57;
					break;
					IL_089d:
					num = 15;
					break;
					IL_07e2:
					num = 1;
					break;
					IL_07ad:
					num = 17;
					break;
					IL_06c6:
					num = 61;
					break;
					IL_043e:
					num = 44;
					break;
					IL_08a9:
					num = 16;
					break;
					IL_072e:
					num = 60;
					break;
				}
			}
		}
	}
}
