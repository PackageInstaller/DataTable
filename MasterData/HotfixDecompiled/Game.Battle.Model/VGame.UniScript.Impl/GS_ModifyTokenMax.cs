namespace VGame.UniScript.Impl
{
	[Name("修改Token持有上限", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改指定类型Token实际持有者的持有上限，不得超过Token表上限。\n回退配置=true 回退为CToken.Max配置值（Max=-1时使用Numeric表上限）；回退配置=false 则设置当前上限。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyTokenMax : AGlobalScriptBase, IMemoryPackable<GS_ModifyTokenMax>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyTokenMaxFormatter : MemoryPackFormatter<GS_ModifyTokenMax>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyTokenMax value)
			{
				GS_ModifyTokenMax.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyTokenMax value)
			{
				GS_ModifyTokenMax.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> type;

		[NonSerialized]
		public ValueInput<Unit> owner;

		[Name("回退配置", 0)]
		[fsSerializeAs("restore")]
		[MemoryPackOrder(0)]
		public bool restore;

		[Name("上限值", 0)]
		[fsSerializeAs("value")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("restore", 0)]
		public int value;

		[NonSerialized]
		public FlowOutput output;

		static GS_ModifyTokenMax()
		{
			GS_ModifyTokenMax.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2123_default;
			__obf_state_2123_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyTokenMax>())
				{
					goto __obf_state_2123_3;
				}
				goto IL_0026;
			__obf_state_2123_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2123_0;
				}
				return;
			__obf_state_2123_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyTokenMax[]>())
				{
					goto __obf_state_2123_4;
				}
				goto IL_003c;
			__obf_state_2123_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyTokenMax>)(new GS_ModifyTokenMaxFormatter()));
				goto IL_0026;
			__obf_state_2123_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyTokenMax[]>)(new ArrayFormatter<GS_ModifyTokenMax>()));
				goto IL_003c;
			__obf_state_2123_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_003c:
				goto __obf_state_2123_1;
			IL_0026:
				goto __obf_state_2123_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyTokenMax? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.restore, in value.value, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyTokenMax? value)
		{
			int num = 44;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 64:
					value.value = num2;
					goto IL_06ef;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0162;
				case 65:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_036b;
				case 30:
					value._tag = text;
					goto IL_0748;
				case 29:
					value._ID = iD;
					goto IL_036b;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_0162;
				case 46:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_06ef;
				case 23:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.restore = flag;
					value.value = num2;
					value.nodeIndex = num3;
					return;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_02ce;
				case 7:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_018a;
				case 54:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					goto IL_09df;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0162;
				case 35:
					value._UID = uID;
					goto IL_0723;
				case 10:
					if (value == null)
					{
						goto IL_0514;
					}
					goto IL_0972;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0162;
				case 33:
					value.nodeIndex = num3;
					return;
				case 50:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04fc;
				case 26:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.restore;
					num2 = value.value;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0972;
				case 34:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 67;
						break;
					}
					goto IL_0674;
				case 37:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0131;
				case 36:
					value._grouptag = grouptag;
					goto IL_018a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0162;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_0162;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 24;
						break;
					}
					goto IL_0162;
				case 2:
					value._name = text2;
					goto IL_0950;
				case 0:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_068c;
				case 1:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_072f;
				case 31:
					value.restore = flag;
					goto IL_06a8;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
					}
					goto IL_0162;
				case 67:
					value._tag = text;
					goto IL_0674;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0162;
				case 45:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0353;
				case 25:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0950;
				case 8:
					value._name = text2;
					goto IL_068c;
				case 59:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06a8;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0162;
				case 62:
					num = ((value != null) ? 26 : 53);
					break;
				case 9:
					value._UID = uID;
					goto IL_0218;
				case 63:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0162;
				case 18:
					num = ((b <= b2) ? 5 : 22);
					break;
				case 17:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0927;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyTokenMax)), ((b2)), ((b)));
					return;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out flag, out num2, out num3);
					goto IL_0514;
				case 38:
					value.nodeIndex = num3;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 40;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 39;
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 9;
					goto IL_0162;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0353;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 63;
						break;
					}
					goto IL_0162;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0162;
				case 48:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0748;
				case 60:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0218;
				case 42:
					value._grouptag = grouptag;
					goto IL_0131;
				case 5:
					num = ((value == null) ? 54 : 57);
					break;
				case 4:
					value._ID = iD;
					goto IL_0927;
				case 58:
					value = new GS_ModifyTokenMax();
					num = ((!MemoryPackSerializer.release) ? 41 : 60);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_0162;
				case 41:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0723;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0162;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_0162;
				case 14:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 57:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.restore;
					num2 = value.value;
					num3 = value.nodeIndex;
					goto IL_09df;
				case 39:
					b2 = (byte)num4;
					num = ((b != b2) ? 18 : 62);
					break;
				case 6:
					value.restore = flag;
					goto IL_072f;
				case 40:
					value = null;
					return;
				case 15:
					value.value = num2;
					goto IL_04fc;
				case 20:
					if (9 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 66:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_02ce;
				case 43:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 56;
							break;
						}
						goto IL_0162;
					}
					IL_06ef:
					num = 14;
					break;
					IL_0131:
					num = 34;
					break;
					IL_0162:
					num = 10;
					break;
					IL_0674:
					num = 17;
					break;
					IL_04fc:
					num = 20;
					break;
					IL_0514:
					num = 58;
					break;
					IL_0972:
					num = 23;
					break;
					IL_0723:
					num = 25;
					break;
					IL_0927:
					num = 66;
					break;
					IL_0748:
					num = 65;
					break;
					IL_0218:
					num = 0;
					break;
					IL_09df:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 3);
						break;
					}
					goto IL_0162;
					IL_036b:
					num = 45;
					break;
					IL_0353:
					num = 1;
					break;
					IL_018a:
					num = 48;
					break;
					IL_06a8:
					num = 46;
					break;
					IL_072f:
					num = 50;
					break;
					IL_02ce:
					num = 59;
					break;
					IL_068c:
					num = 7;
					break;
					IL_0950:
					num = 37;
					break;
				}
			}
		}
	}
}
