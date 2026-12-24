namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Time")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Wait for one (the next) frame", "")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitForOneFrame : AsyncNode, IMemoryPackable<WaitForOneFrame>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitForOneFrameFormatter : MemoryPackFormatter<WaitForOneFrame>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitForOneFrame value)
			{
				WaitForOneFrame.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitForOneFrame value)
			{
				WaitForOneFrame.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(WaitForOneFrame?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static WaitForOneFrame()
		{
			WaitForOneFrame.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_172_default;
			__obf_state_172_4:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitForOneFrame[]>())
				{
					goto __obf_state_172_5;
				}
				goto IL_0052;
			__obf_state_172_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_172_1;
				}
				return;
			__obf_state_172_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitForOneFrame[]>)(new ArrayFormatter<WaitForOneFrame>()));
				goto IL_0052;
			__obf_state_172_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_172_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitForOneFrame>())
				{
					goto __obf_state_172_0;
				}
				goto IL_004a;
			__obf_state_172_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitForOneFrame>)(new WaitForOneFrameFormatter()));
					goto IL_004a;
				}
			IL_004a:
				goto __obf_state_172_4;
			IL_0052:
				goto __obf_state_172_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitForOneFrame? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitForOneFrame? value)
		{
			int num = 53;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02d1;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_03da;
				case 48:
					value._tag = text2;
					goto IL_078e;
				case 47:
					num = ((value == null) ? 44 : 54);
					break;
				case 4:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_078e;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_03da;
				case 39:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_03da;
				case 28:
					num = ((value == null) ? 13 : 55);
					break;
				case 13:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_04ba;
				case 21:
					value.nodeIndex = num3;
					return;
				case 20:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03e6;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 17;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 12;
					break;
				case 50:
					value._tag = text2;
					goto IL_05bb;
				case 35:
					value._grouptag = grouptag;
					goto IL_03e6;
				case 46:
					value.nodeIndex = num3;
					return;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_020c;
				case 12:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 47);
					break;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_03da;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 30;
						break;
					}
					goto IL_03da;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_03da;
				case 23:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0218;
				case 49:
					if (value == null)
					{
						goto IL_02d1;
					}
					goto IL_0857;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_04a2;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_04ba;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_05ee;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0857;
				case 40:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 11:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05a3;
				case 14:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_091d;
				case 38:
					value._UID = uID;
					goto IL_04a2;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_03da;
				case 43:
					value._name = text;
					goto IL_05a3;
				case 34:
					value._UID = uID;
					goto IL_02c5;
				case 33:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_05ee;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_03da;
				case 45:
					value._grouptag = grouptag;
					goto IL_0218;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_03da;
				case 7:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_03da;
				case 0:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_047c;
				case 27:
					value._ID = iD;
					goto IL_047c;
				case 17:
					value = null;
					return;
				case 3:
					value = new WaitForOneFrame();
					num = (MemoryPackSerializer.release ? 1 : 5);
					break;
				case 6:
					value._name = text;
					goto IL_08b6;
				case 29:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_03da;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_03da;
				case 30:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_03da;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_03da;
				case 36:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08b6;
				case 5:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_02c5;
				case 42:
					value._ID = iD;
					goto IL_091d;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(WaitForOneFrame)), ((b2)), ((b)));
					return;
				case 32:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_020c;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_05bb;
				case 9:
					{
						num = ((b > b2) ? 26 : 28);
						break;
					}
					IL_03da:
					num = 49;
					break;
					IL_020c:
					num = 40;
					break;
					IL_05bb:
					num = 14;
					break;
					IL_08b6:
					num = 23;
					break;
					IL_047c:
					num = 32;
					break;
					IL_078e:
					num = 0;
					break;
					IL_02c5:
					num = 36;
					break;
					IL_091d:
					num = 33;
					break;
					IL_03e6:
					num = 52;
					break;
					IL_05a3:
					num = 20;
					break;
					IL_05ee:
					num = 29;
					break;
					IL_04a2:
					num = 11;
					break;
					IL_0857:
					num = 41;
					break;
					IL_04ba:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 25);
						break;
					}
					goto IL_03da;
					IL_0218:
					num = 4;
					break;
					IL_02d1:
					num = 3;
					break;
				}
			}
		}
	}
}
