namespace VGame.UniScript.Impl
{
	[Name("仅与一个角色相邻时", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("空节点，暂无逻辑实现，仅作占位。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnlyAdjacentToOne : AGlobalScriptBase, IMemoryPackable<GS_OnlyAdjacentToOne>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnlyAdjacentToOneFormatter : MemoryPackFormatter<GS_OnlyAdjacentToOne>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnlyAdjacentToOne value)
			{
				GS_OnlyAdjacentToOne.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnlyAdjacentToOne value)
			{
				GS_OnlyAdjacentToOne.Deserialize(ref reader, ref value);
			}
		}

		static GS_OnlyAdjacentToOne()
		{
			GS_OnlyAdjacentToOne.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2129_default;
			__obf_state_2129_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnlyAdjacentToOne[]>())
				{
					goto __obf_state_2129_3;
				}
				goto IL_00ae;
			__obf_state_2129_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnlyAdjacentToOne[]>)(new ArrayFormatter<GS_OnlyAdjacentToOne>()));
				goto IL_00ae;
			__obf_state_2129_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnlyAdjacentToOne>)(new GS_OnlyAdjacentToOneFormatter()));
				goto IL_006e;
			__obf_state_2129_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnlyAdjacentToOne>())
				{
					goto __obf_state_2129_4;
				}
				goto IL_006e;
			__obf_state_2129_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2129_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2129_1;
					}
					return;
				}
			IL_00ae:
				goto __obf_state_2129_5;
			IL_006e:
				goto __obf_state_2129_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnlyAdjacentToOne? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnlyAdjacentToOne? value)
		{
			int num = 24;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_08ea;
				case 13:
					value.nodeIndex = num2;
					return;
				case 19:
					value._name = text;
					goto IL_07fa;
				case 21:
					value = null;
					return;
				case 29:
					value = new GS_OnlyAdjacentToOne();
					num = ((!MemoryPackSerializer.release) ? 2 : 1);
					break;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_0500;
				case 37:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0206;
				case 10:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0390;
				case 52:
					value._tag = text2;
					goto IL_022f;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07c5;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_022f;
				case 36:
					value.nodeIndex = num2;
					return;
				case 31:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0942;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0500;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0500;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07c5;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0500;
				case 35:
					num = ((value != null) ? 50 : 53);
					break;
				case 50:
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
					goto IL_06bb;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0500;
				case 48:
					value._tag = text2;
					goto IL_08ea;
				case 4:
					value._UID = uID;
					goto IL_00f3;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 21;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 25;
					break;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0500;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0500;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_0390;
				case 25:
					b2 = (byte)num3;
					num = ((b == b2) ? 35 : 42);
					break;
				case 8:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07ee;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnlyAdjacentToOne)), ((b2)), ((b)));
					return;
				case 41:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0936;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0500;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 30;
						break;
					}
					goto IL_0500;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_00f3;
				case 38:
					value._name = text;
					goto IL_0206;
				case 40:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05fc;
				case 39:
					if (value == null)
					{
						goto IL_0147;
					}
					goto IL_06bb;
				case 42:
					num = ((b <= b2) ? 20 : 45);
					break;
				case 17:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 20:
					num = ((value != null) ? 12 : 33);
					break;
				case 46:
					value._grouptag = grouptag;
					goto IL_0942;
				case 6:
					value._ID = iD;
					goto IL_05fc;
				case 49:
					value._UID = uID;
					goto IL_010b;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0147;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0500;
				case 44:
					value._grouptag = grouptag;
					goto IL_07ee;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0500;
				case 54:
					value._ID = iD;
					goto IL_0936;
				case 23:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0500;
				case 9:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07fa;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0384;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 51:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0384;
				case 2:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_010b;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0500;
				case 32:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 5;
							break;
						}
						goto IL_0500;
					}
					IL_06bb:
					num = 14;
					break;
					IL_0384:
					num = 23;
					break;
					IL_07fa:
					num = 31;
					break;
					IL_0206:
					num = 8;
					break;
					IL_010b:
					num = 9;
					break;
					IL_0500:
					num = 39;
					break;
					IL_0147:
					num = 29;
					break;
					IL_0942:
					num = 15;
					break;
					IL_05fc:
					num = 51;
					break;
					IL_0936:
					num = 10;
					break;
					IL_07c5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 27);
						break;
					}
					goto IL_0500;
					IL_07ee:
					num = 43;
					break;
					IL_08ea:
					num = 40;
					break;
					IL_022f:
					num = 41;
					break;
					IL_0390:
					num = 17;
					break;
					IL_00f3:
					num = 37;
					break;
				}
			}
		}
	}
}
