namespace Cfg.Commoncondition
{
	public sealed class TargetDifficulty : IMessage<TargetDifficulty>, IMessage, IEquatable<TargetDifficulty>, IDeepCloneable<TargetDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<TargetDifficulty> _parser = new MessageParser<TargetDifficulty>(() => new TargetDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int DifficultyLevelFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_difficultyLevel_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> difficultyLevel_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<TargetDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TargetDifficulty.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> DifficultyLevel => difficultyLevel_;

		[DebuggerNonUserCode]
		public TargetDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public TargetDifficulty(TargetDifficulty other)
			: this()
		{
			difficultyLevel_ = ((RepeatedField<int>)(other.difficultyLevel_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TargetDifficulty Clone()
		{
			return new TargetDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TargetDifficulty)(this)).Equals((Cfg.Commoncondition.TargetDifficulty)(other as TargetDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(TargetDifficulty other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 3 : 1);
					break;
				case 1:
					num = (((RepeatedField<int>)(difficultyLevel_)).Equals((RepeatedField<int>)(other.difficultyLevel_)) ? 5 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
					num2 ^= difficultyLevel_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<int>)(difficultyLevel_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_difficultyLevel_codec));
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
					num2 += ((RepeatedField<int>)(difficultyLevel_)).CalculateSize((FieldCodec<int>)(_repeated_difficultyLevel_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TargetDifficulty other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(difficultyLevel_)).Add((IEnumerable<int>)(other.difficultyLevel_));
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
					case 0:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 4;
							continue;
						}
						goto IL_0098;
					case 3:
						((RepeatedField<int>)(difficultyLevel_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_difficultyLevel_codec));
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 0;
							continue;
						}
						goto IL_0098;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_0098:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
