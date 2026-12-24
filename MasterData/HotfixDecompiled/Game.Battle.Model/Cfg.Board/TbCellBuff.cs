namespace Cfg.Board
{
	public sealed class TbCellBuff : IMessage<TbCellBuff>, IMessage, IEquatable<TbCellBuff>, IDeepCloneable<TbCellBuff>, IBufferMessage
	{
		private static readonly MessageParser<TbCellBuff> _parser = new MessageParser<TbCellBuff>(() => new TbCellBuff());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCellBuff> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Board.CCellBuff>)(Cfg.Board.CCellBuff.Parser));

		private readonly RepeatedField<CCellBuff> dataList_ = new RepeatedField<CCellBuff>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCellBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbCellBuff.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCellBuff> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCellBuff()
		{
		}

		[DebuggerNonUserCode]
		public TbCellBuff(TbCellBuff other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CCellBuff>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCellBuff Clone()
		{
			return new TbCellBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbCellBuff)(this)).Equals((Cfg.Board.TbCellBuff)(other as TbCellBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCellBuff other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Board.CCellBuff>)(dataList_)).Equals((RepeatedField<Cfg.Board.CCellBuff>)(other.dataList_)) ? 1 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 3 : 5);
					break;
				case 1:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0064:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.Board.CCellBuff>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CCellBuff>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
					num2 += ((RepeatedField<Cfg.Board.CCellBuff>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CCellBuff>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCellBuff other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CCellBuff>)(dataList_)).Add((IEnumerable<Cfg.Board.CCellBuff>)(other.dataList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<Cfg.Board.CCellBuff>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CCellBuff>)(_repeated_dataList_codec));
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
