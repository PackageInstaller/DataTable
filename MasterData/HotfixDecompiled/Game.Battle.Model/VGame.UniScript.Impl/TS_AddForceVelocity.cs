namespace VGame.UniScript.Impl
{
	[Name("施加速度", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner施加一个额外的速度。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddForceVelocity : ATargetScriptBase, IMemoryPackable<TS_AddForceVelocity>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddForceVelocityFormatter : MemoryPackFormatter<TS_AddForceVelocity>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddForceVelocity value)
			{
				TS_AddForceVelocity.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddForceVelocity value)
			{
				TS_AddForceVelocity.Deserialize(ref reader, ref value);
			}
		}

		static TS_AddForceVelocity()
		{
			TS_AddForceVelocity.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2210_default;
			__obf_state_2210_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2210_1;
				}
				return;
			__obf_state_2210_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2210_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddForceVelocity>())
				{
					goto __obf_state_2210_4;
				}
				goto IL_005e;
			__obf_state_2210_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddForceVelocity[]>)(new ArrayFormatter<TS_AddForceVelocity>()));
				goto IL_0066;
			__obf_state_2210_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddForceVelocity[]>())
				{
					goto __obf_state_2210_5;
				}
				goto IL_0066;
			__obf_state_2210_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddForceVelocity>)(new TS_AddForceVelocityFormatter()));
					goto IL_005e;
				}
			IL_0066:
				goto __obf_state_2210_0;
			IL_005e:
				goto __obf_state_2210_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddForceVelocity? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddForceVelocity? value)
		{
			int num = 37;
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
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0911;
				case 22:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04dc;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_07a1;
				case 6:
					value._tag = text;
					goto IL_018c;
				case 24:
					if (value != null)
					{
						goto IL_038a;
					}
					goto IL_04c3;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddForceVelocity)), ((b2)), ((b)));
					return;
				case 43:
					num = ((value == null) ? 7 : 27);
					break;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_07a1;
				case 14:
					value.nodeIndex = num2;
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_07a1;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_07a1;
				case 23:
					value.nodeIndex = num2;
					return;
				case 25:
					value = null;
					return;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 33:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 52:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 10:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0826;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_07a1;
				case 49:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0832;
				case 28:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_018c;
				case 36:
					b2 = (byte)num3;
					num = ((b != b2) ? 32 : 1);
					break;
				case 21:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_04b7;
				case 19:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_05eb;
				case 51:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_08cb;
				case 20:
					value._grouptag = grouptag;
					goto IL_0832;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_07a1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 36;
					}
					else
					{
						num = 25;
					}
					break;
				case 17:
					value._UID = uID;
					goto IL_04b7;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_07a1;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_0175;
				case 41:
					value._name = text2;
					goto IL_05eb;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_07a1;
				case 32:
					num = ((b <= b2) ? 43 : 8);
					break;
				case 11:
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
					goto IL_038a;
				case 42:
					value._name = text2;
					goto IL_0826;
				case 29:
					value._grouptag = grouptag;
					goto IL_04dc;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_07cf;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_07a1;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0911;
				case 0:
					value._tag = text;
					goto IL_037e;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_07a1;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04c3;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_07a1;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_07a1;
				case 4:
					value._ID = iD;
					goto IL_083e;
				case 55:
					value = new TS_AddForceVelocity();
					num = ((!MemoryPackSerializer.release) ? 21 : 39);
					break;
				case 53:
					value._UID = uID;
					goto IL_07cf;
				case 31:
					value._ID = iD;
					goto IL_08cb;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_07a1;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_0366;
				case 34:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_083e;
				case 1:
					num = ((value == null) ? 45 : 11);
					break;
				case 5:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0175;
				case 47:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0366;
				case 40:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_037e;
				case 30:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						_ = 7;
						goto IL_07a1;
					}
					IL_038a:
					num = 16;
					break;
					IL_0832:
					num = 40;
					break;
					IL_0366:
					num = 52;
					break;
					IL_04c3:
					num = 55;
					break;
					IL_083e:
					num = 5;
					break;
					IL_0826:
					num = 22;
					break;
					IL_037e:
					num = 34;
					break;
					IL_018c:
					num = 51;
					break;
					IL_07cf:
					num = 10;
					break;
					IL_0175:
					num = 33;
					break;
					IL_0911:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 54 : 15);
						break;
					}
					goto IL_07a1;
					IL_07a1:
					num = 24;
					break;
					IL_08cb:
					num = 47;
					break;
					IL_05eb:
					num = 49;
					break;
					IL_04dc:
					num = 28;
					break;
					IL_04b7:
					num = 19;
					break;
				}
			}
		}
	}
}
