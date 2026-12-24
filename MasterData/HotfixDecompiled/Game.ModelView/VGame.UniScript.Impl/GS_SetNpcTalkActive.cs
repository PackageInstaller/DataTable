namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Npc对话显示隐藏", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetNpcTalkActive : AGlobalScriptBase, IMemoryPackable<GS_SetNpcTalkActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_SetNpcTalkActiveFormatter : MemoryPackFormatter<GS_SetNpcTalkActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetNpcTalkActive value)
			{
				GS_SetNpcTalkActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetNpcTalkActive value)
			{
				GS_SetNpcTalkActive.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<bool> active;

		[NonSerialized]
		public FlowOutput output;

		static GS_SetNpcTalkActive()
		{
			GS_SetNpcTalkActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_705_default;
			__obf_state_705_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_705_2;
				}
				return;
			__obf_state_705_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetNpcTalkActive[]>())
				{
					goto __obf_state_705_1;
				}
				goto IL_004d;
			__obf_state_705_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetNpcTalkActive>())
				{
					goto __obf_state_705_3;
				}
				goto IL_0037;
			__obf_state_705_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetNpcTalkActive>)(new GS_SetNpcTalkActiveFormatter()));
				goto IL_0037;
			__obf_state_705_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetNpcTalkActive[]>)(new ArrayFormatter<GS_SetNpcTalkActive>()));
				goto IL_004d;
			__obf_state_705_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_705_5;
			IL_0037:
				goto __obf_state_705_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetNpcTalkActive? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetNpcTalkActive? value)
		{
			int num = 48;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_07e4;
				case 20:
					value.nodeIndex = num2;
					return;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_07e4;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_07e4;
				case 3:
					value._tag = text2;
					goto IL_0671;
				case 31:
					num = ((b <= b2) ? 14 : 17);
					break;
				case 11:
					value._ID = iD;
					goto IL_046c;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetNpcTalkActive)), ((b2)), ((b)));
					return;
				case 22:
					num = ((value != null) ? 47 : 55);
					break;
				case 23:
					value._grouptag = grouptag;
					goto IL_0808;
				case 43:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_01a4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07e4;
				case 8:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07f0;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_07e4;
				case 19:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 9:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0721;
				case 26:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_08a6;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0671;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_07e4;
				case 46:
					value._UID = uID;
					goto IL_0792;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_07e4;
				case 28:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0716;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0836;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_07e4;
				case 33:
					value._ID = iD;
					goto IL_08c1;
				case 13:
					value = new GS_SetNpcTalkActive();
					num = (MemoryPackSerializer.release ? 39 : 26);
					break;
				case 14:
					num = ((value != null) ? 44 : 28);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_07e4;
				case 5:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_067d;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 22 : 31);
					break;
				case 7:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_046c;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0721;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 52:
					value._tag = text2;
					goto IL_0563;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0716;
				case 16:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0478;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_07e4;
				case 47:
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
					goto IL_0412;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 32;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 24;
					break;
				case 37:
					if (value != null)
					{
						goto IL_0412;
					}
					goto IL_0836;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_01a4;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_07e4;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_07e4;
				case 1:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_08c1;
				case 25:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0808;
				case 53:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 36:
					value._UID = uID;
					goto IL_08a6;
				case 50:
					value.nodeIndex = num2;
					return;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_07e4;
				case 10:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0563;
				case 49:
					value._name = text;
					goto IL_067d;
				case 32:
					value = null;
					return;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0792;
				case 51:
					value._name = text;
					goto IL_0478;
				case 38:
					value._grouptag = grouptag;
					goto IL_07f0;
				case 15:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 35;
							break;
						}
						goto IL_07e4;
					}
					IL_0792:
					num = 16;
					break;
					IL_046c:
					num = 9;
					break;
					IL_08a6:
					num = 5;
					break;
					IL_07e4:
					num = 37;
					break;
					IL_0721:
					num = 53;
					break;
					IL_0412:
					num = 41;
					break;
					IL_0478:
					num = 25;
					break;
					IL_0563:
					num = 1;
					break;
					IL_07f0:
					num = 27;
					break;
					IL_067d:
					num = 8;
					break;
					IL_0671:
					num = 7;
					break;
					IL_01a4:
					num = 19;
					break;
					IL_08c1:
					num = 43;
					break;
					IL_0836:
					num = 13;
					break;
					IL_0716:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 42 : 18);
						break;
					}
					goto IL_07e4;
					IL_0808:
					num = 10;
					break;
				}
			}
		}
	}
}
