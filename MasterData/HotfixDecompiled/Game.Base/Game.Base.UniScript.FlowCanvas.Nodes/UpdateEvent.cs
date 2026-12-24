namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("On Update", 7)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Called per-frame.\nUpdate Interval optionally determines the period in seconds every which update is called. Leave at 0 to call update per-frame as normal.", "")]
	[ExecutionPriority(7)]
	[MemoryPackable(GenerateType.Object)]
	public class UpdateEvent : EventNode, IUpdatable, IGraphElement, IMemoryPackable<UpdateEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UpdateEventFormatter : MemoryPackFormatter<UpdateEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UpdateEvent value)
			{
				UpdateEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UpdateEvent value)
			{
				UpdateEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(UpdateEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("updateInterval")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> updateInterval = (BBParameter<FP>)((FP)(0));

		private FlowOutput update;

		private FP lastUpdatedTime;

		private FP currentTime;

		private FP deltaTime;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			UpdateEvent updateEvent = default;
			while (true)
			{
				UpdateEvent updateEvent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					updateEvent2 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						updateEvent = updateEvent2;
						num = 3;
						continue;
					}
					goto IL_0088;
				case 3:
					updateEvent2 = updateEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (24189612));
					goto IL_0088;
				case 0:
					{
						updateEvent.update = flowOutput;
						((FlowNode)(this)).AddValueOutput((string)("CurrentTime"), (ValueHandler<FP>)((ValueHandler<FP>)(() => currentTime)), (string)(""));
						((FlowNode)(this)).AddValueOutput((string)("DeltaTime"), (ValueHandler<FP>)((ValueHandler<FP>)(() => deltaTime)), (string)(""));
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					updateEvent = updateEvent2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((461918710));
			goto IL_0020;
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 3;
			goto IL_0008;
			IL_0008:
			UpdateEvent updateEvent = default;
			FP fP = default;
			while (true)
			{
				UpdateEvent updateEvent2;
				FP fP2;
				switch (num)
				{
				case 1:
					updateEvent2 = updateEvent;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Xor((-1915689592), (-1923457913))));
					goto IL_00a2;
				case 3:
					updateEvent2 = this;
					fP2 = (FP)(-1);
					if (TraceRt.On)
					{
						fP = fP2;
						updateEvent = updateEvent2;
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 2:
					{
						updateEvent.lastUpdatedTime = fP;
						return;
					}
					IL_00a2:
					fP = fP2;
					updateEvent = updateEvent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((943894739), (70579347))));
			goto IL_006d;
		}

		public void Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_01c5;
			IL_01c5:
			num = 4;
			goto IL_000b;
			IL_000b:
			FP fP7 = default;
			FP fP2 = default;
			UpdateEvent updateEvent2 = default;
			UpdateEvent updateEvent6 = default;
			FP fP6 = default;
			FP fP4 = default;
			UpdateEvent updateEvent4 = default;
			while (true)
			{
				UpdateEvent updateEvent;
				FP fP;
				UpdateEvent updateEvent5;
				FP fP5;
				UpdateEvent updateEvent3;
				FP fP3;
				switch (num)
				{
				case 1:
					((FlowOutput)(update)).Call((default));
					return;
				case 5:
					updateEvent = this;
					fP = fP7;
					if (TraceRt.On)
					{
						fP2 = fP;
						updateEvent2 = updateEvent;
						num = 9;
						continue;
					}
					goto IL_0217;
				case 3:
					updateEvent5 = updateEvent6;
					fP5 = __TraceHelpers.W_FP((fP6), (399310197));
					goto IL_0234;
				case 6:
					fP7 = ((Graph)(((Node)(this)).graph)).elapsedTime;
					if ((fP7) > ((((BBParameter<FP>)(updateInterval)).value) + (lastUpdatedTime)))
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					updateEvent6.deltaTime = fP6;
					((FlowOutput)(update)).Call((default));
					updateEvent3 = this;
					fP3 = fP7;
					if (TraceRt.On)
					{
						fP4 = fP3;
						updateEvent4 = updateEvent3;
						num = 8;
						continue;
					}
					goto IL_0252;
				case 10:
					updateEvent2.currentTime = fP2;
					updateEvent5 = this;
					fP5 = (fP7) - (lastUpdatedTime);
					if (TraceRt.On)
					{
						fP6 = fP5;
						updateEvent6 = updateEvent5;
						num = 3;
						continue;
					}
					goto IL_0234;
				case 7:
					updateEvent4.lastUpdatedTime = fP4;
					return;
				case 4:
					num = ((((BBParameter<FP>)(updateInterval)).value) <= ((FP)(0)) ? 1 : 6);
					continue;
				case 8:
					updateEvent3 = updateEvent4;
					fP3 = __TraceHelpers.W_FP((fP4), (502480554));
					goto IL_0252;
				case 9:
					{
						updateEvent = updateEvent2;
						fP = __TraceHelpers.W_FP((fP2), (ExprUtility.Multiply((-438052735), (-1327483449))));
						goto IL_0217;
					}
					IL_0234:
					fP6 = fP5;
					updateEvent6 = updateEvent5;
					num = 2;
					continue;
					IL_0252:
					fP4 = fP3;
					updateEvent4 = updateEvent3;
					num = 7;
					continue;
					IL_0217:
					fP2 = fP;
					updateEvent2 = updateEvent;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((186805028));
			goto IL_01c5;
		}

		static UpdateEvent()
		{
			UpdateEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_86_default;
			__obf_state_86_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_86_5;
				}
				return;
			__obf_state_86_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UpdateEvent>())
				{
					goto __obf_state_86_0;
				}
				goto IL_006e;
			__obf_state_86_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UpdateEvent[]>)(new ArrayFormatter<UpdateEvent>()));
				goto IL_0076;
			__obf_state_86_4:
				if (!MemoryPackFormatterProvider.IsRegistered<UpdateEvent[]>())
				{
					goto __obf_state_86_2;
				}
				goto IL_0076;
			__obf_state_86_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UpdateEvent>)(new UpdateEventFormatter()));
				goto IL_006e;
			__obf_state_86_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_006e:
				goto __obf_state_86_4;
			IL_0076:
				goto __obf_state_86_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UpdateEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value.updateInterval);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UpdateEvent? value)
		{
			int num = 34;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			BBParameter<FP> bBParameter = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((b <= b2) ? 24 : 31);
					break;
				case 6:
					value.nodeIndex = num2;
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_079a;
				case 24:
					num = ((value == null) ? 61 : 22);
					break;
				case 12:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07d4;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_07d4;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_079a;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_079a;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_079a;
				case 60:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05be;
				case 46:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0958;
				case 27:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_094c;
				case 29:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03e7;
				case 55:
					value = new UpdateEvent();
					num = (MemoryPackSerializer.release ? 27 : 59);
					break;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bBParameter = value.updateInterval;
					num2 = value.nodeIndex;
					goto IL_0941;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 23);
					break;
				case 28:
					value.nodeIndex = num2;
					return;
				case 53:
					value = null;
					return;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_0958;
				case 21:
					value._grouptag = grouptag;
					goto IL_09a8;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_079a;
				case 5:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04e3;
				case 23:
					num = ((value != null) ? 51 : 29);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 53;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 2;
					break;
				case 30:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06c7;
				case 36:
					value._grouptag = grouptag;
					goto IL_05b2;
				case 47:
					value.updateInterval = bBParameter;
					goto IL_04e3;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_079a;
				case 49:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_079a;
				case 37:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0169;
				case 8:
					value._ID = iD;
					goto IL_0684;
				case 35:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_079a;
				case 18:
					value._UID = uID;
					goto IL_094c;
				case 43:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0684;
				case 13:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 52;
						break;
					}
					goto IL_079a;
				case 59:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_09da;
				case 41:
					value._tag = text;
					goto IL_0169;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_079a;
				case 44:
					value._tag = text;
					goto IL_06c7;
				case 0:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_05b2;
				case 20:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a25;
				case 48:
					value._name = text2;
					goto IL_0a25;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_079a;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(UpdateEvent)), ((b2)), ((b)));
					return;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_079a;
				case 61:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					bBParameter = null;
					num2 = 0;
					goto IL_0941;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_079a;
				case 11:
					value.updateInterval = bBParameter;
					goto IL_05be;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_079a;
				case 7:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.updateInterval = bBParameter;
					value.nodeIndex = num2;
					return;
				case 25:
					value._name = text2;
					goto IL_059a;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_079a;
				case 51:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bBParameter = value.updateInterval;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_058e;
				case 56:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0151;
				case 10:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_09a8;
				case 32:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 42;
						break;
					}
					goto IL_079a;
				case 58:
					if (value == null)
					{
						goto IL_03e7;
					}
					goto IL_058e;
				case 1:
					value._ID = iD;
					goto IL_0151;
				case 39:
					value._UID = uID;
					goto IL_09da;
				case 26:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_059a;
				case 38:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 15:
					{
						if (8 <= b)
						{
							num = 28;
							break;
						}
						return;
					}
					IL_09a8:
					num = 37;
					break;
					IL_0151:
					num = 12;
					break;
					IL_058e:
					num = 7;
					break;
					IL_059a:
					num = 0;
					break;
					IL_0a25:
					num = 10;
					break;
					IL_0941:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 9);
						break;
					}
					goto IL_079a;
					IL_09da:
					num = 20;
					break;
					IL_0684:
					num = 46;
					break;
					IL_0169:
					num = 43;
					break;
					IL_03e7:
					num = 55;
					break;
					IL_05b2:
					num = 30;
					break;
					IL_06c7:
					num = 56;
					break;
					IL_07d4:
					num = 60;
					break;
					IL_094c:
					num = 26;
					break;
					IL_0958:
					num = 5;
					break;
					IL_079a:
					num = 58;
					break;
					IL_05be:
					num = 38;
					break;
					IL_04e3:
					num = 15;
					break;
				}
			}
		}
	}
}
