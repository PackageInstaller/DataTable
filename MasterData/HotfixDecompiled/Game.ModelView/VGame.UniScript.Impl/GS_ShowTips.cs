namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示Tips", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ShowTips : AGlobalScriptBase, IMemoryPackable<GS_ShowTips>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_ShowTipsFormatter : MemoryPackFormatter<GS_ShowTips>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowTips value)
			{
				GS_ShowTips.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ShowTips value)
			{
				GS_ShowTips.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<string> msg;

		[NonSerialized]
		public FlowOutput output;

		static GS_ShowTips()
		{
			GS_ShowTips.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_709_default;
			__obf_state_709_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowTips[]>())
				{
					goto __obf_state_709_4;
				}
				goto IL_004d;
			__obf_state_709_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowTips[]>)(new ArrayFormatter<GS_ShowTips>()));
				goto IL_004d;
			__obf_state_709_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_709_1;
				}
				return;
			__obf_state_709_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_709_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowTips>)(new GS_ShowTipsFormatter()));
				goto IL_008d;
			__obf_state_709_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowTips>())
					{
						goto __obf_state_709_3;
					}
					goto IL_008d;
				}
			IL_008d:
				goto __obf_state_709_5;
			IL_004d:
				goto __obf_state_709_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowTips? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ShowTips? value)
		{
			int num = 3;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 49:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_05ac;
				case 24:
					value._UID = uID;
					goto IL_08e7;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_07b7;
				case 46:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0799;
				case 32:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0438;
				case 19:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07c3;
				case 45:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0444;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_078d;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ShowTips)), ((b2)), ((b)));
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_07b7;
				case 13:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_078d;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_07b7;
				case 35:
					value._ID = iD;
					goto IL_00f3;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_07b7;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_07b7;
				case 5:
					value._name = text2;
					goto IL_0799;
				case 21:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06c4;
				case 27:
					value._tag = text;
					goto IL_0438;
				case 29:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_02ad;
				case 2:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0237;
				case 11:
					value._tag = text;
					goto IL_0939;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_07b7;
				case 4:
					value._ID = iD;
					goto IL_07c3;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_07b7;
				case 43:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_07b7;
				case 12:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0939;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 6;
					}
					else
					{
						num = 9;
					}
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_07b7;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05b8;
				case 22:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0444;
				case 18:
					value._UID = uID;
					goto IL_02ad;
				case 38:
					value._name = text2;
					goto IL_06c4;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_07b7;
				case 31:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03d3;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_07b7;
				case 42:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_08e7;
				case 20:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_07b7;
				case 8:
					value.nodeIndex = num2;
					return;
				case 23:
					value.nodeIndex = num2;
					return;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_05ac;
				case 17:
					value._grouptag = grouptag;
					goto IL_0237;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_07b7;
				case 6:
					b2 = (byte)num3;
					num = ((b != b2) ? 47 : 41);
					break;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_07b7;
				case 47:
					num = ((b > b2) ? 14 : 39);
					break;
				case 9:
					value = null;
					return;
				case 54:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_069c;
				case 36:
					value = new GS_ShowTips();
					num = ((!MemoryPackSerializer.release) ? 29 : 42);
					break;
				case 40:
					if (value != null)
					{
						goto IL_03d3;
					}
					goto IL_05b8;
				case 37:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_00f3;
				case 41:
					num = ((value == null) ? 33 : 31);
					break;
				case 39:
					num = ((value != null) ? 45 : 22);
					break;
				case 55:
					{
						value._grouptag = grouptag;
						goto IL_069c;
					}
					IL_02ad:
					num = 21;
					break;
					IL_08e7:
					num = 46;
					break;
					IL_06c4:
					num = 2;
					break;
					IL_069c:
					num = 12;
					break;
					IL_0438:
					num = 0;
					break;
					IL_00f3:
					num = 49;
					break;
					IL_0799:
					num = 54;
					break;
					IL_03d3:
					num = 37;
					break;
					IL_05b8:
					num = 36;
					break;
					IL_078d:
					num = 20;
					break;
					IL_0444:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 26 : 48);
						break;
					}
					goto IL_07b7;
					IL_05ac:
					num = 43;
					break;
					IL_07b7:
					num = 40;
					break;
					IL_0939:
					num = 19;
					break;
					IL_07c3:
					num = 13;
					break;
					IL_0237:
					num = 32;
					break;
				}
			}
		}
	}
}
