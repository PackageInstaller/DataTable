namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Time")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Wait While condition value is true", "")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitWhile : AsyncNode, IMemoryPackable<WaitWhile>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitWhileFormatter : MemoryPackFormatter<WaitWhile>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitWhile value)
			{
				WaitWhile.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitWhile value)
			{
				WaitWhile.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(WaitWhile?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public ValueInput<bool> condition;

		static WaitWhile()
		{
			WaitWhile.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_175_default;
			__obf_state_175_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitWhile[]>)(new ArrayFormatter<WaitWhile>()));
				goto IL_00a6;
			__obf_state_175_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_175_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_175_2;
				}
				return;
			__obf_state_175_0:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitWhile[]>())
				{
					goto __obf_state_175_1;
				}
				goto IL_00a6;
			__obf_state_175_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitWhile>)(new WaitWhileFormatter()));
				goto IL_0050;
			__obf_state_175_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<WaitWhile>())
					{
						goto __obf_state_175_3;
					}
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_175_0;
			IL_00a6:
				goto __obf_state_175_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitWhile? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitWhile? value)
		{
			int num = 23;
			byte b = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					num = ((value == null) ? 32 : 3);
					break;
				case 21:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_013c;
				case 39:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_04d8;
				case 36:
					value._grouptag = grouptag;
					goto IL_0745;
				case 9:
					value.nodeIndex = num2;
					return;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_013c;
				case 10:
					b2 = (byte)num3;
					num = ((b != b2) ? 18 : 11);
					break;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0341;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_013c;
				case 40:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0739;
				case 18:
					num = ((b <= b2) ? 38 : 26);
					break;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_013c;
				case 7:
					value._name = text2;
					goto IL_04d8;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_018b;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_013c;
				case 14:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_013c;
				case 15:
					value = null;
					return;
				case 37:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0839;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_013c;
				case 33:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0341;
				case 25:
					value._ID = iD;
					goto IL_043a;
				case 44:
					value._UID = uID;
					goto IL_018b;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_013c;
				case 29:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_043a;
				case 30:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03f4;
				case 28:
					if (value == null)
					{
						goto IL_0158;
					}
					goto IL_0197;
				case 13:
					value = new WaitWhile();
					num = (MemoryPackSerializer.release ? 42 : 51);
					break;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_013c;
				case 12:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0158;
				case 35:
					value._ID = iD;
					goto IL_0739;
				case 43:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0230;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(WaitWhile)), ((b2)), ((b)));
					return;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_013c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 10;
					}
					else
					{
						num = 15;
					}
					break;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_013c;
				case 4:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0256;
				case 47:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_04cc;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_013c;
				case 50:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0745;
				case 55:
					value._grouptag = grouptag;
					goto IL_0839;
				case 45:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0876;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08f2;
				case 22:
					value._name = text2;
					goto IL_03f4;
				case 0:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0197;
				case 8:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_013c;
				case 27:
					value._tag = text;
					goto IL_0256;
				case 41:
					value._tag = text;
					goto IL_0876;
				case 32:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08f2;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0230;
				case 11:
					num = ((value != null) ? 0 : 12);
					break;
				case 6:
					value._UID = uID;
					goto IL_04cc;
				case 52:
					value.nodeIndex = num2;
					return;
				case 5:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 24;
							break;
						}
						goto IL_013c;
					}
					IL_04d8:
					num = 37;
					break;
					IL_08f2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 8);
						break;
					}
					goto IL_013c;
					IL_0839:
					num = 45;
					break;
					IL_0876:
					num = 40;
					break;
					IL_04cc:
					num = 39;
					break;
					IL_0256:
					num = 29;
					break;
					IL_018b:
					num = 30;
					break;
					IL_0745:
					num = 4;
					break;
					IL_0230:
					num = 47;
					break;
					IL_0739:
					num = 43;
					break;
					IL_0197:
					num = 46;
					break;
					IL_0158:
					num = 13;
					break;
					IL_03f4:
					num = 50;
					break;
					IL_013c:
					num = 28;
					break;
					IL_043a:
					num = 33;
					break;
					IL_0341:
					num = 14;
					break;
				}
			}
		}
	}
}
