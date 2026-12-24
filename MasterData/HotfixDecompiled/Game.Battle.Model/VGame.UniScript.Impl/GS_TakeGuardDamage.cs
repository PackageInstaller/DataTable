namespace VGame.UniScript.Impl
{
	[Name("受到耐力伤害", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("让目标承受一次耐力伤害；target不传则默认作用于Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TakeGuardDamage : AGlobalScriptBase, IMemoryPackable<GS_TakeGuardDamage>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TakeGuardDamageFormatter : MemoryPackFormatter<GS_TakeGuardDamage>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TakeGuardDamage value)
			{
				GS_TakeGuardDamage.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TakeGuardDamage value)
			{
				GS_TakeGuardDamage.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> target;

		[NonSerialized]
		public ValueInput<FP> damageValue;

		[NonSerialized]
		public FlowOutput output;

		static GS_TakeGuardDamage()
		{
			GS_TakeGuardDamage.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2176_default;
			__obf_state_2176_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2176_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TakeGuardDamage[]>())
				{
					goto __obf_state_2176_2;
				}
				goto IL_0074;
			__obf_state_2176_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2176_3;
				}
				return;
			__obf_state_2176_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TakeGuardDamage>())
				{
					goto __obf_state_2176_4;
				}
				goto IL_00a9;
			__obf_state_2176_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TakeGuardDamage>)(new GS_TakeGuardDamageFormatter()));
				goto IL_00a9;
			__obf_state_2176_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TakeGuardDamage[]>)(new ArrayFormatter<GS_TakeGuardDamage>()));
					goto IL_0074;
				}
			IL_00a9:
				goto __obf_state_2176_1;
			IL_0074:
				goto __obf_state_2176_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TakeGuardDamage? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TakeGuardDamage? value)
		{
			int num = 11;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 36:
					value._name = text;
					goto IL_0821;
				case 39:
					value._name = text;
					goto IL_0687;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_034d;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0816;
				case 13:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0770;
				case 28:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 3:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0130;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_034d;
				case 52:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_030a;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_034d;
				case 33:
					value._grouptag = grouptag;
					goto IL_04e0;
				case 8:
					num = ((b > b2) ? 34 : 31);
					break;
				case 35:
					value._ID = iD;
					goto IL_048a;
				case 55:
					b2 = (byte)num3;
					num = ((b == b2) ? 51 : 8);
					break;
				case 41:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0654;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 54;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 55;
					break;
				case 18:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_07db;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0283;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0816;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_034d;
				case 2:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0927;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TakeGuardDamage)), ((b2)), ((b)));
					return;
				case 51:
					num = ((value != null) ? 44 : 4);
					break;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_034d;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_07db;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_034d;
				case 49:
					value._tag = text2;
					goto IL_06ad;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_034d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_034d;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_034d;
				case 44:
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
					goto IL_04ba;
				case 31:
					num = ((value == null) ? 6 : 25);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_034d;
				case 29:
					value._ID = iD;
					goto IL_0933;
				case 23:
					value._tag = text2;
					goto IL_0770;
				case 47:
					value = new GS_TakeGuardDamage();
					num = ((!MemoryPackSerializer.release) ? 52 : 3);
					break;
				case 9:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0821;
				case 46:
					value.nodeIndex = num2;
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_034d;
				case 38:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0933;
				case 27:
					value._grouptag = grouptag;
					goto IL_0654;
				case 7:
					value._UID = uID;
					goto IL_0130;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0927;
				case 21:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_048a;
				case 43:
					if (value == null)
					{
						goto IL_0283;
					}
					goto IL_04ba;
				case 54:
					value = null;
					return;
				case 26:
					value._UID = uID;
					goto IL_030a;
				case 50:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06ad;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_034d;
				case 20:
					value.nodeIndex = num2;
					return;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_034d;
				case 12:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0687;
				case 1:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04e0;
				case 48:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_034d;
				case 17:
					{
						if (7 <= b)
						{
							num = 46;
							break;
						}
						return;
					}
					IL_0821:
					num = 1;
					break;
					IL_0130:
					num = 12;
					break;
					IL_034d:
					num = 43;
					break;
					IL_0654:
					num = 50;
					break;
					IL_0770:
					num = 38;
					break;
					IL_048a:
					num = 18;
					break;
					IL_0933:
					num = 2;
					break;
					IL_0816:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 53 : 14);
						break;
					}
					goto IL_034d;
					IL_04ba:
					num = 28;
					break;
					IL_04e0:
					num = 13;
					break;
					IL_06ad:
					num = 21;
					break;
					IL_0687:
					num = 41;
					break;
					IL_030a:
					num = 9;
					break;
					IL_0927:
					num = 48;
					break;
					IL_0283:
					num = 47;
					break;
					IL_07db:
					num = 17;
					break;
				}
			}
		}
	}
}
