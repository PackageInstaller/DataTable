namespace VGame.UniScript.Impl
{
	[Name("增加血量上限", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按当前血量的百分比增加Owner队伍每个成员的血量上限，同时同步增加当前血量。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddMaxHp : AGlobalScriptBase, IMemoryPackable<GS_AddMaxHp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddMaxHpFormatter : MemoryPackFormatter<GS_AddMaxHp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxHp value)
			{
				GS_AddMaxHp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxHp value)
			{
				GS_AddMaxHp.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> percentAdd;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddMaxHp()
		{
			GS_AddMaxHp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2069_default;
			__obf_state_2069_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxHp[]>)(new ArrayFormatter<GS_AddMaxHp>()));
				goto IL_0048;
			__obf_state_2069_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2069_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2069_0;
				}
				return;
			__obf_state_2069_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxHp>())
				{
					goto __obf_state_2069_3;
				}
				goto IL_0050;
			__obf_state_2069_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxHp[]>())
				{
					goto __obf_state_2069_4;
				}
				goto IL_0048;
			__obf_state_2069_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxHp>)(new GS_AddMaxHpFormatter()));
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_2069_1;
			IL_0048:
				goto __obf_state_2069_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxHp? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxHp? value)
		{
			int num = 51;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = new GS_AddMaxHp();
					num = ((!MemoryPackSerializer.release) ? 13 : 22);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddMaxHp)), ((b2)), ((b)));
					return;
				case 40:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_08f3;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0884;
				case 46:
					value.nodeIndex = num2;
					return;
				case 22:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_081e;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0884;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_0884;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 49:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_082a;
				case 23:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0804;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0884;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0884;
				case 28:
					value._ID = iD;
					goto IL_08f3;
				case 5:
					if (value != null)
					{
						goto IL_04af;
					}
					goto IL_07a9;
				case 13:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_04d3;
				case 18:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07d2;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0884;
				case 32:
					value._name = text;
					goto IL_079d;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06a0;
				case 0:
					num = ((value == null) ? 41 : 54);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_0884;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0884;
				case 30:
					value._ID = iD;
					goto IL_0417;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0884;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 4;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 42;
					break;
				case 42:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 21);
					break;
				case 26:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0781;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0884;
				case 27:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0715;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07a9;
				case 34:
					value._tag = text2;
					goto IL_07f8;
				case 2:
					value._UID = uID;
					goto IL_04d3;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04af;
				case 52:
					value.nodeIndex = num2;
					return;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_06a0;
				case 12:
					value._name = text;
					goto IL_0804;
				case 15:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0884;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0884;
				case 11:
					value._grouptag = grouptag;
					goto IL_07d2;
				case 47:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_079d;
				case 53:
					value._tag = text2;
					goto IL_082a;
				case 33:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0417;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0884;
				case 3:
					value._UID = uID;
					goto IL_081e;
				case 43:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0781;
				case 50:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02a6;
				case 16:
					num = ((value != null) ? 38 : 37);
					break;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0884;
				case 29:
					value._grouptag = grouptag;
					goto IL_0715;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_07f8;
				case 21:
					num = ((b > b2) ? 14 : 0);
					break;
				case 4:
					value = null;
					return;
				case 36:
					{
						value._inputPortValues = inputPortValues;
						goto IL_02a6;
					}
					IL_079d:
					num = 18;
					break;
					IL_08f3:
					num = 26;
					break;
					IL_02a6:
					num = 15;
					break;
					IL_081e:
					num = 47;
					break;
					IL_07d2:
					num = 20;
					break;
					IL_04d3:
					num = 23;
					break;
					IL_04af:
					num = 39;
					break;
					IL_07f8:
					num = 40;
					break;
					IL_07a9:
					num = 1;
					break;
					IL_0715:
					num = 49;
					break;
					IL_0781:
					num = 43;
					break;
					IL_0884:
					num = 5;
					break;
					IL_0804:
					num = 27;
					break;
					IL_082a:
					num = 33;
					break;
					IL_0417:
					num = 50;
					break;
					IL_06a0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 44);
						break;
					}
					goto IL_0884;
				}
			}
		}
	}
}
