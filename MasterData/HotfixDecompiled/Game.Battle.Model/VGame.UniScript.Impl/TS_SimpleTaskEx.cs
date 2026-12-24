namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SimpleTask")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SimpleTaskEx : ATargetScriptBase, IMemoryPackable<TS_SimpleTaskEx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SimpleTaskExFormatter : MemoryPackFormatter<TS_SimpleTaskEx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SimpleTaskEx value)
			{
				TS_SimpleTaskEx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SimpleTaskEx value)
			{
				TS_SimpleTaskEx.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("actionTask")]
		[MemoryPackOrder(0)]
		public SimpleTask actionTask;

		public override string name
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						if (actionTask != null)
						{
							goto IL_002c;
						}
						return "NULL";
					case 2:
						return ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(actionTask)).summaryInfo;
					}
					break;
					IL_002c:
					num = 2;
				}
				TraceRt.E0((0x632E6308 ^ 1611397255));
				goto IL_001c;
			}
		}

		public override string description
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0048;
				IL_0048:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						if (actionTask != null)
						{
							goto IL_002d;
						}
						return "NULL";
					case 2:
						return ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(actionTask)).description;
					}
					break;
					IL_002d:
					num = 2;
				}
				TraceRt.E0((192039544));
				goto IL_0048;
			}
		}

		public void SetAction(SimpleTask action)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 1;
			goto IL_0008;
			IL_0008:
			TS_SimpleTaskEx tS_SimpleTaskEx = default;
			SimpleTask simpleTask = default;
			while (true)
			{
				TS_SimpleTaskEx tS_SimpleTaskEx2;
				SimpleTask simpleTask2;
				switch (num)
				{
				case 2:
					tS_SimpleTaskEx2 = tS_SimpleTaskEx;
					simpleTask2 = simpleTask;
					TraceRt.WO((simpleTask2), (ExprUtility.Xor((-113252747), (-172790761))));
					goto IL_008c;
				case 1:
					tS_SimpleTaskEx2 = this;
					simpleTask2 = action;
					if (TraceRt.On)
					{
						simpleTask = simpleTask2;
						tS_SimpleTaskEx = tS_SimpleTaskEx2;
						num = 2;
						continue;
					}
					goto IL_008c;
				case 3:
					{
						tS_SimpleTaskEx.actionTask = simpleTask;
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(action)).SetOwnerSystem((ITaskSystem)(((Node)(this)).graph));
						((FlowNode)(this)).GatherPorts();
						return;
					}
					IL_008c:
					simpleTask = simpleTask2;
					tS_SimpleTaskEx = tS_SimpleTaskEx2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((243590230));
			goto IL_004b;
		}

		static TS_SimpleTaskEx()
		{
			TS_SimpleTaskEx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2254_default;
			__obf_state_2254_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2254_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SimpleTaskEx>())
				{
					goto __obf_state_2254_3;
				}
				goto IL_00ac;
			__obf_state_2254_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2254_4;
				}
				return;
			__obf_state_2254_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SimpleTaskEx[]>())
				{
					goto __obf_state_2254_2;
				}
				goto IL_0096;
			__obf_state_2254_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SimpleTaskEx[]>)(new ArrayFormatter<TS_SimpleTaskEx>()));
				goto IL_0096;
			__obf_state_2254_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SimpleTaskEx>)(new TS_SimpleTaskExFormatter()));
					goto IL_00ac;
				}
			IL_0096:
				goto __obf_state_2254_0;
			IL_00ac:
				goto __obf_state_2254_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SimpleTaskEx? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.actionTask);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SimpleTaskEx? value)
		{
			int num = 19;
			SimpleTask simpleTask = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref simpleTask);
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_0810;
				case 6:
					num = ((b <= b2) ? 53 : 27);
					break;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					simpleTask = null;
					num2 = 0;
					goto IL_05b4;
				case 32:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0576;
				case 0:
					value._UID = uID;
					goto IL_08ee;
				case 3:
					value = null;
					return;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_0128;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0810;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0810;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 49 : 6);
					break;
				case 43:
					value.actionTask = simpleTask;
					goto IL_058e;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_0810;
				case 42:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_027d;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_074a;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0810;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0810;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					simpleTask = value.actionTask;
					num2 = value.nodeIndex;
					goto IL_05b4;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0810;
				case 22:
					value._ID = iD;
					goto IL_07c0;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_08ee;
				case 55:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actionTask = simpleTask;
					value.nodeIndex = num2;
					return;
				case 59:
					value.actionTask = simpleTask;
					goto IL_01da;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0810;
				case 57:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_078c;
				case 60:
					value._grouptag = grouptag;
					goto IL_0576;
				case 34:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0251;
				case 11:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_074a;
				case 14:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 2:
					if (value != null)
					{
						goto IL_061b;
					}
					goto IL_0627;
				case 51:
					value._tag = text2;
					goto IL_078c;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_0810;
				case 30:
					value._tag = text2;
					goto IL_07b4;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0810;
				case 47:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01c0;
				case 15:
					value.nodeIndex = num2;
					return;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0810;
				case 20:
					value._UID = uID;
					goto IL_0409;
				case 50:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_07b4;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SimpleTaskEx)), ((b2)), ((b)));
					return;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					simpleTask = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<SimpleTask>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0627;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0810;
				case 5:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0128;
				case 61:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 26:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0409;
				case 38:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_058e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 54;
					}
					else
					{
						num = 3;
					}
					break;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 58;
						break;
					}
					goto IL_0810;
				case 9:
					value._grouptag = grouptag;
					goto IL_01c0;
				case 52:
					value._ID = iD;
					goto IL_073e;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0810;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0810;
				case 28:
					value = new TS_SimpleTaskEx();
					num = (MemoryPackSerializer.release ? 26 : 39);
					break;
				case 23:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07c0;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					simpleTask = value.actionTask;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref simpleTask);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_061b;
				case 12:
					value._name = text;
					goto IL_027d;
				case 31:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_01da;
				case 53:
					num = ((value != null) ? 41 : 37);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref simpleTask);
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0810;
				case 49:
					num = ((value != null) ? 1 : 18);
					break;
				case 17:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_073e;
				case 29:
					value._name = text;
					goto IL_0251;
				case 13:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_01da:
					num = 14;
					break;
					IL_07c0:
					num = 5;
					break;
					IL_08ee:
					num = 42;
					break;
					IL_073e:
					num = 11;
					break;
					IL_0810:
					num = 2;
					break;
					IL_074a:
					num = 31;
					break;
					IL_027d:
					num = 47;
					break;
					IL_0576:
					num = 57;
					break;
					IL_058e:
					num = 61;
					break;
					IL_0409:
					num = 34;
					break;
					IL_05b4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 33);
						break;
					}
					goto IL_0810;
					IL_01c0:
					num = 50;
					break;
					IL_07b4:
					num = 17;
					break;
					IL_061b:
					num = 55;
					break;
					IL_0627:
					num = 28;
					break;
					IL_0251:
					num = 32;
					break;
					IL_078c:
					num = 23;
					break;
					IL_0128:
					num = 38;
					break;
				}
			}
		}
	}
}
