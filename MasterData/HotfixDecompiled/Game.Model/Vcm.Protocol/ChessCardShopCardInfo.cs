namespace Vcm.Protocol
{
	public sealed class ChessCardShopCardInfo : IMessage<ChessCardShopCardInfo>, IMessage, IEquatable<ChessCardShopCardInfo>, IDeepCloneable<ChessCardShopCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ChessCardShopCardInfo> _parser = new MessageParser<ChessCardShopCardInfo>(() => new ChessCardShopCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int PriceFieldNumber = 3;

		private int price_;

		public const int LevelFieldNumber = 4;

		private int level_;

		public const int RarityFieldNumber = 5;

		private int rarity_;

		public const int CardMockIdFieldNumber = 6;

		private int cardMockId_;

		public const int CardPoolIdFieldNumber = 7;

		private int cardPoolId_;

		public const int InstanceIdFieldNumber = 9;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardShopCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[113];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ChessCardShopCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Price
		{
			get
			{
				return price_;
			}
			set
			{
				price_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardMockId
		{
			get
			{
				return cardMockId_;
			}
			set
			{
				cardMockId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardPoolId
		{
			get
			{
				return cardPoolId_;
			}
			set
			{
				cardPoolId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardShopCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardShopCardInfo(ChessCardShopCardInfo other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			price_ = other.price_;
			level_ = other.level_;
			rarity_ = other.rarity_;
			cardMockId_ = other.cardMockId_;
			cardPoolId_ = other.cardPoolId_;
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardShopCardInfo Clone()
		{
			return new ChessCardShopCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ChessCardShopCardInfo)(this)).Equals((ChessCardShopCardInfo)(other as ChessCardShopCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardShopCardInfo other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 13:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 16:
					num = ((((ChessCardShopCardInfo)(this)).InstanceId != ((ChessCardShopCardInfo)(other)).InstanceId) ? 9 : 3);
					break;
				case 11:
					num = ((((ChessCardShopCardInfo)(this)).Level != ((ChessCardShopCardInfo)(other)).Level) ? 13 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 10 : 6);
					break;
				case 19:
					return (byte)(0) != 0;
				case 15:
					num = ((!(((ChessCardShopCardInfo)(this)).Name != ((ChessCardShopCardInfo)(other)).Name)) ? 7 : 19);
					break;
				case 0:
					num = ((((ChessCardShopCardInfo)(this)).CardMockId != ((ChessCardShopCardInfo)(other)).CardMockId) ? 4 : 17);
					break;
				case 17:
					num = ((((ChessCardShopCardInfo)(this)).CardPoolId == ((ChessCardShopCardInfo)(other)).CardPoolId) ? 16 : 2);
					break;
				case 7:
					num = ((((ChessCardShopCardInfo)(this)).Price != ((ChessCardShopCardInfo)(other)).Price) ? 14 : 11);
					break;
				case 6:
					num = ((((ChessCardShopCardInfo)(this)).Id != ((ChessCardShopCardInfo)(other)).Id) ? 18 : 15);
					break;
				case 14:
					return (byte)(0) != 0;
				case 8:
					num = ((((ChessCardShopCardInfo)(this)).Rarity != ((ChessCardShopCardInfo)(other)).Rarity) ? 12 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ChessCardShopCardInfo)(this)).InstanceId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a7;
				case 0:
					num2 ^= ((ChessCardShopCardInfo)(this)).Level.GetHashCode();
					goto IL_00ea;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ChessCardShopCardInfo)(this)).Price.GetHashCode()));
					goto IL_026d;
				case 17:
					if (((ChessCardShopCardInfo)(this)).Rarity != 0)
					{
						num = 1;
						continue;
					}
					goto IL_02ad;
				case 8:
					num2 ^= ((ChessCardShopCardInfo)(this)).InstanceId.GetHashCode();
					goto IL_00a7;
				case 3:
					num2 ^= ((ChessCardShopCardInfo)(this)).Id.GetHashCode();
					goto IL_0179;
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 12:
					if (((ChessCardShopCardInfo)(this)).Name.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_016e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ChessCardShopCardInfo)(this)).Rarity.GetHashCode()));
					goto IL_02ad;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ChessCardShopCardInfo)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0179;
				case 11:
					if (((ChessCardShopCardInfo)(this)).CardPoolId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0283;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ChessCardShopCardInfo)(this)).CardPoolId.GetHashCode()));
					goto IL_0283;
				case 14:
					num2 ^= ((ChessCardShopCardInfo)(this)).Name.GetHashCode();
					goto IL_016e;
				case 2:
					num2 ^= ((ChessCardShopCardInfo)(this)).CardMockId.GetHashCode();
					goto IL_0238;
				case 5:
					if (((ChessCardShopCardInfo)(this)).Price != 0)
					{
						num = 15;
						continue;
					}
					goto IL_026d;
				case 16:
					if (((ChessCardShopCardInfo)(this)).CardMockId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0238;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						if (((ChessCardShopCardInfo)(this)).Level != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00ea;
					}
					IL_00a7:
					num = 10;
					continue;
					IL_02ad:
					num = 16;
					continue;
					IL_0238:
					num = 11;
					continue;
					IL_026d:
					num = 4;
					continue;
					IL_0283:
					num = 7;
					continue;
					IL_00ea:
					num = 17;
					continue;
					IL_016e:
					num = 5;
					continue;
					IL_0179:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_225_default;
			__obf_state_225_1:
				if (((ChessCardShopCardInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_225_13;
				}
				goto IL_0082;
			__obf_state_225_17:
				if (((ChessCardShopCardInfo)(this)).CardPoolId != 0)
				{
					goto __obf_state_225_7;
				}
				goto IL_00ae;
			__obf_state_225_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_225_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).Rarity));
				goto IL_022c;
			__obf_state_225_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).Id));
				goto IL_0199;
			__obf_state_225_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).CardPoolId));
				goto IL_00ae;
			__obf_state_225_11:
				if (((ChessCardShopCardInfo)(this)).Level != 0)
				{
					goto __obf_state_225_8;
				}
				goto IL_0318;
			__obf_state_225_5:
				if (((ChessCardShopCardInfo)(this)).Price != 0)
				{
					goto __obf_state_225_15;
				}
				goto IL_030d;
			__obf_state_225_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).Level));
				goto IL_0318;
			__obf_state_225_9:
				if (((ChessCardShopCardInfo)(this)).CardMockId != 0)
				{
					goto __obf_state_225_2;
				}
				goto IL_027f;
			__obf_state_225_6:
				if (((ChessCardShopCardInfo)(this)).InstanceId != 0)
				{
					goto __obf_state_225_4;
				}
				goto IL_0183;
			__obf_state_225_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).CardMockId));
				goto IL_027f;
			__obf_state_225_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).InstanceId));
				goto IL_0183;
			__obf_state_225_default:
				if (((ChessCardShopCardInfo)(this)).Id != 0)
				{
					goto __obf_state_225_12;
				}
				goto IL_0199;
			__obf_state_225_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopCardInfo)(this)).Price));
				goto IL_030d;
			__obf_state_225_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ChessCardShopCardInfo)(this)).Name));
				goto IL_0082;
			__obf_state_225_0:
				if (_unknownFields != null)
				{
					goto __obf_state_225_3;
				}
				return;
			__obf_state_225_16:
				{
					if (((ChessCardShopCardInfo)(this)).Rarity != 0)
					{
						goto __obf_state_225_14;
					}
					goto IL_022c;
				}
			IL_022c:
				goto __obf_state_225_9;
			IL_0183:
				goto __obf_state_225_0;
			IL_0082:
				goto __obf_state_225_5;
			IL_027f:
				goto __obf_state_225_17;
			IL_00ae:
				goto __obf_state_225_6;
			IL_030d:
				goto __obf_state_225_11;
			IL_0318:
				goto __obf_state_225_16;
			IL_0199:
				goto __obf_state_225_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).Level))));
					goto IL_032f;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).CardPoolId));
					goto IL_029c;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).Rarity))));
					goto IL_0241;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ChessCardShopCardInfo)(this)).Name))));
					goto IL_0324;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).Id))))));
					goto IL_01ca;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).Price));
					goto IL_0118;
				case 9:
					if (((ChessCardShopCardInfo)(this)).Price != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0118;
				case 13:
					if (((ChessCardShopCardInfo)(this)).InstanceId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d0;
				case 16:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ChessCardShopCardInfo)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0324;
				case 5:
					if (((ChessCardShopCardInfo)(this)).Level != 0)
					{
						num = 12;
						continue;
					}
					goto IL_032f;
				case 7:
					if (((ChessCardShopCardInfo)(this)).CardPoolId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_029c;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).CardMockId))))));
					goto IL_010d;
				case 17:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopCardInfo)(this)).InstanceId));
					goto IL_00d0;
				default:
					num2 = 0;
					if (((ChessCardShopCardInfo)(this)).Id != 0)
					{
						num = 15;
						continue;
					}
					goto IL_01ca;
				case 11:
					if (((ChessCardShopCardInfo)(this)).CardMockId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010d;
				case 3:
					{
						if (((ChessCardShopCardInfo)(this)).Rarity != 0)
						{
							num = 14;
							continue;
						}
						goto IL_0241;
					}
					IL_01ca:
					num = 2;
					continue;
					IL_0324:
					num = 9;
					continue;
					IL_010d:
					num = 7;
					continue;
					IL_0241:
					num = 11;
					continue;
					IL_029c:
					num = 13;
					continue;
					IL_00d0:
					num = 17;
					continue;
					IL_032f:
					num = 3;
					continue;
					IL_0118:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardShopCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_226_default;
			__obf_state_226_13:
				if (((ChessCardShopCardInfo)(other)).InstanceId != 0)
				{
					goto __obf_state_226_2;
				}
				goto IL_012d;
			__obf_state_226_16:
				((ChessCardShopCardInfo)(this)).CardPoolId = (((ChessCardShopCardInfo)(other)).CardPoolId);
				goto IL_0212;
			__obf_state_226_5:
				if (((ChessCardShopCardInfo)(other)).CardMockId != 0)
				{
					goto __obf_state_226_14;
				}
				goto IL_0173;
			__obf_state_226_11:
				((ChessCardShopCardInfo)(this)).Id = (((ChessCardShopCardInfo)(other)).Id);
				goto IL_0199;
			__obf_state_226_1:
				if (((ChessCardShopCardInfo)(other)).Price != 0)
				{
					goto __obf_state_226_10;
				}
				goto IL_00f9;
			__obf_state_226_3:
				if (((ChessCardShopCardInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_226_12;
				}
				goto IL_024e;
			__obf_state_226_8:
				if (((ChessCardShopCardInfo)(other)).Rarity != 0)
				{
					goto __obf_state_226_7;
				}
				goto IL_00bd;
			__obf_state_226_12:
				((ChessCardShopCardInfo)(this)).Name = (string)(((ChessCardShopCardInfo)(other)).Name);
				goto IL_024e;
			__obf_state_226_7:
				((ChessCardShopCardInfo)(this)).Rarity = (((ChessCardShopCardInfo)(other)).Rarity);
				goto IL_00bd;
			__obf_state_226_10:
				((ChessCardShopCardInfo)(this)).Price = (((ChessCardShopCardInfo)(other)).Price);
				goto IL_00f9;
			__obf_state_226_14:
				((ChessCardShopCardInfo)(this)).CardMockId = (((ChessCardShopCardInfo)(other)).CardMockId);
				goto IL_0173;
			__obf_state_226_4:
				((ChessCardShopCardInfo)(this)).Level = (((ChessCardShopCardInfo)(other)).Level);
				goto IL_008a;
			__obf_state_226_9:
				if (((ChessCardShopCardInfo)(other)).Level != 0)
				{
					goto __obf_state_226_4;
				}
				goto IL_008a;
			__obf_state_226_2:
				((ChessCardShopCardInfo)(this)).InstanceId = (((ChessCardShopCardInfo)(other)).InstanceId);
				goto IL_012d;
			__obf_state_226_default:
				if (((ChessCardShopCardInfo)(other)).Id != 0)
				{
					goto __obf_state_226_11;
				}
				goto IL_0199;
			__obf_state_226_0:
				if (((ChessCardShopCardInfo)(other)).CardPoolId != 0)
				{
					goto __obf_state_226_16;
				}
				goto IL_0212;
			__obf_state_226_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012d:
				goto __obf_state_226_6;
			IL_0173:
				goto __obf_state_226_0;
			IL_008a:
				goto __obf_state_226_8;
			IL_00bd:
				goto __obf_state_226_5;
			IL_0212:
				goto __obf_state_226_13;
			IL_024e:
				goto __obf_state_226_1;
			IL_00f9:
				goto __obf_state_226_9;
			IL_0199:
				goto __obf_state_226_3;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 18:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_02e1;
						}
						num = 5;
						continue;
					case 0:
						((ChessCardShopCardInfo)(this)).CardPoolId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)72)
						{
							goto IL_02e1;
						}
						num = 11;
						continue;
					case 20:
						((ChessCardShopCardInfo)(this)).Price = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((ChessCardShopCardInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((ChessCardShopCardInfo)(this)).Rarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)32) ? 16 : 17);
						continue;
					case 5:
						((ChessCardShopCardInfo)(this)).CardMockId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((ChessCardShopCardInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 12 : 20);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 19;
							continue;
						}
						return;
					case 1:
						if (num2 == (uint)18)
						{
							num = 10;
							continue;
						}
						goto IL_02e1;
					case 3:
						((ChessCardShopCardInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 > (uint)18) ? 6 : 9);
						continue;
					case 7:
						num = ((num2 == (uint)(40)) ? 13 : 18);
						continue;
					case 8:
						num = ((num2 != (uint)56) ? 15 : 0);
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 16:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 7 : 8);
						continue;
					case 11:
						((ChessCardShopCardInfo)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						{
							if (num2 != (uint)32)
							{
								goto IL_02e1;
							}
							num = 14;
							continue;
						}
						IL_02e1:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
