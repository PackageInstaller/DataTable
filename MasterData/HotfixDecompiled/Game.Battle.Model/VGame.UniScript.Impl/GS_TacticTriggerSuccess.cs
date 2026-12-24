namespace VGame.UniScript.Impl
{
	[Name("触发成功", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/策略卡")]
	[Game.Base.UniScript.CanvasCore.Design.Description("策略卡触发成功流程：curNum≥maxNum时消耗充能、刷新UI播Success动画、派发Success事件、播满级成功特效；未满时刷新UI播SuccessFlash动画、派发TriggerSuccess事件、播小成功特效。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TacticTriggerSuccess : AGlobalScriptBase, IMemoryPackable<GS_TacticTriggerSuccess>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TacticTriggerSuccessFormatter : MemoryPackFormatter<GS_TacticTriggerSuccess>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticTriggerSuccess value)
			{
				GS_TacticTriggerSuccess.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TacticTriggerSuccess value)
			{
				GS_TacticTriggerSuccess.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> maxNum;

		[NonSerialized]
		public ValueInput<int> curNum;

		[NonSerialized]
		public ValueInput<bool> nonFullTriggerChain;

		[NonSerialized]
		public FlowOutput output;

		static GS_TacticTriggerSuccess()
		{
			GS_TacticTriggerSuccess.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2175_default;
			__obf_state_2175_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2175_4;
				}
				return;
			__obf_state_2175_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticTriggerSuccess[]>())
				{
					goto __obf_state_2175_1;
				}
				goto IL_005e;
			__obf_state_2175_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2175_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticTriggerSuccess>())
				{
					goto __obf_state_2175_3;
				}
				goto IL_0056;
			__obf_state_2175_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticTriggerSuccess>)(new GS_TacticTriggerSuccessFormatter()));
				goto IL_0056;
			__obf_state_2175_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticTriggerSuccess[]>)(new ArrayFormatter<GS_TacticTriggerSuccess>()));
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_2175_0;
			IL_0056:
				goto __obf_state_2175_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticTriggerSuccess? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TacticTriggerSuccess? value)
		{
			int num = 6;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			byte b = default;
			string uID = default;
			string text = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			string grouptag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					value._UID = uID;
					goto IL_08fd;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 19;
						break;
					}
					goto IL_017b;
				case 35:
					if (2 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_03a5;
				case 31:
					if (5 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_06e5;
				case 43:
					value._tag = text2;
					goto IL_04c5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_017b;
				case 27:
					value._ID = iD;
					goto IL_06e5;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0443;
				case 45:
					if (3 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_075f;
				case 9:
					value._UID = uID;
					goto IL_0443;
				case 12:
					value = new GS_TacticTriggerSuccess();
					num = ((!MemoryPackSerializer.release) ? 44 : 26);
					break;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 24;
						break;
					}
					goto IL_017b;
				case 33:
					num = ((b2 > b) ? 53 : 30);
					break;
				case 23:
					value._tag = text2;
					goto IL_0828;
				case 25:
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
					goto IL_07e2;
				case 20:
					value._name = text;
					goto IL_0543;
				case 28:
					value._grouptag = grouptag;
					goto IL_0569;
				case 22:
					value._name = text;
					goto IL_03a5;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 43;
						break;
					}
					goto IL_04c5;
				case 3:
					if (value == null)
					{
						goto IL_0344;
					}
					goto IL_07e2;
				case 46:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0369;
				case 2:
					if (7 <= b2)
					{
						num = 1;
						break;
					}
					return;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0344;
				case 8:
					if (2 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0543;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0369;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0854;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 14;
						break;
					}
					goto IL_017b;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 29;
						break;
					}
					goto IL_017b;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 44:
					if ((1) <= b2)
					{
						num = 42;
						break;
					}
					goto IL_08fd;
				case 17:
					value.nodeIndex = num3;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 18;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 39;
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_017b;
				case 30:
					num = ((value != null) ? 49 : 46);
					break;
				case 1:
					value.nodeIndex = num3;
					return;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 37;
						break;
					}
					goto IL_017b;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 38;
						break;
					}
					goto IL_017b;
				case 55:
					value._ID = iD;
					goto IL_064f;
				case 18:
					value = null;
					return;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 47;
						break;
					}
					goto IL_017b;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 4;
						break;
					}
					goto IL_017b;
				case 52:
					if (6 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_076f;
				case 54:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0828;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 34;
						break;
					}
					goto IL_017b;
				case 50:
					if (5 <= b2)
					{
						num = 55;
						break;
					}
					goto IL_064f;
				case 36:
					if (7 <= b2)
					{
						num = 17;
						break;
					}
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 15;
						break;
					}
					goto IL_017b;
				case 11:
					if (6 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0854;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 21;
						break;
					}
					goto IL_017b;
				case 40:
					num = ((value != null) ? 25 : 51);
					break;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TacticTriggerSuccess)), ((b)), ((b2)));
					return;
				case 10:
					if (3 <= b2)
					{
						num = 28;
						break;
					}
					goto IL_0569;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 5;
						break;
					}
					goto IL_017b;
				case 41:
					value._grouptag = grouptag;
					goto IL_075f;
				case 39:
					b = (byte)num2;
					num = ((b2 == b) ? 40 : 33);
					break;
				case 7:
					{
						value._inputPortValues = inputPortValues;
						goto IL_076f;
					}
					IL_04c5:
					num = 31;
					break;
					IL_0344:
					num = 12;
					break;
					IL_0569:
					num = 48;
					break;
					IL_0543:
					num = 45;
					break;
					IL_07e2:
					num = 16;
					break;
					IL_0828:
					num = 50;
					break;
					IL_076f:
					num = 36;
					break;
					IL_017b:
					num = 3;
					break;
					IL_064f:
					num = 11;
					break;
					IL_06e5:
					num = 52;
					break;
					IL_03a5:
					num = 10;
					break;
					IL_075f:
					num = 54;
					break;
					IL_08fd:
					num = 8;
					break;
					IL_0854:
					num = 2;
					break;
					IL_0443:
					num = 35;
					break;
					IL_0369:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 32);
						break;
					}
					goto IL_017b;
				}
			}
		}
	}
}
