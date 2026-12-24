namespace VGame.UniScript.Impl
{
	[Name("IsGraphOwner", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断传入的owner是否就是当前图的Owner本人。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_IsGraphOwner : AGlobalScriptBase, IMemoryPackable<GS_IsGraphOwner>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_IsGraphOwnerFormatter : MemoryPackFormatter<GS_IsGraphOwner>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsGraphOwner value)
			{
				GS_IsGraphOwner.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_IsGraphOwner value)
			{
				GS_IsGraphOwner.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Unit> owner;

		static GS_IsGraphOwner()
		{
			GS_IsGraphOwner.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2111_default;
			__obf_state_2111_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsGraphOwner[]>)(new ArrayFormatter<GS_IsGraphOwner>()));
				goto IL_00a6;
			__obf_state_2111_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsGraphOwner[]>())
				{
					goto __obf_state_2111_4;
				}
				goto IL_00a6;
			__obf_state_2111_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2111_1;
				}
				return;
			__obf_state_2111_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsGraphOwner>())
				{
					goto __obf_state_2111_3;
				}
				goto IL_0053;
			__obf_state_2111_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsGraphOwner>)(new GS_IsGraphOwnerFormatter()));
				goto IL_0053;
			__obf_state_2111_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a6:
				goto __obf_state_2111_5;
			IL_0053:
				goto __obf_state_2111_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsGraphOwner? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_IsGraphOwner? value)
		{
			int num = 23;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_077b;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_086c;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_086c;
				case 22:
					value._name = text2;
					goto IL_08f5;
				case 52:
					num = ((value != null) ? 18 : 44);
					break;
				case 17:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_02b8;
				case 25:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07db;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0488;
				case 45:
					num = ((value == null) ? 41 : 49);
					break;
				case 38:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05c3;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_086c;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_086c;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_086c;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0838;
				case 43:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 34:
					value = null;
					return;
				case 35:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03f3;
				case 36:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_08f5;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 52 : 33);
					break;
				case 4:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_086c;
				case 42:
					value._ID = iD;
					goto IL_00ff;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_086c;
				case 7:
					value = new GS_IsGraphOwner();
					num = (MemoryPackSerializer.release ? 6 : 17);
					break;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_077b;
				case 13:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_0838;
				case 15:
					value.nodeIndex = num2;
					return;
				case 46:
					value._ID = iD;
					goto IL_01f3;
				case 10:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_02ac;
				case 0:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_086c;
				case 33:
					num = ((b <= b2) ? 45 : 19);
					break;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_086c;
				case 16:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05cf;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_086c;
				case 48:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_00f3;
				case 18:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_010b;
				case 53:
					value._UID = uID;
					goto IL_02b8;
				case 2:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_01f3;
				case 30:
					value._name = text2;
					goto IL_03f3;
				case 37:
					value._tag = text;
					goto IL_05c3;
				case 40:
					value._tag = text;
					goto IL_02ac;
				case 5:
					value._UID = uID;
					goto IL_0231;
				case 26:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 8;
					}
					else
					{
						num = 34;
					}
					break;
				case 21:
					value._grouptag = grouptag;
					goto IL_00f3;
				case 6:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0231;
				case 54:
					value._grouptag = grouptag;
					goto IL_07db;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_086c;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_05cf;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_086c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_086c;
				case 28:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_00ff;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_IsGraphOwner)), ((b2)), ((b)));
					return;
				case 31:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0488;
				case 32:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 39;
							break;
						}
						goto IL_086c;
					}
					IL_02b8:
					num = 36;
					break;
					IL_03f3:
					num = 48;
					break;
					IL_0838:
					num = 7;
					break;
					IL_0231:
					num = 35;
					break;
					IL_00f3:
					num = 38;
					break;
					IL_077b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 29 : 24);
						break;
					}
					goto IL_086c;
					IL_05cf:
					num = 0;
					break;
					IL_05c3:
					num = 2;
					break;
					IL_08f5:
					num = 25;
					break;
					IL_02ac:
					num = 28;
					break;
					IL_01f3:
					num = 31;
					break;
					IL_010b:
					num = 43;
					break;
					IL_0488:
					num = 4;
					break;
					IL_00ff:
					num = 16;
					break;
					IL_086c:
					num = 13;
					break;
					IL_07db:
					num = 10;
					break;
				}
			}
		}
	}
}
