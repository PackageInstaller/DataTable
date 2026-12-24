namespace Cfg.Commoncondition
{
	public sealed class BoardStar : IMessage<BoardStar>, IMessage, IEquatable<BoardStar>, IDeepCloneable<BoardStar>, IBufferMessage
	{
		private static readonly MessageParser<BoardStar> _parser = new MessageParser<BoardStar>(() => new BoardStar());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<BoardStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BoardStar.Descriptor;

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
		public BoardStar()
		{
		}

		[DebuggerNonUserCode]
		public BoardStar(BoardStar other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BoardStar Clone()
		{
			return new BoardStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BoardStar)(this)).Equals((Cfg.Commoncondition.BoardStar)(other as BoardStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoardStar other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.BoardStar)(this)).Num == ((Cfg.Commoncondition.BoardStar)(other)).Num) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.BoardStar)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BoardStar)(this)).Num.GetHashCode()));
						goto IL_0042;
					}
					IL_0042:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((Cfg.Commoncondition.BoardStar)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BoardStar)(this)).Num));
					break;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BoardStar)(this)).Num))));
					goto IL_001e;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.BoardStar)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BoardStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1240_default;
			__obf_state_1240_2:
				((Cfg.Commoncondition.BoardStar)(this)).Num = (((Cfg.Commoncondition.BoardStar)(other)).Num);
				goto IL_0044;
			__obf_state_1240_default:
				if (((Cfg.Commoncondition.BoardStar)(other)).Num != 0)
				{
					goto __obf_state_1240_2;
				}
				goto IL_0044;
			__obf_state_1240_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1240_1;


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
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 0:
						((Cfg.Commoncondition.BoardStar)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
