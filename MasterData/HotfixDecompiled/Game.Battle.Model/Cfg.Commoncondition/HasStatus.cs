namespace Cfg.Commoncondition
{
	public sealed class HasStatus : IMessage<HasStatus>, IMessage, IEquatable<HasStatus>, IDeepCloneable<HasStatus>, IBufferMessage
	{
		private static readonly MessageParser<HasStatus> _parser = new MessageParser<HasStatus>(() => new HasStatus());

		private UnknownFieldSet _unknownFields;

		public const int StatusIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_statusIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> statusIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<HasStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.HasStatus.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> StatusIdList => statusIdList_;

		[DebuggerNonUserCode]
		public HasStatus()
		{
		}

		[DebuggerNonUserCode]
		public HasStatus(HasStatus other)
			: this()
		{
			statusIdList_ = ((RepeatedField<int>)(other.statusIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public HasStatus Clone()
		{
			return new HasStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.HasStatus)(this)).Equals((Cfg.Commoncondition.HasStatus)(other as HasStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(HasStatus other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<int>)(statusIdList_)).Equals((RepeatedField<int>)(other.statusIdList_)) ? 4 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (statusIdList_.GetHashCode()));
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
				((RepeatedField<int>)(statusIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_statusIdList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<int>)(statusIdList_)).CalculateSize((FieldCodec<int>)(_repeated_statusIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_003c;
					}
					break;
				}
				break;
				IL_003c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(HasStatus other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(statusIdList_)).Add((IEnumerable<int>)(other.statusIdList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<int>)(statusIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_statusIdList_codec));
						break;
					case 3:
						if (num2 != (uint)(10))
						{
							num = 1;
							continue;
						}
						goto IL_009e;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 3;
								continue;
							}
							goto IL_009e;
						}
						IL_009e:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
