namespace VGame.UniScript.Impl
{
	[Name("策略卡特效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/策略卡")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按success开关播放策略卡的成功或失败特效：成功时挂点1+材质2各播一段成功特效，失败时挂点1+材质2各播一段失败特效；owner不传则默认取Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TacticEffect : AGlobalScriptBase, IMemoryPackable<GS_TacticEffect>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TacticEffectFormatter : MemoryPackFormatter<GS_TacticEffect>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticEffect value)
			{
				GS_TacticEffect.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TacticEffect value)
			{
				GS_TacticEffect.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> success;

		[NonSerialized]
		public ValueInput<IUniAgent> owner;

		[NonSerialized]
		public FlowOutput output;

		static GS_TacticEffect()
		{
			GS_TacticEffect.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2171_default;
			__obf_state_2171_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticEffect>)(new GS_TacticEffectFormatter()));
				goto IL_0098;
			__obf_state_2171_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TacticEffect[]>)(new ArrayFormatter<GS_TacticEffect>()));
				goto IL_008d;
			__obf_state_2171_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2171_0;
				}
				return;
			__obf_state_2171_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2171_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticEffect[]>())
				{
					goto __obf_state_2171_3;
				}
				goto IL_008d;
			__obf_state_2171_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_TacticEffect>())
					{
						goto __obf_state_2171_1;
					}
					goto IL_0098;
				}
			IL_008d:
				goto __obf_state_2171_2;
			IL_0098:
				goto __obf_state_2171_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TacticEffect? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TacticEffect? value)
		{
			int num = 17;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					value._grouptag = grouptag;
					goto IL_02a8;
				case 7:
					if (value == null)
					{
						goto IL_0146;
					}
					goto IL_02b4;
				case 27:
					num = ((value == null) ? 48 : 21);
					break;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_04d8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 22;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 54;
					break;
				case 48:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_0448;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_04d8;
				case 26:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0627;
				case 19:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_08b7;
				case 44:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0377;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0725;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_04d8;
				case 42:
					value._UID = uID;
					goto IL_01f5;
				case 37:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0401;
				case 41:
					value._tag = text;
					goto IL_043c;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_04d8;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_04d8;
				case 53:
					value._name = text2;
					goto IL_0377;
				case 1:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_00fd;
				case 13:
					value._tag = text;
					goto IL_032e;
				case 33:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_01f5;
				case 22:
					value = null;
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_04d8;
				case 24:
					value._ID = iD;
					goto IL_05d0;
				case 39:
					value._UID = uID;
					goto IL_0766;
				case 20:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_043c;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_04d8;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_04d8;
				case 9:
					value._name = text2;
					goto IL_0401;
				case 28:
					value.nodeIndex = num3;
					return;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0627;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0146;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_04d8;
				case 43:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 18:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_032e;
				case 23:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0725;
				case 8:
					value._ID = iD;
					goto IL_08b7;
				case 14:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 10:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02b4;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_04d8;
				case 15:
					value.nodeIndex = num3;
					return;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TacticEffect)), ((b2)), ((b)));
					return;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0766;
				case 52:
					value = new GS_TacticEffect();
					num = ((!MemoryPackSerializer.release) ? 33 : 12);
					break;
				case 40:
					num = ((b > b2) ? 25 : 27);
					break;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_04d8;
				case 54:
					b2 = (byte)num2;
					num = ((b == b2) ? 11 : 40);
					break;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0448;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_04d8;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 47;
						break;
					}
					goto IL_04d8;
				case 6:
					value._grouptag = grouptag;
					goto IL_00fd;
				case 49:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02a8;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_04d8;
				case 51:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_05d0;
				case 11:
					{
						num = ((value != null) ? 55 : 38);
						break;
					}
					IL_043c:
					num = 19;
					break;
					IL_0401:
					num = 49;
					break;
					IL_01f5:
					num = 44;
					break;
					IL_0725:
					num = 10;
					break;
					IL_0377:
					num = 1;
					break;
					IL_08b7:
					num = 26;
					break;
					IL_02b4:
					num = 14;
					break;
					IL_0627:
					num = 43;
					break;
					IL_02a8:
					num = 20;
					break;
					IL_0766:
					num = 37;
					break;
					IL_05d0:
					num = 23;
					break;
					IL_0448:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 29 : 50);
						break;
					}
					goto IL_04d8;
					IL_032e:
					num = 51;
					break;
					IL_0146:
					num = 52;
					break;
					IL_00fd:
					num = 18;
					break;
					IL_04d8:
					num = 7;
					break;
				}
			}
		}
	}
}
