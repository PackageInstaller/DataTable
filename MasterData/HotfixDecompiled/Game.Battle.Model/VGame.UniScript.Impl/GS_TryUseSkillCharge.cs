namespace VGame.UniScript.Impl
{
	[Name("尝试使用技能充能", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("尝试消耗一次被动技能充能：bTestOnly=true只判断能不能用不真的消耗；bOverride=true按传入Value消耗指定充能值，否则消耗默认值；bTestOnly=false时还会做一次概率判定(RandNum/Idx)，判定通过才真正消耗。命中走成功，否则走失败。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TryUseSkillCharge : AGlobalScriptBase, IMemoryPackable<GS_TryUseSkillCharge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TryUseSkillChargeFormatter : MemoryPackFormatter<GS_TryUseSkillCharge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TryUseSkillCharge value)
			{
				GS_TryUseSkillCharge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TryUseSkillCharge value)
			{
				GS_TryUseSkillCharge.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("to")]
		[MemoryPackOrder(1)]
		public bool bTestOnly;

		[fsSerializeAs("bo")]
		[MemoryPackOrder(0)]
		public bool bOverride;

		[fsSerializeAs("bl")]
		[MemoryPackOrder(2)]
		public bool bNeedLevel;

		[fsSerializeAs("l")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("bNeedLevel", 1)]
		public List<int> levels = new List<int>();

		public ValueInput<int> Value;

		public ValueInput<FP> randNumPort;

		public ValueInput<int> idxPort;

		[NonSerialized]
		public FlowOutput successOutput;

		[NonSerialized]
		public FlowOutput failOutput;

		static GS_TryUseSkillCharge()
		{
			GS_TryUseSkillCharge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2180_default;
			__obf_state_2180_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2180_4;
				}
				return;
			__obf_state_2180_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkillCharge>)(new GS_TryUseSkillChargeFormatter()));
				goto IL_00c4;
			__obf_state_2180_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkillCharge>())
				{
					goto __obf_state_2180_7;
				}
				goto IL_00c4;
			__obf_state_2180_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2180_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TryUseSkillCharge[]>())
				{
					goto __obf_state_2180_6;
				}
				goto IL_0076;
			__obf_state_2180_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2180_3;
				}
				goto IL_007e;
			__obf_state_2180_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TryUseSkillCharge[]>)(new ArrayFormatter<GS_TryUseSkillCharge>()));
				goto IL_0076;
			__obf_state_2180_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_007e;
				}
			IL_007e:
				goto __obf_state_2180_1;
			IL_00c4:
				goto __obf_state_2180_0;
			IL_0076:
				goto __obf_state_2180_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TryUseSkillCharge? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.bOverride, in value.bTestOnly, in value.bNeedLevel);
			writer.WriteValue(in value.levels);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TryUseSkillCharge? value)
		{
			int num = 17;
			byte b = default;
			List<int> list = default;
			int iD = default;
			bool flag = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag2 = default;
			bool flag3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					if (9 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0955;
				case 35:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0462;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 5;
						break;
					}
					goto IL_0a66;
				case 60:
					value._name = text;
					goto IL_07fb;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 81;
						break;
					}
					goto IL_0b65;
				case 29:
					value._ID = iD;
					goto IL_0d0e;
				case 50:
					value._UID = uID;
					goto IL_04c1;
				case 1:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0d0e;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0a66;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_07d9;
				case 24:
					value.bOverride = flag;
					goto IL_0949;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_0a66;
				case 77:
					value._grouptag = grouptag;
					goto IL_06ec;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 47;
						break;
					}
					goto IL_0a66;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out flag, out flag2, out flag3);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_047a;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.bOverride;
					flag2 = value.bTestOnly;
					flag3 = value.bNeedLevel;
					list = value.levels;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0a22;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 11)
					{
					}
					goto IL_0a66;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 74;
						break;
					}
					goto IL_0a66;
				case 42:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06ae;
				case 15:
					num = ((b > b2) ? 73 : 48);
					break;
				case 18:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_093d;
				case 57:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07d9;
				case 78:
					if (3 <= b)
					{
						num = 77;
						break;
					}
					goto IL_06ec;
				case 8:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					goto IL_09e7;
				case 74:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 69;
						break;
					}
					goto IL_0a66;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 67;
						break;
					}
					goto IL_0a66;
				case 0:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0696;
				case 64:
					value.levels = list;
					goto IL_062d;
				case 76:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.bOverride = flag;
					value.bTestOnly = flag2;
					value.bNeedLevel = flag3;
					value.levels = list;
					value.nodeIndex = num2;
					return;
				case 13:
					value._name = text;
					goto IL_05f9;
				case 32:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05f9;
				case 70:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_07fb;
				case 30:
					num = ((value != null) ? 10 : 23);
					break;
				case 81:
					value._tag = text2;
					goto IL_0b65;
				case 72:
					if (10 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0581;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 65);
					}
					else
					{
						num = 79;
					}
					break;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0a66;
				case 41:
					value.levels = list;
					goto IL_0581;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_0a66;
				case 22:
					value._grouptag = grouptag;
					goto IL_093d;
				case 27:
					value._tag = text2;
					goto IL_0c21;
				case 21:
					value.bTestOnly = flag2;
					goto IL_0b29;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0a66;
				case 62:
					value.nodeIndex = num2;
					return;
				case 59:
					value._ID = iD;
					goto IL_0696;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0a66;
				case 11:
					value.bOverride = flag;
					goto IL_0462;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 63;
						break;
					}
					goto IL_0a66;
				case 43:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0949;
				case 3:
					if (9 <= b)
					{
						num = 66;
						break;
					}
					goto IL_016b;
				case 80:
					if (11 <= b)
					{
						num = 62;
						break;
					}
					return;
				case 54:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0a8c;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 10)
					{
						num = 14;
						break;
					}
					goto IL_0a66;
				case 79:
					value = null;
					return;
				case 20:
					value = new GS_TryUseSkillCharge();
					num = (MemoryPackSerializer.release ? 71 : 34);
					break;
				case 19:
					if (10 <= b)
					{
						num = 64;
						break;
					}
					goto IL_062d;
				case 39:
					num4 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e1a;
				case 7:
					value._UID = uID;
					goto IL_09b5;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0a66;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0a66;
				case 66:
					value.bNeedLevel = flag3;
					goto IL_016b;
				case 58:
					if (11 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_09b5;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 75;
						break;
					}
					goto IL_0a66;
				case 12:
					value.nodeIndex = num2;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0a66;
				case 68:
					value.bNeedLevel = flag3;
					goto IL_0955;
				case 40:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0b29;
				case 6:
					value.bTestOnly = flag2;
					goto IL_09e7;
				case 65:
					num4 = 11;
					goto IL_0e1a;
				case 69:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0a66;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_0a66;
				case 16:
					if (value == null)
					{
						goto IL_047a;
					}
					goto IL_0a22;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0a66;
				case 71:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_04c1;
				case 53:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 15);
					break;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0a8c;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0c21;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 51;
						break;
					}
					goto IL_0a66;
				case 73:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TryUseSkillCharge)), ((b2)), ((b)));
					return;
				case 48:
					num = ((value != null) ? 37 : 42);
					break;
				case 37:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						flag = value.bOverride;
						flag2 = value.bTestOnly;
						flag3 = value.bNeedLevel;
						list = value.levels;
						num2 = value.nodeIndex;
						goto IL_06ae;
					}
					IL_0955:
					num = 72;
					break;
					IL_09e7:
					num = 4;
					break;
					IL_04c1:
					num = 32;
					break;
					IL_0d0e:
					num = 54;
					break;
					IL_093d:
					num = 49;
					break;
					IL_0462:
					num = 40;
					break;
					IL_06ae:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 44);
						break;
					}
					goto IL_0a66;
					IL_09b5:
					num = 70;
					break;
					IL_0e1a:
					num3 = num4;
					num = 53;
					break;
					IL_0b65:
					num = 0;
					break;
					IL_07fb:
					num = 18;
					break;
					IL_0a8c:
					num = 43;
					break;
					IL_016b:
					num = 19;
					break;
					IL_0a22:
					num = 76;
					break;
					IL_047a:
					num = 20;
					break;
					IL_0b29:
					num = 3;
					break;
					IL_0c21:
					num = 1;
					break;
					IL_06ec:
					num = 2;
					break;
					IL_0a66:
					num = 16;
					break;
					IL_0581:
					num = 58;
					break;
					IL_0949:
					num = 8;
					break;
					IL_07d9:
					num = 35;
					break;
					IL_05f9:
					num = 78;
					break;
					IL_062d:
					num = 80;
					break;
					IL_0696:
					num = 57;
					break;
				}
			}
		}
	}
}
