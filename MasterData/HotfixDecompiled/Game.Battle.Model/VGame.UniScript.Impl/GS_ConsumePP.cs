namespace VGame.UniScript.Impl
{
	[Name("消耗PP", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从consumeTarget的队伍PP中扣掉consumeValue点；consumeEnemy=true时改扣敌方队伍的PP。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ConsumePP : AGlobalScriptBase, IMemoryPackable<GS_ConsumePP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ConsumePPFormatter : MemoryPackFormatter<GS_ConsumePP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumePP value)
			{
				GS_ConsumePP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ConsumePP value)
			{
				GS_ConsumePP.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> consumeTarget;

		[NonSerialized]
		public ValueInput<bool> consumeEnemy;

		[NonSerialized]
		public ValueInput<FP> consumeValue;

		[NonSerialized]
		public FlowOutput output;

		static GS_ConsumePP()
		{
			GS_ConsumePP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2089_default;
			__obf_state_2089_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2089_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumePP[]>)(new ArrayFormatter<GS_ConsumePP>()));
				goto IL_0026;
			__obf_state_2089_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumePP>())
				{
					goto __obf_state_2089_0;
				}
				goto IL_009a;
			__obf_state_2089_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2089_5;
				}
				return;
			__obf_state_2089_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumePP[]>())
				{
					goto __obf_state_2089_4;
				}
				goto IL_0026;
			__obf_state_2089_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumePP>)(new GS_ConsumePPFormatter()));
					goto IL_009a;
				}
			IL_0026:
				goto __obf_state_2089_2;
			IL_009a:
				goto __obf_state_2089_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumePP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ConsumePP? value)
		{
			int num = 38;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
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
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_087b;
				case 9:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_06af;
				case 37:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0803;
				case 22:
					num = ((b <= b2) ? 40 : 1);
					break;
				case 25:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0531;
				case 34:
					value._UID = uID;
					goto IL_0464;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_0777;
				case 23:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03cf;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0777;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_080f;
				case 48:
					value = null;
					return;
				case 14:
					value._name = text;
					goto IL_05c3;
				case 8:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0678;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 48;
					}
					break;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0678;
				case 12:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0714;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01a2;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0777;
				case 2:
					value.nodeIndex = num2;
					return;
				case 10:
					value._ID = iD;
					goto IL_0531;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 22 : 3);
					break;
				case 27:
					value._tag = text2;
					goto IL_02a3;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02a3;
				case 5:
					value._name = text;
					goto IL_0803;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0777;
				case 26:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 35:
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
					goto IL_090a;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_0777;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0777;
				case 49:
					if (value == null)
					{
						goto IL_01a2;
					}
					goto IL_090a;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0777;
				case 41:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0240;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0777;
				case 3:
					num = ((value != null) ? 35 : 15);
					break;
				case 50:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0777;
				case 40:
					num = ((value != null) ? 18 : 33);
					break;
				case 24:
					value._grouptag = grouptag;
					goto IL_03cf;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_087b;
				case 4:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0464;
				case 20:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_038d;
				case 52:
					value._grouptag = grouptag;
					goto IL_0240;
				case 32:
					value._tag = text2;
					goto IL_038d;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ConsumePP)), ((b2)), ((b)));
					return;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0777;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0777;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0777;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0777;
				case 51:
					value._ID = iD;
					goto IL_06af;
				case 55:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_080f;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0777;
				case 47:
					value._UID = uID;
					goto IL_0714;
				case 39:
					value = new GS_ConsumePP();
					num = (MemoryPackSerializer.release ? 4 : 12);
					break;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 53:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_05c3;
				case 0:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_0714:
					num = 53;
					break;
					IL_0777:
					num = 49;
					break;
					IL_0531:
					num = 55;
					break;
					IL_06af:
					num = 8;
					break;
					IL_038d:
					num = 9;
					break;
					IL_0678:
					num = 50;
					break;
					IL_05c3:
					num = 23;
					break;
					IL_080f:
					num = 26;
					break;
					IL_0240:
					num = 54;
					break;
					IL_087b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 19);
						break;
					}
					goto IL_0777;
					IL_090a:
					num = 21;
					break;
					IL_0803:
					num = 41;
					break;
					IL_03cf:
					num = 20;
					break;
					IL_02a3:
					num = 25;
					break;
					IL_0464:
					num = 37;
					break;
					IL_01a2:
					num = 39;
					break;
				}
			}
		}
	}
}
