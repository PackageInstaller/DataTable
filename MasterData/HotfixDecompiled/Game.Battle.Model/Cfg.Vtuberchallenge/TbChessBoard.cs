namespace Cfg.Vtuberchallenge
{
	public sealed class TbChessBoard : IMessage<TbChessBoard>, IMessage, IEquatable<TbChessBoard>, IDeepCloneable<TbChessBoard>, IBufferMessage
	{
		private static readonly MessageParser<TbChessBoard> _parser = new MessageParser<TbChessBoard>(() => new TbChessBoard());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CChessBoard> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Vtuberchallenge.CChessBoard>)(Cfg.Vtuberchallenge.CChessBoard.Parser));

		private readonly RepeatedField<CChessBoard> dataList_ = new RepeatedField<CChessBoard>();

		[DebuggerNonUserCode]
		public static MessageParser<TbChessBoard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.TbChessBoard.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CChessBoard> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbChessBoard()
		{
		}

		[DebuggerNonUserCode]
		public TbChessBoard(TbChessBoard other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbChessBoard Clone()
		{
			return new TbChessBoard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.TbChessBoard)(this)).Equals((Cfg.Vtuberchallenge.TbChessBoard)(other as TbChessBoard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbChessBoard other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 5);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(dataList_)).Equals((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(other.dataList_))) ? 2 : 4);
					break;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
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
					((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Vtuberchallenge.CChessBoard>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(dataList_)).CalculateSize((FieldCodec<Cfg.Vtuberchallenge.CChessBoard>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbChessBoard other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(dataList_)).Add((IEnumerable<Cfg.Vtuberchallenge.CChessBoard>)(other.dataList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Vtuberchallenge.CChessBoard>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Vtuberchallenge.CChessBoard>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
