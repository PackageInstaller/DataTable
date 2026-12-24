namespace VGame.UniScript.Impl
{
	[Name("消耗连携值（耗蓝）", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从consumeTarget身上扣掉consumeValue点连携值(Mana)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ConsumeMana : AGlobalScriptBase, IMemoryPackable<GS_ConsumeMana>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ConsumeManaFormatter : MemoryPackFormatter<GS_ConsumeMana>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumeMana value)
			{
				GS_ConsumeMana.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ConsumeMana value)
			{
				GS_ConsumeMana.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> consumeTarget;

		[NonSerialized]
		public ValueInput<FP> consumeValue;

		[NonSerialized]
		public FlowOutput output;

		static GS_ConsumeMana()
		{
			GS_ConsumeMana.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2088_default;
			__obf_state_2088_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumeMana>())
				{
					goto __obf_state_2088_3;
				}
				goto IL_0026;
			__obf_state_2088_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumeMana[]>)(new ArrayFormatter<GS_ConsumeMana>()));
				goto IL_0095;
			__obf_state_2088_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2088_2;
				}
				return;
			__obf_state_2088_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumeMana>)(new GS_ConsumeManaFormatter()));
				goto IL_0026;
			__obf_state_2088_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2088_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumeMana[]>())
					{
						goto __obf_state_2088_1;
					}
					goto IL_0095;
				}
			IL_0026:
				goto __obf_state_2088_0;
			IL_0095:
				goto __obf_state_2088_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumeMana? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ConsumeMana? value)
		{
			int num = 42;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_02fc;
				case 27:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04f9;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_08e4;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_08e4;
				case 55:
					value._name = text2;
					goto IL_0407;
				case 53:
					value._ID = iD;
					goto IL_0927;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 2 : 32);
					break;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_01cf;
				case 45:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03fb;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08e4;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_08e4;
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0813;
				case 46:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0535;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_08e4;
				case 0:
					value._ID = iD;
					goto IL_04f9;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ConsumeMana)), ((b2)), ((b)));
					return;
				case 24:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02cf;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_08e4;
				case 48:
					value._UID = uID;
					goto IL_0413;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08fc;
				case 18:
					num = ((value != null) ? 4 : 7);
					break;
				case 9:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0927;
				case 30:
					value = null;
					return;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_08e4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_08e4;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_08e4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 22;
					break;
				case 29:
					value.nodeIndex = num2;
					return;
				case 40:
					value._name = text2;
					goto IL_0535;
				case 13:
					value = new GS_ConsumeMana();
					num = ((!MemoryPackSerializer.release) ? 54 : 39);
					break;
				case 44:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 11:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02fc;
				case 31:
					value._UID = uID;
					goto IL_0480;
				case 39:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0413;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_08e4;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_08e4;
				case 32:
					num = ((b > b2) ? 15 : 18);
					break;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_08e4;
				case 34:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04b0;
				case 41:
					value._grouptag = grouptag;
					goto IL_02cf;
				case 36:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_03fb;
				case 38:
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
					goto IL_0727;
				case 4:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0813;
				case 28:
					value._tag = text;
					goto IL_0611;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_08e4;
				case 6:
					value.nodeIndex = num2;
					return;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_04b0;
				case 20:
					if (value != null)
					{
						goto IL_0727;
					}
					goto IL_08fc;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0611;
				case 2:
					num = ((value != null) ? 38 : 37);
					break;
				case 10:
					value._tag = text;
					goto IL_01cf;
				case 12:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 52;
						break;
					}
					goto IL_08e4;
				case 54:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0480;
				case 47:
					{
						if (2 <= b)
						{
							num = 55;
							break;
						}
						goto IL_0407;
					}
					IL_0413:
					num = 46;
					break;
					IL_0927:
					num = 34;
					break;
					IL_02cf:
					num = 51;
					break;
					IL_0611:
					num = 9;
					break;
					IL_0727:
					num = 12;
					break;
					IL_04b0:
					num = 36;
					break;
					IL_0535:
					num = 45;
					break;
					IL_0813:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 50 : 49);
						break;
					}
					goto IL_08e4;
					IL_0480:
					num = 47;
					break;
					IL_0407:
					num = 24;
					break;
					IL_04f9:
					num = 11;
					break;
					IL_03fb:
					num = 1;
					break;
					IL_08e4:
					num = 20;
					break;
					IL_01cf:
					num = 27;
					break;
					IL_02fc:
					num = 44;
					break;
					IL_08fc:
					num = 13;
					break;
				}
			}
		}
	}
}
