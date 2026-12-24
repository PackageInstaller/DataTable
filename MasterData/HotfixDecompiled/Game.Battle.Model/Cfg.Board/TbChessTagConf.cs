namespace Cfg.Board
{
	public sealed class TbChessTagConf : IMessage<TbChessTagConf>, IMessage, IEquatable<TbChessTagConf>, IDeepCloneable<TbChessTagConf>, IBufferMessage
	{
		private static readonly MessageParser<TbChessTagConf> _parser = new MessageParser<TbChessTagConf>(() => new TbChessTagConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CChessTagConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Board.CChessTagConf>)(Cfg.Board.CChessTagConf.Parser));

		private readonly RepeatedField<CChessTagConf> dataList_ = new RepeatedField<CChessTagConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbChessTagConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbChessTagConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CChessTagConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbChessTagConf()
		{
		}

		[DebuggerNonUserCode]
		public TbChessTagConf(TbChessTagConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CChessTagConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbChessTagConf Clone()
		{
			return new TbChessTagConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbChessTagConf)(this)).Equals((Cfg.Board.TbChessTagConf)(other as TbChessTagConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbChessTagConf other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Board.CChessTagConf>)(dataList_)).Equals((RepeatedField<Cfg.Board.CChessTagConf>)(other.dataList_)) ? 4 : 1);
					break;
				case 4:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Board.CChessTagConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChessTagConf>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Board.CChessTagConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CChessTagConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbChessTagConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CChessTagConf>)(dataList_)).Add((IEnumerable<Cfg.Board.CChessTagConf>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.Board.CChessTagConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChessTagConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
