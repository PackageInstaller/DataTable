namespace Cfg.Storyarchive
{
	public sealed class TBBasic : IMessage<TBBasic>, IMessage, IEquatable<TBBasic>, IDeepCloneable<TBBasic>, IBufferMessage
	{
		private static readonly MessageParser<TBBasic> _parser = new MessageParser<TBBasic>(() => new TBBasic());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBasic> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Storyarchive.CBasic>)(Cfg.Storyarchive.CBasic.Parser));

		private readonly RepeatedField<CBasic> dataList_ = new RepeatedField<CBasic>();

		[DebuggerNonUserCode]
		public static MessageParser<TBBasic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.TBBasic.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBasic> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBBasic()
		{
		}

		[DebuggerNonUserCode]
		public TBBasic(TBBasic other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Storyarchive.CBasic>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBBasic Clone()
		{
			return new TBBasic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.TBBasic)(this)).Equals((Cfg.Storyarchive.TBBasic)(other as TBBasic));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBBasic other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = (((RepeatedField<Cfg.Storyarchive.CBasic>)(dataList_)).Equals((RepeatedField<Cfg.Storyarchive.CBasic>)(other.dataList_)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<Cfg.Storyarchive.CBasic>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.CBasic>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Storyarchive.CBasic>)(dataList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.CBasic>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBBasic other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Storyarchive.CBasic>)(dataList_)).Add((IEnumerable<Cfg.Storyarchive.CBasic>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.Storyarchive.CBasic>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.CBasic>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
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
