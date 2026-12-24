namespace VGame.UniScript.Impl
{
	[Name("胜利结算", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/场景特性")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按双方当前队伍得分判定Winner（得分高者胜），派发胜利事件；若passiveSkillId非0则给胜方挂上指定被动技能。Winner端口输出胜方队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SceneVictorySettle : AGlobalScriptBase, IMemoryPackable<GS_SceneVictorySettle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SceneVictorySettleFormatter : MemoryPackFormatter<GS_SceneVictorySettle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneVictorySettle value)
			{
				GS_SceneVictorySettle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SceneVictorySettle value)
			{
				GS_SceneVictorySettle.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> passiveSkillId;

		[NonSerialized]
		public ValueInput<int> skillLevel;

		[NonSerialized]
		public FlowOutput outputTrue;

		[NonSerialized]
		public ValueOutput<TeamEntity> winner;

		static GS_SceneVictorySettle()
		{
			GS_SceneVictorySettle.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2148_default;
			__obf_state_2148_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneVictorySettle>)(new GS_SceneVictorySettleFormatter()));
				goto IL_005e;
			__obf_state_2148_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2148_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2148_2;
				}
				return;
			__obf_state_2148_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneVictorySettle[]>)(new ArrayFormatter<GS_SceneVictorySettle>()));
				goto IL_00b1;
			__obf_state_2148_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneVictorySettle>())
				{
					goto __obf_state_2148_4;
				}
				goto IL_005e;
			__obf_state_2148_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneVictorySettle[]>())
					{
						goto __obf_state_2148_3;
					}
					goto IL_00b1;
				}
			IL_00b1:
				goto __obf_state_2148_1;
			IL_005e:
				goto __obf_state_2148_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneVictorySettle? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SceneVictorySettle? value)
		{
			int num = 32;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0912;
				case 26:
					value._UID = uID;
					goto IL_088e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0912;
				case 51:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0912;
				case 4:
					value.nodeIndex = num2;
					return;
				case 29:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_010b;
				case 37:
					value._grouptag = grouptag;
					goto IL_0933;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0912;
				case 55:
					value = new GS_SceneVictorySettle();
					num = ((!MemoryPackSerializer.release) ? 0 : 45);
					break;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SceneVictorySettle)), ((b2)), ((b)));
					return;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0912;
				case 45:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0398;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_04ca;
				case 25:
					value._name = text;
					goto IL_025b;
				case 31:
					if (value == null)
					{
						goto IL_00ff;
					}
					goto IL_0243;
				case 20:
					num = ((b <= b2) ? 36 : 42);
					break;
				case 41:
					value._name = text;
					goto IL_04b0;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0912;
				case 14:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0933;
				case 22:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_025b;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 13;
						break;
					}
					goto IL_0912;
				case 10:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 16;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 27;
					break;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0912;
				case 30:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_091e;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_085e;
				case 11:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_04b0;
				case 27:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 15);
					break;
				case 47:
					value._ID = iD;
					goto IL_08bc;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0912;
				case 36:
					num = ((value == null) ? 30 : 50);
					break;
				case 21:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0640;
				case 6:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0340;
				case 38:
					value._tag = text2;
					goto IL_04ca;
				case 15:
					num = ((value != null) ? 19 : 5);
					break;
				case 53:
					value._tag = text2;
					goto IL_08b0;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0640;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0912;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0912;
				case 35:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 33:
					value._ID = iD;
					goto IL_010b;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0912;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_00ff;
				case 50:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_091e;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0912;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_08b0;
				case 16:
					value = null;
					return;
				case 19:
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
					goto IL_0243;
				case 0:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_088e;
				case 24:
					value.nodeIndex = num2;
					return;
				case 1:
					value._grouptag = grouptag;
					goto IL_0340;
				case 46:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_085e;
				case 3:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_08bc;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0912;
				case 44:
					{
						value._UID = uID;
						goto IL_0398;
					}
					IL_088e:
					num = 11;
					break;
					IL_04b0:
					num = 6;
					break;
					IL_010b:
					num = 21;
					break;
					IL_08b0:
					num = 29;
					break;
					IL_0243:
					num = 51;
					break;
					IL_00ff:
					num = 55;
					break;
					IL_0340:
					num = 49;
					break;
					IL_0640:
					num = 35;
					break;
					IL_025b:
					num = 14;
					break;
					IL_08bc:
					num = 46;
					break;
					IL_04ca:
					num = 3;
					break;
					IL_085e:
					num = 10;
					break;
					IL_091e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 8);
						break;
					}
					goto IL_0912;
					IL_0398:
					num = 22;
					break;
					IL_0912:
					num = 31;
					break;
					IL_0933:
					num = 39;
					break;
				}
			}
		}
	}
}
