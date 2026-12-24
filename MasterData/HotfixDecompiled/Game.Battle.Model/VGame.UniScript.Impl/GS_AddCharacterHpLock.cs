namespace VGame.UniScript.Impl
{
	[Name("锁血", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner增加或移除锁血。角色锁血(默认)：生效期间Owner角色的抗压最多扣到剩配置值(数值或按最大抗压的百分比)，没有抗压时无效。队伍锁血(勾选队伍锁血)：生效期间Owner所在队伍的HP最多扣到剩配置值(数值或按最大队伍HP的百分比)，斩杀同样受限。若当前值已比配置值小，则锁到当前值不变，即取最小。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddCharacterHpLock : AGlobalScriptBase, IMemoryPackable<GS_AddCharacterHpLock>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddCharacterHpLockFormatter : MemoryPackFormatter<GS_AddCharacterHpLock>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddCharacterHpLock value)
			{
				GS_AddCharacterHpLock.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddCharacterHpLock value)
			{
				GS_AddCharacterHpLock.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public FlowOutput output;

		public int lastLockId;

		public Unit lastTarget;

		public TeamEntity lastTeam;

		public ValueInput<bool> add;

		public ValueInput<bool> isTeam;

		public ValueInput<bool> isPercent;

		public ValueInput<FP> value;

		static GS_AddCharacterHpLock()
		{
			GS_AddCharacterHpLock.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2064_default;
			__obf_state_2064_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddCharacterHpLock[]>())
				{
					goto __obf_state_2064_3;
				}
				goto IL_0095;
			__obf_state_2064_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2064_4;
				}
				return;
			__obf_state_2064_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddCharacterHpLock[]>)(new ArrayFormatter<GS_AddCharacterHpLock>()));
				goto IL_0095;
			__obf_state_2064_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddCharacterHpLock>)(new GS_AddCharacterHpLockFormatter()));
				goto IL_008a;
			__obf_state_2064_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddCharacterHpLock>())
				{
					goto __obf_state_2064_2;
				}
				goto IL_008a;
			__obf_state_2064_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_008a:
				goto __obf_state_2064_1;
			IL_0095:
				goto __obf_state_2064_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddCharacterHpLock? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddCharacterHpLock? value)
		{
			int num = 26;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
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
				case 39:
					value._tag = text2;
					goto IL_0362;
				case 20:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 29:
					value._grouptag = grouptag;
					goto IL_0809;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0135;
				case 6:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_088c;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0526;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0135;
				case 10:
					value._UID = uID;
					goto IL_05c5;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0135;
				case 50:
					value._UID = uID;
					goto IL_01bc;
				case 24:
					value.nodeIndex = num2;
					return;
				case 46:
					num = ((value == null) ? 12 : 37);
					break;
				case 16:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_084e;
				case 31:
					num = ((b > b2) ? 21 : 9);
					break;
				case 52:
					b2 = (byte)num3;
					num = ((b == b2) ? 46 : 31);
					break;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0135;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0135;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0135;
				case 1:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0362;
				case 45:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05e8;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_0135;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_0135;
				case 11:
					if (value == null)
					{
						goto IL_0209;
					}
					goto IL_0232;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0135;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_0135;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0135;
				case 47:
					value._ID = iD;
					goto IL_03a9;
				case 13:
					value = null;
					return;
				case 27:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03a9;
				case 30:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_04db;
				case 25:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0809;
				case 41:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_05ad;
				case 53:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_01bc;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_05ad;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_04db;
				case 37:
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
					goto IL_0232;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddCharacterHpLock)), ((b2)), ((b)));
					return;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0135;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 52;
					}
					else
					{
						num = 13;
					}
					break;
				case 18:
					value.nodeIndex = num2;
					return;
				case 9:
					num = ((value != null) ? 32 : 16);
					break;
				case 28:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_042e;
				case 4:
					value._name = text;
					goto IL_079e;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0209;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 49:
					value = new GS_AddCharacterHpLock();
					num = (MemoryPackSerializer.release ? 38 : 53);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0135;
				case 8:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_079e;
				case 3:
					value._tag = text2;
					goto IL_0526;
				case 54:
					value._name = text;
					goto IL_042e;
				case 35:
					value._grouptag = grouptag;
					goto IL_05e8;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0135;
				case 38:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_05c5;
				case 51:
					value._ID = iD;
					goto IL_088c;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_084e;
				case 5:
					{
						if (7 <= b)
						{
							num = 24;
							break;
						}
						return;
					}
					IL_05c5:
					num = 8;
					break;
					IL_0809:
					num = 1;
					break;
					IL_079e:
					num = 45;
					break;
					IL_042e:
					num = 25;
					break;
					IL_0526:
					num = 27;
					break;
					IL_084e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 48);
						break;
					}
					goto IL_0135;
					IL_0362:
					num = 6;
					break;
					IL_088c:
					num = 30;
					break;
					IL_05ad:
					num = 20;
					break;
					IL_0135:
					num = 11;
					break;
					IL_04db:
					num = 5;
					break;
					IL_03a9:
					num = 41;
					break;
					IL_0232:
					num = 36;
					break;
					IL_0209:
					num = 49;
					break;
					IL_01bc:
					num = 28;
					break;
					IL_05e8:
					num = 43;
					break;
				}
			}
		}
	}
}
