namespace VGame.UniScript.Impl
{
	[Color("bf7fff", "eed9a7")]
	[Name("主动触发条件(GoTo Input)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("配合CT_ManualCondition使用，In触发时按选定的Key主动激活对应的FSM转移条件。", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ManualCondition : AGlobalScriptBase, IMemoryPackable<GS_ManualCondition>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ManualConditionFormatter : MemoryPackFormatter<GS_ManualCondition>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ManualCondition value)
			{
				GS_ManualCondition.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ManualCondition value)
			{
				GS_ManualCondition.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Key")]
		[MemoryPackOrder(0)]
		public string Key;

		[NonSerialized]
		[fsHideInInspector]
		private Dictionary<string, FSMConnection> _conditions = new Dictionary<string, FSMConnection>();

		public override string name => ZString.Concat((string)("触发："), (string)(Key));

		public Dictionary<string, FSMConnection> GetAllConditions()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_003d;
			IL_003d:
			num = 9;
			goto IL_000c;
			IL_000c:
			Dictionary<string, FSMConnection> dictionary2 = default;
			FSMState fSMState = default;
			FSMConnection fSMConnection = default;
			List<Connection> list = default;
			int num2 = default;
			while (true)
			{
				Dictionary<string, FSMConnection> dictionary;
				switch (num)
				{
				case 0:
					dictionary = dictionary2;
					TraceRt.WS((42666199));
					goto IL_0179;
				case 9:
					dictionary = _conditions;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 0;
						continue;
					}
					goto IL_0179;
				case 1:
					dictionary2.Clear();
					fSMState = ((Node)(this)).graph.ParentAssignable as FSMState;
					if (fSMState != null)
					{
						num = 2;
						continue;
					}
					goto IL_00fa;
				case 4:
					fSMConnection = list[num2] as FSMConnection;
					if (fSMConnection != null)
					{
						num = 5;
						continue;
					}
					goto IL_0106;
				case 5:
					CheckCondition((ConditionTask)(((FSMConnection)(fSMConnection)).condition), (FSMConnection)(fSMConnection));
					goto IL_0106;
				case 8:
					if (num2 >= list.Count)
					{
						goto IL_00fa;
					}
					num = 4;
					continue;
				case 2:
					list = ((Node)(fSMState)).outConnections;
					num2 = 0;
					goto IL_015f;
				case 6:
					num2 += 1;
					goto IL_015f;
				case 3:
					{
						return _conditions;
					}
					IL_015f:
					num = 8;
					continue;
					IL_0179:
					dictionary2 = dictionary;
					num = 1;
					continue;
					IL_0106:
					num = 6;
					continue;
					IL_00fa:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((338515431));
			goto IL_003d;
		}

		static GS_ManualCondition()
		{
			GS_ManualCondition.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2117_default;
			__obf_state_2117_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ManualCondition[]>)(new ArrayFormatter<GS_ManualCondition>()));
				goto IL_00ae;
			__obf_state_2117_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ManualCondition[]>())
				{
					goto __obf_state_2117_3;
				}
				goto IL_00ae;
			__obf_state_2117_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2117_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ManualCondition>())
				{
					goto __obf_state_2117_1;
				}
				goto IL_003f;
			__obf_state_2117_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2117_2;
				}
				return;
			__obf_state_2117_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ManualCondition>)(new GS_ManualConditionFormatter()));
					goto IL_003f;
				}
			IL_00ae:
				goto __obf_state_2117_4;
			IL_003f:
				goto __obf_state_2117_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ManualCondition? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.Key);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ManualCondition? value)
		{
			int num = 16;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string key = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._name = text;
					goto IL_0762;
				case 26:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_085c;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_07d9;
				case 56:
					value.Key = key;
					goto IL_01ad;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0749;
				case 21:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_09a7;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_07d9;
				case 10:
					value.nodeIndex = num3;
					return;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					key = value.Key;
					num3 = value.nodeIndex;
					goto IL_01d0;
				case 23:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_08d8;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_07d9;
				case 17:
					num = ((b <= b2) ? 48 : 38);
					break;
				case 51:
					value._ID = iD;
					goto IL_085c;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					key = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d0;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0527;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_07d9;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_07d9;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					key = value.Key;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_016d;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_07d9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 9;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 18;
					break;
				case 2:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0a1c;
				case 19:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_06c8;
				case 58:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_07d9;
				case 28:
					value._UID = uID;
					goto IL_06c8;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_07d9;
				case 48:
					num = ((value != null) ? 12 : 40);
					break;
				case 25:
					if (value != null)
					{
						goto IL_016d;
					}
					goto IL_0527;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_09a7;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_07d9;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 61;
						break;
					}
					goto IL_07d9;
				case 1:
					value.Key = key;
					goto IL_0391;
				case 35:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_07d9;
				case 57:
					value._tag = text2;
					goto IL_0117;
				case 14:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06e2;
				case 22:
					value._tag = text2;
					goto IL_07cd;
				case 20:
					value = new GS_ManualCondition();
					num = (MemoryPackSerializer.release ? 19 : 2);
					break;
				case 18:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 41);
					break;
				case 55:
					value._UID = uID;
					goto IL_0a1c;
				case 27:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0762;
				case 59:
					if (4 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0117;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ManualCondition)), ((b2)), ((b)));
					return;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_07d9;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_07d9;
				case 43:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 39:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 50:
					value._grouptag = grouptag;
					goto IL_0942;
				case 36:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_07d9;
				case 52:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_026d;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_07d9;
				case 9:
					value = null;
					return;
				case 60:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Key = key;
					value.nodeIndex = num3;
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_07d9;
				case 13:
					value.nodeIndex = num3;
					return;
				case 7:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07cd;
				case 30:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_01ad;
				case 46:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0391;
				case 54:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0749;
				case 31:
					value._ID = iD;
					goto IL_06e2;
				case 6:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0942;
				case 15:
					value._grouptag = grouptag;
					goto IL_08d8;
				case 45:
					value._name = text;
					goto IL_026d;
				case 41:
					{
						num = ((value == null) ? 32 : 24);
						break;
					}
					IL_085c:
					num = 21;
					break;
					IL_0762:
					num = 23;
					break;
					IL_09a7:
					num = 46;
					break;
					IL_016d:
					num = 60;
					break;
					IL_026d:
					num = 6;
					break;
					IL_0942:
					num = 7;
					break;
					IL_0527:
					num = 20;
					break;
					IL_0749:
					num = 30;
					break;
					IL_07cd:
					num = 14;
					break;
					IL_01ad:
					num = 39;
					break;
					IL_06e2:
					num = 54;
					break;
					IL_0117:
					num = 26;
					break;
					IL_0391:
					num = 43;
					break;
					IL_08d8:
					num = 59;
					break;
					IL_01d0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 58);
						break;
					}
					goto IL_07d9;
					IL_07d9:
					num = 25;
					break;
					IL_06c8:
					num = 27;
					break;
					IL_0a1c:
					num = 52;
					break;
				}
			}
		}
	}
}
