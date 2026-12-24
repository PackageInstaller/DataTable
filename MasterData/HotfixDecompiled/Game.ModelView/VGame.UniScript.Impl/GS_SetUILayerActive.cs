namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示隐藏uilayer", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetUILayerActive : AGlobalScriptBase, IMemoryPackable<GS_SetUILayerActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_SetUILayerActiveFormatter : MemoryPackFormatter<GS_SetUILayerActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetUILayerActive value)
			{
				GS_SetUILayerActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetUILayerActive value)
			{
				GS_SetUILayerActive.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> UIChannel;

		public ValueInput<bool> active;

		[fsSerializeAs("controlInput")]
		[MemoryPackOrder(0)]
		[Game.Base.UniScript.CanvasCore.Design.Name("同时控制ui输入", 0)]
		public bool controlInput;

		[NonSerialized]
		public FlowOutput output;

		static GS_SetUILayerActive()
		{
			GS_SetUILayerActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_706_default;
			__obf_state_706_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetUILayerActive>)(new GS_SetUILayerActiveFormatter()));
				goto IL_0037;
			__obf_state_706_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetUILayerActive[]>)(new ArrayFormatter<GS_SetUILayerActive>()));
				goto IL_00ae;
			__obf_state_706_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetUILayerActive[]>())
				{
					goto __obf_state_706_3;
				}
				goto IL_00ae;
			__obf_state_706_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_706_2;
				}
				return;
			__obf_state_706_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_706_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SetUILayerActive>())
					{
						goto __obf_state_706_1;
					}
					goto IL_0037;
				}
			IL_00ae:
				goto __obf_state_706_4;
			IL_0037:
				goto __obf_state_706_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetUILayerActive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.controlInput, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetUILayerActive? value)
		{
			int num = 8;
			int iD = default;
			byte b = default;
			bool flag = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_09c1;
				case 24:
					value._UID = uID;
					goto IL_01d4;
				case 11:
					value.controlInput = flag;
					goto IL_042c;
				case 53:
					value._UID = uID;
					goto IL_08d8;
				case 2:
					value._ID = iD;
					goto IL_010b;
				case 12:
					value._tag = text2;
					goto IL_0524;
				case 20:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0444;
				case 54:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0725;
				case 10:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_026b;
				case 0:
					value.controlInput = flag;
					goto IL_02e1;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_09c1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 36;
					}
					else
					{
						num = 45;
					}
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_09c1;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_01fd;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 43;
						break;
					}
					goto IL_09c1;
				case 61:
					value._grouptag = grouptag;
					goto IL_07fb;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_09c1;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_09c1;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.controlInput;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_023f;
				case 36:
					b2 = (byte)num3;
					num = ((b == b2) ? 23 : 17);
					break;
				case 59:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_042c;
				case 23:
					num = ((value != null) ? 9 : 3);
					break;
				case 5:
					value._grouptag = grouptag;
					goto IL_0420;
				case 13:
					num = ((value == null) ? 21 : 27);
					break;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0552;
				case 56:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_01d4;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_09c1;
				case 7:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02e1;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetUILayerActive)), ((b2)), ((b)));
					return;
				case 32:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01fd;
				case 34:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_08d8;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_09c1;
				case 44:
					value._ID = iD;
					goto IL_0709;
				case 51:
					value.nodeIndex = num2;
					return;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_09c1;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_09c1;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.controlInput;
					num2 = value.nodeIndex;
					goto IL_03f1;
				case 45:
					value = null;
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_09c1;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_0a2c;
				case 57:
					value.nodeIndex = num2;
					return;
				case 55:
					value._tag = text2;
					goto IL_026b;
				case 26:
					value._name = text;
					goto IL_0725;
				case 16:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_09c1;
				case 37:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0a2c;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_09c1;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_09c1;
				case 48:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0524;
				case 14:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 46:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_07fb;
				case 31:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_010b;
				case 21:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03f1;
				case 41:
					if (value != null)
					{
						goto IL_023f;
					}
					goto IL_0552;
				case 30:
					value._name = text;
					goto IL_0444;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_09c1;
				case 49:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0420;
				case 28:
					value = new GS_SetUILayerActive();
					num = ((!MemoryPackSerializer.release) ? 56 : 34);
					break;
				case 38:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0709;
				case 58:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.controlInput = flag;
					value.nodeIndex = num2;
					return;
				case 17:
					num = ((b <= b2) ? 13 : 40);
					break;
				case 43:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						if (b != 8)
						{
						}
						goto IL_09c1;
					}
					IL_09c1:
					num = 41;
					break;
					IL_023f:
					num = 58;
					break;
					IL_0444:
					num = 46;
					break;
					IL_07fb:
					num = 10;
					break;
					IL_0524:
					num = 38;
					break;
					IL_01fd:
					num = 7;
					break;
					IL_0a2c:
					num = 59;
					break;
					IL_03f1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 47 : 35);
						break;
					}
					goto IL_09c1;
					IL_010b:
					num = 37;
					break;
					IL_042c:
					num = 16;
					break;
					IL_0709:
					num = 32;
					break;
					IL_08d8:
					num = 20;
					break;
					IL_02e1:
					num = 14;
					break;
					IL_0552:
					num = 28;
					break;
					IL_01d4:
					num = 54;
					break;
					IL_026b:
					num = 31;
					break;
					IL_0420:
					num = 48;
					break;
					IL_0725:
					num = 49;
					break;
				}
			}
		}
	}
}
