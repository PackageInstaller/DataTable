namespace VGame.UniScript.Impl
{
	[Name("判定属性对比", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/数值")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判定选中的属性在目标号位角色的破/防/专/闪四项Real值里，是否为最高（或最低）的那一项，命中走True，否则走False。\nnumericId：仅支持四项(RealCrushVal/RealBlockVal/RealFocusVal/RealDodgeVal)，其它值直接走False；isLowest：true判最低、false判最高；isEnemy：true取敌方、false取我方；slotIdx：号位(1开始)，取不到成员走False。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CheckAdvantageNumeric : AGlobalScriptBase, IMemoryPackable<GS_CheckAdvantageNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CheckAdvantageNumericFormatter : MemoryPackFormatter<GS_CheckAdvantageNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckAdvantageNumeric value)
			{
				GS_CheckAdvantageNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CheckAdvantageNumeric value)
			{
				GS_CheckAdvantageNumeric.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.numeric.ENumericId> numericId;

		[NonSerialized]
		public ValueInput<bool> isLowest;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<int> slotIdx;

		[NonSerialized]
		public FlowOutput outputTrue;

		[NonSerialized]
		public FlowOutput outputFalse;

		static GS_CheckAdvantageNumeric()
		{
			GS_CheckAdvantageNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2080_default;
			__obf_state_2080_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckAdvantageNumeric[]>())
				{
					goto __obf_state_2080_1;
				}
				goto IL_0034;
			__obf_state_2080_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckAdvantageNumeric>())
				{
					goto __obf_state_2080_0;
				}
				goto IL_0084;
			__obf_state_2080_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckAdvantageNumeric>)(new GS_CheckAdvantageNumericFormatter()));
				goto IL_0084;
			__obf_state_2080_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckAdvantageNumeric[]>)(new ArrayFormatter<GS_CheckAdvantageNumeric>()));
				goto IL_0034;
			__obf_state_2080_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2080_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2080_5;
					}
					return;
				}
			IL_0034:
				goto __obf_state_2080_2;
			IL_0084:
				goto __obf_state_2080_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckAdvantageNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CheckAdvantageNumeric? value)
		{
			int num = 27;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0926;
				case 2:
					value._grouptag = grouptag;
					goto IL_0761;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_03d9;
				case 11:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0622;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_08cb;
				case 49:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_082f;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_08cb;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CheckAdvantageNumeric)), ((b2)), ((b)));
					return;
				case 26:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08ef;
				case 51:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 45 : 34);
					break;
				case 34:
					num = ((value == null) ? 24 : 8);
					break;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_08cb;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_08cb;
				case 41:
					value.nodeIndex = num2;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_08cb;
				case 20:
					value._name = text2;
					goto IL_0817;
				case 47:
					value._tag = text;
					goto IL_0622;
				case 50:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_073d;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06ea;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_08cb;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0749;
				case 37:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0860;
				case 1:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0761;
				case 25:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0817;
				case 32:
					value = new GS_CheckAdvantageNumeric();
					num = (MemoryPackSerializer.release ? 43 : 50);
					break;
				case 5:
					value._tag = text;
					goto IL_038e;
				case 54:
					value._grouptag = grouptag;
					goto IL_06ba;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_08cb;
				case 14:
					value = null;
					return;
				case 45:
					num = ((b > b2) ? 48 : 44);
					break;
				case 29:
					value._ID = iD;
					goto IL_082f;
				case 31:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0749;
				case 8:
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
					goto IL_0854;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_08cb;
				case 12:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0926;
				case 53:
					value._ID = iD;
					goto IL_0860;
				case 43:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_01ca;
				case 13:
					value._UID = uID;
					goto IL_073d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 3;
					}
					else
					{
						num = 14;
					}
					break;
				case 46:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_06ba;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08cb;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_08cb;
				case 4:
					value._name = text2;
					goto IL_08ef;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_08cb;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_08cb;
				case 36:
					value._UID = uID;
					goto IL_01ca;
				case 42:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03d9;
				case 10:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_038e;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_08cb;
				case 40:
					value.nodeIndex = num2;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_08cb;
				case 44:
					num = ((value != null) ? 21 : 12);
					break;
				case 30:
					{
						if (value == null)
						{
							goto IL_06ea;
						}
						goto IL_0854;
					}
					IL_0817:
					num = 46;
					break;
					IL_08cb:
					num = 30;
					break;
					IL_0622:
					num = 37;
					break;
					IL_03d9:
					num = 51;
					break;
					IL_01ca:
					num = 26;
					break;
					IL_0854:
					num = 39;
					break;
					IL_0761:
					num = 11;
					break;
					IL_08ef:
					num = 1;
					break;
					IL_06ba:
					num = 10;
					break;
					IL_038e:
					num = 49;
					break;
					IL_0926:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 19);
						break;
					}
					goto IL_08cb;
					IL_082f:
					num = 42;
					break;
					IL_0860:
					num = 31;
					break;
					IL_0749:
					num = 9;
					break;
					IL_06ea:
					num = 32;
					break;
					IL_073d:
					num = 25;
					break;
				}
			}
		}
	}
}
