namespace VGame.UniScript.Impl
{
	[Name("修改数值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改指定数值的某个位置(Base/Add/Pct等)，正常为加、勾选降低数值为减。作用对象由对象类型(队伍/全员/其他成员/1号位等)和是否敌方决定。Reset端口可回滚本次修改。\n勾选强制累加：同一节点再次触发时一定在上次修改上累加；不勾选(默认)：按数值本身的行为，属性/公式类为覆盖上次修改，动态类或Base位置仍为累加。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_ModifyNumeric : ATargetScriptBase, IMemoryPackable<TS_ModifyNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ModifyNumericFormatter : MemoryPackFormatter<TS_ModifyNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ModifyNumeric value)
			{
				TS_ModifyNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ModifyNumeric value)
			{
				TS_ModifyNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numericId;

		public ValueInput<cfg.numeric.ENumericPart> numericPart;

		public ValueInput<FP> value;

		public ValueInput<bool> isMinus;

		public ValueInput<bool> isEnemy;

		public ValueInput<cfg.script.EOwnerType> ownerType;

		public ValueInput<bool> accumulate;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public Dictionary<Entity, ModifierHandle> op;

		static TS_ModifyNumeric()
		{
			TS_ModifyNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2245_default;
			__obf_state_2245_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ModifyNumeric[]>())
				{
					goto __obf_state_2245_5;
				}
				goto IL_009d;
			__obf_state_2245_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ModifyNumeric>())
				{
					goto __obf_state_2245_4;
				}
				goto IL_0026;
			__obf_state_2245_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ModifyNumeric[]>)(new ArrayFormatter<TS_ModifyNumeric>()));
				goto IL_009d;
			__obf_state_2245_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ModifyNumeric>)(new TS_ModifyNumericFormatter()));
				goto IL_0026;
			__obf_state_2245_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2245_1;
				}
				return;
			__obf_state_2245_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_009d:
				goto __obf_state_2245_0;
			IL_0026:
				goto __obf_state_2245_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ModifyNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ModifyNumeric? value)
		{
			int num = 2;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b = default;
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
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_07ee;
				case 49:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_08ca;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_081e;
				case 29:
					value.nodeIndex = num2;
					return;
				case 0:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0695;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_081e;
				case 22:
					value._UID = uID;
					goto IL_06db;
				case 5:
					value._ID = iD;
					goto IL_0545;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_081e;
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 41 : 39);
					break;
				case 6:
					value._name = text2;
					goto IL_0635;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_081e;
				case 46:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_07a3;
				case 15:
					value = null;
					return;
				case 48:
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
					goto IL_03e0;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_081e;
				case 53:
					value._ID = iD;
					goto IL_0695;
				case 12:
					value._name = text2;
					goto IL_05e8;
				case 40:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05e8;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_081e;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_081e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 3;
					}
					else
					{
						num = 15;
					}
					break;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_08ca;
				case 39:
					num = ((b <= b2) ? 47 : 18);
					break;
				case 4:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0545;
				case 35:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07ee;
				case 10:
					value._grouptag = grouptag;
					goto IL_07a3;
				case 41:
					num = ((value == null) ? 33 : 48);
					break;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_081e;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0131;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08e2;
				case 55:
					value._tag = text;
					goto IL_08ed;
				case 47:
					num = ((value != null) ? 21 : 34);
					break;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_08ed;
				case 28:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_06db;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_081e;
				case 23:
					value = new TS_ModifyNumeric();
					num = (MemoryPackSerializer.release ? 28 : 51);
					break;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ModifyNumeric)), ((b2)), ((b)));
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_081e;
				case 32:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0635;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_081e;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_081e;
				case 25:
					value.nodeIndex = num2;
					return;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_081e;
				case 8:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 11:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_081e;
				case 34:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08e2;
				case 51:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_089b;
				case 42:
					value._UID = uID;
					goto IL_089b;
				case 37:
					value._grouptag = grouptag;
					goto IL_07d8;
				case 17:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07d8;
				case 7:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0812;
				case 30:
					if (value == null)
					{
						goto IL_0131;
					}
					goto IL_03e0;
				case 27:
					{
						value._tag = text;
						goto IL_0812;
					}
					IL_0812:
					num = 4;
					break;
					IL_07d8:
					num = 36;
					break;
					IL_089b:
					num = 40;
					break;
					IL_0695:
					num = 35;
					break;
					IL_05e8:
					num = 46;
					break;
					IL_03e0:
					num = 49;
					break;
					IL_07a3:
					num = 7;
					break;
					IL_08ed:
					num = 0;
					break;
					IL_08e2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 38);
						break;
					}
					goto IL_081e;
					IL_0131:
					num = 23;
					break;
					IL_0635:
					num = 17;
					break;
					IL_081e:
					num = 30;
					break;
					IL_07ee:
					num = 8;
					break;
					IL_0545:
					num = 31;
					break;
					IL_08ca:
					num = 11;
					break;
					IL_06db:
					num = 32;
					break;
				}
			}
		}
	}
}
