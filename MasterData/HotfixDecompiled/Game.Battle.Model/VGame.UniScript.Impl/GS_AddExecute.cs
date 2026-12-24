namespace VGame.UniScript.Impl
{
	[Name("斩杀", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner增加或移除斩杀。开启时目标当前队伍HP/最大队伍HP≤血线比例时触发斩杀，造成固定HP伤害，不受任何数值修正影响；多来源覆盖式，最新一次生效。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddExecute : AGlobalScriptBase, IMemoryPackable<GS_AddExecute>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddExecuteFormatter : MemoryPackFormatter<GS_AddExecute>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddExecute value)
			{
				GS_AddExecute.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddExecute value)
			{
				GS_AddExecute.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public FlowOutput output;

		public Unit lastTarget;

		[fsSerializeAs("add")]
		[MemoryPackOrder(0)]
		public bool add = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("hpLineRatio")]
		[MemoryPackOrder(1)]
		public FP hpLineRatio = FP.Zero;

		[fsSerializeAs("executeDamage")]
		[MemoryPackOrder(2)]
		public FP executeDamage = FP.Zero;

		static GS_AddExecute()
		{
			GS_AddExecute.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2067_default;
			__obf_state_2067_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddExecute>())
				{
					goto __obf_state_2067_2;
				}
				goto IL_0034;
			__obf_state_2067_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddExecute[]>())
				{
					goto __obf_state_2067_5;
				}
				goto IL_005b;
			__obf_state_2067_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddExecute>)(new GS_AddExecuteFormatter()));
				goto IL_0034;
			__obf_state_2067_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2067_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddExecute[]>)(new ArrayFormatter<GS_AddExecute>()));
				goto IL_005b;
			__obf_state_2067_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2067_1;
					}
					return;
				}
			IL_0034:
				goto __obf_state_2067_4;
			IL_005b:
				goto __obf_state_2067_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddExecute? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.add, in value.hpLineRatio, in value.executeDamage, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddExecute? value)
		{
			int num = 16;
			byte b = default;
			FP fP2 = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			FP fP = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 19:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_01d4;
				case 72:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_04d2;
				case 66:
					if (3 <= b)
					{
						num = 75;
						break;
					}
					goto IL_024b;
				case 13:
					if (10 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 45:
					value.executeDamage = fP2;
					goto IL_0b44;
				case 47:
					value._name = text2;
					goto IL_0537;
				case 58:
					value._ID = iD;
					goto IL_02a2;
				case 48:
					b2 = (byte)num2;
					num = ((b != b2) ? 67 : 27);
					break;
				case 75:
					value._grouptag = grouptag;
					goto IL_024b;
				case 74:
					value._inputPortValues = inputPortValues;
					goto IL_06e6;
				case 14:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_06e6;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_02c4;
				case 21:
					if ((1) <= b)
					{
						num = 63;
						break;
					}
					goto IL_072e;
				case 68:
					if (10 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 24:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06f2;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_04d2;
				case 61:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					fP = default;
					fP2 = default;
					num3 = 0;
					goto IL_0c89;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 62 : 59);
					}
					else
					{
						num = 9;
					}
					break;
				case 11:
					value.add = flag;
					goto IL_01b2;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_04d2;
				case 2:
					value._tag = text;
					goto IL_091f;
				case 1:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0537;
				case 33:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					goto IL_03be;
				case 27:
					num = ((value != null) ? 30 : 31);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_04d2;
				case 22:
					value._grouptag = grouptag;
					goto IL_045e;
				case 20:
					value._tag = text;
					goto IL_0ae1;
				case 53:
					if (9 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0b44;
				case 55:
					value.hpLineRatio = fP;
					goto IL_03be;
				case 12:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0975;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 17;
						break;
					}
					goto IL_04d2;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_04d2;
				case 37:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_091f;
				case 54:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_045e;
				case 64:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_095d;
				case 70:
					value.executeDamage = fP2;
					goto IL_0c61;
				case 67:
					num = ((b <= b2) ? 43 : 52);
					break;
				case 9:
					value = null;
					return;
				case 18:
					value._name = text2;
					goto IL_095d;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_04d2;
				case 62:
					num4 = 10;
					goto IL_0c94;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_04d2;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_04d2;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_04d2;
				case 26:
					value._ID = iD;
					goto IL_0975;
				case 43:
					num = ((value == null) ? 61 : 60);
					break;
				case 44:
					value.hpLineRatio = fP;
					goto IL_01d4;
				case 23:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0afe;
				case 30:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					fP = value.hpLineRatio;
					fP2 = value.executeDamage;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0943;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 9)
					{
						num = 7;
						break;
					}
					goto IL_04d2;
				case 35:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.add = flag;
					value.hpLineRatio = fP;
					value.executeDamage = fP2;
					value.nodeIndex = num3;
					return;
				case 0:
					value.add = flag;
					goto IL_06f2;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 10)
					{
					}
					goto IL_04d2;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_04d2;
				case 51:
					value.nodeIndex = num3;
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 9)
					{
						num = 57;
						break;
					}
					goto IL_04d2;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_04d2;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 10;
					goto IL_04d2;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 65;
						break;
					}
					goto IL_04d2;
				case 60:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					fP = value.hpLineRatio;
					fP2 = value.executeDamage;
					num3 = value.nodeIndex;
					goto IL_0c89;
				case 15:
					if (value == null)
					{
						goto IL_0452;
					}
					goto IL_0943;
				case 73:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0ae1;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_04d2;
				case 59:
					num4 = 10;
					goto IL_0c94;
				case 10:
					value = new GS_AddExecute();
					num = ((!MemoryPackSerializer.release) ? 23 : 21);
					break;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddExecute)), ((b2)), ((b)));
					return;
				case 36:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01b2;
				case 3:
					value._UID = uID;
					goto IL_0afe;
				case 63:
					value._UID = uID;
					goto IL_072e;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP, FP, int>(out flag, out fP, out fP2, out num3);
					goto IL_0452;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_04d2;
				case 5:
					value.nodeIndex = num3;
					return;
				case 29:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_02a2;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 8)
					{
						num = 25;
						break;
					}
					goto IL_04d2;
				case 71:
					if (9 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0c61;
				case 69:
					{
						if (6 <= b)
						{
							num = 41;
							break;
						}
						goto IL_02c4;
					}
					IL_091f:
					num = 29;
					break;
					IL_01b2:
					num = 33;
					break;
					IL_01d4:
					num = 71;
					break;
					IL_0452:
					num = 10;
					break;
					IL_02a2:
					num = 14;
					break;
					IL_0c89:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 56 : 72);
						break;
					}
					goto IL_04d2;
					IL_0943:
					num = 35;
					break;
					IL_0537:
					num = 54;
					break;
					IL_0afe:
					num = 1;
					break;
					IL_0b44:
					num = 13;
					break;
					IL_0c94:
					num2 = num4;
					num = 48;
					break;
					IL_04d2:
					num = 15;
					break;
					IL_06f2:
					num = 19;
					break;
					IL_0c61:
					num = 68;
					break;
					IL_095d:
					num = 66;
					break;
					IL_072e:
					num = 64;
					break;
					IL_02c4:
					num = 36;
					break;
					IL_0975:
					num = 69;
					break;
					IL_0ae1:
					num = 12;
					break;
					IL_045e:
					num = 73;
					break;
					IL_024b:
					num = 37;
					break;
					IL_06e6:
					num = 24;
					break;
					IL_03be:
					num = 53;
					break;
				}
			}
		}
	}
}
