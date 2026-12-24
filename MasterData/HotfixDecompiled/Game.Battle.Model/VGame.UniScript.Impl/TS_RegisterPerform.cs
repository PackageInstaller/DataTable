namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Name("注册表演", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("向战斗表演系统注册一个指定类型的表演，在被触发后按回合开始/攻击前/攻击开始/输入结束/攻击结束等阶段依次发出对应事件。Reset可提前取消注册。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_RegisterPerform : ATargetScriptBase, IMemoryPackable<TS_RegisterPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_RegisterPerformFormatter : MemoryPackFormatter<TS_RegisterPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_RegisterPerform value)
			{
				TS_RegisterPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_RegisterPerform value)
			{
				TS_RegisterPerform.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("perform")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public cfg.Perform.EPerformType perform;

		[NonSerialized]
		public FlowInput In;

		[NonSerialized]
		public new FlowInput Reset;

		[NonSerialized]
		public ValueInput<bool> ContinuePort;

		[NonSerialized]
		public ValueInput<bool> bIgnoreConditionPort;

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
		public int regID = -1;

		[NonSerialized]
		public int lastRegID = -1;

		static TS_RegisterPerform()
		{
			TS_RegisterPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2248_default;
			__obf_state_2248_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2248_7;
				}
				goto IL_0071;
			__obf_state_2248_6:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_RegisterPerform[]>())
				{
					goto __obf_state_2248_2;
				}
				goto IL_00b1;
			__obf_state_2248_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0071;
			__obf_state_2248_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2248_3;
				}
				return;
			__obf_state_2248_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_RegisterPerform[]>)(new ArrayFormatter<TS_RegisterPerform>()));
				goto IL_00b1;
			__obf_state_2248_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_RegisterPerform>)(new TS_RegisterPerformFormatter()));
				goto IL_0047;
			__obf_state_2248_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_RegisterPerform>())
				{
					goto __obf_state_2248_4;
				}
				goto IL_0047;
			__obf_state_2248_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
					return;
				}
			IL_00b1:
				goto __obf_state_2248_5;
			IL_0047:
				goto __obf_state_2248_6;
			IL_0071:
				goto __obf_state_2248_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_RegisterPerform? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.perform, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_RegisterPerform? value)
		{
			int num = 4;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			cfg.Perform.EPerformType ePerformType = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_024a;
				case 11:
					value._ID = iD;
					goto IL_0715;
				case 20:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07d8;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_024a;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_024a;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_024a;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_024a;
				case 38:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 12:
					value = null;
					return;
				case 1:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_060d;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_024a;
				case 54:
					value._tag = text2;
					goto IL_07d8;
				case 50:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06a9;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_024a;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_024a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 6;
					}
					else
					{
						num = 12;
					}
					break;
				case 51:
					num = ((value == null) ? 43 : 39);
					break;
				case 42:
					value = new TS_RegisterPerform();
					num = (MemoryPackSerializer.release ? 17 : 40);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_024a;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_RegisterPerform)), ((b2)), ((b)));
					return;
				case 28:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0619;
				case 5:
					value._UID = uID;
					goto IL_0a19;
				case 47:
					value._tag = text2;
					goto IL_0619;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_024a;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					ePerformType = (cfg.Perform.EPerformType)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0785;
				case 60:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_063e;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					ePerformType = value.perform;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_010b;
				case 33:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0487;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_024a;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0a31;
				case 61:
					value._grouptag = grouptag;
					goto IL_0632;
				case 29:
					value._name = text;
					goto IL_0790;
				case 34:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0632;
				case 52:
					num = ((value != null) ? 0 : 23);
					break;
				case 30:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 6:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 51);
					break;
				case 24:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_099e;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_024a;
				case 56:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0a31;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_024a;
				case 32:
					value._grouptag = grouptag;
					goto IL_063e;
				case 15:
					value.nodeIndex = num2;
					return;
				case 41:
					value.nodeIndex = num2;
					return;
				case 10:
					value._name = text;
					goto IL_099e;
				case 37:
					value.perform = ePerformType;
					goto IL_02b3;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_024a;
				case 17:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0593;
				case 35:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_02b3;
				case 8:
					value._UID = uID;
					goto IL_0593;
				case 22:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0715;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0487;
				case 16:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0790;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType, int>(out ePerformType, out num2);
					goto IL_0657;
				case 40:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a19;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_024a;
				case 58:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.perform = ePerformType;
					value.nodeIndex = num2;
					return;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					ePerformType = value.perform;
					num2 = value.nodeIndex;
					goto IL_0785;
				case 57:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_0657;
				case 2:
					value.perform = ePerformType;
					goto IL_060d;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_024a;
				case 31:
					value._ID = iD;
					goto IL_06a9;
				case 25:
					{
						num = ((b <= b2) ? 52 : 55);
						break;
					}
					IL_0619:
					num = 22;
					break;
					IL_0657:
					num = 42;
					break;
					IL_060d:
					num = 38;
					break;
					IL_0593:
					num = 16;
					break;
					IL_02b3:
					num = 30;
					break;
					IL_024a:
					num = 57;
					break;
					IL_099e:
					num = 60;
					break;
					IL_07d8:
					num = 50;
					break;
					IL_0715:
					num = 56;
					break;
					IL_0790:
					num = 34;
					break;
					IL_0632:
					num = 28;
					break;
					IL_0a31:
					num = 1;
					break;
					IL_0487:
					num = 35;
					break;
					IL_010b:
					num = 58;
					break;
					IL_063e:
					num = 20;
					break;
					IL_0785:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 9);
						break;
					}
					goto IL_024a;
					IL_06a9:
					num = 33;
					break;
					IL_0a19:
					num = 24;
					break;
				}
			}
		}
	}
}
