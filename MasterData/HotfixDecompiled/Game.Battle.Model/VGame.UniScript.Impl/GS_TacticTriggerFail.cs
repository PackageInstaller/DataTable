namespace VGame.UniScript.Impl
{
	[Name("触发失败", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/策略卡")]
	[Game.Base.UniScript.CanvasCore.Design.Description("策略卡触发失败流程：刷新UI播FailFlash动画、派发被动技TriggerFail事件、播失败特效。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TacticTriggerFail : AGlobalScriptBase, IMemoryPackable<GS_TacticTriggerFail>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TacticTriggerFailFormatter : MemoryPackFormatter<GS_TacticTriggerFail>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticTriggerFail value)
			{
				GS_TacticTriggerFail.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TacticTriggerFail value)
			{
				GS_TacticTriggerFail.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> maxNum;

		[NonSerialized]
		public ValueInput<int> curNum;

		[NonSerialized]
		public FlowOutput output;

		static GS_TacticTriggerFail()
		{
			GS_TacticTriggerFail.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2174_default;
			__obf_state_2174_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2174_1;
				}
				return;
			__obf_state_2174_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticTriggerFail>)(new GS_TacticTriggerFailFormatter()));
				goto IL_008a;
			__obf_state_2174_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticTriggerFail[]>)(new ArrayFormatter<GS_TacticTriggerFail>()));
				goto IL_0058;
			__obf_state_2174_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticTriggerFail[]>())
				{
					goto __obf_state_2174_5;
				}
				goto IL_0058;
			__obf_state_2174_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2174_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticTriggerFail>())
					{
						goto __obf_state_2174_0;
					}
					goto IL_008a;
				}
			IL_008a:
				goto __obf_state_2174_2;
			IL_0058:
				goto __obf_state_2174_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticTriggerFail? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TacticTriggerFail? value)
		{
			int num = 8;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0426;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_050b;
				case 0:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_050b;
				case 6:
					value._ID = iD;
					goto IL_02b7;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_050b;
				case 19:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0402;
				case 18:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06a2;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0426;
				case 27:
					value._ID = iD;
					goto IL_018c;
				case 7:
					value._tag = text;
					goto IL_0402;
				case 54:
					value = null;
					return;
				case 40:
					num = ((value == null) ? 20 : 1);
					break;
				case 50:
					value._UID = uID;
					goto IL_04db;
				case 28:
					value._UID = uID;
					goto IL_0524;
				case 46:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03da;
				case 29:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0581;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 35;
					}
					else
					{
						num = 54;
					}
					break;
				case 11:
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
					goto IL_08d4;
				case 48:
					value._name = text2;
					goto IL_0581;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_03da;
				case 42:
					value._grouptag = grouptag;
					goto IL_08b6;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TacticTriggerFail)), ((b2)), ((b)));
					return;
				case 33:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0856;
				case 32:
					if (value == null)
					{
						goto IL_0752;
					}
					goto IL_08d4;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_050b;
				case 2:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 36:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0524;
				case 47:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08b6;
				case 12:
					value._name = text2;
					goto IL_06a2;
				case 5:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0235;
				case 31:
					value.nodeIndex = num3;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_050b;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0697;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_050b;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0752;
				case 9:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_02b7;
				case 52:
					num = ((b > b2) ? 15 : 40);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_050b;
				case 10:
					value._grouptag = grouptag;
					goto IL_0856;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_050b;
				case 38:
					num = ((value != null) ? 11 : 26);
					break;
				case 55:
					value.nodeIndex = num3;
					return;
				case 20:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0697;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_050b;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_050b;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_050b;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_050b;
				case 13:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_04db;
				case 39:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_050b;
				case 35:
					b2 = (byte)num2;
					num = ((b != b2) ? 52 : 38);
					break;
				case 24:
					value._tag = text;
					goto IL_0235;
				case 23:
					value = new GS_TacticTriggerFail();
					num = (MemoryPackSerializer.release ? 36 : 13);
					break;
				case 34:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_018c;
				case 37:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 3;
							break;
						}
						goto IL_050b;
					}
					IL_08d4:
					num = 0;
					break;
					IL_0426:
					num = 2;
					break;
					IL_0402:
					num = 34;
					break;
					IL_050b:
					num = 32;
					break;
					IL_02b7:
					num = 46;
					break;
					IL_0581:
					num = 33;
					break;
					IL_03da:
					num = 39;
					break;
					IL_0524:
					num = 18;
					break;
					IL_04db:
					num = 29;
					break;
					IL_0697:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 53 : 49);
						break;
					}
					goto IL_050b;
					IL_018c:
					num = 45;
					break;
					IL_0235:
					num = 9;
					break;
					IL_06a2:
					num = 47;
					break;
					IL_0752:
					num = 23;
					break;
					IL_0856:
					num = 5;
					break;
					IL_08b6:
					num = 19;
					break;
				}
			}
		}
	}
}
