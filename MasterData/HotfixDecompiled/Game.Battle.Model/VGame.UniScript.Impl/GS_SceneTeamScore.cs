namespace VGame.UniScript.Impl
{
	[Name("队伍得分", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/场景特性")]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改Owner所在队伍的回合得分：Reset开启时先把当前得分清零；再按value加分（降低数值勾选则做减法），并派发得分事件；同时输出双方队伍的最高分和最低分。图停止时会自动还原本节点造成的加成。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SceneTeamScore : AGlobalScriptBase, IMemoryPackable<GS_SceneTeamScore>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SceneTeamScoreFormatter : MemoryPackFormatter<GS_SceneTeamScore>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTeamScore value)
			{
				GS_SceneTeamScore.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SceneTeamScore value)
			{
				GS_SceneTeamScore.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> owner;

		[NonSerialized]
		public ValueInput<FP> value;

		[NonSerialized]
		public ValueInput<bool> isMinus;

		[NonSerialized]
		public ValueInput<bool> reset;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public ValueOutput<FP> maxScore;

		[NonSerialized]
		public ValueOutput<FP> minScore;

		static GS_SceneTeamScore()
		{
			GS_SceneTeamScore.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2146_default;
			__obf_state_2146_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2146_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTeamScore>)(new GS_SceneTeamScoreFormatter()));
				goto IL_0058;
			__obf_state_2146_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTeamScore[]>())
				{
					goto __obf_state_2146_4;
				}
				goto IL_00ae;
			__obf_state_2146_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2146_2;
				}
				return;
			__obf_state_2146_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTeamScore[]>)(new ArrayFormatter<GS_SceneTeamScore>()));
				goto IL_00ae;
			__obf_state_2146_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTeamScore>())
					{
						goto __obf_state_2146_1;
					}
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_2146_5;
			IL_00ae:
				goto __obf_state_2146_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTeamScore? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SceneTeamScore? value)
		{
			int num = 24;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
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
				case 0:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_030f;
				case 12:
					value = new GS_SceneTeamScore();
					num = ((!MemoryPackSerializer.release) ? 2 : 8);
					break;
				case 8:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_035f;
				case 52:
					value.nodeIndex = num2;
					return;
				case 39:
					value._name = text;
					goto IL_07ea;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0598;
				case 29:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0713;
				case 31:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0891;
				case 42:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0501;
				case 49:
					value._tag = text2;
					goto IL_01a5;
				case 13:
					value._tag = text2;
					goto IL_0713;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02ea;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					goto IL_02ea;
				case 21:
					value._grouptag = grouptag;
					goto IL_018c;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_02ea;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_02ea;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_041b;
				case 48:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 11:
					value._UID = uID;
					goto IL_035f;
				case 15:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 35:
					if (value == null)
					{
						goto IL_022e;
					}
					goto IL_031b;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_02ea;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SceneTeamScore)), ((b2)), ((b)));
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02ea;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0278;
				case 45:
					num = ((value != null) ? 23 : 40);
					break;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_02ea;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_02ea;
				case 27:
					value._ID = iD;
					goto IL_026c;
				case 54:
					value = null;
					return;
				case 43:
					value._name = text;
					goto IL_0891;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_02ea;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_02ea;
				case 53:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_085e;
				case 1:
					num = ((value == null) ? 51 : 26);
					break;
				case 46:
					num = ((b <= b2) ? 1 : 34);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 22;
					}
					else
					{
						num = 54;
					}
					break;
				case 30:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0598;
				case 37:
					value._grouptag = grouptag;
					goto IL_085e;
				case 23:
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
					goto IL_031b;
				case 20:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_026c;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_02ea;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_030f;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_02ea;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_02ea;
				case 18:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_02ea;
				case 22:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 45);
					break;
				case 7:
					value._ID = iD;
					goto IL_0501;
				case 51:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0278;
				case 36:
					value._UID = uID;
					goto IL_041b;
				case 44:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_07ea;
				case 41:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_018c;
				case 50:
					value.nodeIndex = num2;
					return;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_022e;
				case 16:
					{
						if (4 <= b)
						{
							num = 49;
							break;
						}
						goto IL_01a5;
					}
					IL_022e:
					num = 12;
					break;
					IL_07ea:
					num = 41;
					break;
					IL_041b:
					num = 31;
					break;
					IL_018c:
					num = 16;
					break;
					IL_030f:
					num = 15;
					break;
					IL_02ea:
					num = 35;
					break;
					IL_01a5:
					num = 20;
					break;
					IL_085e:
					num = 29;
					break;
					IL_035f:
					num = 44;
					break;
					IL_0501:
					num = 0;
					break;
					IL_026c:
					num = 30;
					break;
					IL_0891:
					num = 53;
					break;
					IL_0278:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 6);
						break;
					}
					goto IL_02ea;
					IL_0713:
					num = 42;
					break;
					IL_0598:
					num = 18;
					break;
					IL_031b:
					num = 48;
					break;
				}
			}
		}
	}
}
