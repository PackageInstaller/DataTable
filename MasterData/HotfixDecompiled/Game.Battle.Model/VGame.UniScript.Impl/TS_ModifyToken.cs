namespace VGame.UniScript.Impl
{
	[Name("修改Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改Owner身上的Token数量：bMulti关时按type修改单个Token；bMulti开时按flag批量修改该分类下已有的所有Token，若bRand开则从中随机挑randNum个修改。最终修改数量通过finalModify输出。", "")]
	[MemoryPackable(GenerateType.Object)]
	[HasRefreshButton]
	public class TS_ModifyToken : ATargetScriptBase, IMemoryPackable<TS_ModifyToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ModifyTokenFormatter : MemoryPackFormatter<TS_ModifyToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ModifyToken value)
			{
				TS_ModifyToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ModifyToken value)
			{
				TS_ModifyToken.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bm")]
		[MemoryPackOrder(0)]
		public bool bMulti;

		[fsSerializeAs("br")]
		[MemoryPackOrder(1)]
		public bool bRand;

		[NonSerialized]
		public int finalModifyNum;

		public FlowInput In;

		public FlowOutput Out;

		public ValueInput<cfg.token.ETokenType> type;

		public ValueInput<cfg.token.ETokenFlag> flag;

		public ValueInput<int> randNum;

		public ValueInput<int> tokenNum;

		public ValueOutput<int> finalModify;

		static TS_ModifyToken()
		{
			TS_ModifyToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2246_default;
			__obf_state_2246_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2246_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2246_1;
				}
				return;
			__obf_state_2246_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ModifyToken>)(new TS_ModifyTokenFormatter()));
				goto IL_0067;
			__obf_state_2246_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ModifyToken>())
				{
					goto __obf_state_2246_0;
				}
				goto IL_0067;
			__obf_state_2246_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ModifyToken[]>())
				{
					goto __obf_state_2246_5;
				}
				goto IL_0077;
			__obf_state_2246_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ModifyToken[]>)(new ArrayFormatter<TS_ModifyToken>()));
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_2246_2;
			IL_0067:
				goto __obf_state_2246_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ModifyToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.bMulti, in value.bRand, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ModifyToken? value)
		{
			int num = 54;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			bool flag2 = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 60:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0629;
				case 59:
					b2 = (byte)num3;
					num = ((b == b2) ? 42 : 63);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_05b5;
				case 38:
					value.bRand = flag2;
					goto IL_08da;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_05b5;
				case 17:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.bMulti = flag;
					value.bRand = flag2;
					value.nodeIndex = num2;
					return;
				case 47:
					value._grouptag = grouptag;
					goto IL_04a1;
				case 55:
					value._UID = uID;
					goto IL_05a9;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0a67;
				case 37:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_05a9;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_05b5;
				case 25:
					value._grouptag = grouptag;
					goto IL_0629;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_05b5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 59;
					}
					else
					{
						num = 18;
					}
					break;
				case 64:
					value = new TS_ModifyToken();
					num = (MemoryPackSerializer.release ? 21 : 37);
					break;
				case 14:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0409;
				case 36:
					value._name = text;
					goto IL_09f2;
				case 62:
					value._ID = iD;
					goto IL_0843;
				case 42:
					num = ((value != null) ? 56 : 44);
					break;
				case 5:
					value._ID = iD;
					goto IL_0409;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out flag, out flag2, out num2);
					goto IL_0af8;
				case 16:
					if (5 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0843;
				case 35:
					value.nodeIndex = num2;
					return;
				case 19:
					if (9 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 23:
					value._UID = uID;
					goto IL_08c2;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_05b5;
				case 67:
					value.bMulti = flag;
					goto IL_0a4f;
				case 33:
					num = ((value != null) ? 65 : 4);
					break;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_05b5;
				case 9:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 22:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_071a;
				case 53:
					value.bMulti = flag;
					goto IL_0adf;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_071a;
				case 12:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_070e;
				case 13:
					value.nodeIndex = num2;
					return;
				case 3:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08da;
				case 52:
					if (value != null)
					{
						goto IL_0726;
					}
					goto IL_0af8;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_05b5;
				case 2:
					value._name = text;
					goto IL_02c8;
				case 65:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.bMulti;
					flag2 = value.bRand;
					num2 = value.nodeIndex;
					goto IL_08f4;
				case 40:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_09f2;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ModifyToken)), ((b2)), ((b)));
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_05b5;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_05b5;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_070e;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_05b5;
				case 49:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04a1;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_05b5;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_05b5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_05b5;
				case 18:
					value = null;
					return;
				case 48:
					value.bRand = flag2;
					goto IL_0335;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_05b5;
				case 24:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02c8;
				case 63:
					num = ((b <= b2) ? 33 : 58);
					break;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num2 = 0;
					goto IL_08f4;
				case 66:
					value._tag = text2;
					goto IL_0a67;
				case 56:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.bMulti;
					flag2 = value.bRand;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0726;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_05b5;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_05b5;
				case 21:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_08c2;
				case 29:
					value._tag = text2;
					goto IL_0642;
				case 30:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0335;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 7;
						break;
					}
					goto IL_05b5;
				case 57:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0adf;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_05b5;
				case 11:
					if (7 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0a4f;
				case 8:
					{
						if (4 <= b)
						{
							num = 29;
							break;
						}
						goto IL_0642;
					}
					IL_0a67:
					num = 16;
					break;
					IL_0af8:
					num = 64;
					break;
					IL_0642:
					num = 14;
					break;
					IL_05a9:
					num = 40;
					break;
					IL_0843:
					num = 12;
					break;
					IL_0335:
					num = 19;
					break;
					IL_09f2:
					num = 49;
					break;
					IL_0409:
					num = 22;
					break;
					IL_04a1:
					num = 8;
					break;
					IL_08f4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 46 : 1);
						break;
					}
					goto IL_05b5;
					IL_08da:
					num = 9;
					break;
					IL_02c8:
					num = 60;
					break;
					IL_0726:
					num = 17;
					break;
					IL_070e:
					num = 57;
					break;
					IL_0adf:
					num = 30;
					break;
					IL_0629:
					num = 31;
					break;
					IL_071a:
					num = 11;
					break;
					IL_05b5:
					num = 52;
					break;
					IL_0a4f:
					num = 3;
					break;
					IL_08c2:
					num = 24;
					break;
				}
			}
		}
	}
}
