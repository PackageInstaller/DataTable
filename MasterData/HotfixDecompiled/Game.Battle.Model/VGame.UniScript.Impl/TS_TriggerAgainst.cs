namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Name("触发僵持", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("触发一次僵持流程，在回合开始/攻击前/攻击开始/输入结束/攻击结束等阶段依次发出对应事件。Reset可提前取消。", "")]
	[MemoryPackable(GenerateType.Object)]
	[HasRefreshButton]
	public class TS_TriggerAgainst : ATargetScriptBase, IMemoryPackable<TS_TriggerAgainst>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_TriggerAgainstFormatter : MemoryPackFormatter<TS_TriggerAgainst>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TriggerAgainst value)
			{
				TS_TriggerAgainst.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_TriggerAgainst value)
			{
				TS_TriggerAgainst.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowInput In;

		[NonSerialized]
		public new FlowInput Reset;

		[NonSerialized]
		public FlowOutput TurnStart;

		[NonSerialized]
		public FlowOutput PreAttackStart;

		[NonSerialized]
		public FlowOutput AttackStart;

		[NonSerialized]
		public FlowOutput AtkInputOver;

		[NonSerialized]
		public FlowOutput AttackEnd;

		[NonSerialized]
		public new FlowOutput Fail;

		[NonSerialized]
		public ValueInput<bool> ContinuePort;

		[fsSerializeAs("bForceNid")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public bool bForceNid;

		[fsSerializeAs("performType")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public cfg.Perform.EPerformType performType = (cfg.Perform.EPerformType)ExprUtility.Xor((-2121671537), (-2121671549));

		[NonSerialized]
		public ValueInput<cfg.numeric.ENumericId> ForceNid;

		[NonSerialized]
		public int regID = -1;

		static TS_TriggerAgainst()
		{
			TS_TriggerAgainst.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2258_default;
			__obf_state_2258_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2258_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TriggerAgainst>)(new TS_TriggerAgainstFormatter()));
				goto IL_00ab;
			__obf_state_2258_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2258_0;
				}
				goto IL_0071;
			__obf_state_2258_7:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TriggerAgainst[]>())
				{
					goto __obf_state_2258_4;
				}
				goto IL_005b;
			__obf_state_2258_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TriggerAgainst>())
				{
					goto __obf_state_2258_6;
				}
				goto IL_00ab;
			__obf_state_2258_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0071;
			__obf_state_2258_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2258_3;
				}
				return;
			__obf_state_2258_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TriggerAgainst[]>)(new ArrayFormatter<TS_TriggerAgainst>()));
					goto IL_005b;
				}
			IL_0071:
				goto __obf_state_2258_5;
			IL_00ab:
				goto __obf_state_2258_7;
			IL_005b:
				goto __obf_state_2258_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TriggerAgainst? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.bForceNid, in value.performType, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_TriggerAgainst? value)
		{
			int num = 54;
			bool flag = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			cfg.Perform.EPerformType ePerformType = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0b51;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0423;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 52;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 61;
					break;
				case 50:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0334;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.bForceNid;
					ePerformType = value.performType;
					num2 = value.nodeIndex;
					goto IL_05db;
				case 44:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_040b;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0b51;
				case 23:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07f3;
				case 29:
					value._ID = iD;
					goto IL_0470;
				case 47:
					num = ((b > b2) ? 49 : 5);
					break;
				case 11:
					value.bForceNid = flag;
					goto IL_07ff;
				case 41:
					value._grouptag = grouptag;
					goto IL_07f3;
				case 67:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0abb;
				case 33:
					value._ID = iD;
					goto IL_040b;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0b51;
				case 60:
					value.performType = ePerformType;
					goto IL_0abb;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_0b51;
				case 53:
					value._tag = text2;
					goto IL_0976;
				case 52:
					value = null;
					return;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.Perform.EPerformType, int>(out flag, out ePerformType, out num2);
					goto IL_06e4;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 8)
					{
						num = 9;
						break;
					}
					goto IL_0b51;
				case 8:
					value.performType = ePerformType;
					goto IL_0ae0;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_0b51;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0b51;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					flag = (byte)(0) != 0;
					ePerformType = (cfg.Perform.EPerformType)(0);
					num2 = 0;
					goto IL_05db;
				case 35:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07ff;
				case 30:
					value._name = text;
					goto IL_0458;
				case 65:
					if (9 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 66:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_0b51;
				case 27:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0ae0;
				case 20:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_04bf;
				case 38:
					value._UID = uID;
					goto IL_04b3;
				case 51:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0246;
				case 2:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0b51;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_TriggerAgainst)), ((b2)), ((b)));
					return;
				case 46:
					value.nodeIndex = num2;
					return;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0b51;
				case 61:
					b2 = (byte)num3;
					num = ((b != b2) ? 47 : 36);
					break;
				case 39:
					value._tag = text2;
					goto IL_0690;
				case 34:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0690;
				case 24:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0423;
				case 37:
					value = new TS_TriggerAgainst();
					num = ((!MemoryPackSerializer.release) ? 62 : 19);
					break;
				case 5:
					num = ((value == null) ? 4 : 32);
					break;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.bForceNid;
					ePerformType = value.performType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_099f;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_0334;
				case 18:
					value.bForceNid = flag;
					goto IL_0246;
				case 45:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.bForceNid = flag;
					value.performType = ePerformType;
					value.nodeIndex = num2;
					return;
				case 48:
					if (2 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0656;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0b51;
				case 62:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_04b3;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0976;
				case 56:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0b51;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_0b51;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0b51;
				case 6:
					value._grouptag = grouptag;
					goto IL_04bf;
				case 36:
					num = ((value == null) ? 40 : 1);
					break;
				case 63:
					value._name = text;
					goto IL_0656;
				case 28:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0458;
				case 19:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_05cf;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 8)
					{
						num = 64;
						break;
					}
					goto IL_0b51;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0b51;
				case 3:
					value._UID = uID;
					goto IL_05cf;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0b51;
				case 59:
					if (value == null)
					{
						goto IL_06e4;
					}
					goto IL_099f;
				case 26:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0470;
				case 58:
					value.nodeIndex = num2;
					return;
				case 7:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 22;
							break;
						}
						goto IL_0b51;
					}
					IL_0ae0:
					num = 65;
					break;
					IL_05db:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 66 : 14);
						break;
					}
					goto IL_0b51;
					IL_06e4:
					num = 37;
					break;
					IL_05cf:
					num = 48;
					break;
					IL_0976:
					num = 44;
					break;
					IL_0423:
					num = 35;
					break;
					IL_0656:
					num = 20;
					break;
					IL_099f:
					num = 45;
					break;
					IL_0abb:
					num = 2;
					break;
					IL_07ff:
					num = 27;
					break;
					IL_0690:
					num = 26;
					break;
					IL_0470:
					num = 24;
					break;
					IL_0b51:
					num = 59;
					break;
					IL_07f3:
					num = 16;
					break;
					IL_0246:
					num = 67;
					break;
					IL_04b3:
					num = 28;
					break;
					IL_04bf:
					num = 34;
					break;
					IL_0334:
					num = 51;
					break;
					IL_0458:
					num = 23;
					break;
					IL_040b:
					num = 50;
					break;
				}
			}
		}
	}
}
