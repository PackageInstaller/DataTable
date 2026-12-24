namespace Cfg.Commoncondition
{
	public sealed class TargetPosition : IMessage<TargetPosition>, IMessage, IEquatable<TargetPosition>, IDeepCloneable<TargetPosition>, IBufferMessage
	{
		private static readonly MessageParser<TargetPosition> _parser = new MessageParser<TargetPosition>(() => new TargetPosition());

		private UnknownFieldSet _unknownFields;

		public const int PositionIDFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_positionID_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> positionID_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<TargetPosition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TargetPosition.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> PositionID => positionID_;

		[DebuggerNonUserCode]
		public TargetPosition()
		{
		}

		[DebuggerNonUserCode]
		public TargetPosition(TargetPosition other)
			: this()
		{
			positionID_ = ((RepeatedField<int>)(other.positionID_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TargetPosition Clone()
		{
			return new TargetPosition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TargetPosition)(this)).Equals((Cfg.Commoncondition.TargetPosition)(other as TargetPosition));
		}

		[DebuggerNonUserCode]
		public bool Equals(TargetPosition other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<int>)(positionID_)).Equals((RepeatedField<int>)(other.positionID_)) ? 0 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 2);
					break;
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
					num2 = ExprUtility.Xor((num2), (positionID_.GetHashCode()));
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
				((RepeatedField<int>)(positionID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_positionID_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<int>)(positionID_)).CalculateSize((FieldCodec<int>)(_repeated_positionID_codec));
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
		public void MergeFrom(TargetPosition other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(positionID_)).Add((IEnumerable<int>)(other.positionID_));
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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<int>)(positionID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_positionID_codec));
						break;
					case 3:
						if (num2 != (uint)(10))
						{
							num = 0;
							continue;
						}
						goto IL_008a;
					default:
						if (num2 != (uint)8)
						{
							num = 3;
							continue;
						}
						goto IL_008a;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 1;
							continue;
						}
						IL_008a:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
