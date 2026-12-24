namespace VGame.Battle.Model
{
	[Name("设置被动技能黑板", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetPSkillBlackboard : ATargetScriptBase, IMemoryPackable<TS_SetPSkillBlackboard>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetPSkillBlackboardFormatter : MemoryPackFormatter<TS_SetPSkillBlackboard>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPSkillBlackboard value)
			{
				TS_SetPSkillBlackboard.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetPSkillBlackboard value)
			{
				TS_SetPSkillBlackboard.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("psId")]
		[MemoryPackOrder(1)]
		[fsHideInInspector]
		public int pSkillId;

		[fsSerializeAs("key")]
		[MemoryPackOrder(2)]
		[fsHideInInspector]
		public string bbKey;

		public ValueInput<object> bbVal;

		public FP oldVal;

		public FlowOutput output;

		static TS_SetPSkillBlackboard()
		{
			TS_SetPSkillBlackboard.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPSkillBlackboard[]>())
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPSkillBlackboard>())
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPSkillBlackboard[]>)(new ArrayFormatter<TS_SetPSkillBlackboard>()));
					break;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPSkillBlackboard>)(new TS_SetPSkillBlackboardFormatter()));
						goto IL_0092;
					}
					IL_0092:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPSkillBlackboard? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.pSkillId);
			writer.WriteString(value.bbKey);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetPSkillBlackboard? value)
		{
			int num = 8;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text3 = default;
			string grouptag = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0a99;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetPSkillBlackboard)), ((b2)), ((b)));
					return;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_014b;
				case 5:
					value.pSkillId = num4;
					goto IL_09f8;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_014b;
				case 50:
					value._tag = text;
					goto IL_0b0c;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0961;
				case 51:
					value.bbKey = text2;
					goto IL_07dd;
				case 0:
					value._grouptag = grouptag;
					goto IL_04c8;
				case 33:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_060d;
				case 47:
					value = null;
					return;
				case 55:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_06c5;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_014b;
				case 36:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.pSkillId = num4;
					value.bbKey = text2;
					value.nodeIndex = num2;
					return;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_020b;
				case 9:
					value._name = text3;
					goto IL_060d;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_014b;
				case 66:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0157;
				case 53:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.pSkillId;
					text2 = value.bbKey;
					num2 = value.nodeIndex;
					goto IL_0932;
				case 23:
					value._ID = iD;
					goto IL_0b00;
				case 60:
					num = ((value != null) ? 52 : 16);
					break;
				case 45:
					value._grouptag = grouptag;
					goto IL_0262;
				case 58:
					value._ID = iD;
					goto IL_0a99;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 56;
						break;
					}
					goto IL_014b;
				case 46:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04c8;
				case 56:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_014b;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_014b;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 14;
						break;
					}
					goto IL_014b;
				case 41:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b0c;
				case 2:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0b18;
				case 21:
					value.nodeIndex = num2;
					return;
				case 42:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_026e;
				case 65:
					num = ((value != null) ? 53 : 67);
					break;
				case 22:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 43:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_014b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 63;
					}
					else
					{
						num = 47;
					}
					break;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0663;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_014b;
				case 64:
					value.pSkillId = num4;
					goto IL_0b24;
				case 11:
					value._UID = uID;
					goto IL_0663;
				case 38:
					value.nodeIndex = num2;
					return;
				case 52:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.pSkillId;
					text2 = value.bbKey;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_054f;
				case 67:
					uID = null;
					text3 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					text2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0932;
				case 31:
					value._UID = uID;
					goto IL_0224;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 7;
						break;
					}
					goto IL_014b;
				case 27:
					if (value == null)
					{
						goto IL_020b;
					}
					goto IL_054f;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_014b;
				case 15:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_09f8;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_014b;
				case 24:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0b00;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_026e;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_014b;
				case 44:
					if (9 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 13:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0262;
				case 63:
					b2 = (byte)num3;
					num = ((b != b2) ? 37 : 60);
					break;
				case 10:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					goto IL_07dd;
				case 49:
					value._name = text3;
					goto IL_0b18;
				case 62:
					value = new TS_SetPSkillBlackboard();
					num = (MemoryPackSerializer.release ? 59 : 1);
					break;
				case 37:
					num = ((b > b2) ? 30 : 65);
					break;
				case 59:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0224;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_014b;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_014b;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 61;
						break;
					}
					goto IL_014b;
				case 25:
					value.bbKey = text2;
					goto IL_06c5;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_014b;
				case 57:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0961;
				case 35:
					value._tag = text;
					goto IL_0157;
				case 40:
					{
						if (7 <= b)
						{
							num = 64;
							break;
						}
						goto IL_0b24;
					}
					IL_0961:
					num = 40;
					break;
					IL_0262:
					num = 66;
					break;
					IL_0b0c:
					num = 6;
					break;
					IL_0b00:
					num = 42;
					break;
					IL_0932:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 54);
						break;
					}
					goto IL_014b;
					IL_09f8:
					num = 55;
					break;
					IL_0157:
					num = 24;
					break;
					IL_0a99:
					num = 57;
					break;
					IL_0224:
					num = 2;
					break;
					IL_054f:
					num = 36;
					break;
					IL_0b24:
					num = 10;
					break;
					IL_0663:
					num = 33;
					break;
					IL_020b:
					num = 62;
					break;
					IL_014b:
					num = 27;
					break;
					IL_06c5:
					num = 44;
					break;
					IL_026e:
					num = 15;
					break;
					IL_060d:
					num = 46;
					break;
					IL_0b18:
					num = 13;
					break;
					IL_04c8:
					num = 41;
					break;
					IL_07dd:
					num = 22;
					break;
				}
			}
		}
	}
}
