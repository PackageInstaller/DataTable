namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示UI界面", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ShowTempUI : TriggerNode, IMemoryPackable<GS_ShowTempUI>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_ShowTempUIFormatter : MemoryPackFormatter<GS_ShowTempUI>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowTempUI value)
			{
				GS_ShowTempUI.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ShowTempUI value)
			{
				GS_ShowTempUI.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<bool> show;

		public ValueInput<Entity> target;

		public ValueInput<string> Panel;

		public new FlowOutput output;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static GS_ShowTempUI()
		{
			GS_ShowTempUI.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_708_default;
			__obf_state_708_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowTempUI[]>)(new ArrayFormatter<GS_ShowTempUI>()));
				goto IL_00a6;
			__obf_state_708_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowTempUI>)(new GS_ShowTempUIFormatter()));
				goto IL_00b1;
			__obf_state_708_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_708_1;
				}
				return;
			__obf_state_708_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowTempUI>())
				{
					goto __obf_state_708_2;
				}
				goto IL_00b1;
			__obf_state_708_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowTempUI[]>())
				{
					goto __obf_state_708_3;
				}
				goto IL_00a6;
			__obf_state_708_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00b1:
				goto __obf_state_708_4;
			IL_00a6:
				goto __obf_state_708_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowTempUI? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ShowTempUI? value)
		{
			int num = 28;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_033e;
				case 11:
					num = ((value == null) ? 16 : 4);
					break;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_033e;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_014f;
				case 51:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_033e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 44;
					break;
				case 47:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0527;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_074a;
				case 26:
					value._grouptag = grouptag;
					goto IL_0527;
				case 27:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_02db;
				case 53:
					if (value != null)
					{
						goto IL_0777;
					}
					goto IL_084e;
				case 54:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0166;
				case 7:
					value._grouptag = grouptag;
					goto IL_047a;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_033e;
				case 6:
					value._UID = uID;
					goto IL_073e;
				case 18:
					value._ID = iD;
					goto IL_0166;
				case 8:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_014f;
				case 50:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0761;
				case 2:
					value._tag = text2;
					goto IL_051b;
				case 38:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0282;
				case 40:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03bb;
				case 19:
					value._name = text;
					goto IL_0137;
				case 0:
					value._name = text;
					goto IL_0282;
				case 31:
					value._ID = iD;
					goto IL_0761;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_03bb;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_033e;
				case 25:
					value.nodeIndex = num2;
					return;
				case 17:
					value = new GS_ShowTempUI();
					num = (MemoryPackSerializer.release ? 45 : 27);
					break;
				case 20:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_047a;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_073e;
				case 15:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0137;
				case 3:
					value._UID = uID;
					goto IL_02db;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_033e;
				case 4:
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
					goto IL_0777;
				case 39:
					value._tag = text2;
					goto IL_0328;
				case 55:
					value = null;
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_033e;
				case 44:
					b2 = (byte)num3;
					num = ((b != b2) ? 49 : 11);
					break;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_033e;
				case 37:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 22:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_051b;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_033e;
				case 13:
					num = ((value == null) ? 41 : 14);
					break;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_084e;
				case 49:
					num = ((b <= b2) ? 13 : 46);
					break;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0328;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_033e;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_074a;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ShowTempUI)), ((b2)), ((b)));
					return;
				case 42:
					value.nodeIndex = num2;
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_033e;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_033e;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_033e;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_033e;
				case 32:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.nodeIndex = num2;
						return;
					}
					IL_073e:
					num = 38;
					break;
					IL_047a:
					num = 33;
					break;
					IL_0166:
					num = 8;
					break;
					IL_0777:
					num = 32;
					break;
					IL_084e:
					num = 17;
					break;
					IL_033e:
					num = 53;
					break;
					IL_02db:
					num = 15;
					break;
					IL_0328:
					num = 54;
					break;
					IL_074a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 10);
						break;
					}
					goto IL_033e;
					IL_014f:
					num = 37;
					break;
					IL_0137:
					num = 47;
					break;
					IL_03bb:
					num = 51;
					break;
					IL_0527:
					num = 22;
					break;
					IL_0282:
					num = 20;
					break;
					IL_051b:
					num = 50;
					break;
					IL_0761:
					num = 40;
					break;
				}
			}
		}
	}
}
