namespace VGame.UniScript.Impl
{
	[Name("按Buff等级分支", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本/分支")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据当前Buff图的等级(Level)走对应编号的出口，Level=N走N号出口；Level超出出口数量时走最后一个出口。只能在Buff图中使用。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchByBuffLevel : FlowControlNode, IMemoryPackable<SwitchByBuffLevel>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchByBuffLevelFormatter : MemoryPackFormatter<SwitchByBuffLevel>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchByBuffLevel value)
			{
				SwitchByBuffLevel.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchByBuffLevel value)
			{
				SwitchByBuffLevel.Deserialize(ref reader, ref value);
			}
		}

		[ExposeField]
		[GatherPortsCallback]
		[DelayedField]
		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		public int _portCount = 4;

		static SwitchByBuffLevel()
		{
			SwitchByBuffLevel.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2192_default;
			__obf_state_2192_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchByBuffLevel>)(new SwitchByBuffLevelFormatter()));
				goto IL_002e;
			__obf_state_2192_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2192_4;
				}
				return;
			__obf_state_2192_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2192_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchByBuffLevel>())
				{
					goto __obf_state_2192_1;
				}
				goto IL_002e;
			__obf_state_2192_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchByBuffLevel[]>)(new ArrayFormatter<SwitchByBuffLevel>()));
				goto IL_0055;
			__obf_state_2192_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchByBuffLevel[]>())
					{
						goto __obf_state_2192_3;
					}
					goto IL_0055;
				}
			IL_002e:
				goto __obf_state_2192_2;
			IL_0055:
				goto __obf_state_2192_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchByBuffLevel? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._portCount, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchByBuffLevel? value)
		{
			int num = 3;
			int iD = default;
			byte b = default;
			int portCount = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0867;
				case 18:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_07f2;
				case 51:
					value = new SwitchByBuffLevel();
					num = ((!MemoryPackSerializer.release) ? 15 : 20);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_0867;
				case 1:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0587;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0867;
				case 5:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_073c;
				case 41:
					value._UID = uID;
					goto IL_084f;
				case 20:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_084f;
				case 60:
					value._grouptag = grouptag;
					goto IL_0483;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0867;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					goto IL_0831;
				case 29:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_085b;
				case 50:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 53:
					value.nodeIndex = num2;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_0867;
				case 10:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0483;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_0867;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0510;
				case 23:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0193;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_0867;
				case 15:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_05b2;
				case 59:
					num = ((b <= b2) ? 17 : 26);
					break;
				case 6:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_01fb;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_073c;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_0867;
				case 34:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_015a;
				case 31:
					value._UID = uID;
					goto IL_05b2;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out portCount, out num2);
					goto IL_0912;
				case 37:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0944;
				case 56:
					value._name = text;
					goto IL_0193;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_04a9;
				case 30:
					value._ID = iD;
					goto IL_05be;
				case 49:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.nodeIndex = num2;
					return;
				case 4:
					if (value != null)
					{
						goto IL_0510;
					}
					goto IL_0912;
				case 12:
					b2 = (byte)num3;
					num = ((b == b2) ? 38 : 59);
					break;
				case 14:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_04a9;
				case 11:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 12;
					}
					else
					{
						num = 11;
					}
					break;
				case 27:
					value._name = text;
					goto IL_07f2;
				case 52:
					value.nodeIndex = num2;
					return;
				case 46:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_05be;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0867;
				case 17:
					num = ((value == null) ? 19 : 25);
					break;
				case 61:
					value._portCount = portCount;
					goto IL_0938;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					portCount = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0831;
				case 47:
					value._grouptag = grouptag;
					goto IL_015a;
				case 55:
					value._tag = text2;
					goto IL_01fb;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_0867;
				case 24:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_0867;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0867;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0867;
				case 0:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0938;
				case 45:
					value._ID = iD;
					goto IL_0587;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0867;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0867;
				case 28:
					value._portCount = portCount;
					goto IL_085b;
				case 44:
					value._tag = text2;
					goto IL_0944;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchByBuffLevel)), ((b2)), ((b)));
					return;
				case 38:
					num = ((value == null) ? 13 : 7);
					break;
				case 16:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out portCount);
						if (b != 7)
						{
							num = 33;
							break;
						}
						goto IL_0867;
					}
					IL_0193:
					num = 10;
					break;
					IL_0510:
					num = 49;
					break;
					IL_07f2:
					num = 34;
					break;
					IL_073c:
					num = 0;
					break;
					IL_0938:
					num = 24;
					break;
					IL_0831:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 48);
						break;
					}
					goto IL_0867;
					IL_085b:
					num = 50;
					break;
					IL_0587:
					num = 14;
					break;
					IL_05be:
					num = 5;
					break;
					IL_04a9:
					num = 29;
					break;
					IL_0944:
					num = 1;
					break;
					IL_0912:
					num = 51;
					break;
					IL_0867:
					num = 4;
					break;
					IL_015a:
					num = 6;
					break;
					IL_0483:
					num = 37;
					break;
					IL_01fb:
					num = 46;
					break;
					IL_05b2:
					num = 18;
					break;
					IL_084f:
					num = 23;
					break;
				}
			}
		}
	}
}
