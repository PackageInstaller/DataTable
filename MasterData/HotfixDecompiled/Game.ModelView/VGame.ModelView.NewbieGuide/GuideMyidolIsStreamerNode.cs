namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("我推-是否是主播账号", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideMyidolIsStreamerNode : GuideBoolCondNodeBase, IMemoryPackable<GuideMyidolIsStreamerNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideMyidolIsStreamerNodeFormatter : MemoryPackFormatter<GuideMyidolIsStreamerNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideMyidolIsStreamerNode value)
			{
				GuideMyidolIsStreamerNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideMyidolIsStreamerNode value)
			{
				GuideMyidolIsStreamerNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideMyidolIsStreamerNode()
		{
			GuideMyidolIsStreamerNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1227_default;
			__obf_state_1227_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideMyidolIsStreamerNode>)(new GuideMyidolIsStreamerNodeFormatter()));
				goto IL_0095;
			__obf_state_1227_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideMyidolIsStreamerNode[]>)(new ArrayFormatter<GuideMyidolIsStreamerNode>()));
				goto IL_008a;
			__obf_state_1227_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1227_3;
				}
				return;
			__obf_state_1227_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideMyidolIsStreamerNode>())
				{
					goto __obf_state_1227_1;
				}
				goto IL_0095;
			__obf_state_1227_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideMyidolIsStreamerNode[]>())
				{
					goto __obf_state_1227_4;
				}
				goto IL_008a;
			__obf_state_1227_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_008a:
				goto __obf_state_1227_5;
			IL_0095:
				goto __obf_state_1227_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideMyidolIsStreamerNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideMyidolIsStreamerNode? value)
		{
			int num = 47;
			byte b = default;
			int iD = default;
			string text = default;
			string grouptag = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					value._name = text;
					goto IL_0592;
				case 4:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_08cf;
				case 29:
					value._grouptag = grouptag;
					goto IL_07bc;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_02ec;
				case 8:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05c8;
				case 49:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_07c8;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_02ec;
				case 22:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_062b;
				case 53:
					num = ((value == null) ? 13 : 8);
					break;
				case 55:
					if (value != null)
					{
						goto IL_05c8;
					}
					goto IL_05d4;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_08cf;
				case 25:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_07bc;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_02ec;
				case 37:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02bb;
				case 18:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0538;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_02ec;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_02ec;
				case 30:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 32:
					value._UID = uID;
					goto IL_06ec;
				case 5:
					value._tag = text2;
					goto IL_07c8;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_02ec;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_02ec;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideMyidolIsStreamerNode)), ((b2)), ((b)));
					return;
				case 42:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_04a8;
				case 1:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04a8;
				case 14:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0416;
				case 20:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03a0;
				case 43:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 53);
					break;
				case 10:
					num = ((b <= b2) ? 3 : 28);
					break;
				case 40:
					value.nodeIndex = num2;
					return;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_02ec;
				case 19:
					value._tag = text2;
					goto IL_03a0;
				case 41:
					value._ID = iD;
					goto IL_02bb;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_02ec;
				case 36:
					value = null;
					return;
				case 9:
					value._name = text;
					goto IL_08db;
				case 0:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0767;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_02ec;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_062b;
				case 27:
					value._ID = iD;
					goto IL_0767;
				case 3:
					num = ((value == null) ? 42 : 38);
					break;
				case 50:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_08db;
				case 12:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 43;
					}
					else
					{
						num = 36;
					}
					break;
				case 17:
					value._UID = uID;
					goto IL_0538;
				case 21:
					value._grouptag = grouptag;
					goto IL_0416;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_02ec;
				case 26:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 44:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0592;
				case 45:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_06ec;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_02ec;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05d4;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_02ec;
				case 34:
					value = new GuideMyidolIsStreamerNode();
					num = (MemoryPackSerializer.release ? 18 : 45);
					break;
				case 52:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 35;
							break;
						}
						goto IL_02ec;
					}
					IL_06ec:
					num = 44;
					break;
					IL_08cf:
					num = 1;
					break;
					IL_07c8:
					num = 0;
					break;
					IL_05c8:
					num = 26;
					break;
					IL_0538:
					num = 50;
					break;
					IL_02bb:
					num = 4;
					break;
					IL_0767:
					num = 22;
					break;
					IL_08db:
					num = 25;
					break;
					IL_02ec:
					num = 55;
					break;
					IL_05d4:
					num = 34;
					break;
					IL_03a0:
					num = 37;
					break;
					IL_07bc:
					num = 49;
					break;
					IL_0416:
					num = 20;
					break;
					IL_04a8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 15);
						break;
					}
					goto IL_02ec;
					IL_062b:
					num = 30;
					break;
					IL_0592:
					num = 14;
					break;
				}
			}
		}
	}
}
