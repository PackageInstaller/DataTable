namespace VGame.Battle.Model
{
	[Name("监听爆点分数变化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_RoundScoreChange : EventNode, IMemoryPackable<TG_RoundScoreChange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_RoundScoreChangeFormatter : MemoryPackFormatter<TG_RoundScoreChange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_RoundScoreChange value)
			{
				TG_RoundScoreChange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_RoundScoreChange value)
			{
				TG_RoundScoreChange.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		public ValueInput<ETriggerTarget> target;

		public TeamEntity Team;

		public int oldSource;

		public int newSource;

		public int addSource;

		public int enemySource;

		static TG_RoundScoreChange()
		{
			TG_RoundScoreChange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2421_default;
			__obf_state_2421_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2421_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2421_0;
				}
				return;
			__obf_state_2421_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_RoundScoreChange>())
				{
					goto __obf_state_2421_4;
				}
				goto IL_0096;
			__obf_state_2421_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_RoundScoreChange[]>())
				{
					goto __obf_state_2421_2;
				}
				goto IL_00a1;
			__obf_state_2421_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_RoundScoreChange>)(new TG_RoundScoreChangeFormatter()));
				goto IL_0096;
			__obf_state_2421_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_RoundScoreChange[]>)(new ArrayFormatter<TG_RoundScoreChange>()));
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_2421_3;
			IL_0096:
				goto __obf_state_2421_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_RoundScoreChange? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_RoundScoreChange? value)
		{
			int num = 44;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0397;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0397;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_0397;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04d6;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_RoundScoreChange)), ((b2)), ((b)));
					return;
				case 17:
					value.nodeIndex = num2;
					return;
				case 45:
					value._grouptag = grouptag;
					goto IL_048a;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_01bf;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0397;
				case 0:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_04d6;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0397;
				case 25:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05d0;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0445;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0397;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_06ce;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_05d0;
				case 1:
					value = null;
					return;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_05f5;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_0397;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_0397;
				case 36:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_01bf;
				case 27:
					if (value == null)
					{
						goto IL_0445;
					}
					goto IL_05a8;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0397;
				case 14:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0397;
				case 46:
					value._UID = uID;
					goto IL_06ce;
				case 9:
					value._tag = text;
					goto IL_094e;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0397;
				case 19:
					num = ((b <= b2) ? 28 : 48);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0397;
				case 5:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0660;
				case 47:
					value._name = text2;
					goto IL_092a;
				case 33:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_011b;
				case 35:
					value._grouptag = grouptag;
					goto IL_07ae;
				case 39:
					value._UID = uID;
					goto IL_03a3;
				case 52:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 6:
					value._ID = iD;
					goto IL_011b;
				case 15:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_048a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 1;
					}
					break;
				case 16:
					value._tag = text;
					goto IL_05f5;
				case 22:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_03a3;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 19 : 50);
					break;
				case 53:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 38:
					value.nodeIndex = num2;
					return;
				case 30:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_094e;
				case 29:
					value = new TG_RoundScoreChange();
					num = ((!MemoryPackSerializer.release) ? 54 : 22);
					break;
				case 2:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_092a;
				case 21:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0285;
				case 8:
					value._name = text2;
					goto IL_0285;
				case 26:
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
					goto IL_05a8;
				case 34:
					value._ID = iD;
					goto IL_0660;
				case 50:
					num = ((value == null) ? 32 : 26);
					break;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0397;
				case 42:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_07ae;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0397;
				case 28:
					{
						num = ((value == null) ? 0 : 3);
						break;
					}
					IL_048a:
					num = 10;
					break;
					IL_0285:
					num = 15;
					break;
					IL_05f5:
					num = 5;
					break;
					IL_04d6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 41);
						break;
					}
					goto IL_0397;
					IL_06ce:
					num = 21;
					break;
					IL_0445:
					num = 29;
					break;
					IL_05d0:
					num = 52;
					break;
					IL_03a3:
					num = 2;
					break;
					IL_07ae:
					num = 30;
					break;
					IL_0397:
					num = 27;
					break;
					IL_011b:
					num = 36;
					break;
					IL_092a:
					num = 42;
					break;
					IL_0660:
					num = 25;
					break;
					IL_094e:
					num = 33;
					break;
					IL_01bf:
					num = 14;
					break;
					IL_05a8:
					num = 53;
					break;
				}
			}
		}
	}
}
