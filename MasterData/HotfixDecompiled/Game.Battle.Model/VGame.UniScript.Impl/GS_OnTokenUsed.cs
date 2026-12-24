namespace VGame.UniScript.Impl
{
	[Name("使用Token时", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听指定类型(tokenType)的Token变化：数量增加走Enable，减少走Disable，同时输出触发者Owner和变化数量Num。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnTokenUsed : AGlobalScriptBase, IMemoryPackable<GS_OnTokenUsed>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnTokenUsedFormatter : MemoryPackFormatter<GS_OnTokenUsed>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnTokenUsed value)
			{
				GS_OnTokenUsed.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnTokenUsed value)
			{
				GS_OnTokenUsed.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> tokenType;

		[NonSerialized]
		public FlowOutput enable;

		[NonSerialized]
		public FlowOutput disable;

		public Unit lastOwner;

		public int lastNum;

		static GS_OnTokenUsed()
		{
			GS_OnTokenUsed.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2130_default;
			__obf_state_2130_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnTokenUsed>)(new GS_OnTokenUsedFormatter()));
				goto IL_006e;
			__obf_state_2130_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2130_4;
				}
				return;
			__obf_state_2130_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2130_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnTokenUsed[]>())
				{
					goto __obf_state_2130_3;
				}
				goto IL_00ae;
			__obf_state_2130_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnTokenUsed[]>)(new ArrayFormatter<GS_OnTokenUsed>()));
				goto IL_00ae;
			__obf_state_2130_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_OnTokenUsed>())
					{
						goto __obf_state_2130_2;
					}
					goto IL_006e;
				}
			IL_006e:
				goto __obf_state_2130_1;
			IL_00ae:
				goto __obf_state_2130_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnTokenUsed? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnTokenUsed? value)
		{
			int num = 12;
			int iD = default;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0721;
				case 31:
					num = ((b <= b2) ? 42 : 1);
					break;
				case 42:
					num = ((value == null) ? 51 : 14);
					break;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0721;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0721;
				case 39:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_04e6;
				case 49:
					value._ID = iD;
					goto IL_0822;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0721;
				case 28:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_03fc;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0721;
				case 32:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0924;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01ec;
				case 44:
					num = ((value != null) ? 33 : 4);
					break;
				case 11:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 18;
					}
					else
					{
						num = 45;
					}
					break;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_05f0;
				case 27:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_016b;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0721;
				case 53:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_06d7;
				case 45:
					value = null;
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_06d7;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnTokenUsed)), ((b2)), ((b)));
					return;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0721;
				case 51:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_030e;
				case 36:
					value._grouptag = grouptag;
					goto IL_02a3;
				case 16:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02a3;
				case 48:
					value._UID = uID;
					goto IL_0555;
				case 43:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05f0;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0721;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_0721;
				case 30:
					value = new GS_OnTokenUsed();
					num = ((!MemoryPackSerializer.release) ? 3 : 26);
					break;
				case 55:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0222;
				case 7:
					value._ID = iD;
					goto IL_04e6;
				case 52:
					value._tag = text;
					goto IL_0525;
				case 10:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 14:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_030e;
				case 47:
					value._tag = text;
					goto IL_016b;
				case 20:
					value._name = text2;
					goto IL_03fc;
				case 33:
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
					goto IL_087f;
				case 54:
					value._name = text2;
					goto IL_0222;
				case 37:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 6:
					value._UID = uID;
					goto IL_08f4;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_0721;
				case 40:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0525;
				case 38:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0822;
				case 8:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					b2 = (byte)num3;
					num = ((b != b2) ? 31 : 44);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0721;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0721;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0924;
				case 3:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0555;
				case 29:
					if (value == null)
					{
						goto IL_01ec;
					}
					goto IL_087f;
				case 24:
					value.nodeIndex = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0721;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0721;
				case 26:
					{
						if ((1) <= b)
						{
							num = 6;
							break;
						}
						goto IL_08f4;
					}
					IL_016b:
					num = 39;
					break;
					IL_05f0:
					num = 37;
					break;
					IL_0822:
					num = 32;
					break;
					IL_04e6:
					num = 43;
					break;
					IL_08f4:
					num = 55;
					break;
					IL_087f:
					num = 8;
					break;
					IL_0525:
					num = 38;
					break;
					IL_0222:
					num = 16;
					break;
					IL_0721:
					num = 29;
					break;
					IL_01ec:
					num = 30;
					break;
					IL_0555:
					num = 28;
					break;
					IL_0924:
					num = 10;
					break;
					IL_02a3:
					num = 27;
					break;
					IL_030e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 50 : 19);
						break;
					}
					goto IL_0721;
					IL_03fc:
					num = 53;
					break;
					IL_06d7:
					num = 40;
					break;
				}
			}
		}
	}
}
