namespace Cfg.Commoncondition
{
	public sealed class BoardEquipCard : IMessage<BoardEquipCard>, IMessage, IEquatable<BoardEquipCard>, IDeepCloneable<BoardEquipCard>, IBufferMessage
	{
		private static readonly MessageParser<BoardEquipCard> _parser = new MessageParser<BoardEquipCard>(() => new BoardEquipCard());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int MinLevelFieldNumber = 2;

		private int minLevel_;

		public const int RarityFieldNumber = 3;

		private int rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<BoardEquipCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((-1712765078), (1712765111))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BoardEquipCard.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinLevel
		{
			get
			{
				return minLevel_;
			}
			set
			{
				minLevel_ = value;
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
		public BoardEquipCard()
		{
		}

		[DebuggerNonUserCode]
		public BoardEquipCard(BoardEquipCard other)
			: this()
		{
			num_ = other.num_;
			minLevel_ = other.minLevel_;
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BoardEquipCard Clone()
		{
			return new BoardEquipCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BoardEquipCard)(this)).Equals((Cfg.Commoncondition.BoardEquipCard)(other as BoardEquipCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoardEquipCard other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other == this) ? 1 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoncondition.BoardEquipCard)(this)).Num == ((Cfg.Commoncondition.BoardEquipCard)(other)).Num) ? 8 : 0);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity == ((Cfg.Commoncondition.BoardEquipCard)(other)).Rarity) ? 4 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel == ((Cfg.Commoncondition.BoardEquipCard)(other)).MinLevel) ? 2 : 6);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity.GetHashCode()));
					goto IL_0036;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.BoardEquipCard)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 5:
					num2 ^= ((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel.GetHashCode();
					goto IL_00eb;
				case 7:
					if (((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 6:
					if (((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00eb;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BoardEquipCard)(this)).Num.GetHashCode()));
					goto IL_008e;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_008e:
					num = 6;
					continue;
					IL_00eb:
					num = 7;
					continue;
					IL_0036:
					num = 1;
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
						goto __obf_state_1238_default;
			__obf_state_1238_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel));
				goto IL_00c2;
			__obf_state_1238_0:
				if (((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel != 0)
				{
					goto __obf_state_1238_6;
				}
				goto IL_00c2;
			__obf_state_1238_7:
				if (((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity != 0)
				{
					goto __obf_state_1238_5;
				}
				goto IL_008f;
			__obf_state_1238_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BoardEquipCard)(this)).Num));
				goto IL_0070;
			__obf_state_1238_default:
				if (((Cfg.Commoncondition.BoardEquipCard)(this)).Num != 0)
				{
					goto __obf_state_1238_4;
				}
				goto IL_0070;
			__obf_state_1238_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity));
				goto IL_008f;
			__obf_state_1238_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1238_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1238_2;
					}
					return;
				}
			IL_00c2:
				goto __obf_state_1238_7;
			IL_0070:
				goto __obf_state_1238_0;
			IL_008f:
				goto __obf_state_1238_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007a;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel));
					goto IL_010c;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BoardEquipCard)(this)).Num));
					goto IL_015d;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity))));
					goto IL_007a;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.BoardEquipCard)(this)).Num != 0)
						{
							num = 5;
							continue;
						}
						goto IL_015d;
					}
					IL_015d:
					num = 0;
					continue;
					IL_007a:
					num = 3;
					continue;
					IL_010c:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BoardEquipCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1239_default;
			__obf_state_1239_3:
				((Cfg.Commoncondition.BoardEquipCard)(this)).Num = (((Cfg.Commoncondition.BoardEquipCard)(other)).Num);
				goto IL_002f;
			__obf_state_1239_default:
				if (((Cfg.Commoncondition.BoardEquipCard)(other)).Num != 0)
				{
					goto __obf_state_1239_3;
				}
				goto IL_002f;
			__obf_state_1239_2:
				if (((Cfg.Commoncondition.BoardEquipCard)(other)).MinLevel != 0)
				{
					goto __obf_state_1239_4;
				}
				goto IL_00b7;
			__obf_state_1239_6:
				((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity = (((Cfg.Commoncondition.BoardEquipCard)(other)).Rarity);
				goto IL_00c3;
			__obf_state_1239_5:
				if (((Cfg.Commoncondition.BoardEquipCard)(other)).Rarity != 0)
				{
					goto __obf_state_1239_6;
				}
				goto IL_00c3;
			__obf_state_1239_4:
				((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel = (((Cfg.Commoncondition.BoardEquipCard)(other)).MinLevel);
				goto IL_00b7;
			__obf_state_1239_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_1239_2;
			IL_00c3:
				goto __obf_state_1239_0;
			IL_00b7:
				goto __obf_state_1239_5;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 7);
						continue;
					case 7:
						((Cfg.Commoncondition.BoardEquipCard)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)(24)) ? 2 : 0);
						continue;
					case 0:
						((Cfg.Commoncondition.BoardEquipCard)(this)).Rarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoncondition.BoardEquipCard)(this)).MinLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
