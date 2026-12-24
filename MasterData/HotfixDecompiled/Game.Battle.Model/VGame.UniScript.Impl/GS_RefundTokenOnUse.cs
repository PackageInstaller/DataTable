namespace VGame.UniScript.Impl
{
	[Name("消耗Token时回复Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听指定类型的Token被消耗事件：按概率(RandNum,默认1)判定命中，命中则按回复系数(RefundRatio,默认1)回加Token，回加量=消耗量×系数(向下取整)。仅响应有被动技能来源的消耗。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RefundTokenOnUse : AGlobalScriptBase, IMemoryPackable<GS_RefundTokenOnUse>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RefundTokenOnUseFormatter : MemoryPackFormatter<GS_RefundTokenOnUse>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RefundTokenOnUse value)
			{
				GS_RefundTokenOnUse.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RefundTokenOnUse value)
			{
				GS_RefundTokenOnUse.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> tokenType;

		[NonSerialized]
		public ValueInput<FP> randNum;

		[NonSerialized]
		public ValueInput<FP> refundRatio;

		[NonSerialized]
		public FlowOutput refunded;

		public Unit lastOwner;

		public int lastRefundNum;

		static GS_RefundTokenOnUse()
		{
			GS_RefundTokenOnUse.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RefundTokenOnUse[]>)(new ArrayFormatter<GS_RefundTokenOnUse>()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RefundTokenOnUse>)(new GS_RefundTokenOnUseFormatter()));
					goto IL_0044;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_RefundTokenOnUse[]>())
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_RefundTokenOnUse>())
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
						return;
					}
					IL_0044:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RefundTokenOnUse? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RefundTokenOnUse? value)
		{
			int num = 13;
			int iD = default;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_02e9;
				case 33:
					value._ID = iD;
					goto IL_087e;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RefundTokenOnUse)), ((b2)), ((b)));
					return;
				case 1:
					num = ((b <= b2) ? 37 : 12);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_02e9;
				case 34:
					num = ((value == null) ? 45 : 32);
					break;
				case 27:
					value._UID = uID;
					goto IL_051f;
				case 47:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 55:
					value.nodeIndex = num2;
					return;
				case 15:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_06c1;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_02e9;
				case 39:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 1 : 34);
					break;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_02e9;
				case 43:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0923;
				case 36:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_051f;
				case 42:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01e7;
				case 2:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0543;
				case 46:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_087e;
				case 21:
					value._grouptag = grouptag;
					goto IL_077f;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_02e9;
				case 35:
					value._name = text;
					goto IL_00f3;
				case 31:
					value.nodeIndex = num2;
					return;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_02e9;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_02e9;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_06cd;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02e9;
				case 32:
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
					goto IL_08ff;
				case 44:
					value._grouptag = grouptag;
					goto IL_07f6;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02e9;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 5;
					}
					else
					{
						num = 28;
					}
					break;
				case 25:
					value._name = text;
					goto IL_0543;
				case 54:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_00f3;
				case 16:
					value._tag = text2;
					goto IL_0923;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_02e9;
				case 51:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06cd;
				case 48:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_07a9;
				case 9:
					value._tag = text2;
					goto IL_07a9;
				case 49:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_077f;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 14;
						break;
					}
					goto IL_02e9;
				case 53:
					value = new GS_RefundTokenOnUse();
					num = ((!MemoryPackSerializer.release) ? 36 : 22);
					break;
				case 22:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0365;
				case 38:
					value._UID = uID;
					goto IL_0365;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_02e9;
				case 11:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_02e9;
				case 23:
					value._ID = iD;
					goto IL_06c1;
				case 37:
					num = ((value != null) ? 30 : 3);
					break;
				case 28:
					value = null;
					return;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_041f;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_01e7;
				case 3:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_041f;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_02e9;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_034a;
				case 7:
					if (value == null)
					{
						goto IL_034a;
					}
					goto IL_08ff;
				case 26:
					{
						if (3 <= b)
						{
							num = 44;
							break;
						}
						goto IL_07f6;
					}
					IL_034a:
					num = 53;
					break;
					IL_041f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 6);
						break;
					}
					goto IL_02e9;
					IL_02e9:
					num = 7;
					break;
					IL_0543:
					num = 49;
					break;
					IL_01e7:
					num = 47;
					break;
					IL_051f:
					num = 2;
					break;
					IL_0365:
					num = 54;
					break;
					IL_0923:
					num = 15;
					break;
					IL_07a9:
					num = 46;
					break;
					IL_087e:
					num = 51;
					break;
					IL_07f6:
					num = 48;
					break;
					IL_08ff:
					num = 11;
					break;
					IL_06cd:
					num = 39;
					break;
					IL_06c1:
					num = 42;
					break;
					IL_00f3:
					num = 26;
					break;
					IL_077f:
					num = 43;
					break;
				}
			}
		}
	}
}
