namespace VGame.UniScript.Impl
{
	[Name("类型增伤/特攻增伤", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddAtkModify : AGlobalScriptBase, IMemoryPackable<GS_AddAtkModify>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddAtkModifyFormatter : MemoryPackFormatter<GS_AddAtkModify>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddAtkModify value)
			{
				GS_AddAtkModify.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddAtkModify value)
			{
				GS_AddAtkModify.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.numeric.ENumericId> nidPort;

		[NonSerialized]
		public ValueInput<cfg.numeric.ENumericPart> partPort;

		[NonSerialized]
		public ValueInput<FP> valuePort;

		[NonSerialized]
		public ValueInput<Unit> owner;

		[NonSerialized]
		public ValueInput<int> vaildTime;

		[NonSerialized]
		public ValueInput<bool> vaildNow;

		[NonSerialized]
		public FlowOutput output;

		[fsSerializeAs("fliters")]
		[MemoryPackOrder(0)]
		public List<atkFliter> fliters = new List<atkFliter>();

		static GS_AddAtkModify()
		{
			GS_AddAtkModify.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2063_default;
			__obf_state_2063_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2063_0;
				}
				goto IL_0082;
			__obf_state_2063_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<atkFliter>>())
				{
					goto __obf_state_2063_3;
				}
				return;
			__obf_state_2063_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddAtkModify[]>)(new ArrayFormatter<GS_AddAtkModify>()));
				goto IL_00f2;
			__obf_state_2063_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0082;
			__obf_state_2063_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddAtkModify>())
				{
					goto __obf_state_2063_1;
				}
				goto IL_002e;
			__obf_state_2063_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<atkFliter>>)(new ListFormatter<atkFliter>()));
				return;
			__obf_state_2063_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddAtkModify[]>())
				{
					goto __obf_state_2063_7;
				}
				goto IL_00f2;
			__obf_state_2063_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddAtkModify>)(new GS_AddAtkModifyFormatter()));
					goto IL_002e;
				}
			IL_0082:
				goto __obf_state_2063_6;
			IL_002e:
				goto __obf_state_2063_4;
			IL_00f2:
				goto __obf_state_2063_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddAtkModify? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			ListFormatter.SerializePackable(ref writer, value.fliters);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddAtkModify? value)
		{
			int num = 42;
			byte b = default;
			List<atkFliter> list = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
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
				case 7:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0345;
				case 20:
					value.fliters = list;
					goto IL_0203;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_09b1;
				case 11:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_06be;
				case 10:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0741;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.fliters = list;
					value.nodeIndex = num2;
					return;
				case 59:
					value = null;
					return;
				case 16:
					value._UID = uID;
					goto IL_094d;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0256;
				case 51:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 24);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_09b1;
				case 1:
					value._ID = iD;
					goto IL_0262;
				case 32:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_046a;
				case 44:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0759;
				case 30:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_09b1;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddAtkModify)), ((b2)), ((b)));
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_09b1;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_026e;
				case 61:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.fliters;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					ListFormatter.DeserializePackable(ref reader, ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_09bd;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_09b1;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_09b1;
				case 49:
					if (value != null)
					{
						goto IL_09bd;
					}
					goto IL_0a41;
				case 13:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_04c5;
				case 21:
					value._grouptag = grouptag;
					goto IL_07e9;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_09b1;
				case 52:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 59;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 51;
					break;
				case 19:
					value._ID = iD;
					goto IL_0701;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ListFormatter.DeserializePackable<atkFliter>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0a41;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_09b1;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0741;
				case 6:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_09b1;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_09b1;
				case 46:
					num = ((b <= b2) ? 35 : 25);
					break;
				case 45:
					value._tag = text2;
					goto IL_026e;
				case 43:
					value.fliters = list;
					goto IL_0345;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.fliters;
					num2 = value.nodeIndex;
					goto IL_04c5;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_09b1;
				case 37:
					value._name = text;
					goto IL_06be;
				case 12:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0203;
				case 35:
					num = ((value == null) ? 13 : 26);
					break;
				case 23:
					value._grouptag = grouptag;
					goto IL_06e9;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_094d;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_09b1;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_09b1;
				case 33:
					value._tag = text2;
					goto IL_0759;
				case 36:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_06e9;
				case 22:
					value.nodeIndex = num2;
					return;
				case 56:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_07e9;
				case 17:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 54;
						break;
					}
					goto IL_09b1;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_09b1;
				case 24:
					num = ((value != null) ? 34 : 9);
					break;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_09b1;
				case 48:
					value._name = text;
					goto IL_04d0;
				case 3:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0256;
				case 2:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_04d0;
				case 4:
					value._UID = uID;
					goto IL_046a;
				case 14:
					value = new GS_AddAtkModify();
					num = (MemoryPackSerializer.release ? 32 : 27);
					break;
				case 57:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0262;
				case 40:
					{
						if (5 <= b)
						{
							num = 19;
							break;
						}
						goto IL_0701;
					}
					IL_0203:
					num = 61;
					break;
					IL_09bd:
					num = 39;
					break;
					IL_04d0:
					num = 56;
					break;
					IL_0741:
					num = 7;
					break;
					IL_026e:
					num = 57;
					break;
					IL_06e9:
					num = 44;
					break;
					IL_06be:
					num = 36;
					break;
					IL_0759:
					num = 40;
					break;
					IL_0345:
					num = 6;
					break;
					IL_046a:
					num = 2;
					break;
					IL_0262:
					num = 10;
					break;
					IL_0701:
					num = 3;
					break;
					IL_09b1:
					num = 49;
					break;
					IL_0256:
					num = 12;
					break;
					IL_07e9:
					num = 18;
					break;
					IL_04c5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 50);
						break;
					}
					goto IL_09b1;
					IL_094d:
					num = 11;
					break;
					IL_0a41:
					num = 14;
					break;
				}
			}
		}
	}
}
