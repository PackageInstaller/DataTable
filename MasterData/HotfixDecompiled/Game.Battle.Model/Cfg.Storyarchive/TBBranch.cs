namespace Cfg.Storyarchive
{
	public sealed class TBBranch : IMessage<TBBranch>, IMessage, IEquatable<TBBranch>, IDeepCloneable<TBBranch>, IBufferMessage
	{
		private static readonly MessageParser<TBBranch> _parser = new MessageParser<TBBranch>(() => new TBBranch());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBranch> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Storyarchive.CBranch>)(Cfg.Storyarchive.CBranch.Parser));

		private readonly RepeatedField<CBranch> dataList_ = new RepeatedField<CBranch>();

		[DebuggerNonUserCode]
		public static MessageParser<TBBranch> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.TBBranch.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBranch> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBBranch()
		{
		}

		[DebuggerNonUserCode]
		public TBBranch(TBBranch other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Storyarchive.CBranch>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBBranch Clone()
		{
			return new TBBranch(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.TBBranch)(this)).Equals((Cfg.Storyarchive.TBBranch)(other as TBBranch));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBBranch other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 5:
					num = (((RepeatedField<Cfg.Storyarchive.CBranch>)(dataList_)).Equals((RepeatedField<Cfg.Storyarchive.CBranch>)(other.dataList_)) ? 1 : 3);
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<Cfg.Storyarchive.CBranch>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.CBranch>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Storyarchive.CBranch>)(dataList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.CBranch>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBBranch other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Storyarchive.CBranch>)(dataList_)).Add((IEnumerable<Cfg.Storyarchive.CBranch>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<Cfg.Storyarchive.CBranch>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.CBranch>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
