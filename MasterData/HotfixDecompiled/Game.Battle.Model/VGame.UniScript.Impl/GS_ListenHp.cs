namespace VGame.UniScript.Impl
{
	[Name("监听血量", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听回血相关事件（回血结算、触发回血、回耐结算），任一发生时触发Out。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ListenHp : AGlobalScriptBase, IMemoryPackable<GS_ListenHp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ListenHpFormatter : MemoryPackFormatter<GS_ListenHp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenHp value)
			{
				GS_ListenHp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ListenHp value)
			{
				GS_ListenHp.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_ListenHp()
		{
			GS_ListenHp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2112_default;
			__obf_state_2112_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenHp>)(new GS_ListenHpFormatter()));
				goto IL_00a9;
			__obf_state_2112_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2112_0;
				}
				return;
			__obf_state_2112_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenHp[]>())
				{
					goto __obf_state_2112_2;
				}
				goto IL_009e;
			__obf_state_2112_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenHp>())
				{
					goto __obf_state_2112_3;
				}
				goto IL_00a9;
			__obf_state_2112_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2112_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenHp[]>)(new ArrayFormatter<GS_ListenHp>()));
					goto IL_009e;
				}
			IL_00a9:
				goto __obf_state_2112_1;
			IL_009e:
				goto __obf_state_2112_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenHp? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ListenHp? value)
		{
			int num = 13;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_05f7;
				case 15:
					value._ID = iD;
					goto IL_0849;
				case 36:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0320;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_05f7;
				case 22:
					value = null;
					return;
				case 43:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_077b;
				case 25:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0277;
				case 17:
					value = new GS_ListenHp();
					num = (MemoryPackSerializer.release ? 42 : 32);
					break;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_05f7;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 22;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 3;
					break;
				case 54:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0849;
				case 34:
					value.nodeIndex = num2;
					return;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_04e2;
				case 29:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01fa;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_05f7;
				case 46:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0222;
				case 26:
					value._grouptag = grouptag;
					goto IL_0222;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_01fa;
				case 48:
					num = ((value != null) ? 43 : 50);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05f7;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ListenHp)), ((b2)), ((b)));
					return;
				case 40:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_02d3;
				case 51:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05ca;
				case 4:
					value._name = text2;
					goto IL_07bf;
				case 38:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0261;
				case 49:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04e2;
				case 12:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07bf;
				case 16:
					value._UID = uID;
					goto IL_01d6;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 24 : 1);
					break;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_05f7;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_05f7;
				case 27:
					value._tag = text;
					goto IL_0320;
				case 37:
					value._name = text2;
					goto IL_02d3;
				case 5:
					value._ID = iD;
					goto IL_0261;
				case 42:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0573;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_05f7;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_05f7;
				case 1:
					num = ((value != null) ? 6 : 47);
					break;
				case 6:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_076f;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_01d6;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_057f;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_05f7;
				case 10:
					if (value == null)
					{
						goto IL_057f;
					}
					goto IL_076f;
				case 14:
					value._UID = uID;
					goto IL_0573;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_05f7;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_077b;
				case 35:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 24:
					num = ((b <= b2) ? 48 : 20);
					break;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_05f7;
				case 28:
					value.nodeIndex = num2;
					return;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_05f7;
				case 45:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 9:
					value._tag = text;
					goto IL_05ca;
				case 23:
					value._grouptag = grouptag;
					goto IL_0277;
				case 33:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 8;
							break;
						}
						goto IL_05f7;
					}
					IL_0222:
					num = 36;
					break;
					IL_05f7:
					num = 10;
					break;
					IL_0277:
					num = 51;
					break;
					IL_057f:
					num = 17;
					break;
					IL_01fa:
					num = 45;
					break;
					IL_076f:
					num = 39;
					break;
					IL_04e2:
					num = 35;
					break;
					IL_0573:
					num = 40;
					break;
					IL_077b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 30 : 52);
						break;
					}
					goto IL_05f7;
					IL_0320:
					num = 54;
					break;
					IL_0849:
					num = 49;
					break;
					IL_01d6:
					num = 12;
					break;
					IL_0261:
					num = 29;
					break;
					IL_07bf:
					num = 46;
					break;
					IL_05ca:
					num = 38;
					break;
					IL_02d3:
					num = 25;
					break;
				}
			}
		}
	}
}
