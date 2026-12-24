namespace VGame.UniScript.Impl
{
	[Name("设置大拼刀必胜标记", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置角色的大拼刀必胜标记：1优先于0，相同则比较原属性。Owner默认指向自身，需要给其他角色打标记时再连Owner。仅战斗初始化、清理或Open AI重置时自动清零，回合之间由配置设置或清除。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetAgainstWinPriority : ATargetScriptBase, IMemoryPackable<TS_SetAgainstWinPriority>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetAgainstWinPriorityFormatter : MemoryPackFormatter<TS_SetAgainstWinPriority>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetAgainstWinPriority value)
			{
				TS_SetAgainstWinPriority.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetAgainstWinPriority value)
			{
				TS_SetAgainstWinPriority.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<bool> enabled;

		[NonSerialized]
		public FlowOutput output;

		static TS_SetAgainstWinPriority()
		{
			TS_SetAgainstWinPriority.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2249_default;
			__obf_state_2249_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2249_5;
				}
				return;
			__obf_state_2249_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetAgainstWinPriority[]>)(new ArrayFormatter<TS_SetAgainstWinPriority>()));
				goto IL_0037;
			__obf_state_2249_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetAgainstWinPriority>())
				{
					goto __obf_state_2249_0;
				}
				goto IL_0050;
			__obf_state_2249_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetAgainstWinPriority[]>())
				{
					goto __obf_state_2249_4;
				}
				goto IL_0037;
			__obf_state_2249_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetAgainstWinPriority>)(new TS_SetAgainstWinPriorityFormatter()));
				goto IL_0050;
			__obf_state_2249_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0037:
				goto __obf_state_2249_1;
			IL_0050:
				goto __obf_state_2249_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetAgainstWinPriority? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetAgainstWinPriority? value)
		{
			int num = 49;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0161;
				case 25:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 27:
					value._name = text2;
					goto IL_06c5;
				case 5:
					value._tag = text;
					goto IL_026e;
				case 18:
					if (value == null)
					{
						goto IL_0262;
					}
					goto IL_0348;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0204;
				case 1:
					num = ((value != null) ? 37 : 11);
					break;
				case 44:
					value.nodeIndex = num2;
					return;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0204;
				case 9:
					num = ((value == null) ? 43 : 53);
					break;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0204;
				case 35:
					value._ID = iD;
					goto IL_07d1;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0204;
				case 3:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01e0;
				case 48:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01f8;
				case 52:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06c5;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0262;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_0204;
				case 45:
					value._grouptag = grouptag;
					goto IL_01f8;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0204;
				case 15:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02aa;
				case 28:
					value._grouptag = grouptag;
					goto IL_01e0;
				case 14:
					value.nodeIndex = num2;
					return;
				case 16:
					value._ID = iD;
					goto IL_01a2;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0204;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetAgainstWinPriority)), ((b2)), ((b)));
					return;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_06d1;
				case 8:
					value._name = text2;
					goto IL_084a;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0204;
				case 47:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01a2;
				case 53:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0348;
				case 23:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 26:
					value = new TS_SetAgainstWinPriority();
					num = ((!MemoryPackSerializer.release) ? 0 : 42);
					break;
				case 50:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 22);
					break;
				case 29:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 22:
					num = ((b <= b2) ? 1 : 34);
					break;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_02aa;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_0204;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_027a;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0204;
				case 51:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0116;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_0204;
				case 12:
					value._UID = uID;
					goto IL_06d1;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0204;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0116;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0204;
				case 31:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_07d1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 50;
					}
					else
					{
						num = 7;
					}
					break;
				case 46:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_088f;
				case 11:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_027a;
				case 7:
					value = null;
					return;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0204;
				case 17:
					value._tag = text;
					goto IL_088f;
				case 13:
					value._UID = uID;
					goto IL_0161;
				case 54:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_084a;
				case 4:
					{
						if (4 <= b)
						{
							num = 5;
							break;
						}
						goto IL_026e;
					}
					IL_088f:
					num = 31;
					break;
					IL_0204:
					num = 18;
					break;
					IL_01f8:
					num = 4;
					break;
					IL_0348:
					num = 23;
					break;
					IL_0116:
					num = 29;
					break;
					IL_027a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 55 : 21);
						break;
					}
					goto IL_0204;
					IL_01e0:
					num = 46;
					break;
					IL_0262:
					num = 26;
					break;
					IL_07d1:
					num = 51;
					break;
					IL_026e:
					num = 47;
					break;
					IL_06c5:
					num = 48;
					break;
					IL_084a:
					num = 3;
					break;
					IL_06d1:
					num = 54;
					break;
					IL_01a2:
					num = 15;
					break;
					IL_0161:
					num = 52;
					break;
					IL_02aa:
					num = 25;
					break;
				}
			}
		}
	}
}
