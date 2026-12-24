namespace VGame.UniScript.Impl
{
	[Name("回复角色耐力", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("回复目标角色的耐力(Guard)。默认目标为Owner，可通过对象类型(全员/其他成员/1号位等)与是否敌方来批量选择目标；若显式连接healTarget则以healTarget为唯一目标(兼容旧逻辑)。勾选revive后即使目标当前耐力为0也可回复。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_HealGuard : ATargetScriptBase, IMemoryPackable<TS_HealGuard>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_HealGuardFormatter : MemoryPackFormatter<TS_HealGuard>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_HealGuard value)
			{
				TS_HealGuard.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_HealGuard value)
			{
				TS_HealGuard.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> healTarget;

		public ValueInput<cfg.numeric.EValueAddType> addType;

		public ValueInput<FP> value;

		public ValueInput<bool> revive;

		public ValueInput<bool> isEnemy;

		public ValueInput<cfg.script.EOwnerType> ownerType;

		[NonSerialized]
		public FlowOutput output;

		static TS_HealGuard()
		{
			TS_HealGuard.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2243_default;
			__obf_state_2243_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_HealGuard[]>())
				{
					goto __obf_state_2243_5;
				}
				goto IL_007f;
			__obf_state_2243_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_HealGuard>)(new TS_HealGuardFormatter()));
				goto IL_008a;
			__obf_state_2243_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2243_1;
				}
				return;
			__obf_state_2243_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2243_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_HealGuard[]>)(new ArrayFormatter<TS_HealGuard>()));
				goto IL_007f;
			__obf_state_2243_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_HealGuard>())
					{
						goto __obf_state_2243_4;
					}
					goto IL_008a;
				}
			IL_007f:
				goto __obf_state_2243_0;
			IL_008a:
				goto __obf_state_2243_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_HealGuard? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_HealGuard? value)
		{
			int num = 39;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0846;
				case 37:
					num = ((value != null) ? 34 : 19);
					break;
				case 48:
					value._grouptag = grouptag;
					goto IL_0458;
				case 44:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04ba;
				case 18:
					value.nodeIndex = num2;
					return;
				case 42:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0868;
				case 45:
					b2 = (byte)num3;
					num = ((b != b2) ? 12 : 25);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0846;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0347;
				case 23:
					value = new TS_HealGuard();
					num = (MemoryPackSerializer.release ? 21 : 7);
					break;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0723;
				case 22:
					value._ID = iD;
					goto IL_04ba;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_0846;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_0846;
				case 32:
					value._tag = text2;
					goto IL_0868;
				case 10:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 21:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0250;
				case 15:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_038f;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0846;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0846;
				case 27:
					value._UID = uID;
					goto IL_0250;
				case 7:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_083a;
				case 25:
					num = ((value == null) ? 29 : 26);
					break;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0846;
				case 52:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0723;
				case 51:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_01e7;
				case 17:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_011b;
				case 4:
					value = null;
					return;
				case 43:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0458;
				case 33:
					value._ID = iD;
					goto IL_04ae;
				case 9:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_039b;
				case 50:
					if (value == null)
					{
						goto IL_0347;
					}
					goto IL_085c;
				case 26:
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
					goto IL_085c;
				case 55:
					value._name = text;
					goto IL_01e7;
				case 35:
					value._grouptag = grouptag;
					goto IL_013f;
				case 16:
					value._tag = text2;
					goto IL_038f;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_HealGuard)), ((b2)), ((b)));
					return;
				case 41:
					value.nodeIndex = num2;
					return;
				case 31:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_013f;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0846;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_011b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 45;
					}
					else
					{
						num = 4;
					}
					break;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0654;
				case 11:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 49:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 38:
					value._name = text;
					goto IL_039b;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0846;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 13;
						break;
					}
					goto IL_0846;
				case 12:
					num = ((b <= b2) ? 37 : 40);
					break;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0846;
				case 14:
					value._UID = uID;
					goto IL_083a;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0654;
				case 1:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04ae;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0846;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0846;
				case 20:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						_ = 7;
						goto IL_0846;
					}
					IL_0458:
					num = 42;
					break;
					IL_038f:
					num = 1;
					break;
					IL_0654:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 53);
						break;
					}
					goto IL_0846;
					IL_0250:
					num = 9;
					break;
					IL_0868:
					num = 44;
					break;
					IL_013f:
					num = 15;
					break;
					IL_085c:
					num = 11;
					break;
					IL_0723:
					num = 10;
					break;
					IL_039b:
					num = 31;
					break;
					IL_04ae:
					num = 52;
					break;
					IL_0846:
					num = 50;
					break;
					IL_011b:
					num = 49;
					break;
					IL_04ba:
					num = 17;
					break;
					IL_01e7:
					num = 43;
					break;
					IL_0347:
					num = 23;
					break;
					IL_083a:
					num = 51;
					break;
				}
			}
		}
	}
}
