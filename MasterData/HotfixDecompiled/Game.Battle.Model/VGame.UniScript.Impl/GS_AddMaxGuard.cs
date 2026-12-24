namespace VGame.UniScript.Impl
{
	[Name("增加耐力上限", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按当前耐力值的百分比增加目标角色的耐力上限，同时同步增加当前耐力。默认作用于Owner；可通过对象类型(全员/其他成员/1号位等)与是否敌方批量选择目标。若显式连接owner端口且对象类型保持默认(Character)，则以该Owner为唯一目标(兼容旧逻辑)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddMaxGuard : AGlobalScriptBase, IMemoryPackable<GS_AddMaxGuard>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddMaxGuardFormatter : MemoryPackFormatter<GS_AddMaxGuard>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxGuard value)
			{
				GS_AddMaxGuard.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxGuard value)
			{
				GS_AddMaxGuard.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public ValueInput<FP> percentAdd;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<cfg.script.EOwnerType> ownerType;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddMaxGuard()
		{
			GS_AddMaxGuard.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2068_default;
			__obf_state_2068_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxGuard[]>())
				{
					goto __obf_state_2068_4;
				}
				goto IL_0034;
			__obf_state_2068_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxGuard>())
				{
					goto __obf_state_2068_0;
				}
				goto IL_003c;
			__obf_state_2068_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2068_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxGuard[]>)(new ArrayFormatter<GS_AddMaxGuard>()));
				goto IL_0034;
			__obf_state_2068_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2068_5;
				}
				return;
			__obf_state_2068_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxGuard>)(new GS_AddMaxGuardFormatter()));
					goto IL_003c;
				}
			IL_0034:
				goto __obf_state_2068_2;
			IL_003c:
				goto __obf_state_2068_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxGuard? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxGuard? value)
		{
			int num = 36;
			byte b = default;
			int num3 = default;
			int num2 = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 7;
					break;
				case 35:
					value._grouptag = grouptag;
					goto IL_05cd;
				case 3:
					value._grouptag = grouptag;
					goto IL_0265;
				case 0:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05cd;
				case 47:
					if (value == null)
					{
						goto IL_05a9;
					}
					goto IL_084e;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0121;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_0121;
				case 51:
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
					goto IL_084e;
				case 10:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_085a;
				case 26:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0149;
				case 40:
					value.nodeIndex = num2;
					return;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0121;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0121;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0121;
				case 43:
					value._tag = text2;
					goto IL_085a;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0121;
				case 31:
					value.nodeIndex = num2;
					return;
				case 33:
					value._ID = iD;
					goto IL_0699;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_0121;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_04ff;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05a9;
				case 21:
					value._tag = text2;
					goto IL_01b0;
				case 15:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_06df;
				case 55:
					num = ((value == null) ? 23 : 41);
					break;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_01bc;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0121;
				case 7:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 13);
					break;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0121;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0121;
				case 28:
					value._UID = uID;
					goto IL_0149;
				case 13:
					num = ((value != null) ? 51 : 9);
					break;
				case 48:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 19:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0265;
				case 50:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04ff;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0121;
				case 54:
					value._ID = iD;
					goto IL_06df;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddMaxGuard)), ((b2)), ((b)));
					return;
				case 25:
					num = ((b > b2) ? 29 : 55);
					break;
				case 5:
					value = new GS_AddMaxGuard();
					num = (MemoryPackSerializer.release ? 26 : 22);
					break;
				case 20:
					value._UID = uID;
					goto IL_0626;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0121;
				case 2:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0699;
				case 1:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 53:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0797;
				case 37:
					value = null;
					return;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0121;
				case 34:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_01b0;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_05fd;
				case 27:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_05fd;
				case 44:
					value._name = text;
					goto IL_0722;
				case 8:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0722;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0626;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0121;
				case 52:
					value._name = text;
					goto IL_0797;
				case 41:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_01bc;
					}
					IL_04ff:
					num = 48;
					break;
					IL_0722:
					num = 0;
					break;
					IL_084e:
					num = 10;
					break;
					IL_05fd:
					num = 1;
					break;
					IL_0699:
					num = 27;
					break;
					IL_0797:
					num = 19;
					break;
					IL_05a9:
					num = 5;
					break;
					IL_0626:
					num = 8;
					break;
					IL_0265:
					num = 34;
					break;
					IL_0149:
					num = 53;
					break;
					IL_085a:
					num = 15;
					break;
					IL_01bc:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 49);
						break;
					}
					goto IL_0121;
					IL_05cd:
					num = 30;
					break;
					IL_0121:
					num = 47;
					break;
					IL_06df:
					num = 50;
					break;
					IL_01b0:
					num = 2;
					break;
				}
			}
		}
	}
}
