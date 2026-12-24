namespace Cfg.Story
{
	public sealed class TbStoryLogic : IMessage<TbStoryLogic>, IMessage, IEquatable<TbStoryLogic>, IDeepCloneable<TbStoryLogic>, IBufferMessage
	{
		private static readonly MessageParser<TbStoryLogic> _parser = new MessageParser<TbStoryLogic>(() => new TbStoryLogic());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTbStoryLogic> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Story.CTbStoryLogic>)(Cfg.Story.CTbStoryLogic.Parser));

		private readonly RepeatedField<CTbStoryLogic> dataList_ = new RepeatedField<CTbStoryLogic>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStoryLogic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.TbStoryLogic.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTbStoryLogic> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStoryLogic()
		{
		}

		[DebuggerNonUserCode]
		public TbStoryLogic(TbStoryLogic other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Story.CTbStoryLogic>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStoryLogic Clone()
		{
			return new TbStoryLogic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.TbStoryLogic)(this)).Equals((Cfg.Story.TbStoryLogic)(other as TbStoryLogic));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStoryLogic other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (((RepeatedField<Cfg.Story.CTbStoryLogic>)(dataList_)).Equals((RepeatedField<Cfg.Story.CTbStoryLogic>)(other.dataList_)) ? 0 : 3);
					break;
				case 3:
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<Cfg.Story.CTbStoryLogic>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Story.CTbStoryLogic>)(dataList_)).CalculateSize((FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbStoryLogic other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Story.CTbStoryLogic>)(dataList_)).Add((IEnumerable<Cfg.Story.CTbStoryLogic>)(other.dataList_));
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
						((RepeatedField<Cfg.Story.CTbStoryLogic>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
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
					}
					break;
				}
			}
		}
	}
}
