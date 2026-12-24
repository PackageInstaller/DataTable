namespace VGame.UniScript.Impl
{
	[Name("格挡前置逻辑", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillBlockPreLogic : AsyncNode, IMemoryPackable<GS_SkillBlockPreLogic>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillBlockPreLogicFormatter : MemoryPackFormatter<GS_SkillBlockPreLogic>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBlockPreLogic value)
			{
				GS_SkillBlockPreLogic.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillBlockPreLogic value)
			{
				GS_SkillBlockPreLogic.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> isBackHit;

		[NonSerialized]
		public ValueInput<int> attackType;

		[NonSerialized]
		public Unit bpListenUnit;

		[NonSerialized]
		public Unit bpAttacker;

		[NonSerialized]
		public int bpAttackType;

		[NonSerialized]
		public bool bpListening;

		static GS_SkillBlockPreLogic()
		{
			GS_SkillBlockPreLogic.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2157_default;
			__obf_state_2157_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBlockPreLogic>())
				{
					goto __obf_state_2157_4;
				}
				goto IL_003c;
			__obf_state_2157_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBlockPreLogic>)(new GS_SkillBlockPreLogicFormatter()));
				goto IL_003c;
			__obf_state_2157_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2157_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBlockPreLogic[]>)(new ArrayFormatter<GS_SkillBlockPreLogic>()));
				goto IL_0095;
			__obf_state_2157_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBlockPreLogic[]>())
				{
					goto __obf_state_2157_2;
				}
				goto IL_0095;
			__obf_state_2157_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2157_3;
					}
					return;
				}
			IL_003c:
				goto __obf_state_2157_1;
			IL_0095:
				goto __obf_state_2157_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBlockPreLogic? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillBlockPreLogic? value)
		{
			int num = 24;
			int num2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0376;
				case 29:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0201;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0376;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_0376;
				case 42:
					num = ((b <= b2) ? 39 : 15);
					break;
				case 46:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0376;
				case 40:
					value._name = text;
					goto IL_0352;
				case 6:
					value._UID = uID;
					goto IL_0201;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_0376;
				case 35:
					value._grouptag = grouptag;
					goto IL_072a;
				case 21:
					value._tag = text2;
					goto IL_02b1;
				case 0:
					value._ID = iD;
					goto IL_036a;
				case 2:
					value._UID = uID;
					goto IL_0752;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06db;
				case 49:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 47:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0352;
				case 53:
					value._grouptag = grouptag;
					goto IL_019f;
				case 7:
					value._name = text;
					goto IL_0241;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0376;
				case 17:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_072a;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0839;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_0376;
				case 13:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_036a;
				case 18:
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
					goto IL_08b4;
				case 5:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02b1;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0376;
				case 27:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0752;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0376;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 37;
					}
					else
					{
						num = 11;
					}
					break;
				case 9:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 31:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0798;
				case 52:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0839;
				case 1:
					value.nodeIndex = num2;
					return;
				case 12:
					num = ((value != null) ? 18 : 30);
					break;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0376;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0376;
				case 23:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0241;
				case 39:
					num = ((value != null) ? 16 : 52);
					break;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0376;
				case 11:
					value = null;
					return;
				case 4:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_056b;
				case 33:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_071e;
				case 20:
					value._tag = text2;
					goto IL_071e;
				case 54:
					if (value == null)
					{
						goto IL_06db;
					}
					goto IL_08b4;
				case 37:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 42);
					break;
				case 26:
					value._ID = iD;
					goto IL_0798;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0376;
				case 44:
					value = new GS_SkillBlockPreLogic();
					num = (MemoryPackSerializer.release ? 27 : 29);
					break;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillBlockPreLogic)), ((b2)), ((b)));
					return;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_056b;
				case 51:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0736;
				case 48:
					value.nodeIndex = num2;
					return;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0736;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0376;
				case 43:
					{
						if (3 <= b)
						{
							num = 53;
							break;
						}
						goto IL_019f;
					}
					IL_0736:
					num = 49;
					break;
					IL_0376:
					num = 54;
					break;
					IL_0241:
					num = 17;
					break;
					IL_071e:
					num = 31;
					break;
					IL_019f:
					num = 5;
					break;
					IL_056b:
					num = 9;
					break;
					IL_0201:
					num = 47;
					break;
					IL_06db:
					num = 44;
					break;
					IL_0752:
					num = 23;
					break;
					IL_0798:
					num = 4;
					break;
					IL_036a:
					num = 51;
					break;
					IL_02b1:
					num = 13;
					break;
					IL_072a:
					num = 33;
					break;
					IL_08b4:
					num = 46;
					break;
					IL_0352:
					num = 43;
					break;
					IL_0839:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 32);
						break;
					}
					goto IL_0376;
				}
			}
		}
	}
}
