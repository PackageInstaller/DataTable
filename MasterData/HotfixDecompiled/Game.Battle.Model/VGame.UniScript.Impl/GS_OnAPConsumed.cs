namespace VGame.UniScript.Impl
{
	[Name("消耗AP后", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听AP消耗事件，己方消耗时直接触发Exec；敌方消耗时需listenEnemy开启才触发。backTrigger控制后排是否计入，触发时通过Ap消耗值输出本次消耗量。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnAPConsumed : AGlobalScriptBase, IMemoryPackable<GS_OnAPConsumed>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnAPConsumedFormatter : MemoryPackFormatter<GS_OnAPConsumed>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnAPConsumed value)
			{
				GS_OnAPConsumed.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnAPConsumed value)
			{
				GS_OnAPConsumed.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public ValueInput<bool> listenEnemy;

		[NonSerialized]
		public FlowOutput exec;

		public FP lastApConsumed;

		static GS_OnAPConsumed()
		{
			GS_OnAPConsumed.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2126_default;
			__obf_state_2126_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnAPConsumed[]>())
				{
					goto __obf_state_2126_2;
				}
				goto IL_0079;
			__obf_state_2126_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnAPConsumed>())
				{
					goto __obf_state_2126_0;
				}
				goto IL_003c;
			__obf_state_2126_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnAPConsumed>)(new GS_OnAPConsumedFormatter()));
				goto IL_003c;
			__obf_state_2126_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2126_5;
				}
				return;
			__obf_state_2126_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnAPConsumed[]>)(new ArrayFormatter<GS_OnAPConsumed>()));
				goto IL_0079;
			__obf_state_2126_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0079:
				goto __obf_state_2126_4;
			IL_003c:
				goto __obf_state_2126_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnAPConsumed? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnAPConsumed? value)
		{
			int num = 55;
			int num3 = default;
			string uID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 51:
					if (value != null)
					{
						goto IL_055e;
					}
					goto IL_0775;
				case 21:
					num = ((value != null) ? 27 : 28);
					break;
				case 18:
					value._UID = uID;
					goto IL_020f;
				case 20:
					value.nodeIndex = num3;
					return;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_055e;
				case 2:
					if (3 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_02f2;
				case 37:
					value._name = text;
					goto IL_0586;
				case 5:
					value._name = text;
					goto IL_0552;
				case 23:
					value._grouptag = grouptag;
					goto IL_02f2;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_06c9;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 36;
						break;
					}
					goto IL_06d5;
				case 17:
					value = new GS_OnAPConsumed();
					num = (MemoryPackSerializer.release ? 3 : 4);
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_06d5;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 14;
						break;
					}
					goto IL_06d5;
				case 4:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_020f;
				case 53:
					b = (byte)num2;
					num = ((b2 != b) ? 25 : 21);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 53;
					}
					else
					{
						num = 40;
					}
					break;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 19;
						break;
					}
					goto IL_06d5;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 30;
						break;
					}
					goto IL_06d5;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0448;
				case 29:
					if (6 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0736;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 7;
						break;
					}
					goto IL_06d5;
				case 25:
					num = ((b2 > b) ? 39 : 32);
					break;
				case 16:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0448;
				case 43:
					value._tag = text2;
					goto IL_08e1;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 33;
						break;
					}
					goto IL_06d5;
				case 10:
					if (2 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0552;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_06d5;
				case 48:
					if (4 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_08e1;
				case 32:
					num = ((value == null) ? 16 : 22);
					break;
				case 49:
					value._ID = iD;
					goto IL_0834;
				case 24:
					if (5 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_0834;
				case 45:
					if (7 <= b2)
					{
						num = 15;
						break;
					}
					return;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 12;
						break;
					}
					goto IL_06d5;
				case 40:
					value = null;
					return;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_06d5;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0775;
				case 35:
					if (7 <= b2)
					{
						num = 20;
						break;
					}
					return;
				case 15:
					value.nodeIndex = num3;
					return;
				case 38:
					if (3 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_075b;
				case 46:
					if (6 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_081a;
				case 1:
					value._UID = uID;
					goto IL_06c9;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_081a;
				case 31:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 6;
						break;
					}
					goto IL_06d5;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 54;
						break;
					}
					goto IL_06d5;
				case 13:
					value._tag = text2;
					goto IL_0203;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_0736;
				case 47:
					value._ID = iD;
					goto IL_00f3;
				case 44:
					value._grouptag = grouptag;
					goto IL_075b;
				case 34:
					if (4 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0203;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 42;
						break;
					}
					goto IL_06d5;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 52;
						break;
					}
					goto IL_06d5;
				case 0:
					if (5 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_00f3;
				case 26:
					if (2 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0586;
				case 39:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnAPConsumed)), ((b)), ((b2)));
						return;
					}
					IL_0552:
					num = 2;
					break;
					IL_00f3:
					num = 29;
					break;
					IL_0203:
					num = 0;
					break;
					IL_081a:
					num = 35;
					break;
					IL_0586:
					num = 38;
					break;
					IL_075b:
					num = 34;
					break;
					IL_02f2:
					num = 48;
					break;
					IL_0834:
					num = 46;
					break;
					IL_020f:
					num = 10;
					break;
					IL_08e1:
					num = 24;
					break;
					IL_055e:
					num = 31;
					break;
					IL_06d5:
					num = 51;
					break;
					IL_0736:
					num = 45;
					break;
					IL_0448:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 41);
						break;
					}
					goto IL_06d5;
					IL_0775:
					num = 17;
					break;
					IL_06c9:
					num = 26;
					break;
				}
			}
		}
	}
}
