namespace Cfg.Commoneffect
{
	public sealed class AddStageStory : IMessage<AddStageStory>, IMessage, IEquatable<AddStageStory>, IDeepCloneable<AddStageStory>, IBufferMessage
	{
		private static readonly MessageParser<AddStageStory> _parser = new MessageParser<AddStageStory>(() => new AddStageStory());

		private UnknownFieldSet _unknownFields;

		public const int LogicIDListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_logicIDList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> logicIDList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<AddStageStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AddStageStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> LogicIDList => logicIDList_;

		[DebuggerNonUserCode]
		public AddStageStory()
		{
		}

		[DebuggerNonUserCode]
		public AddStageStory(AddStageStory other)
			: this()
		{
			logicIDList_ = ((RepeatedField<int>)(other.logicIDList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddStageStory Clone()
		{
			return new AddStageStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AddStageStory)(this)).Equals((Cfg.Commoneffect.AddStageStory)(other as AddStageStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddStageStory other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<int>)(logicIDList_)).Equals((RepeatedField<int>)(other.logicIDList_)) ? 4 : 2);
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
					num2 = ExprUtility.Xor((num2), (logicIDList_.GetHashCode()));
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
				((RepeatedField<int>)(logicIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_logicIDList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(logicIDList_)).CalculateSize((FieldCodec<int>)(_repeated_logicIDList_codec))));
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
		public void MergeFrom(AddStageStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(logicIDList_)).Add((IEnumerable<int>)(other.logicIDList_));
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
						((RepeatedField<int>)(logicIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_logicIDList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)(10))
						{
							num = 1;
							continue;
						}
						goto IL_009e;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 4;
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
