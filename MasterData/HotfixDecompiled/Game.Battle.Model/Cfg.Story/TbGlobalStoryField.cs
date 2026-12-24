namespace Cfg.Story
{
	public sealed class TbGlobalStoryField : IMessage<TbGlobalStoryField>, IMessage, IEquatable<TbGlobalStoryField>, IDeepCloneable<TbGlobalStoryField>, IBufferMessage
	{
		private static readonly MessageParser<TbGlobalStoryField> _parser = new MessageParser<TbGlobalStoryField>(() => new TbGlobalStoryField());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<GlobalStoryField> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Story.GlobalStoryField>)(Cfg.Story.GlobalStoryField.Parser));

		private readonly RepeatedField<GlobalStoryField> dataList_ = new RepeatedField<GlobalStoryField>();

		[DebuggerNonUserCode]
		public static MessageParser<TbGlobalStoryField> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.TbGlobalStoryField.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<GlobalStoryField> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbGlobalStoryField()
		{
		}

		[DebuggerNonUserCode]
		public TbGlobalStoryField(TbGlobalStoryField other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Story.GlobalStoryField>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbGlobalStoryField Clone()
		{
			return new TbGlobalStoryField(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.TbGlobalStoryField)(this)).Equals((Cfg.Story.TbGlobalStoryField)(other as TbGlobalStoryField));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbGlobalStoryField other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<Cfg.Story.GlobalStoryField>)(dataList_)).Equals((RepeatedField<Cfg.Story.GlobalStoryField>)(other.dataList_))) ? 0 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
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
					((RepeatedField<Cfg.Story.GlobalStoryField>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Story.GlobalStoryField>)(dataList_)).CalculateSize((FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbGlobalStoryField other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Story.GlobalStoryField>)(dataList_)).Add((IEnumerable<Cfg.Story.GlobalStoryField>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<Cfg.Story.GlobalStoryField>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
