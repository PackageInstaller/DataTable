namespace VGame.UniScript.Impl
{
	[Name("角色登场后", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("在角色登场时触发：ignoreFirstRound开启则跳过第1回合开局的触发；每次己方/敌方换人后也会在攻击结算后各触发一次。触发时输出当前主战角色和其CharacterId。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnCharacterOnStage : AGlobalScriptBase, IMemoryPackable<GS_OnCharacterOnStage>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnCharacterOnStageFormatter : MemoryPackFormatter<GS_OnCharacterOnStage>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnCharacterOnStage value)
			{
				GS_OnCharacterOnStage.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnCharacterOnStage value)
			{
				GS_OnCharacterOnStage.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> ignoreFirstRound;

		[NonSerialized]
		public FlowOutput trigger;

		public Unit currentMain;

		public int characterId;

		public bool atkAfterResultActive;

		public bool defAfterResultActive;

		static GS_OnCharacterOnStage()
		{
			GS_OnCharacterOnStage.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnCharacterOnStage[]>)(new ArrayFormatter<GS_OnCharacterOnStage>()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnCharacterOnStage>)(new GS_OnCharacterOnStageFormatter()));
					goto IL_004c;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_OnCharacterOnStage>())
					{
						num = 1;
						continue;
					}
					goto IL_004c;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_OnCharacterOnStage[]>())
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_004c:
					num = 5;
					continue;
				}
				num = 4;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnCharacterOnStage? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnCharacterOnStage? value)
		{
			int num = 36;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					value._grouptag = grouptag;
					goto IL_0886;
				case 25:
					value.nodeIndex = num2;
					return;
				case 33:
					num = ((b > b2) ? 54 : 12);
					break;
				case 52:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_087a;
				case 39:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0247;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02c1;
				case 34:
					value._name = text;
					goto IL_08d5;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_059b;
				case 3:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0768;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_02c1;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_02c1;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnCharacterOnStage)), ((b2)), ((b)));
					return;
				case 7:
					value._name = text;
					goto IL_0838;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_02c1;
				case 13:
					value._ID = iD;
					goto IL_0247;
				case 12:
					num = ((value == null) ? 3 : 44);
					break;
				case 0:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_04da;
				case 50:
					if (value != null)
					{
						goto IL_015b;
					}
					goto IL_059b;
				case 32:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0886;
				case 21:
					value._grouptag = grouptag;
					goto IL_087a;
				case 14:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 4:
					value._tag = text2;
					goto IL_08bc;
				case 51:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_013f;
				case 48:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0838;
				case 23:
					value = new GS_OnCharacterOnStage();
					num = ((!MemoryPackSerializer.release) ? 40 : 51);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_02c1;
				case 53:
					value._UID = uID;
					goto IL_013f;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_02c1;
				case 20:
					value._ID = iD;
					goto IL_0892;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_02c1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_02c1;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_04da;
				case 1:
					value._UID = uID;
					goto IL_03ad;
				case 45:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 19:
					value = null;
					return;
				case 38:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_061c;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_02c1;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_061c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 27;
					}
					else
					{
						num = 19;
					}
					break;
				case 17:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_08d5;
				case 2:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08bc;
				case 11:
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
					goto IL_015b;
				case 18:
					num = ((value == null) ? 43 : 11);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_02c1;
				case 41:
					value.nodeIndex = num2;
					return;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0768;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02c1;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_02c1;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_02c1;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_03ad;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_02c1;
				case 9:
					value._tag = text2;
					goto IL_0133;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0133;
				case 27:
					b2 = (byte)num3;
					num = ((b == b2) ? 18 : 33);
					break;
				case 31:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0892;
				case 47:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.nodeIndex = num2;
						return;
					}
					IL_0133:
					num = 39;
					break;
					IL_015b:
					num = 47;
					break;
					IL_02c1:
					num = 50;
					break;
					IL_04da:
					num = 45;
					break;
					IL_0886:
					num = 35;
					break;
					IL_0247:
					num = 0;
					break;
					IL_0838:
					num = 32;
					break;
					IL_061c:
					num = 14;
					break;
					IL_03ad:
					num = 48;
					break;
					IL_0768:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 28);
						break;
					}
					goto IL_02c1;
					IL_0892:
					num = 38;
					break;
					IL_087a:
					num = 2;
					break;
					IL_059b:
					num = 23;
					break;
					IL_013f:
					num = 17;
					break;
					IL_08bc:
					num = 31;
					break;
					IL_08d5:
					num = 52;
					break;
				}
			}
		}
	}
}
