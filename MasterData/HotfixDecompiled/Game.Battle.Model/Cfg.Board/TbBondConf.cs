namespace Cfg.Board
{
	public sealed class TbBondConf : IMessage<TbBondConf>, IMessage, IEquatable<TbBondConf>, IDeepCloneable<TbBondConf>, IBufferMessage
	{
		private static readonly MessageParser<TbBondConf> _parser = new MessageParser<TbBondConf>(() => new TbBondConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBondConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Board.CBondConf>)(Cfg.Board.CBondConf.Parser));

		private readonly RepeatedField<CBondConf> dataList_ = new RepeatedField<CBondConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBondConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbBondConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBondConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBondConf()
		{
		}

		[DebuggerNonUserCode]
		public TbBondConf(TbBondConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CBondConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBondConf Clone()
		{
			return new TbBondConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbBondConf)(this)).Equals((Cfg.Board.TbBondConf)(other as TbBondConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBondConf other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Board.CBondConf>)(dataList_)).Equals((RepeatedField<Cfg.Board.CBondConf>)(other.dataList_)) ? 2 : 4);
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<Cfg.Board.CBondConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CBondConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Board.CBondConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CBondConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBondConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CBondConf>)(dataList_)).Add((IEnumerable<Cfg.Board.CBondConf>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<Cfg.Board.CBondConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CBondConf>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
