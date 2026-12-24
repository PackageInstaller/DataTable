namespace VGame.Battle.Model
{
	[Name("监听命中后续", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听通用攻击段命中后续", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_AttackHitPost : EventNode, IMemoryPackable<TG_AttackHitPost>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_AttackHitPostFormatter : MemoryPackFormatter<TG_AttackHitPost>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_AttackHitPost value)
			{
				TG_AttackHitPost.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_AttackHitPost value)
			{
				TG_AttackHitPost.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		public Unit Attacker;

		public Unit Defender;

		public cfg.skill.EAttackResult AttackResult;

		static TG_AttackHitPost()
		{
			TG_AttackHitPost.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2418_default;
			__obf_state_2418_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2418_0;
				}
				return;
			__obf_state_2418_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_AttackHitPost>)(new TG_AttackHitPostFormatter()));
				goto IL_003f;
			__obf_state_2418_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_AttackHitPost>())
				{
					goto __obf_state_2418_5;
				}
				goto IL_003f;
			__obf_state_2418_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_AttackHitPost[]>)(new ArrayFormatter<TG_AttackHitPost>()));
				goto IL_008a;
			__obf_state_2418_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2418_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_AttackHitPost[]>())
					{
						goto __obf_state_2418_4;
					}
					goto IL_008a;
				}
			IL_003f:
				goto __obf_state_2418_2;
			IL_008a:
				goto __obf_state_2418_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_AttackHitPost? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_AttackHitPost? value)
		{
			int num = 1;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0839;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0272;
				case 15:
					value = null;
					return;
				case 39:
					value._grouptag = grouptag;
					goto IL_0839;
				case 30:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_042d;
				case 40:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_07f2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 38;
					}
					else
					{
						num = 15;
					}
					break;
				case 5:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_023a;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0272;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 14:
					num = ((b <= b2) ? 6 : 41);
					break;
				case 36:
					value.nodeIndex = num2;
					return;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0272;
				case 26:
					value._name = text;
					goto IL_07f2;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0767;
				case 49:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_016f;
				case 55:
					value._grouptag = grouptag;
					goto IL_076f;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0515;
				case 10:
					value._name = text;
					goto IL_07fe;
				case 46:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0816;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0272;
				case 18:
					if (value == null)
					{
						goto IL_0515;
					}
					goto IL_08d2;
				case 47:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 23:
					value._UID = uID;
					goto IL_016f;
				case 6:
					num = ((value != null) ? 12 : 52);
					break;
				case 50:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_07fe;
				case 31:
					value = new TG_AttackHitPost();
					num = ((!MemoryPackSerializer.release) ? 49 : 9);
					break;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_023a;
				case 32:
					value._UID = uID;
					goto IL_07a8;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0509;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_AttackHitPost)), ((b2)), ((b)));
					return;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0272;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0272;
				case 16:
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
					goto IL_08d2;
				case 37:
					value._ID = iD;
					goto IL_080a;
				case 19:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_061c;
				case 33:
					value._tag = text2;
					goto IL_0509;
				case 53:
					value.nodeIndex = num2;
					return;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0272;
				case 45:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_080a;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0272;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0272;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0272;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0272;
				case 11:
					num = ((value != null) ? 16 : 51);
					break;
				case 29:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 38:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 11);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0272;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0816;
				case 27:
					value._tag = text2;
					goto IL_061c;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0272;
				case 9:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_07a8;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0272;
				case 21:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_076f;
				case 13:
					value._ID = iD;
					goto IL_042d;
				case 52:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = ExprUtility.Multiply((-1691519837), (0));
						inputPortValues = null;
						num2 = 0;
						goto IL_0767;
					}
					IL_0515:
					num = 31;
					break;
					IL_076f:
					num = 28;
					break;
					IL_016f:
					num = 50;
					break;
					IL_0767:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 43);
						break;
					}
					goto IL_0272;
					IL_0272:
					num = 18;
					break;
					IL_061c:
					num = 45;
					break;
					IL_080a:
					num = 46;
					break;
					IL_07f2:
					num = 20;
					break;
					IL_0509:
					num = 30;
					break;
					IL_07a8:
					num = 40;
					break;
					IL_0839:
					num = 19;
					break;
					IL_023a:
					num = 47;
					break;
					IL_08d2:
					num = 8;
					break;
					IL_042d:
					num = 5;
					break;
					IL_0816:
					num = 29;
					break;
					IL_07fe:
					num = 21;
					break;
				}
			}
		}
	}
}
