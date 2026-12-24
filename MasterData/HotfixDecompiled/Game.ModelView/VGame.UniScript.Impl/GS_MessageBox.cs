namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("消息框", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_MessageBox : AGlobalScriptBase, IMemoryPackable<GS_MessageBox>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_MessageBoxFormatter : MemoryPackFormatter<GS_MessageBox>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_MessageBox value)
			{
				GS_MessageBox.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_MessageBox value)
			{
				GS_MessageBox.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<string> msg;

		[NonSerialized]
		public FlowOutput output;

		static GS_MessageBox()
		{
			GS_MessageBox.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_704_default;
			__obf_state_704_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_704_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_MessageBox>)(new GS_MessageBoxFormatter()));
				goto IL_0063;
			__obf_state_704_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_704_1;
				}
				return;
			__obf_state_704_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_MessageBox[]>())
				{
					goto __obf_state_704_5;
				}
				goto IL_004a;
			__obf_state_704_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_MessageBox[]>)(new ArrayFormatter<GS_MessageBox>()));
				goto IL_004a;
			__obf_state_704_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_MessageBox>())
					{
						goto __obf_state_704_2;
					}
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_704_0;
			IL_004a:
				goto __obf_state_704_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_MessageBox? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_MessageBox? value)
		{
			int num = 22;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					value._UID = uID;
					goto IL_0348;
				case 30:
					if (6 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_04bc;
				case 53:
					if (4 <= b2)
					{
						num = 35;
						break;
					}
					goto IL_0816;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 7)
					{
					}
					goto IL_0552;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 3;
					}
					break;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 14;
						break;
					}
					goto IL_0552;
				case 7:
					if ((1) <= b2)
					{
						num = 50;
						break;
					}
					goto IL_01bd;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 55;
						break;
					}
					goto IL_0552;
				case 2:
					if (2 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_07a6;
				case 39:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_079e;
				case 40:
					if (4 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_04b0;
				case 12:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_01c9;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 48;
						break;
					}
					goto IL_0552;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_MessageBox)), ((b)), ((b2)));
					return;
				case 29:
					if (3 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0915;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 26;
						break;
					}
					goto IL_0552;
				case 34:
					if (5 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_02fc;
				case 4:
					num = ((b2 > b) ? 32 : 11);
					break;
				case 17:
					if (7 <= b2)
					{
						num = 36;
						break;
					}
					return;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 46;
						break;
					}
					goto IL_0552;
				case 19:
					if (2 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_01f1;
				case 10:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_079e;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 45;
						break;
					}
					goto IL_0552;
				case 37:
					value._name = text2;
					goto IL_01f1;
				case 15:
					value.nodeIndex = num3;
					return;
				case 20:
					if ((1) <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0348;
				case 47:
					value._tag = text;
					goto IL_04b0;
				case 23:
					if (5 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_02f0;
				case 35:
					value._tag = text;
					goto IL_0816;
				case 13:
					value._ID = iD;
					goto IL_02f0;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0552;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0702;
				case 8:
					value._ID = iD;
					goto IL_02fc;
				case 18:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_04d5;
				case 6:
					if (7 <= b2)
					{
						num = 15;
						break;
					}
					return;
				case 44:
					value._grouptag = grouptag;
					goto IL_0915;
				case 16:
					value = new GS_MessageBox();
					num = ((!MemoryPackSerializer.release) ? 7 : 20);
					break;
				case 36:
					value.nodeIndex = num3;
					return;
				case 0:
					value._grouptag = grouptag;
					goto IL_0765;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 21;
						break;
					}
					goto IL_0552;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 52;
						break;
					}
					goto IL_0552;
				case 5:
					if (value != null)
					{
						goto IL_04d5;
					}
					goto IL_0702;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_04bc;
				case 3:
					value = null;
					return;
				case 9:
					if (3 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_0765;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 28;
						break;
					}
					goto IL_0552;
				case 54:
					value._name = text2;
					goto IL_07a6;
				case 11:
					num = ((value != null) ? 10 : 39);
					break;
				case 25:
					if (6 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_01c9;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 43;
						break;
					}
					goto IL_0552;
				case 27:
					num = ((value != null) ? 18 : 31);
					break;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 33;
						break;
					}
					goto IL_0552;
				case 50:
					value._UID = uID;
					goto IL_01bd;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 38;
						break;
					}
					goto IL_0552;
				case 1:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 4 : 27);
						break;
					}
					IL_0915:
					num = 53;
					break;
					IL_01c9:
					num = 17;
					break;
					IL_04b0:
					num = 23;
					break;
					IL_0765:
					num = 40;
					break;
					IL_079e:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 42);
						break;
					}
					goto IL_0552;
					IL_0816:
					num = 34;
					break;
					IL_0348:
					num = 2;
					break;
					IL_04d5:
					num = 12;
					break;
					IL_0702:
					num = 16;
					break;
					IL_04bc:
					num = 6;
					break;
					IL_02f0:
					num = 30;
					break;
					IL_07a6:
					num = 9;
					break;
					IL_01f1:
					num = 29;
					break;
					IL_0552:
					num = 5;
					break;
					IL_01bd:
					num = 19;
					break;
					IL_02fc:
					num = 25;
					break;
				}
			}
		}
	}
}
