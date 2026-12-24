namespace Cfg.Cultivation
{
	public sealed class UnlockBoard : IMessage<UnlockBoard>, IMessage, IEquatable<UnlockBoard>, IDeepCloneable<UnlockBoard>, IBufferMessage
	{
		private static readonly MessageParser<UnlockBoard> _parser = new MessageParser<UnlockBoard>(() => new UnlockBoard());

		private UnknownFieldSet _unknownFields;

		public const int BoardIDFieldNumber = 1;

		private int boardID_;

		[DebuggerNonUserCode]
		public static MessageParser<UnlockBoard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.UnlockBoard.Descriptor;

		[DebuggerNonUserCode]
		public int BoardID
		{
			get
			{
				return boardID_;
			}
			set
			{
				boardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UnlockBoard()
		{
		}

		[DebuggerNonUserCode]
		public UnlockBoard(UnlockBoard other)
			: this()
		{
			boardID_ = other.boardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UnlockBoard Clone()
		{
			return new UnlockBoard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.UnlockBoard)(this)).Equals((Cfg.Cultivation.UnlockBoard)(other as UnlockBoard));
		}

		[DebuggerNonUserCode]
		public bool Equals(UnlockBoard other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.UnlockBoard)(this)).BoardID == ((Cfg.Cultivation.UnlockBoard)(other)).BoardID) ? 2 : 1);
					break;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Cultivation.UnlockBoard)(this)).BoardID.GetHashCode();
					goto IL_0056;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Cultivation.UnlockBoard)(this)).BoardID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0056;
					}
					IL_0056:
					num = 3;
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
						goto __obf_state_1034_default;
			__obf_state_1034_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1034_2;
				}
				return;
			__obf_state_1034_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.UnlockBoard)(this)).BoardID));
				goto IL_0030;
			__obf_state_1034_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1034_default:
				{
					if (((Cfg.Cultivation.UnlockBoard)(this)).BoardID != 0)
					{
						goto __obf_state_1034_0;
					}
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_1034_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Cultivation.UnlockBoard)(this)).BoardID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.UnlockBoard)(this)).BoardID));
					goto IL_0051;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0051:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UnlockBoard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1035_default;
			__obf_state_1035_default:
				if (((Cfg.Cultivation.UnlockBoard)(other)).BoardID != 0)
				{
					goto __obf_state_1035_2;
				}
				goto IL_0059;
			__obf_state_1035_2:
				((Cfg.Cultivation.UnlockBoard)(this)).BoardID = (((Cfg.Cultivation.UnlockBoard)(other)).BoardID);
				goto IL_0059;
			__obf_state_1035_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1035_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Cultivation.UnlockBoard)(this)).BoardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
