namespace VGame.UniScript.Impl
{
	[Name("回合得分事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Target所在队伍派发回合得分事件（得分类型跟随当前赛点特性）。（已废弃）", "")]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class GS_SendRoundScoreEvent : AGlobalScriptBase, IMemoryPackable<GS_SendRoundScoreEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SendRoundScoreEventFormatter : MemoryPackFormatter<GS_SendRoundScoreEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SendRoundScoreEvent value)
			{
				GS_SendRoundScoreEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SendRoundScoreEvent value)
			{
				GS_SendRoundScoreEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> Target;

		public ValueInput<bool> IsEnemy;

		public ValueInput<bool> IsWinner;

		public FlowOutput Output;

		static GS_SendRoundScoreEvent()
		{
			GS_SendRoundScoreEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2150_default;
			__obf_state_2150_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SendRoundScoreEvent>())
				{
					goto __obf_state_2150_0;
				}
				goto IL_006c;
			__obf_state_2150_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2150_5;
				}
				return;
			__obf_state_2150_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2150_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SendRoundScoreEvent>)(new GS_SendRoundScoreEventFormatter()));
				goto IL_006c;
			__obf_state_2150_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SendRoundScoreEvent[]>)(new ArrayFormatter<GS_SendRoundScoreEvent>()));
				goto IL_0064;
			__obf_state_2150_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SendRoundScoreEvent[]>())
					{
						goto __obf_state_2150_2;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_2150_3;
			IL_006c:
				goto __obf_state_2150_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SendRoundScoreEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SendRoundScoreEvent? value)
		{
			int num = 3;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 29;
					break;
				case 16:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_06df;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_057e;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_089b;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_08bf;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_03af;
				case 23:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_057e;
				case 29:
					b2 = (byte)num3;
					num = ((b != b2) ? 13 : 9);
					break;
				case 12:
					value = null;
					return;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_03af;
				case 34:
					if (value != null)
					{
						goto IL_051f;
					}
					goto IL_0687;
				case 9:
					num = ((value != null) ? 11 : 8);
					break;
				case 27:
					value._tag = text2;
					goto IL_01ca;
				case 10:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 49:
					num = ((value == null) ? 16 : 42);
					break;
				case 33:
					value._ID = iD;
					goto IL_0185;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06df;
				case 4:
					value._ID = iD;
					goto IL_03d5;
				case 2:
					value._grouptag = grouptag;
					goto IL_0885;
				case 44:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0492;
				case 14:
					value._tag = text2;
					goto IL_08bf;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_03af;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_01ca;
				case 18:
					value._grouptag = grouptag;
					goto IL_00f0;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_03af;
				case 5:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0185;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0687;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_023d;
				case 19:
					value._name = text;
					goto IL_0492;
				case 24:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 26:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_00f0;
				case 30:
					value._name = text;
					goto IL_01f3;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_03af;
				case 13:
					num = ((b <= b2) ? 49 : 25);
					break;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_03af;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03af;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 36;
						break;
					}
					goto IL_03af;
				case 35:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 22:
					value.nodeIndex = num2;
					return;
				case 6:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_089b;
				case 38:
					value._UID = uID;
					goto IL_054a;
				case 28:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_054a;
				case 32:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0885;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_03af;
				case 55:
					value._UID = uID;
					goto IL_023d;
				case 52:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01f3;
				case 48:
					value = new GS_SendRoundScoreEvent();
					num = (MemoryPackSerializer.release ? 40 : 28);
					break;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_03af;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_03af;
				case 7:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_03d5;
				case 11:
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
					goto IL_051f;
				case 17:
					value.nodeIndex = num2;
					return;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SendRoundScoreEvent)), ((b2)), ((b)));
					return;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_03af;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_03af;
				case 1:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						_ = 7;
						goto IL_03af;
					}
					IL_0185:
					num = 23;
					break;
					IL_03af:
					num = 34;
					break;
					IL_08bf:
					num = 7;
					break;
					IL_01ca:
					num = 5;
					break;
					IL_054a:
					num = 44;
					break;
					IL_089b:
					num = 24;
					break;
					IL_051f:
					num = 10;
					break;
					IL_0687:
					num = 48;
					break;
					IL_01f3:
					num = 32;
					break;
					IL_057e:
					num = 35;
					break;
					IL_023d:
					num = 52;
					break;
					IL_06df:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 53);
						break;
					}
					goto IL_03af;
					IL_00f0:
					num = 51;
					break;
					IL_0492:
					num = 26;
					break;
					IL_0885:
					num = 46;
					break;
					IL_03d5:
					num = 6;
					break;
				}
			}
		}
	}
}
