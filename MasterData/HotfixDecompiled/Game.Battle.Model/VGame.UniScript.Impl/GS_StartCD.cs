namespace VGame.UniScript.Impl
{
	[Name("开启CD", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把当前游戏时间写入RefTime变量，作为CD的起点，配合判断CD节点使用。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_StartCD : ParameterVariableNode, IMemoryPackable<GS_StartCD>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_StartCDFormatter : MemoryPackFormatter<GS_StartCD>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StartCD value)
			{
				GS_StartCD.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_StartCD value)
			{
				GS_StartCD.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("RefTime")]
		[MemoryPackOrder(0)]
		[BlackboardOnly]
		public BBParameter<FP> RefTime;

		public override BBParameter parameter => RefTime;

		public override string name
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ZString.Concat((string)("开始CD："), (string)(RefTime.ToString()));
				}
				TraceRt.E0((440065633));
				goto IL_0020;
			}
		}

		static GS_StartCD()
		{
			GS_StartCD.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2167_default;
			__obf_state_2167_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StartCD[]>)(new ArrayFormatter<GS_StartCD>()));
				goto IL_003f;
			__obf_state_2167_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2167_4;
				}
				return;
			__obf_state_2167_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_StartCD>())
				{
					goto __obf_state_2167_2;
				}
				goto IL_0026;
			__obf_state_2167_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StartCD>)(new GS_StartCDFormatter()));
				goto IL_0026;
			__obf_state_2167_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2167_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_StartCD[]>())
					{
						goto __obf_state_2167_3;
					}
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_2167_5;
			IL_0026:
				goto __obf_state_2167_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StartCD? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value.RefTime);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_StartCD? value)
		{
			int num = 31;
			byte b = default;
			BBParameter<FP> refTime = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0257;
				case 18:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_024b;
				case 11:
					value.RefTime = refTime;
					goto IL_0193;
				case 44:
					value._UID = uID;
					goto IL_06ed;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_0257;
				case 7:
					value._grouptag = grouptag;
					goto IL_0785;
				case 2:
					value._name = text;
					goto IL_0263;
				case 21:
					value._ID = iD;
					goto IL_02c6;
				case 35:
					value._ID = iD;
					goto IL_016a;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0257;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0257;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_0257;
				case 20:
					value.nodeIndex = num2;
					return;
				case 24:
					num = ((value != null) ? 28 : 10);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 4;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 19;
					break;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.RefTime = refTime;
					value.nodeIndex = num2;
					return;
				case 38:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0257;
				case 51:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0193;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_0257;
				case 3:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02c6;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0867;
				case 27:
					value.RefTime = refTime;
					goto IL_096e;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					refTime = value.RefTime;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref refTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_023f;
				case 9:
					value._tag = text2;
					goto IL_01e9;
				case 0:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0785;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0257;
				case 55:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_096e;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					refTime = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02fe;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0257;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_050d;
				case 25:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0322;
				case 49:
					value._UID = uID;
					goto IL_0a44;
				case 59:
					value = new GS_StartCD();
					num = ((!MemoryPackSerializer.release) ? 61 : 33);
					break;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 12;
						break;
					}
					goto IL_0257;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0257;
				case 54:
					num = ((value == null) ? 57 : 1);
					break;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0257;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					refTime = null;
					num2 = 0;
					goto IL_03f5;
				case 33:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_06ed;
				case 4:
					value = null;
					return;
				case 56:
					value._tag = text2;
					goto IL_050d;
				case 14:
					value._name = text;
					goto IL_06c2;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_024b;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					refTime = value.RefTime;
					num2 = value.nodeIndex;
					goto IL_03f5;
				case 50:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06c2;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0257;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0257;
				case 61:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a44;
				case 34:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0263;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 54 : 15);
					break;
				case 30:
					if (value != null)
					{
						goto IL_023f;
					}
					goto IL_02fe;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0257;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0257;
				case 22:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_016a;
				case 36:
					value.nodeIndex = num2;
					return;
				case 52:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 15:
					num = ((b > b2) ? 46 : 24);
					break;
				case 42:
					value._grouptag = grouptag;
					goto IL_0322;
				case 29:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01e9;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_StartCD)), ((b2)), ((b)));
					return;
				case 5:
					{
						if (6 <= b)
						{
							num = 6;
							break;
						}
						goto IL_0867;
					}
					IL_0867:
					num = 55;
					break;
					IL_02c6:
					num = 18;
					break;
					IL_0263:
					num = 0;
					break;
					IL_0785:
					num = 17;
					break;
					IL_06c2:
					num = 25;
					break;
					IL_03f5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 48);
						break;
					}
					goto IL_0257;
					IL_06ed:
					num = 34;
					break;
					IL_0193:
					num = 52;
					break;
					IL_0257:
					num = 30;
					break;
					IL_0a44:
					num = 50;
					break;
					IL_0322:
					num = 29;
					break;
					IL_024b:
					num = 51;
					break;
					IL_050d:
					num = 3;
					break;
					IL_02fe:
					num = 59;
					break;
					IL_016a:
					num = 5;
					break;
					IL_01e9:
					num = 22;
					break;
					IL_023f:
					num = 47;
					break;
					IL_096e:
					num = 38;
					break;
				}
			}
		}
	}
}
