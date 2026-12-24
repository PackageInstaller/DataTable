namespace Cfg.Myidol
{
	public sealed class TbStreamerLetterTag : IMessage<TbStreamerLetterTag>, IMessage, IEquatable<TbStreamerLetterTag>, IDeepCloneable<TbStreamerLetterTag>, IBufferMessage
	{
		private static readonly MessageParser<TbStreamerLetterTag> _parser = new MessageParser<TbStreamerLetterTag>(() => new TbStreamerLetterTag());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStreamerLetterTag> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Myidol.CStreamerLetterTag>)(Cfg.Myidol.CStreamerLetterTag.Parser));

		private readonly RepeatedField<CStreamerLetterTag> dataList_ = new RepeatedField<CStreamerLetterTag>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStreamerLetterTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.TbStreamerLetterTag.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStreamerLetterTag> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStreamerLetterTag()
		{
		}

		[DebuggerNonUserCode]
		public TbStreamerLetterTag(TbStreamerLetterTag other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStreamerLetterTag Clone()
		{
			return new TbStreamerLetterTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.TbStreamerLetterTag)(this)).Equals((Cfg.Myidol.TbStreamerLetterTag)(other as TbStreamerLetterTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStreamerLetterTag other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(dataList_)).Equals((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(other.dataList_)) ? 1 : 5);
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.CStreamerLetterTag>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 += ((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(dataList_)).CalculateSize((FieldCodec<Cfg.Myidol.CStreamerLetterTag>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0059;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0059:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbStreamerLetterTag other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(dataList_)).Add((IEnumerable<Cfg.Myidol.CStreamerLetterTag>)(other.dataList_));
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
						((RepeatedField<Cfg.Myidol.CStreamerLetterTag>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.CStreamerLetterTag>)(_repeated_dataList_codec));
						break;
					case 1:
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
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
