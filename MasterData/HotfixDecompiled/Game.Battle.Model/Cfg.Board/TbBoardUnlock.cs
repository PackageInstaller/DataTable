namespace Cfg.Board
{
	public sealed class TbBoardUnlock : IMessage<TbBoardUnlock>, IMessage, IEquatable<TbBoardUnlock>, IDeepCloneable<TbBoardUnlock>, IBufferMessage
	{
		private static readonly MessageParser<TbBoardUnlock> _parser = new MessageParser<TbBoardUnlock>(() => new TbBoardUnlock());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBoardUnlock> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Board.CBoardUnlock>)(Cfg.Board.CBoardUnlock.Parser));

		private readonly RepeatedField<CBoardUnlock> dataList_ = new RepeatedField<CBoardUnlock>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBoardUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbBoardUnlock.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBoardUnlock> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBoardUnlock()
		{
		}

		[DebuggerNonUserCode]
		public TbBoardUnlock(TbBoardUnlock other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CBoardUnlock>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBoardUnlock Clone()
		{
			return new TbBoardUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbBoardUnlock)(this)).Equals((Cfg.Board.TbBoardUnlock)(other as TbBoardUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBoardUnlock other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Board.CBoardUnlock>)(dataList_)).Equals((RepeatedField<Cfg.Board.CBoardUnlock>)(other.dataList_)) ? 1 : 4);
					break;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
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
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_001e:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.Board.CBoardUnlock>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CBoardUnlock>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Board.CBoardUnlock>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CBoardUnlock>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBoardUnlock other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CBoardUnlock>)(dataList_)).Add((IEnumerable<Cfg.Board.CBoardUnlock>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<Cfg.Board.CBoardUnlock>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CBoardUnlock>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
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
