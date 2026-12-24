namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Time")]
	[Game.Base.UniScript.CanvasCore.Design.Description("等待若干帧后再继续执行", "")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitForFrames : AsyncNode, IMemoryPackable<WaitForFrames>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitForFramesFormatter : MemoryPackFormatter<WaitForFrames>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitForFrames value)
			{
				WaitForFrames.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitForFrames value)
			{
				WaitForFrames.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(WaitForFrames?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public ValueInput<int> frames;

		static WaitForFrames()
		{
			WaitForFrames.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_173_default;
			__obf_state_173_5:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitForFrames[]>())
				{
					goto __obf_state_173_2;
				}
				goto IL_0098;
			__obf_state_173_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_173_1;
				}
				return;
			__obf_state_173_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_173_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitForFrames[]>)(new ArrayFormatter<WaitForFrames>()));
				goto IL_0098;
			__obf_state_173_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitForFrames>)(new WaitForFramesFormatter()));
				goto IL_008d;
			__obf_state_173_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<WaitForFrames>())
					{
						goto __obf_state_173_3;
					}
					goto IL_008d;
				}
			IL_008d:
				goto __obf_state_173_5;
			IL_0098:
				goto __obf_state_173_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitForFrames? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitForFrames? value)
		{
			int num = 38;
			byte b = default;
			int iD = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 47:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_06e6;
				case 3:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0831;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_06e6;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_06e6;
				case 11:
					value = null;
					return;
				case 36:
					num = ((value != null) ? 2 : 20);
					break;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_056e;
				case 41:
					value.nodeIndex = num2;
					return;
				case 13:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 42:
					value._UID = uID;
					goto IL_0876;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(WaitForFrames)), ((b2)), ((b)));
					return;
				case 8:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0876;
				case 24:
					b2 = (byte)num3;
					num = ((b != b2) ? 35 : 36);
					break;
				case 23:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03f4;
				case 33:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_06e6;
				case 27:
					value._grouptag = grouptag;
					goto IL_085a;
				case 32:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0667;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_06e6;
				case 17:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_06e6;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0831;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 24;
					}
					else
					{
						num = 11;
					}
					break;
				case 0:
					value._name = text2;
					goto IL_067f;
				case 49:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_013a;
				case 29:
					value._ID = iD;
					goto IL_0256;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_06e6;
				case 16:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_085a;
				case 54:
					if (value != null)
					{
						goto IL_0163;
					}
					goto IL_0291;
				case 6:
					value._tag = text;
					goto IL_0667;
				case 21:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_06e6;
				case 4:
					value.nodeIndex = num2;
					return;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0291;
				case 12:
					value._ID = iD;
					goto IL_05ec;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_06e6;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_06e6;
				case 46:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06bb;
				case 35:
					num = ((b > b2) ? 53 : 26);
					break;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_06e6;
				case 9:
					value = new WaitForFrames();
					num = ((!MemoryPackSerializer.release) ? 50 : 8);
					break;
				case 37:
					value._name = text2;
					goto IL_03f4;
				case 2:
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
					goto IL_0163;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_06e6;
				case 19:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_06bb;
				case 55:
					value._tag = text;
					goto IL_056e;
				case 5:
					value._grouptag = grouptag;
					goto IL_013a;
				case 31:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_01b9;
				case 51:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_067f;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_06e6;
				case 30:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 43:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0256;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_06e6;
				case 50:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_08ba;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_01b9;
				case 15:
					value._UID = uID;
					goto IL_08ba;
				case 48:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05ec;
				case 26:
					{
						num = ((value != null) ? 1 : 19);
						break;
					}
					IL_056e:
					num = 43;
					break;
					IL_08ba:
					num = 51;
					break;
					IL_0667:
					num = 48;
					break;
					IL_01b9:
					num = 46;
					break;
					IL_085a:
					num = 32;
					break;
					IL_06e6:
					num = 54;
					break;
					IL_06bb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 47);
						break;
					}
					goto IL_06e6;
					IL_03f4:
					num = 16;
					break;
					IL_0831:
					num = 30;
					break;
					IL_05ec:
					num = 31;
					break;
					IL_0163:
					num = 13;
					break;
					IL_0291:
					num = 9;
					break;
					IL_0256:
					num = 3;
					break;
					IL_0876:
					num = 23;
					break;
					IL_013a:
					num = 22;
					break;
					IL_067f:
					num = 49;
					break;
				}
			}
		}
	}
}
