namespace Cfg.Commoneffect
{
	public sealed class SetStoryVariable : IMessage<SetStoryVariable>, IMessage, IEquatable<SetStoryVariable>, IDeepCloneable<SetStoryVariable>, IBufferMessage
	{
		private static readonly MessageParser<SetStoryVariable> _parser = new MessageParser<SetStoryVariable>(() => new SetStoryVariable());

		private UnknownFieldSet _unknownFields;

		public const int StoryVariableListFieldNumber = 1;

		private static readonly FieldCodec<StoryVariablePair> _repeated_storyVariableList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Commoneffect.StoryVariablePair>)(Cfg.Commoneffect.StoryVariablePair.Parser));

		private readonly RepeatedField<StoryVariablePair> storyVariableList_ = new RepeatedField<StoryVariablePair>();

		[DebuggerNonUserCode]
		public static MessageParser<SetStoryVariable> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.SetStoryVariable.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<StoryVariablePair> StoryVariableList => storyVariableList_;

		[DebuggerNonUserCode]
		public SetStoryVariable()
		{
		}

		[DebuggerNonUserCode]
		public SetStoryVariable(SetStoryVariable other)
			: this()
		{
			storyVariableList_ = ((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(other.storyVariableList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SetStoryVariable Clone()
		{
			return new SetStoryVariable(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.SetStoryVariable)(this)).Equals((Cfg.Commoneffect.SetStoryVariable)(other as SetStoryVariable));
		}

		[DebuggerNonUserCode]
		public bool Equals(SetStoryVariable other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 4 : 2);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(storyVariableList_)).Equals((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(other.storyVariableList_))) ? 1 : 5);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (storyVariableList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				}
				break;
				IL_0064:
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
				((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(storyVariableList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.StoryVariablePair>)(_repeated_storyVariableList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(storyVariableList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.StoryVariablePair>)(_repeated_storyVariableList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SetStoryVariable other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(storyVariableList_)).Add((IEnumerable<Cfg.Commoneffect.StoryVariablePair>)(other.storyVariableList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<Cfg.Commoneffect.StoryVariablePair>)(storyVariableList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.StoryVariablePair>)(_repeated_storyVariableList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
