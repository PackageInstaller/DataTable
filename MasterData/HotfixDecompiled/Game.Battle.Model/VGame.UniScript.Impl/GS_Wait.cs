namespace VGame.UniScript.Impl
{
	[Name("Wait", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("等待waitTime毫秒后触发Finish；In进入时立即走Start；Break强制提前触发一次Finish，Cancel仅取消定时不触发Finish。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_Wait : AScriptBase, IMemoryPackable<GS_Wait>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_WaitFormatter : MemoryPackFormatter<GS_Wait>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Wait value)
			{
				GS_Wait.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_Wait value)
			{
				GS_Wait.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> waitTime;

		public FlowOutput startPort;

		public FlowOutput finishPort;

		public long timerID;

		public bool bFinish;

		static GS_Wait()
		{
			GS_Wait.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2182_default;
			__obf_state_2182_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Wait>)(new GS_WaitFormatter()));
				goto IL_0092;
			__obf_state_2182_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2182_0;
				}
				return;
			__obf_state_2182_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Wait[]>())
				{
					goto __obf_state_2182_3;
				}
				goto IL_002e;
			__obf_state_2182_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Wait>())
				{
					goto __obf_state_2182_2;
				}
				goto IL_0092;
			__obf_state_2182_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Wait[]>)(new ArrayFormatter<GS_Wait>()));
				goto IL_002e;
			__obf_state_2182_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0092:
				goto __obf_state_2182_1;
			IL_002e:
				goto __obf_state_2182_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Wait? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_Wait? value)
		{
			int num = 0;
			int num2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_059c;
				case 34:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_033e;
				case 6:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0707;
				case 11:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_072a;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_059c;
				case 44:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0544;
				case 7:
					value.nodeIndex = num2;
					return;
				case 26:
					value = null;
					return;
				case 12:
					value.nodeIndex = num2;
					return;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0713;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_059c;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_059c;
				case 49:
					value = new GS_Wait();
					num = ((!MemoryPackSerializer.release) ? 11 : 34);
					break;
				case 16:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02a4;
				case 50:
					value._grouptag = grouptag;
					goto IL_02a4;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_Wait)), ((b2)), ((b)));
					return;
				case 29:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_059c;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_059c;
				case 51:
					if (value != null)
					{
						goto IL_01f0;
					}
					goto IL_0939;
				case 40:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04ae;
				case 46:
					b2 = (byte)num3;
					num = ((b != b2) ? 41 : 22);
					break;
				case 33:
					value._ID = iD;
					goto IL_0707;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 46;
					break;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_059c;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0945;
				case 5:
					value._ID = iD;
					goto IL_0544;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_059c;
				case 23:
					value._UID = uID;
					goto IL_072a;
				case 22:
					num = ((value != null) ? 54 : 15);
					break;
				case 41:
					num = ((b <= b2) ? 1 : 14);
					break;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_059c;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_089a;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_059c;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0713;
				case 30:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_059c;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_059c;
				case 43:
					value._tag = text2;
					goto IL_0673;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0939;
				case 52:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0945;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_01d8;
				case 10:
					value._UID = uID;
					goto IL_033e;
				case 28:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_03ce;
				case 38:
					value._tag = text2;
					goto IL_01d8;
				case 1:
					num = ((value == null) ? 48 : 25);
					break;
				case 55:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01b0;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_059c;
				case 54:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01f0;
				case 8:
					value._name = text;
					goto IL_01b0;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_03ce;
				case 19:
					value._name = text;
					goto IL_04ae;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_059c;
				case 37:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_089a;
				case 4:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 43;
							break;
						}
						goto IL_0673;
					}
					IL_01f0:
					num = 21;
					break;
					IL_0939:
					num = 49;
					break;
					IL_01b0:
					num = 28;
					break;
					IL_0544:
					num = 37;
					break;
					IL_03ce:
					num = 4;
					break;
					IL_01d8:
					num = 44;
					break;
					IL_0673:
					num = 6;
					break;
					IL_02a4:
					num = 53;
					break;
					IL_089a:
					num = 30;
					break;
					IL_059c:
					num = 51;
					break;
					IL_033e:
					num = 55;
					break;
					IL_0945:
					num = 29;
					break;
					IL_072a:
					num = 40;
					break;
					IL_0713:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 39);
						break;
					}
					goto IL_059c;
					IL_0707:
					num = 52;
					break;
					IL_04ae:
					num = 16;
					break;
				}
			}
		}
	}
}
