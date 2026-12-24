namespace Cfg.Passiveskill
{
	public sealed class TBFavourNumericSkill : IMessage<TBFavourNumericSkill>, IMessage, IEquatable<TBFavourNumericSkill>, IDeepCloneable<TBFavourNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBFavourNumericSkill> _parser = new MessageParser<TBFavourNumericSkill>(() => new TBFavourNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFavourNumericSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CFavourNumericSkill>)(CFavourNumericSkill.Parser));

		private readonly RepeatedField<CFavourNumericSkill> dataList_ = new RepeatedField<CFavourNumericSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBFavourNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBFavourNumericSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFavourNumericSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBFavourNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBFavourNumericSkill(TBFavourNumericSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<CFavourNumericSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBFavourNumericSkill Clone()
		{
			return new TBFavourNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBFavourNumericSkill)(this)).Equals((TBFavourNumericSkill)(other as TBFavourNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBFavourNumericSkill other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 1 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((!((RepeatedField<CFavourNumericSkill>)(dataList_)).Equals((RepeatedField<CFavourNumericSkill>)(other.dataList_))) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<CFavourNumericSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<CFavourNumericSkill>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CFavourNumericSkill>)(dataList_)).CalculateSize((FieldCodec<CFavourNumericSkill>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBFavourNumericSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CFavourNumericSkill>)(dataList_)).Add((IEnumerable<CFavourNumericSkill>)(other.dataList_));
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
							num = 0;
							continue;
						}
						return;
					case 3:
						((RepeatedField<CFavourNumericSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CFavourNumericSkill>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
