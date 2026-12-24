namespace VGame.UniScript.Impl
{
	[Name("初始化策略卡", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/策略卡")]
	[Game.Base.UniScript.CanvasCore.Design.Description("初始化策略卡UI：等一帧后按当前策略卡配置刷新UI(设置上限maxNum、当前值0、播Idle动画)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TacticInit : AsyncNode, IMemoryPackable<GS_TacticInit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TacticInitFormatter : MemoryPackFormatter<GS_TacticInit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticInit value)
			{
				GS_TacticInit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TacticInit value)
			{
				GS_TacticInit.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> maxNum;

		static GS_TacticInit()
		{
			GS_TacticInit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2172_default;
			__obf_state_2172_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2172_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticInit[]>)(new ArrayFormatter<GS_TacticInit>()));
				goto IL_0047;
			__obf_state_2172_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticInit>)(new GS_TacticInitFormatter()));
				goto IL_0070;
			__obf_state_2172_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2172_0;
				}
				return;
			__obf_state_2172_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticInit>())
				{
					goto __obf_state_2172_5;
				}
				goto IL_0070;
			__obf_state_2172_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticInit[]>())
					{
						goto __obf_state_2172_4;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_2172_1;
			IL_0070:
				goto __obf_state_2172_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticInit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TacticInit? value)
		{
			int num = 54;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					value._tag = text2;
					goto IL_03ed;
				case 21:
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
					goto IL_091d;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_061e;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TacticInit)), ((b2)), ((b)));
					return;
				case 14:
					value._name = text;
					goto IL_0612;
				case 55:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05fa;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_061e;
				case 13:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0335;
				case 23:
					value._ID = iD;
					goto IL_07fa;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_02d2;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_061e;
				case 12:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0842;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_061e;
				case 39:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_07fa;
				case 10:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_037e;
				case 17:
					value._ID = iD;
					goto IL_0412;
				case 44:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0412;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_061e;
				case 7:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0612;
				case 30:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06af;
				case 28:
					value.nodeIndex = num2;
					return;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_06af;
				case 27:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02d2;
				case 53:
					num = ((b > b2) ? 51 : 9);
					break;
				case 4:
					value.nodeIndex = num2;
					return;
				case 8:
					value = new GS_TacticInit();
					num = (MemoryPackSerializer.release ? 38 : 10);
					break;
				case 32:
					value._grouptag = grouptag;
					goto IL_05fa;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_01d6;
				case 33:
					value = null;
					return;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_061e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 24;
					}
					else
					{
						num = 33;
					}
					break;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0101;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_061e;
				case 50:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d6;
				case 26:
					if (value == null)
					{
						goto IL_0101;
					}
					goto IL_091d;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_061e;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 35 : 53);
					break;
				case 9:
					num = ((value != null) ? 0 : 50);
					break;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_061e;
				case 42:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 16:
					value._UID = uID;
					goto IL_037e;
				case 25:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_061e;
				case 35:
					num = ((value == null) ? 31 : 21);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_061e;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_061e;
				case 3:
					value._grouptag = grouptag;
					goto IL_0335;
				case 36:
					value._UID = uID;
					goto IL_0125;
				case 47:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03ed;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_061e;
				case 45:
					value._tag = text2;
					goto IL_0119;
				case 38:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0125;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_061e;
				case 11:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 5:
					value._name = text;
					goto IL_0842;
				case 46:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 45;
							break;
						}
						goto IL_0119;
					}
					IL_06af:
					num = 25;
					break;
					IL_0119:
					num = 44;
					break;
					IL_05fa:
					num = 47;
					break;
					IL_0125:
					num = 12;
					break;
					IL_0412:
					num = 30;
					break;
					IL_0612:
					num = 13;
					break;
					IL_037e:
					num = 7;
					break;
					IL_0101:
					num = 8;
					break;
					IL_03ed:
					num = 39;
					break;
					IL_061e:
					num = 26;
					break;
					IL_0842:
					num = 55;
					break;
					IL_01d6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 52 : 22);
						break;
					}
					goto IL_061e;
					IL_02d2:
					num = 11;
					break;
					IL_07fa:
					num = 27;
					break;
					IL_0335:
					num = 46;
					break;
					IL_091d:
					num = 42;
					break;
				}
			}
		}
	}
}
