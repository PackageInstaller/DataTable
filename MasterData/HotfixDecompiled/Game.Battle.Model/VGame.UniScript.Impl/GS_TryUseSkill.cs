namespace VGame.UniScript.Impl
{
	[Name("尝试释放技能", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("尝试释放技能，技能通过技能编辑器配置，每个技能有两个初始事件，canUse和onUse，canUse用来判断释放条件，onUse是真正的执行逻辑", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TryUseSkill : AsyncNode, IMemoryPackable<GS_TryUseSkill>, IMemoryPackFormatterRegister
	{
		public delegate void BeforeSkillStart(SkillGraph skillGraph);

		[Serializable]
		[MemoryPackable(GenerateType.Object)]
		public struct STypeValue : IMemoryPackable<STypeValue>, IMemoryPackFormatterRegister
		{
			[Preserve]
			private sealed class STypeValueFormatter : MemoryPackFormatter<STypeValue>
			{
				[Preserve]
				public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref STypeValue value)
				{
					STypeValue.Serialize(ref writer, ref value);
				}

				[Preserve]
				public unsafe override void Deserialize(ref MemoryPackReader reader, ref STypeValue value)
				{
					GS_TryUseSkill.STypeValue.Deserialize(ref reader, ref value);
				}
			}

			[fsSerializeAs("T")]
			[MemoryPackOrder(0)]
			public System.Type T;

			[fsSerializeAs("Value")]
			[MemoryPackOrder(1)]
			[fsHideInInspector]
			public object Value;

			static STypeValue()
			{
				GS_TryUseSkill.STypeValue.RegisterFormatter();
			}

			[Preserve]
			public static void RegisterFormatter()
			{
								goto __obf_state_2178_default;
				__obf_state_2178_default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkill.STypeValue>())
					{
						goto __obf_state_2178_2;
					}
					goto IL_0026;
				__obf_state_2178_0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkill.STypeValue[]>)(new ArrayFormatter<STypeValue>()));
					return;
				__obf_state_2178_2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkill.STypeValue>)(new STypeValueFormatter()));
					goto IL_0026;
				__obf_state_2178_3:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkill.STypeValue[]>())
						{
							goto __obf_state_2178_0;
						}
						return;
					}
				IL_0026:
					goto __obf_state_2178_3;


			}

			[Preserve]
			public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref STypeValue value) where TBufferWriter : class, IBufferWriter<byte>
			{
				byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
				writer.WriteObjectHeader(memberCount);
				writer.WriteValue(in value.T);
				writer.WriteValue(in value.Value);
			}

			[Preserve]
			public unsafe static void Deserialize(ref MemoryPackReader reader, ref STypeValue value)
			{
				int num = 14;
				byte b2 = default;
				int num2 = default;
				byte b = default;
				System.Type t = default;
				object value2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						b2 = (byte)num2;
						num = ((b == b2) ? 0 : 8);
						break;
					case 2:
						value.T = t;
						goto IL_01ba;
					case 13:
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(STypeValue)), ((b2)), ((b)));
						return;
					case 18:
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref t);
						if (b != (1))
						{
							num = 6;
							break;
						}
						goto IL_00fa;
					case 16:
						value.Value = value2;
						return;
					case 9:
						if ((1) <= b)
						{
							num = 2;
							break;
						}
						goto IL_01ba;
					case 8:
						num = ((b > b2) ? 13 : 3);
						break;
					case 12:
						value.Value = value2;
						return;
					default:
						if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
						{
							num = 10;
							break;
						}
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 4;
						break;
					case 5:
						if ((1) <= b)
						{
							num = 7;
							break;
						}
						goto IL_01fb;
					case 3:
						t = null;
						value2 = null;
						if (b != 0)
						{
							num = ((!MemoryPackSerializer.release) ? 18 : 1);
							break;
						}
						goto IL_00fa;
					case 1:
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref t);
						if (b != (1))
						{
							num = 15;
							break;
						}
						goto IL_00fa;
					case 15:
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref value2);
						_ = 2;
						goto IL_00fa;
					case 7:
						value.T = t;
						goto IL_01fb;
					case 6:
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref value2);
						if (b != 2)
						{
						}
						goto IL_00fa;
					case 0:
						t = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<System.Type>();
						value2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<object>();
						goto IL_00fa;
					case 11:
						if (2 <= b)
						{
							num = 12;
							break;
						}
						return;
					case 17:
						value = default;
						num = (MemoryPackSerializer.release ? 5 : 9);
						break;
					case 19:
						if (2 <= b)
						{
							num = 16;
							break;
						}
						return;
					case 10:
						{
							value = default;
							return;
						}
						IL_00fa:
						num = 17;
						break;
						IL_01fb:
						num = 19;
						break;
						IL_01ba:
						num = 11;
						break;
					}
				}
			}
		}

		[Preserve]
		private sealed class GS_TryUseSkillFormatter : MemoryPackFormatter<GS_TryUseSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TryUseSkill value)
			{
				GS_TryUseSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TryUseSkill value)
			{
				GS_TryUseSkill.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("VariableDic")]
		[MemoryPackOrder(0)]
		public Dictionary<string, STypeValue> VariableDic = new Dictionary<string, STypeValue>();

		[NonSerialized]
		[fsHideInInspector]
		public Dictionary<string, ValueInput> VariableInput = new Dictionary<string, ValueInput>();

		public ValueInput<int> SkillId;

		[fsSerializeAs("InFSM")]
		[MemoryPackOrder(1)]
		public bool InFSM;

		public FlowOutput _successEnter;

		public FlowOutput _successComplete;

		public FlowOutput _failed;

		public Dictionary<string, STypeValue> TempVariableDic = new Dictionary<string, STypeValue>();

		public SkillGraph skill;

		static GS_TryUseSkill()
		{
			GS_TryUseSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2179_default;
			__obf_state_2179_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, GS_TryUseSkill.STypeValue>>())
				{
					goto __obf_state_2179_6;
				}
				return;
			__obf_state_2179_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkill[]>())
				{
					goto __obf_state_2179_2;
				}
				goto IL_00de;
			__obf_state_2179_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkill>)(new GS_TryUseSkillFormatter()));
				goto IL_0079;
			__obf_state_2179_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2179_7;
				}
				goto IL_003f;
			__obf_state_2179_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkill[]>)(new ArrayFormatter<GS_TryUseSkill>()));
				goto IL_00de;
			__obf_state_2179_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkill>())
				{
					goto __obf_state_2179_4;
				}
				goto IL_0079;
			__obf_state_2179_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_003f;
			__obf_state_2179_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, GS_TryUseSkill.STypeValue>>)(new DictionaryFormatter<string, STypeValue>()));
					return;
				}
			IL_00de:
				goto __obf_state_2179_5;
			IL_003f:
				goto __obf_state_2179_3;
			IL_0079:
				goto __obf_state_2179_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TryUseSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.VariableDic);
			writer.WriteUnmanaged(in value.InFSM, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TryUseSkill? value)
		{
			int num = 16;
			Dictionary<string, STypeValue> variableDic = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool inFSM = default;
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
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_09b9;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					variableDic = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, GS_TryUseSkill.STypeValue>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out inFSM, out num2);
					goto IL_08e2;
				case 15:
					value._tag = text2;
					goto IL_01d0;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TryUseSkill)), ((b2)), ((b)));
					return;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_09b9;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_09b9;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_09b9;
				case 30:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_09e9;
				case 47:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0a86;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_09b9;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0534;
				case 65:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0a60;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_09b9;
				case 21:
					value = new GS_TryUseSkill();
					num = (MemoryPackSerializer.release ? 57 : 23);
					break;
				case 56:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_01d0;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_09b9;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_09b9;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_09b9;
				case 2:
					value._UID = uID;
					goto IL_0503;
				case 12:
					value._name = text;
					goto IL_09e9;
				case 35:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 37:
					b2 = (byte)num3;
					num = ((b != b2) ? 53 : 40);
					break;
				case 17:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0a96;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_09b9;
				case 8:
					if (9 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 67:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					variableDic = null;
					inFSM = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0868;
				case 24:
					value._tag = text2;
					goto IL_0a96;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_09b9;
				case 60:
					value._name = text;
					goto IL_0a86;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out inFSM);
					if (b != 8)
					{
						num = 11;
						break;
					}
					goto IL_09b9;
				case 51:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_04af;
				case 22:
					num = ((value != null) ? 49 : 67);
					break;
				case 58:
					value.nodeIndex = num2;
					return;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_09b9;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.VariableDic = variableDic;
					value.InFSM = inFSM;
					value.nodeIndex = num2;
					return;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_09b9;
				case 5:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0850;
				case 52:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0726;
				case 31:
					value.InFSM = inFSM;
					goto IL_08a5;
				case 0:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02e8;
				case 26:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0304;
				case 19:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_068d;
				case 23:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_02ce;
				case 57:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0503;
				case 29:
					value._ID = iD;
					goto IL_0a60;
				case 27:
					if (value != null)
					{
						goto IL_050f;
					}
					goto IL_08e2;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					variableDic = value.VariableDic;
					inFSM = value.InFSM;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out inFSM);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_050f;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0304;
				case 50:
					value.VariableDic = variableDic;
					goto IL_02e8;
				case 32:
					value._UID = uID;
					goto IL_02ce;
				case 63:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0534;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_09b9;
				case 43:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_08a5;
				case 40:
					num = ((value != null) ? 9 : 18);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 61;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 37;
					break;
				case 1:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_09c5;
				case 25:
					value._grouptag = grouptag;
					goto IL_0850;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_09b9;
				case 54:
					value.VariableDic = variableDic;
					goto IL_04af;
				case 53:
					num = ((b > b2) ? 62 : 22);
					break;
				case 3:
					value.InFSM = inFSM;
					goto IL_0726;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					variableDic = value.VariableDic;
					inFSM = value.InFSM;
					num2 = value.nodeIndex;
					goto IL_0868;
				case 64:
					value.nodeIndex = num2;
					return;
				case 61:
					value = null;
					return;
				case 28:
					value._ID = iD;
					goto IL_068d;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out inFSM);
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_09b9;
				case 45:
					value._grouptag = grouptag;
					goto IL_09c5;
				case 6:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 42;
							break;
						}
						goto IL_09b9;
					}
					IL_0a86:
					num = 1;
					break;
					IL_0a96:
					num = 65;
					break;
					IL_09c5:
					num = 56;
					break;
					IL_09e9:
					num = 5;
					break;
					IL_08e2:
					num = 21;
					break;
					IL_0503:
					num = 47;
					break;
					IL_050f:
					num = 34;
					break;
					IL_02ce:
					num = 30;
					break;
					IL_068d:
					num = 26;
					break;
					IL_0304:
					num = 51;
					break;
					IL_02e8:
					num = 43;
					break;
					IL_08a5:
					num = 35;
					break;
					IL_0726:
					num = 8;
					break;
					IL_0850:
					num = 17;
					break;
					IL_09b9:
					num = 27;
					break;
					IL_04af:
					num = 52;
					break;
					IL_01d0:
					num = 19;
					break;
					IL_0a60:
					num = 63;
					break;
					IL_0868:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 38);
						break;
					}
					goto IL_09b9;
					IL_0534:
					num = 0;
					break;
				}
			}
		}
	}
}
