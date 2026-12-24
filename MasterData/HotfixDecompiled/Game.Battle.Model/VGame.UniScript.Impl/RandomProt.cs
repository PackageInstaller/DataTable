namespace VGame.UniScript.Impl
{
	[Name("Switch Random", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Calls one random output each time In is called.", "")]
	[ContextDefinedOutputs(new System.Type[]
	{
		typeof(Flow),
		typeof(int)
	})]
	[MemoryPackable(GenerateType.Object)]
	public class RandomProt : FlowControlNode, IMemoryPackable<RandomProt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RandomProtFormatter : MemoryPackFormatter<RandomProt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomProt value)
			{
				RandomProt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RandomProt value)
			{
				RandomProt.Deserialize(ref reader, ref value);
			}
		}

		[ExposeField]
		[GatherPortsCallback]
		[DelayedField]
		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		public int _portCount = 4;

		[ExposeField]
		[fsSerializeAs("bOnlyView")]
		[MemoryPackOrder(1)]
		public bool bOnlyView;

		public int current;

		static RandomProt()
		{
			RandomProt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2190_default;
			__obf_state_2190_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomProt[]>)(new ArrayFormatter<RandomProt>()));
				goto IL_0095;
			__obf_state_2190_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2190_5:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomProt[]>())
				{
					goto __obf_state_2190_3;
				}
				goto IL_0095;
			__obf_state_2190_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomProt>())
				{
					goto __obf_state_2190_1;
				}
				goto IL_00ae;
			__obf_state_2190_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomProt>)(new RandomProtFormatter()));
				goto IL_00ae;
			__obf_state_2190_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2190_0;
					}
					return;
				}
			IL_00ae:
				goto __obf_state_2190_5;
			IL_0095:
				goto __obf_state_2190_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomProt? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._portCount, in value.bOnlyView, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RandomProt? value)
		{
			int num = 25;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int portCount = default;
			byte b2 = default;
			int num3 = default;
			string text2 = default;
			string grouptag = default;
			int iD = default;
			bool flag = default;
			int num2 = default;
			string uID = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0a0e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0a0e;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
					if (b != 7)
					{
						num = 67;
						break;
					}
					goto IL_0a0e;
				case 23:
					b2 = (byte)num3;
					num = ((b != b2) ? 50 : 38);
					break;
				case 38:
					num = ((value == null) ? 59 : 46);
					break;
				case 45:
					value = null;
					return;
				case 18:
					value._name = text2;
					goto IL_066a;
				case 62:
					value._grouptag = grouptag;
					goto IL_03d8;
				case 64:
					if (9 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 63:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_03cc;
				case 46:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					flag = value.bOnlyView;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0760;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_0a0e;
				case 61:
					value._portCount = portCount;
					goto IL_07e9;
				case 8:
					value.bOnlyView = flag;
					goto IL_03fe;
				case 57:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0afa;
				case 11:
					value._tag = text;
					goto IL_0375;
				case 43:
					value.nodeIndex = num2;
					return;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0a0e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 60;
						break;
					}
					goto IL_0a0e;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 19;
						break;
					}
					goto IL_0a0e;
				case 30:
					value._ID = iD;
					goto IL_0193;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 29;
						break;
					}
					goto IL_0a0e;
				case 6:
					value._name = text2;
					goto IL_052a;
				case 20:
					value.nodeIndex = num2;
					return;
				case 24:
					if (3 <= b)
					{
						num = 62;
						break;
					}
					goto IL_03d8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_0a0e;
				case 65:
					if (9 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 37:
					value._tag = text;
					goto IL_0329;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0a0e;
				case 58:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0329;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0a0e;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(RandomProt)), ((b2)), ((b)));
					return;
				case 34:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04eb;
				case 55:
					value._portCount = portCount;
					goto IL_0217;
				case 0:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.bOnlyView = flag;
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 45;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 23;
					break;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0a0e;
				case 7:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03fe;
				case 28:
					value._UID = uID;
					goto IL_0867;
				case 31:
					value.bOnlyView = flag;
					goto IL_0873;
				case 2:
					value._grouptag = grouptag;
					goto IL_0578;
				case 49:
					num = ((value == null) ? 35 : 53);
					break;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_03cc;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0a0e;
				case 52:
					value._UID = uID;
					goto IL_08aa;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0a0e;
				case 10:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_07e9;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0afa;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_0a0e;
				case 39:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_066a;
				case 4:
					if (value == null)
					{
						goto IL_072d;
					}
					goto IL_0760;
				case 35:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					portCount = 0;
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_013f;
				case 33:
					value._ID = iD;
					goto IL_04eb;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out portCount, out flag, out num2);
					goto IL_072d;
				case 9:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0193;
				case 12:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_052a;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0a0e;
				case 14:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0375;
				case 47:
					value = new RandomProt();
					num = (MemoryPackSerializer.release ? 40 : 66);
					break;
				case 66:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0867;
				case 53:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					flag = value.bOnlyView;
					num2 = value.nodeIndex;
					goto IL_013f;
				case 48:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0873;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_0a0e;
				case 50:
					num = ((b <= b2) ? 49 : 32);
					break;
				case 54:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0578;
				case 51:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0217;
				case 40:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_08aa;
				case 5:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 1;
							break;
						}
						goto IL_0a0e;
					}
					IL_052a:
					num = 54;
					break;
					IL_066a:
					num = 24;
					break;
					IL_0193:
					num = 63;
					break;
					IL_013f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 41);
						break;
					}
					goto IL_0a0e;
					IL_072d:
					num = 47;
					break;
					IL_0375:
					num = 34;
					break;
					IL_0afa:
					num = 10;
					break;
					IL_08aa:
					num = 12;
					break;
					IL_03fe:
					num = 64;
					break;
					IL_0578:
					num = 58;
					break;
					IL_0873:
					num = 65;
					break;
					IL_0867:
					num = 39;
					break;
					IL_07e9:
					num = 48;
					break;
					IL_0760:
					num = 0;
					break;
					IL_0217:
					num = 7;
					break;
					IL_03cc:
					num = 51;
					break;
					IL_04eb:
					num = 57;
					break;
					IL_0a0e:
					num = 4;
					break;
					IL_0329:
					num = 9;
					break;
					IL_03d8:
					num = 14;
					break;
				}
			}
		}
	}
}
