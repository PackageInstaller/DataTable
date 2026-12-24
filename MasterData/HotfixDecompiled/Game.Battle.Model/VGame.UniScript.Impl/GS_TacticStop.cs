namespace VGame.UniScript.Impl
{
	[Name("策略卡停止", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/策略卡")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听回合暂停/回合结束/被动技反初始化事件，任一发生时触发End出口；destroyOnEnd=true时同步移除当前Buff。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TacticStop : AGlobalScriptBase, IMemoryPackable<GS_TacticStop>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TacticStopFormatter : MemoryPackFormatter<GS_TacticStop>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticStop value)
			{
				GS_TacticStop.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TacticStop value)
			{
				GS_TacticStop.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> destroyOnEnd;

		[NonSerialized]
		public FlowOutput end;

		static GS_TacticStop()
		{
			GS_TacticStop.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2173_default;
			__obf_state_2173_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2173_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticStop[]>())
				{
					goto __obf_state_2173_2;
				}
				goto IL_0076;
			__obf_state_2173_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticStop>)(new GS_TacticStopFormatter()));
				goto IL_005e;
			__obf_state_2173_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2173_5;
				}
				return;
			__obf_state_2173_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticStop>())
				{
					goto __obf_state_2173_0;
				}
				goto IL_005e;
			__obf_state_2173_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticStop[]>)(new ArrayFormatter<GS_TacticStop>()));
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_2173_4;
			IL_005e:
				goto __obf_state_2173_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticStop? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TacticStop? value)
		{
			int num = 0;
			byte b = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01d9;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0616;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0616;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0616;
				case 42:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 1);
					break;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 55;
						break;
					}
					goto IL_0616;
				case 5:
					if (value != null)
					{
						goto IL_029e;
					}
					goto IL_0741;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TacticStop)), ((b2)), ((b)));
					return;
				case 23:
					value._tag = text2;
					goto IL_02cf;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_0616;
				case 19:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_05e4;
				case 32:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_043c;
				case 12:
					value._grouptag = grouptag;
					goto IL_01d9;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0616;
				case 29:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 22:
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
					goto IL_029e;
				case 27:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0282;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0735;
				case 46:
					num = ((b > b2) ? 6 : 50);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0616;
				case 50:
					num = ((value != null) ? 14 : 49);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_04ae;
				case 9:
					value._name = text;
					goto IL_05cc;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0616;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0616;
				case 16:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0501;
				case 31:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_02cf;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0616;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0616;
				case 33:
					value._ID = iD;
					goto IL_0840;
				case 53:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05cc;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_066d;
				case 17:
					value.nodeIndex = num2;
					return;
				case 26:
					value._tag = text2;
					goto IL_066d;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_0616;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 42;
					}
					else
					{
						num = 43;
					}
					break;
				case 28:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_043c;
				case 36:
					value = new GS_TacticStop();
					num = ((!MemoryPackSerializer.release) ? 16 : 4);
					break;
				case 52:
					value._grouptag = grouptag;
					goto IL_0282;
				case 35:
					value._ID = iD;
					goto IL_090e;
				case 11:
					value._UID = uID;
					goto IL_0501;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0616;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0741;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0616;
				case 3:
					value._UID = uID;
					goto IL_04ae;
				case 48:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0840;
				case 38:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0735;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0525;
				case 13:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_090e;
				case 49:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0525;
				case 43:
					value = null;
					return;
				case 39:
					value._name = text;
					goto IL_05e4;
				case 20:
					value.nodeIndex = num2;
					return;
				case 1:
					{
						num = ((value == null) ? 34 : 22);
						break;
					}
					IL_0741:
					num = 36;
					break;
					IL_0525:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 10);
						break;
					}
					goto IL_0616;
					IL_0735:
					num = 29;
					break;
					IL_01d9:
					num = 54;
					break;
					IL_090e:
					num = 38;
					break;
					IL_0282:
					num = 31;
					break;
					IL_0616:
					num = 5;
					break;
					IL_043c:
					num = 28;
					break;
					IL_066d:
					num = 48;
					break;
					IL_0840:
					num = 32;
					break;
					IL_05e4:
					num = 18;
					break;
					IL_0501:
					num = 53;
					break;
					IL_02cf:
					num = 13;
					break;
					IL_05cc:
					num = 27;
					break;
					IL_04ae:
					num = 19;
					break;
					IL_029e:
					num = 8;
					break;
				}
			}
		}
	}
}
