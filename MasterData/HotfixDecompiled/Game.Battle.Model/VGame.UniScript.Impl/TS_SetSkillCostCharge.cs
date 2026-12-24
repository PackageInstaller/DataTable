namespace VGame.UniScript.Impl
{
	[Name("设置技能使用充能", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改指定角色持有的指定技能的使用充能值。Owner 默认指向自身，需要改别人时再连 Owner。按技能 ID 定位唯一持有的实例。勾选 IsOverride 时直接把使用充能设为 Value，否则在当前使用充能上加 Value。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetSkillCostCharge : ATargetScriptBase, IMemoryPackable<TS_SetSkillCostCharge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetSkillCostChargeFormatter : MemoryPackFormatter<TS_SetSkillCostCharge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetSkillCostCharge value)
			{
				TS_SetSkillCostCharge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetSkillCostCharge value)
			{
				TS_SetSkillCostCharge.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> SkillID;

		public ValueInput<int> Value;

		[NonSerialized]
		public ValueInput<bool> IsOverride;

		[NonSerialized]
		public FlowOutput output;

		static TS_SetSkillCostCharge()
		{
			TS_SetSkillCostCharge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetSkillCostCharge>)(new TS_SetSkillCostChargeFormatter()));
					goto IL_004b;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SetSkillCostCharge[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetSkillCostCharge[]>)(new ArrayFormatter<TS_SetSkillCostCharge>()));
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<TS_SetSkillCostCharge>())
						{
							num = 4;
							continue;
						}
						goto IL_004b;
					}
					IL_004b:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetSkillCostCharge? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetSkillCostCharge? value)
		{
			int num = 28;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0517;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_06e8;
				case 26:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_048d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 8;
					break;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 29;
						break;
					}
					goto IL_0517;
				case 52:
					num = ((value != null) ? 15 : 49);
					break;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_0517;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0517;
				case 24:
					value._tag = text2;
					goto IL_0447;
				case 27:
					value._UID = uID;
					goto IL_0723;
				case 48:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01bf;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0517;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_027f;
				case 1:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_032e;
				case 0:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_033a;
				case 12:
					value._name = text;
					goto IL_01bf;
				case 6:
					value.nodeIndex = num2;
					return;
				case 34:
					value.nodeIndex = num2;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_0517;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_073b;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 52);
					break;
				case 47:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0447;
				case 21:
					num = ((value != null) ? 2 : 26);
					break;
				case 32:
					value = null;
					return;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_033a;
				case 18:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0517;
				case 20:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0267;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0517;
				case 42:
					value._UID = uID;
					goto IL_0717;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0517;
				case 43:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0581;
				case 40:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 50:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06e8;
				case 14:
					if (value == null)
					{
						goto IL_027f;
					}
					goto IL_06dc;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0517;
				case 10:
					value._ID = iD;
					goto IL_032e;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetSkillCostCharge)), ((b2)), ((b)));
					return;
				case 25:
					value._grouptag = grouptag;
					goto IL_0352;
				case 16:
					value._grouptag = grouptag;
					goto IL_0267;
				case 46:
					value._name = text;
					goto IL_0581;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0517;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0517;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 38:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0352;
				case 30:
					value._tag = text2;
					goto IL_073b;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_048d;
				case 51:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0723;
				case 13:
					value._ID = iD;
					goto IL_0794;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0517;
				case 33:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0717;
				case 15:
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
					goto IL_06dc;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0517;
				case 11:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0794;
				case 9:
					value = new TS_SetSkillCostCharge();
					num = ((!MemoryPackSerializer.release) ? 51 : 33);
					break;
				case 17:
					{
						num = ((b <= b2) ? 21 : 7);
						break;
					}
					IL_033a:
					num = 18;
					break;
					IL_0794:
					num = 50;
					break;
					IL_032e:
					num = 0;
					break;
					IL_027f:
					num = 9;
					break;
					IL_0352:
					num = 47;
					break;
					IL_06dc:
					num = 39;
					break;
					IL_048d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 44);
						break;
					}
					goto IL_0517;
					IL_0581:
					num = 20;
					break;
					IL_01bf:
					num = 38;
					break;
					IL_0717:
					num = 48;
					break;
					IL_0723:
					num = 43;
					break;
					IL_0267:
					num = 36;
					break;
					IL_0447:
					num = 11;
					break;
					IL_06e8:
					num = 40;
					break;
					IL_0517:
					num = 14;
					break;
					IL_073b:
					num = 1;
					break;
				}
			}
		}
	}
}
