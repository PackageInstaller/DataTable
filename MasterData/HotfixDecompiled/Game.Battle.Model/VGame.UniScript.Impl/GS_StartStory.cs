namespace VGame.UniScript.Impl
{
	[Name("启用(停止)剧情", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_StartStory : AGlobalScriptBase, IMemoryPackable<GS_StartStory>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_StartStoryFormatter : MemoryPackFormatter<GS_StartStory>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StartStory value)
			{
				GS_StartStory.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_StartStory value)
			{
				GS_StartStory.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("FirstStop")]
		[MemoryPackOrder(0)]
		[GatherPortsCallback]
		public bool FirstStop;

		public ValueInput<int> storyId;

		[fsSerializeAs("e")]
		[MemoryPackOrder(1)]
		public bool enable = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput output;

		public ValueInput<Unit> Target;

		static GS_StartStory()
		{
			GS_StartStory.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2168_default;
			__obf_state_2168_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StartStory>)(new GS_StartStoryFormatter()));
				goto IL_0077;
			__obf_state_2168_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_StartStory>())
				{
					goto __obf_state_2168_1;
				}
				goto IL_0077;
			__obf_state_2168_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2168_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StartStory[]>)(new ArrayFormatter<GS_StartStory>()));
				goto IL_005e;
			__obf_state_2168_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_StartStory[]>())
				{
					goto __obf_state_2168_3;
				}
				goto IL_005e;
			__obf_state_2168_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2168_4;
					}
					return;
				}
			IL_0077:
				goto __obf_state_2168_5;
			IL_005e:
				goto __obf_state_2168_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StartStory? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.FirstStop, in value.enable, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_StartStory? value)
		{
			int num = 47;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool firstStop = default;
			bool flag = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((value == null) ? 48 : 51);
					break;
				case 65:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_StartStory)), ((b2)), ((b)));
					return;
				case 17:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 35);
					break;
				case 40:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					goto IL_024d;
				case 19:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.FirstStop = firstStop;
					value.enable = flag;
					value.nodeIndex = num3;
					return;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_077e;
				case 58:
					value.nodeIndex = num3;
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 9;
					goto IL_04c1;
				case 21:
					if (4 <= b)
					{
						num = 57;
						break;
					}
					goto IL_018d;
				case 49:
					value = new GS_StartStory();
					num = ((!MemoryPackSerializer.release) ? 30 : 10);
					break;
				case 64:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					firstStop = value.FirstStop;
					flag = value.enable;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out firstStop);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_09b1;
				case 56:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 60;
						break;
					}
					goto IL_04c1;
				case 48:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					firstStop = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_0b46;
				case 23:
					value._tag = text;
					goto IL_05e5;
				case 29:
					if (9 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 54:
					value = null;
					return;
				case 6:
					num = ((value != null) ? 64 : 13);
					break;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0881;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_04c1;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_04c1;
				case 51:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					firstStop = value.FirstStop;
					flag = value.enable;
					num3 = value.nodeIndex;
					goto IL_0b46;
				case 57:
					value._tag = text;
					goto IL_018d;
				case 24:
					value._grouptag = grouptag;
					goto IL_0796;
				case 42:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0453;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_04c1;
				case 27:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0ac2;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_04c1;
				case 4:
					if (8 <= b)
					{
						num = 62;
						break;
					}
					goto IL_046b;
				case 55:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0553;
				case 44:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_067a;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_04c1;
				case 32:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0881;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 0;
						break;
					}
					goto IL_04c1;
				case 35:
					num = ((b <= b2) ? 9 : 65);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out firstStop);
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_04c1;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out firstStop);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_04c1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 17;
					}
					else
					{
						num = 54;
					}
					break;
				case 3:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_035f;
				case 22:
					value._name = text2;
					goto IL_035f;
				case 16:
					value._ID = iD;
					goto IL_0b51;
				case 8:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_05e5;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_04c1;
				case 67:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03b2;
				case 28:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0796;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_04c1;
				case 1:
					value.FirstStop = firstStop;
					goto IL_0553;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_04c1;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_04c1;
				case 12:
					if (value == null)
					{
						goto IL_0383;
					}
					goto IL_09b1;
				case 53:
					value._UID = uID;
					goto IL_077e;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_067a;
				case 18:
					value._ID = iD;
					goto IL_012f;
				case 36:
					value._grouptag = grouptag;
					goto IL_03b2;
				case 15:
					value.enable = flag;
					goto IL_08e7;
				case 14:
					value.FirstStop = firstStop;
					goto IL_024d;
				case 20:
					value._name = text2;
					goto IL_0453;
				case 66:
					value._UID = uID;
					goto IL_0ac2;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_04c1;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
					}
					goto IL_04c1;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out firstStop, out flag, out num3);
					goto IL_0383;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_04c1;
				case 2:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_012f;
				case 25:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_08e7;
				case 45:
					value.nodeIndex = num3;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 63;
						break;
					}
					goto IL_04c1;
				case 52:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0b51;
				case 62:
					{
						value.enable = flag;
						goto IL_046b;
					}
					IL_0453:
					num = 67;
					break;
					IL_0796:
					num = 21;
					break;
					IL_08e7:
					num = 27;
					break;
					IL_012f:
					num = 44;
					break;
					IL_0383:
					num = 49;
					break;
					IL_018d:
					num = 52;
					break;
					IL_03b2:
					num = 8;
					break;
					IL_0881:
					num = 40;
					break;
					IL_0b51:
					num = 32;
					break;
					IL_04c1:
					num = 12;
					break;
					IL_035f:
					num = 28;
					break;
					IL_05e5:
					num = 2;
					break;
					IL_0b46:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 59);
						break;
					}
					goto IL_04c1;
					IL_077e:
					num = 3;
					break;
					IL_067a:
					num = 55;
					break;
					IL_0553:
					num = 25;
					break;
					IL_09b1:
					num = 19;
					break;
					IL_046b:
					num = 29;
					break;
					IL_0ac2:
					num = 42;
					break;
					IL_024d:
					num = 4;
					break;
				}
			}
		}
	}
}
