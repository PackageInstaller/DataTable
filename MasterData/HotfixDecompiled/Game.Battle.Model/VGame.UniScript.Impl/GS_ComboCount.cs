namespace VGame.UniScript.Impl
{
	[Name("连击计数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听战斗事件累计命中次数：命中达到triggerTime次触发Trigger出口，之后自动重置；出手或闪避会重置计数；同一回合内命中只算1次。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ComboCount : AGlobalScriptBase, IMemoryPackable<GS_ComboCount>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ComboCountFormatter : MemoryPackFormatter<GS_ComboCount>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ComboCount value)
			{
				GS_ComboCount.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ComboCount value)
			{
				GS_ComboCount.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<ETriggerTarget> eventTarget;

		[NonSerialized]
		public ValueInput<int> triggerTime;

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public FlowOutput trigger;

		public int execCount;

		public int turnCnt;

		static GS_ComboCount()
		{
			GS_ComboCount.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2086_default;
			__obf_state_2086_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ComboCount[]>)(new ArrayFormatter<GS_ComboCount>()));
				goto IL_00b1;
			__obf_state_2086_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2086_4;
				}
				return;
			__obf_state_2086_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ComboCount[]>())
				{
					goto __obf_state_2086_3;
				}
				goto IL_00b1;
			__obf_state_2086_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2086_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ComboCount>())
				{
					goto __obf_state_2086_1;
				}
				goto IL_0026;
			__obf_state_2086_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ComboCount>)(new GS_ComboCountFormatter()));
					goto IL_0026;
				}
			IL_00b1:
				goto __obf_state_2086_5;
			IL_0026:
				goto __obf_state_2086_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ComboCount? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ComboCount? value)
		{
			int num = 36;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					value._name = text2;
					goto IL_0795;
				case 34:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_0733;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ComboCount)), ((b2)), ((b)));
					return;
				case 38:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0856;
				case 37:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0759;
				case 6:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_033d;
				case 22:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0907;
				case 41:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0390;
				case 51:
					value = new GS_ComboCount();
					num = ((!MemoryPackSerializer.release) ? 16 : 1);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0733;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_04ce;
				case 5:
					value.nodeIndex = num3;
					return;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0733;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 45;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 9;
					break;
				case 54:
					value._ID = iD;
					goto IL_0759;
				case 45:
					value = null;
					return;
				case 16:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0820;
				case 13:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_04b7;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0733;
				case 2:
					value._UID = uID;
					goto IL_0913;
				case 30:
					value._tag = text;
					goto IL_0856;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0733;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0733;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0913;
				case 42:
					num = ((value == null) ? 31 : 49);
					break;
				case 29:
					value._grouptag = grouptag;
					goto IL_0390;
				case 0:
					value._tag = text;
					goto IL_0261;
				case 39:
					if (value != null)
					{
						goto IL_0412;
					}
					goto IL_04ce;
				case 52:
					num = ((value == null) ? 13 : 48);
					break;
				case 48:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_04b7;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0733;
				case 4:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0331;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_049f;
				case 32:
					value.nodeIndex = num3;
					return;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0733;
				case 53:
					num = ((b > b2) ? 47 : 52);
					break;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0733;
				case 50:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0412;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0733;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0733;
				case 3:
					value._name = text2;
					goto IL_033d;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0733;
				case 43:
					value._UID = uID;
					goto IL_0820;
				case 19:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_049f;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_08d7;
				case 10:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0261;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0733;
				case 17:
					value._grouptag = grouptag;
					goto IL_0331;
				case 46:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0795;
				case 55:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08d7;
				case 21:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 9:
					b2 = (byte)num2;
					num = ((b == b2) ? 42 : 53);
					break;
				case 35:
					value._ID = iD;
					goto IL_0907;
				case 15:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 23;
							break;
						}
						goto IL_0733;
					}
					IL_0820:
					num = 46;
					break;
					IL_0733:
					num = 39;
					break;
					IL_08d7:
					num = 50;
					break;
					IL_033d:
					num = 41;
					break;
					IL_0759:
					num = 19;
					break;
					IL_049f:
					num = 34;
					break;
					IL_04ce:
					num = 51;
					break;
					IL_0331:
					num = 10;
					break;
					IL_0795:
					num = 4;
					break;
					IL_0412:
					num = 21;
					break;
					IL_0261:
					num = 22;
					break;
					IL_0856:
					num = 37;
					break;
					IL_0390:
					num = 38;
					break;
					IL_0913:
					num = 6;
					break;
					IL_04b7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 27);
						break;
					}
					goto IL_0733;
					IL_0907:
					num = 55;
					break;
				}
			}
		}
	}
}
