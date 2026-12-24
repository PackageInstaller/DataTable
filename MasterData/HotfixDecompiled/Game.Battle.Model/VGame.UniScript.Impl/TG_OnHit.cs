namespace VGame.UniScript.Impl
{
	[Name("命中触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_OnHit : EventNode, IMemoryPackable<TG_OnHit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_OnHitFormatter : MemoryPackFormatter<TG_OnHit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_OnHit value)
			{
				TG_OnHit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_OnHit value)
			{
				TG_OnHit.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput Out;

		static TG_OnHit()
		{
			TG_OnHit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2189_default;
			__obf_state_2189_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2189_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_OnHit[]>)(new ArrayFormatter<TG_OnHit>()));
				goto IL_002e;
			__obf_state_2189_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2189_4;
				}
				return;
			__obf_state_2189_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_OnHit>)(new TG_OnHitFormatter()));
				goto IL_0036;
			__obf_state_2189_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_OnHit>())
				{
					goto __obf_state_2189_3;
				}
				goto IL_0036;
			__obf_state_2189_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_OnHit[]>())
					{
						goto __obf_state_2189_1;
					}
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_2189_0;
			IL_0036:
				goto __obf_state_2189_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_OnHit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_OnHit? value)
		{
			int num = 10;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 31 : 43);
					break;
				case 15:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0855;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_05f9;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_05f9;
				case 39:
					value = new TG_OnHit();
					num = (MemoryPackSerializer.release ? 23 : 55);
					break;
				case 51:
					value = null;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_05f9;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_05f9;
				case 27:
					value._grouptag = grouptag;
					goto IL_06c5;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04a9;
				case 33:
					value._ID = iD;
					goto IL_0855;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_05f9;
				case 34:
					value._name = text;
					goto IL_03db;
				case 13:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06c5;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0189;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_05f9;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_05a7;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_05f9;
				case 28:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0624;
				case 46:
					value._ID = iD;
					goto IL_013c;
				case 17:
					value._UID = uID;
					goto IL_0533;
				case 45:
					value._tag = text2;
					goto IL_0624;
				case 22:
					if (value == null)
					{
						goto IL_0189;
					}
					goto IL_06d1;
				case 24:
					value.nodeIndex = num2;
					return;
				case 40:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_03db;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_02e4;
				case 36:
					value._tag = text2;
					goto IL_0323;
				case 48:
					value._grouptag = grouptag;
					goto IL_0748;
				case 3:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05f9;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0323;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_04a9;
				case 5:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 55:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0154;
				case 43:
					num = ((value != null) ? 52 : 14);
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_OnHit)), ((b2)), ((b)));
					return;
				case 26:
					value._UID = uID;
					goto IL_0154;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_05f9;
				case 30:
					num = ((value == null) ? 7 : 41);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_05f9;
				case 9:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_02e4;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_05f9;
				case 52:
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
					goto IL_06d1;
				case 42:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_013c;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_05f9;
				case 31:
					num = ((b <= b2) ? 30 : 1);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 51;
					}
					break;
				case 20:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0748;
				case 47:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05a7;
				case 44:
					value.nodeIndex = num2;
					return;
				case 21:
					value._name = text;
					goto IL_033f;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0533;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_05f9;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_05f9;
				case 18:
					{
						if (2 <= b)
						{
							num = 21;
							break;
						}
						goto IL_033f;
					}
					IL_013c:
					num = 9;
					break;
					IL_0855:
					num = 47;
					break;
					IL_0624:
					num = 15;
					break;
					IL_033f:
					num = 13;
					break;
					IL_05a7:
					num = 3;
					break;
					IL_0189:
					num = 39;
					break;
					IL_03db:
					num = 20;
					break;
					IL_05f9:
					num = 22;
					break;
					IL_04a9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 37);
						break;
					}
					goto IL_05f9;
					IL_0154:
					num = 40;
					break;
					IL_06c5:
					num = 28;
					break;
					IL_0748:
					num = 38;
					break;
					IL_0323:
					num = 42;
					break;
					IL_02e4:
					num = 5;
					break;
					IL_06d1:
					num = 53;
					break;
					IL_0533:
					num = 18;
					break;
				}
			}
		}
	}
}
