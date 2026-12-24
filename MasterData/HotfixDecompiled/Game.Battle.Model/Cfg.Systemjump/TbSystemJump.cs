namespace Cfg.Systemjump
{
	public sealed class TbSystemJump : IMessage<TbSystemJump>, IMessage, IEquatable<TbSystemJump>, IDeepCloneable<TbSystemJump>, IBufferMessage
	{
		private static readonly MessageParser<TbSystemJump> _parser = new MessageParser<TbSystemJump>(() => new TbSystemJump());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSystemJumpConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Systemjump.CSystemJumpConf>)(Cfg.Systemjump.CSystemJumpConf.Parser));

		private readonly RepeatedField<CSystemJumpConf> dataList_ = new RepeatedField<CSystemJumpConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSystemJump> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemjumpReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Systemjump.TbSystemJump.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSystemJumpConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSystemJump()
		{
		}

		[DebuggerNonUserCode]
		public TbSystemJump(TbSystemJump other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSystemJump Clone()
		{
			return new TbSystemJump(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Systemjump.TbSystemJump)(this)).Equals((Cfg.Systemjump.TbSystemJump)(other as TbSystemJump));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSystemJump other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 1 : 4);
					break;
				case 1:
					num = (((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(dataList_)).Equals((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(other.dataList_)) ? 5 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Systemjump.CSystemJumpConf>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Systemjump.CSystemJumpConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSystemJump other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(dataList_)).Add((IEnumerable<Cfg.Systemjump.CSystemJumpConf>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 2:
						((RepeatedField<Cfg.Systemjump.CSystemJumpConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Systemjump.CSystemJumpConf>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
