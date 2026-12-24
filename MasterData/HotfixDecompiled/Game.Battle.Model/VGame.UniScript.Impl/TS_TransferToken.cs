namespace VGame.UniScript.Impl
{
	[Name("转移Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把来源的指定Token转移给目标，转移数量0为全部，正数为至多指定数量。可选保留来源及播放飞行特效；同队转移不支持特效。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_TransferToken : ATargetScriptBase, IResourceMapping, IMemoryPackable<TS_TransferToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_TransferTokenFormatter : MemoryPackFormatter<TS_TransferToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TransferToken value)
			{
				TS_TransferToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_TransferToken value)
			{
				TS_TransferToken.Deserialize(ref reader, ref value);
			}
		}

		[Name("播放特效", 0)]
		[fsSerializeAs("playEffect")]
		[MemoryPackOrder(0)]
		public bool playEffect;

		[Name("特效配置", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("playEffect", 1)]
		[fsSerializeAs("flyEffect")]
		[MemoryPackOrder(1)]
		public FlyEffectParam flyEffect = new FlyEffectParam
		{
			count = (1),
			speed = (FP)(12),
			arcOffset = (FP)(5),
			arcHeight = ((FP)(6)) / ((FP)(5))
		};

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> tokenType;

		[NonSerialized]
		public ValueInput<ETokenTransferRole> victim;

		[NonSerialized]
		public ValueInput<ETokenTransferRole> beneficiary;

		[NonSerialized]
		public ValueInput<bool> keepSource;

		[NonSerialized]
		public ValueInput<int> transferCount;

		[NonSerialized]
		public FlowOutput output;

		[MemoryPackIgnore]
		[ResourceMapping(EResourceMappingType.Effect, 0)]
		public string FlyEffectResourceMappingPath
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!playEffect)
						{
							return string.Empty;
						}
						break;
					case 0:
						return flyEffect.path;
					}
					num = 0;
				}
			}
		}

		static TS_TransferToken()
		{
			TS_TransferToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2257_default;
			__obf_state_2257_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2257_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TransferToken[]>())
				{
					goto __obf_state_2257_3;
				}
				goto IL_0095;
			__obf_state_2257_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2257_0;
				}
				return;
			__obf_state_2257_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TransferToken>())
				{
					goto __obf_state_2257_2;
				}
				goto IL_00b1;
			__obf_state_2257_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TransferToken>)(new TS_TransferTokenFormatter()));
				goto IL_00b1;
			__obf_state_2257_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TransferToken[]>)(new ArrayFormatter<TS_TransferToken>()));
					goto IL_0095;
				}
			IL_00b1:
				goto __obf_state_2257_1;
			IL_0095:
				goto __obf_state_2257_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TransferToken? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.playEffect);
			writer.WritePackable(in value.flyEffect);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_TransferToken? value)
		{
			int num = 55;
			FlyEffectParam flyEffectParam = default;
			byte b = default;
			bool flag = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flyEffectParam);
					if (b != 8)
					{
						num = 28;
						break;
					}
					goto IL_02fd;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flyEffectParam);
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_02fd;
				case 48:
					value._name = text;
					goto IL_0313;
				case 36:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_09a4;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_019e;
				case 53:
					value._UID = uID;
					goto IL_0220;
				case 57:
					value.playEffect = flag;
					goto IL_09e6;
				case 31:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0915;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_02fd;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_02fd;
				case 46:
					value._grouptag = grouptag;
					goto IL_09fe;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_TransferToken)), ((b2)), ((b)));
					return;
				case 52:
					if (9 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 12:
					if (value != null)
					{
						goto IL_03b6;
					}
					goto IL_0b3a;
				case 50:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_05e5;
				case 18:
					value.nodeIndex = num2;
					return;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_064e;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_02fd;
				case 63:
					value._grouptag = grouptag;
					goto IL_0b46;
				case 11:
					value._ID = iD;
					goto IL_0b52;
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 5);
					break;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_09a4;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_02fd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 3;
					break;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_02fd;
				case 0:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_06db;
				case 15:
					value.flyEffect = flyEffectParam;
					goto IL_05e5;
				case 39:
					value.flyEffect = flyEffectParam;
					goto IL_0915;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_02fd;
				case 38:
					value._UID = uID;
					goto IL_064e;
				case 37:
					value = null;
					return;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_02fd;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.playEffect;
					flyEffectParam = value.flyEffect;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flyEffectParam);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03b6;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_02fd;
				case 30:
					num = ((value != null) ? 49 : 47);
					break;
				case 4:
					value._ID = iD;
					goto IL_06f3;
				case 61:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.playEffect = flag;
					value.flyEffect = flyEffectParam;
					value.nodeIndex = num2;
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 67;
						break;
					}
					goto IL_02fd;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					flyEffectParam = default;
					num2 = 0;
					goto IL_09db;
				case 7:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0b46;
				case 59:
					value._tag = text2;
					goto IL_026e;
				case 23:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_09fe;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_02fd;
				case 56:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_02fd;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.playEffect;
					flyEffectParam = value.flyEffect;
					num2 = value.nodeIndex;
					goto IL_09db;
				case 42:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0b52;
				case 5:
					num = ((b > b2) ? 29 : 62);
					break;
				case 62:
					num = ((value == null) ? 41 : 13);
					break;
				case 21:
					if (9 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 1:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06f3;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_02fd;
				case 66:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_09e6;
				case 10:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_068f;
				case 24:
					value.nodeIndex = num2;
					return;
				case 6:
					value = new TS_TransferToken();
					num = ((!MemoryPackSerializer.release) ? 58 : 51);
					break;
				case 51:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0220;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_02fd;
				case 20:
					value.playEffect = flag;
					goto IL_068f;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_02fd;
				case 9:
					value._tag = text2;
					goto IL_019e;
				case 40:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02e1;
				case 19:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0313;
				case 26:
					value._name = text;
					goto IL_02e1;
				case 54:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_026e;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					flyEffectParam = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<FlyEffectParam>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0b3a;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_02fd;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_02fd;
				case 22:
					{
						value._inputPortValues = inputPortValues;
						goto IL_06db;
					}
					IL_0220:
					num = 40;
					break;
					IL_09e6:
					num = 31;
					break;
					IL_02e1:
					num = 7;
					break;
					IL_02fd:
					num = 12;
					break;
					IL_019e:
					num = 1;
					break;
					IL_0b52:
					num = 36;
					break;
					IL_068f:
					num = 50;
					break;
					IL_0b46:
					num = 14;
					break;
					IL_064e:
					num = 19;
					break;
					IL_09a4:
					num = 10;
					break;
					IL_05e5:
					num = 52;
					break;
					IL_026e:
					num = 42;
					break;
					IL_03b6:
					num = 61;
					break;
					IL_09db:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 64);
						break;
					}
					goto IL_02fd;
					IL_0b3a:
					num = 6;
					break;
					IL_06f3:
					num = 0;
					break;
					IL_09fe:
					num = 54;
					break;
					IL_0313:
					num = 23;
					break;
					IL_06db:
					num = 66;
					break;
					IL_0915:
					num = 21;
					break;
				}
			}
		}
	}
}
