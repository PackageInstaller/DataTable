namespace VGame.UniScript.Impl
{
	[Name("对方可被Counter", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断敌方主角当前能否被Counter反击：援助阶段直接走False，否则看敌方是否处于CanCounter状态；命中走True，否则走False。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_EnemyCanBeCounter : AGlobalScriptBase, IMemoryPackable<GS_EnemyCanBeCounter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_EnemyCanBeCounterFormatter : MemoryPackFormatter<GS_EnemyCanBeCounter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnemyCanBeCounter value)
			{
				GS_EnemyCanBeCounter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_EnemyCanBeCounter value)
			{
				GS_EnemyCanBeCounter.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		public bool isSupport;

		public bool atkEndActive;

		static GS_EnemyCanBeCounter()
		{
			GS_EnemyCanBeCounter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2096_default;
			__obf_state_2096_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2096_2;
				}
				return;
			__obf_state_2096_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_EnemyCanBeCounter[]>())
				{
					goto __obf_state_2096_1;
				}
				goto IL_00ac;
			__obf_state_2096_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnemyCanBeCounter[]>)(new ArrayFormatter<GS_EnemyCanBeCounter>()));
				goto IL_00ac;
			__obf_state_2096_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2096_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_EnemyCanBeCounter>())
				{
					goto __obf_state_2096_4;
				}
				goto IL_00a1;
			__obf_state_2096_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnemyCanBeCounter>)(new GS_EnemyCanBeCounterFormatter()));
					goto IL_00a1;
				}
			IL_00ac:
				goto __obf_state_2096_3;
			IL_00a1:
				goto __obf_state_2096_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnemyCanBeCounter? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_EnemyCanBeCounter? value)
		{
			int num = 52;
			string text = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 51:
					value._tag = text;
					goto IL_05c2;
				case 3:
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
					goto IL_0197;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_01a3;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0945;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0945;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_08b6;
				case 9:
					value.nodeIndex = num2;
					return;
				case 10:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_06b8;
				case 14:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0764;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0945;
				case 23:
					value._UID = uID;
					goto IL_06b8;
				case 31:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 19);
					break;
				case 24:
					value = new GS_EnemyCanBeCounter();
					num = ((!MemoryPackSerializer.release) ? 10 : 53);
					break;
				case 54:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_029f;
				case 30:
					value._grouptag = grouptag;
					goto IL_07b4;
				case 5:
					if (value != null)
					{
						goto IL_0197;
					}
					goto IL_0383;
				case 38:
					value._ID = iD;
					goto IL_0512;
				case 17:
					value.nodeIndex = num2;
					return;
				case 12:
					num = ((value == null) ? 22 : 3);
					break;
				case 35:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0512;
				case 33:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_07b4;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_01a3;
				case 39:
					value._name = text2;
					goto IL_0498;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_092d;
				case 48:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_05c2;
				case 2:
					value._tag = text;
					goto IL_029f;
				case 15:
					num = ((value == null) ? 50 : 6);
					break;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0945;
				case 46:
					value._ID = iD;
					goto IL_02bb;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 31;
					break;
				case 4:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0498;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_EnemyCanBeCounter)), ((b2)), ((b)));
					return;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0945;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_0945;
				case 44:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_07fa;
				case 47:
					value._grouptag = grouptag;
					goto IL_0914;
				case 7:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0914;
				case 11:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_0945;
				case 37:
					value = null;
					return;
				case 36:
					value._name = text2;
					goto IL_07fa;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0945;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0945;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0945;
				case 13:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0945;
				case 27:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_092d;
				case 19:
					num = ((b > b2) ? 0 : 15);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0945;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0383;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0945;
				case 45:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02bb;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0764;
				case 42:
					value._UID = uID;
					goto IL_08b6;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_0945;
				case 18:
					{
						if (7 <= b)
						{
							num = 17;
							break;
						}
						return;
					}
					IL_0945:
					num = 5;
					break;
					IL_08b6:
					num = 44;
					break;
					IL_0512:
					num = 27;
					break;
					IL_0383:
					num = 24;
					break;
					IL_07b4:
					num = 48;
					break;
					IL_029f:
					num = 35;
					break;
					IL_0914:
					num = 54;
					break;
					IL_07fa:
					num = 33;
					break;
					IL_01a3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 8);
						break;
					}
					goto IL_0945;
					IL_0197:
					num = 11;
					break;
					IL_02bb:
					num = 14;
					break;
					IL_0764:
					num = 18;
					break;
					IL_05c2:
					num = 45;
					break;
					IL_06b8:
					num = 4;
					break;
					IL_092d:
					num = 13;
					break;
					IL_0498:
					num = 7;
					break;
				}
			}
		}
	}
}
