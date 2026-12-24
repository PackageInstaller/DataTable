namespace Cfg.Board
{
	public sealed class TbMercenary : IMessage<TbMercenary>, IMessage, IEquatable<TbMercenary>, IDeepCloneable<TbMercenary>, IBufferMessage
	{
		private static readonly MessageParser<TbMercenary> _parser = new MessageParser<TbMercenary>(() => new TbMercenary());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMercenary> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Board.CMercenary>)(Cfg.Board.CMercenary.Parser));

		private readonly RepeatedField<CMercenary> dataList_ = new RepeatedField<CMercenary>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMercenary> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbMercenary.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMercenary> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMercenary()
		{
		}

		[DebuggerNonUserCode]
		public TbMercenary(TbMercenary other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CMercenary>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMercenary Clone()
		{
			return new TbMercenary(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbMercenary)(this)).Equals((Cfg.Board.TbMercenary)(other as TbMercenary));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMercenary other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 2 : 3);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Board.CMercenary>)(dataList_)).Equals((RepeatedField<Cfg.Board.CMercenary>)(other.dataList_))) ? 4 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<Cfg.Board.CMercenary>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CMercenary>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Board.CMercenary>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CMercenary>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbMercenary other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CMercenary>)(dataList_)).Add((IEnumerable<Cfg.Board.CMercenary>)(other.dataList_));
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
					case 1:
						((RepeatedField<Cfg.Board.CMercenary>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CMercenary>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
