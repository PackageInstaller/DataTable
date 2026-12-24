namespace VGame.UniScript.Impl
{
	[Name("锁定出手权持续攻击", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner的ExecutantLock数值置1/置0来锁定或释放出手权：持续攻击=true上锁，false解锁。注：lockTarget参数当前未生效，实际总是作用于图Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillLockAttackRight : AGlobalScriptBase, IMemoryPackable<GS_SkillLockAttackRight>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillLockAttackRightFormatter : MemoryPackFormatter<GS_SkillLockAttackRight>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillLockAttackRight value)
			{
				GS_SkillLockAttackRight.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillLockAttackRight value)
			{
				GS_SkillLockAttackRight.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> lockTarget;

		[NonSerialized]
		public ValueInput<bool> continuousAttack;

		[NonSerialized]
		public FlowOutput outFlow;

		static GS_SkillLockAttackRight()
		{
			GS_SkillLockAttackRight.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2162_default;
			__obf_state_2162_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillLockAttackRight>())
				{
					goto __obf_state_2162_5;
				}
				goto IL_007e;
			__obf_state_2162_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillLockAttackRight[]>)(new ArrayFormatter<GS_SkillLockAttackRight>()));
				goto IL_0076;
			__obf_state_2162_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillLockAttackRight>)(new GS_SkillLockAttackRightFormatter()));
				goto IL_007e;
			__obf_state_2162_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2162_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillLockAttackRight[]>())
				{
					goto __obf_state_2162_2;
				}
				goto IL_0076;
			__obf_state_2162_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2162_0;
					}
					return;
				}
			IL_007e:
				goto __obf_state_2162_1;
			IL_0076:
				goto __obf_state_2162_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillLockAttackRight? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillLockAttackRight? value)
		{
			int num = 44;
			byte b = default;
			int iD = default;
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
				case 7:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0199;
				case 45:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_01b1;
				case 32:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0527;
				case 48:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0419;
				case 30:
					value._ID = iD;
					goto IL_0431;
				case 17:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_020a;
				case 41:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_0199;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0716;
				case 42:
					value.nodeIndex = num2;
					return;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_01b1;
				case 46:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02d6;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_01b1;
				case 55:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_01b1;
				case 26:
					value._grouptag = grouptag;
					goto IL_0527;
				case 22:
					if (value != null)
					{
						goto IL_0721;
					}
					goto IL_08d4;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_01b1;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_01b1;
				case 53:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 51);
					break;
				case 25:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04db;
				case 23:
					value.nodeIndex = num2;
					return;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_08f9;
				case 38:
					value._UID = uID;
					goto IL_0419;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_01b1;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01b1;
				case 4:
					value._tag = text2;
					goto IL_062b;
				case 12:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0431;
				case 54:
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
					goto IL_0721;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_01b1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 53;
					}
					else
					{
						num = 16;
					}
					break;
				case 43:
					value._UID = uID;
					goto IL_0456;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08d4;
				case 20:
					num = ((b > b2) ? 10 : 14);
					break;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_01b1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01b1;
				case 9:
					value._name = text;
					goto IL_05fc;
				case 51:
					num = ((value != null) ? 54 : 11);
					break;
				case 36:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05fc;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_020a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_01b1;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillLockAttackRight)), ((b2)), ((b)));
					return;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_01b1;
				case 37:
					value._ID = iD;
					goto IL_04db;
				case 3:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07b0;
				case 27:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_08f9;
				case 14:
					num = ((value == null) ? 28 : 2);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_01b1;
				case 34:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_062b;
				case 16:
					value = null;
					return;
				case 0:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0456;
				case 52:
					value._tag = text2;
					goto IL_07b0;
				case 47:
					value = new GS_SkillLockAttackRight();
					num = (MemoryPackSerializer.release ? 48 : 0);
					break;
				case 39:
					value._name = text;
					goto IL_02d6;
				case 28:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						inputPortValues = null;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0716;
					}
					IL_0431:
					num = 17;
					break;
					IL_0721:
					num = 55;
					break;
					IL_08d4:
					num = 47;
					break;
					IL_07b0:
					num = 12;
					break;
					IL_0419:
					num = 46;
					break;
					IL_02d6:
					num = 7;
					break;
					IL_05fc:
					num = 32;
					break;
					IL_0456:
					num = 36;
					break;
					IL_0716:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 50);
						break;
					}
					goto IL_01b1;
					IL_0527:
					num = 3;
					break;
					IL_0199:
					num = 34;
					break;
					IL_062b:
					num = 25;
					break;
					IL_08f9:
					num = 45;
					break;
					IL_04db:
					num = 27;
					break;
					IL_01b1:
					num = 22;
					break;
					IL_020a:
					num = 41;
					break;
				}
			}
		}
	}
}
