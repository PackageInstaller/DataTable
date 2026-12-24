namespace Cfg.Assist
{
	public sealed class TbAssistItemExp : IMessage<TbAssistItemExp>, IMessage, IEquatable<TbAssistItemExp>, IDeepCloneable<TbAssistItemExp>, IBufferMessage
	{
		private static readonly MessageParser<TbAssistItemExp> _parser = new MessageParser<TbAssistItemExp>(() => new TbAssistItemExp());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAssistItemExp> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Assist.CAssistItemExp>)(Cfg.Assist.CAssistItemExp.Parser));

		private readonly RepeatedField<CAssistItemExp> dataList_ = new RepeatedField<CAssistItemExp>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAssistItemExp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.TbAssistItemExp.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAssistItemExp> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAssistItemExp()
		{
		}

		[DebuggerNonUserCode]
		public TbAssistItemExp(TbAssistItemExp other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Assist.CAssistItemExp>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAssistItemExp Clone()
		{
			return new TbAssistItemExp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.TbAssistItemExp)(this)).Equals((Cfg.Assist.TbAssistItemExp)(other as TbAssistItemExp));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAssistItemExp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<Cfg.Assist.CAssistItemExp>)(dataList_)).Equals((RepeatedField<Cfg.Assist.CAssistItemExp>)(other.dataList_))) ? 2 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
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
				((RepeatedField<Cfg.Assist.CAssistItemExp>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Assist.CAssistItemExp>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Assist.CAssistItemExp>)(dataList_)).CalculateSize((FieldCodec<Cfg.Assist.CAssistItemExp>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbAssistItemExp other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Assist.CAssistItemExp>)(dataList_)).Add((IEnumerable<Cfg.Assist.CAssistItemExp>)(other.dataList_));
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
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Assist.CAssistItemExp>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Assist.CAssistItemExp>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
