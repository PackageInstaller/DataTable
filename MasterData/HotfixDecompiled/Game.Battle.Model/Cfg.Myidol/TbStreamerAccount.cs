namespace Cfg.Myidol
{
	public sealed class TbStreamerAccount : IMessage<TbStreamerAccount>, IMessage, IEquatable<TbStreamerAccount>, IDeepCloneable<TbStreamerAccount>, IBufferMessage
	{
		private static readonly MessageParser<TbStreamerAccount> _parser = new MessageParser<TbStreamerAccount>(() => new TbStreamerAccount());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStreamerAccount> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CStreamerAccount>)(CStreamerAccount.Parser));

		private readonly RepeatedField<CStreamerAccount> dataList_ = new RepeatedField<CStreamerAccount>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStreamerAccount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbStreamerAccount.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStreamerAccount> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStreamerAccount()
		{
		}

		[DebuggerNonUserCode]
		public TbStreamerAccount(TbStreamerAccount other)
			: this()
		{
			dataList_ = ((RepeatedField<CStreamerAccount>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStreamerAccount Clone()
		{
			return new TbStreamerAccount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbStreamerAccount)(this)).Equals((TbStreamerAccount)(other as TbStreamerAccount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStreamerAccount other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 5);
					break;
				case 3:
					num = (((RepeatedField<CStreamerAccount>)(dataList_)).Equals((RepeatedField<CStreamerAccount>)(other.dataList_)) ? 1 : 4);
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				((RepeatedField<CStreamerAccount>)(dataList_)).WriteTo(ref output, (FieldCodec<CStreamerAccount>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CStreamerAccount>)(dataList_)).CalculateSize((FieldCodec<CStreamerAccount>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbStreamerAccount other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CStreamerAccount>)(dataList_)).Add((IEnumerable<CStreamerAccount>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((RepeatedField<CStreamerAccount>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CStreamerAccount>)(_repeated_dataList_codec));
						break;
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
