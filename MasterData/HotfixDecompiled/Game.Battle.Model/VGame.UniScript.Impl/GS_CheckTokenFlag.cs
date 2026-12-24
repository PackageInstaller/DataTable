namespace VGame.UniScript.Impl
{
	[Name("检测Token分类", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断指定Token(type)的配置分类(TokenFlag)是否包含flag，命中走True，否则走False。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CheckTokenFlag : AGlobalScriptBase, IMemoryPackable<GS_CheckTokenFlag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CheckTokenFlagFormatter : MemoryPackFormatter<GS_CheckTokenFlag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckTokenFlag value)
			{
				GS_CheckTokenFlag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CheckTokenFlag value)
			{
				GS_CheckTokenFlag.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.token.ETokenType> type;

		public ValueInput<cfg.token.ETokenFlag> flag;

		[NonSerialized]
		public FlowOutput truePort;

		[NonSerialized]
		public FlowOutput falsePort;

		static GS_CheckTokenFlag()
		{
			GS_CheckTokenFlag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2084_default;
			__obf_state_2084_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckTokenFlag>)(new GS_CheckTokenFlagFormatter()));
				goto IL_00a3;
			__obf_state_2084_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckTokenFlag>())
				{
					goto __obf_state_2084_3;
				}
				goto IL_00a3;
			__obf_state_2084_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckTokenFlag[]>())
				{
					goto __obf_state_2084_2;
				}
				goto IL_002e;
			__obf_state_2084_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckTokenFlag[]>)(new ArrayFormatter<GS_CheckTokenFlag>()));
				goto IL_002e;
			__obf_state_2084_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2084_4;
				}
				return;
			__obf_state_2084_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a3:
				goto __obf_state_2084_1;
			IL_002e:
				goto __obf_state_2084_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckTokenFlag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CheckTokenFlag? value)
		{
			int num = 13;
			byte b2 = default;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 36;
						break;
					}
					goto IL_0774;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 15;
						break;
					}
					goto IL_0774;
				case 31:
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
					goto IL_0288;
				case 32:
					if (4 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_0573;
				case 27:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 11:
					value._UID = uID;
					goto IL_04da;
				case 2:
					value._tag = text2;
					goto IL_0573;
				case 19:
					value._ID = iD;
					goto IL_088a;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 20;
						break;
					}
					goto IL_0774;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_0774;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03a2;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 8;
						break;
					}
					goto IL_0774;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 9;
						break;
					}
					goto IL_0774;
				case 14:
					if (2 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_0371;
				case 0:
					value._grouptag = grouptag;
					goto IL_08e5;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_091a;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_047d;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 38;
						break;
					}
					goto IL_0774;
				case 47:
					value._ID = iD;
					goto IL_00f3;
				case 43:
					if (7 <= b2)
					{
						num = 40;
						break;
					}
					return;
				case 17:
					if (6 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0598;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 7;
						break;
					}
					goto IL_0774;
				case 30:
					value._grouptag = grouptag;
					goto IL_0447;
				case 34:
					if (7 <= b2)
					{
						num = 55;
						break;
					}
					return;
				case 40:
					value.nodeIndex = num2;
					return;
				case 42:
					b = (byte)num3;
					num = ((b2 != b) ? 51 : 16);
					break;
				case 24:
					if (3 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_08e5;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 28;
						break;
					}
					goto IL_0774;
				case 3:
					value._tag = text2;
					goto IL_07c7;
				case 16:
					num = ((value != null) ? 31 : 49);
					break;
				case 51:
					num = ((b2 > b) ? 18 : 45);
					break;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_07c7;
				case 45:
					num = ((value == null) ? 41 : 1);
					break;
				case 5:
					if ((1) <= b2)
					{
						num = 11;
						break;
					}
					goto IL_04da;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0598;
				case 25:
					if (5 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_00f3;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03a2;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 46;
						break;
					}
					goto IL_0774;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 42;
					}
					else
					{
						num = 6;
					}
					break;
				case 33:
					if ((1) <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0896;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0774;
				case 26:
					if (value != null)
					{
						goto IL_0288;
					}
					goto IL_091a;
				case 52:
					if (6 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_047d;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 50;
						break;
					}
					goto IL_0774;
				case 21:
					if (3 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_0447;
				case 22:
					value = new GS_CheckTokenFlag();
					num = (MemoryPackSerializer.release ? 5 : 33);
					break;
				case 23:
					if (5 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_088a;
				case 48:
					if (2 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_05f0;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 39;
						break;
					}
					goto IL_0774;
				case 55:
					value.nodeIndex = num2;
					return;
				case 10:
					value._UID = uID;
					goto IL_0896;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 44;
						break;
					}
					goto IL_0774;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CheckTokenFlag)), ((b)), ((b2)));
					return;
				case 6:
					value = null;
					return;
				case 54:
					value._name = text;
					goto IL_05f0;
				case 53:
					{
						value._name = text;
						goto IL_0371;
					}
					IL_0598:
					num = 43;
					break;
					IL_04da:
					num = 48;
					break;
					IL_05f0:
					num = 24;
					break;
					IL_00f3:
					num = 52;
					break;
					IL_047d:
					num = 34;
					break;
					IL_0896:
					num = 14;
					break;
					IL_091a:
					num = 22;
					break;
					IL_08e5:
					num = 32;
					break;
					IL_0371:
					num = 21;
					break;
					IL_0573:
					num = 25;
					break;
					IL_03a2:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 29 : 4);
						break;
					}
					goto IL_0774;
					IL_0288:
					num = 27;
					break;
					IL_07c7:
					num = 23;
					break;
					IL_0774:
					num = 26;
					break;
					IL_088a:
					num = 17;
					break;
					IL_0447:
					num = 35;
					break;
				}
			}
		}
	}
}
