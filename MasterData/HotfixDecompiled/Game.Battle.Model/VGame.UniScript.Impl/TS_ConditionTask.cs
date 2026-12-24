namespace VGame.UniScript.Impl
{
	[Name("判断条件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_ConditionTask : ATargetScriptBase, IMemoryPackable<TS_ConditionTask>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ConditionTaskFormatter : MemoryPackFormatter<TS_ConditionTask>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ConditionTask value)
			{
				TS_ConditionTask.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ConditionTask value)
			{
				TS_ConditionTask.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("conditionList")]
		[MemoryPackOrder(0)]
		public ConditionList conditionList;

		[NonSerialized]
		public FlowOutput OnSuccess;

		[NonSerialized]
		public FlowOutput OnFail;

		static TS_ConditionTask()
		{
			TS_ConditionTask.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2217_default;
			__obf_state_2217_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2217_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ConditionTask>())
				{
					goto __obf_state_2217_1;
				}
				goto IL_00b1;
			__obf_state_2217_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ConditionTask>)(new TS_ConditionTaskFormatter()));
				goto IL_00b1;
			__obf_state_2217_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2217_3;
				}
				return;
			__obf_state_2217_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ConditionTask[]>())
				{
					goto __obf_state_2217_4;
				}
				goto IL_0066;
			__obf_state_2217_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ConditionTask[]>)(new ArrayFormatter<TS_ConditionTask>()));
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_2217_5;
			IL_00b1:
				goto __obf_state_2217_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ConditionTask? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value.conditionList);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ConditionTask? value)
		{
			int num = 55;
			ConditionList conditionList = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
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
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_09ec;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_09ec;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_09ec;
				case 50:
					if (value == null)
					{
						goto IL_0470;
					}
					goto IL_05a1;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_05ed;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.conditionList = conditionList;
					value.nodeIndex = num2;
					return;
				case 43:
					value.conditionList = conditionList;
					goto IL_06ab;
				case 16:
					value.nodeIndex = num2;
					return;
				case 54:
					value._UID = uID;
					goto IL_06fc;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_09ec;
				case 38:
					value._ID = iD;
					goto IL_09f8;
				case 3:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_06ab;
				case 48:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0282;
				case 5:
					value._name = text2;
					goto IL_0589;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0470;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ConditionTask)), ((b2)), ((b)));
					return;
				case 20:
					value._grouptag = grouptag;
					goto IL_085f;
				case 2:
					num = ((value != null) ? 25 : 15);
					break;
				case 41:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_06fc;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_09ec;
				case 14:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0621;
				case 7:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0589;
				case 36:
					value._tag = text;
					goto IL_0621;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_09ec;
				case 35:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_085f;
				case 26:
					value = new TS_ConditionTask();
					num = (MemoryPackSerializer.release ? 41 : 61);
					break;
				case 33:
					value._UID = uID;
					goto IL_03a7;
				case 45:
					value._grouptag = grouptag;
					goto IL_02a6;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_09ec;
				case 52:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					conditionList = value.conditionList;
					num2 = value.nodeIndex;
					goto IL_0433;
				case 9:
					value.conditionList = conditionList;
					goto IL_0282;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_0233;
				case 29:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					conditionList = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0433;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_09ec;
				case 6:
					value = null;
					return;
				case 60:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02c2;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_09ec;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_09ec;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_09ec;
				case 11:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_05ed;
				case 24:
					value._name = text2;
					goto IL_02c2;
				case 44:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_028e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 6;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 39;
					break;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_09ec;
				case 40:
					value.nodeIndex = num2;
					return;
				case 42:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0464;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					conditionList = value.conditionList;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05a1;
				case 23:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_09f8;
				case 58:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_09ec;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_09ec;
				case 61:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_03a7;
				case 18:
					num = ((b > b2) ? 17 : 34);
					break;
				case 31:
					value._ID = iD;
					goto IL_0464;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_09ec;
				case 39:
					b2 = (byte)num3;
					num = ((b == b2) ? 2 : 18);
					break;
				case 22:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0233;
				case 13:
					if (8 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 34:
					num = ((value == null) ? 29 : 52);
					break;
				case 4:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02a6;
				case 19:
					value._tag = text;
					goto IL_028e;
				case 37:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 12;
							break;
						}
						goto IL_09ec;
					}
					IL_05ed:
					num = 48;
					break;
					IL_0621:
					num = 42;
					break;
					IL_05a1:
					num = 46;
					break;
					IL_0470:
					num = 26;
					break;
					IL_085f:
					num = 14;
					break;
					IL_0464:
					num = 11;
					break;
					IL_0589:
					num = 4;
					break;
					IL_0282:
					num = 58;
					break;
					IL_028e:
					num = 23;
					break;
					IL_09f8:
					num = 22;
					break;
					IL_02c2:
					num = 35;
					break;
					IL_0233:
					num = 3;
					break;
					IL_0433:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 37);
						break;
					}
					goto IL_09ec;
					IL_09ec:
					num = 50;
					break;
					IL_06fc:
					num = 7;
					break;
					IL_02a6:
					num = 44;
					break;
					IL_03a7:
					num = 60;
					break;
					IL_06ab:
					num = 13;
					break;
				}
			}
		}
	}
}
