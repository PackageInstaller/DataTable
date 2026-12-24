namespace Cfg.Passiveskill
{
	public sealed class TBPSkillEvent : IMessage<TBPSkillEvent>, IMessage, IEquatable<TBPSkillEvent>, IDeepCloneable<TBPSkillEvent>, IBufferMessage
	{
		private static readonly MessageParser<TBPSkillEvent> _parser = new MessageParser<TBPSkillEvent>(() => new TBPSkillEvent());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPSkillEvent> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Passiveskill.CPSkillEvent>)(Cfg.Passiveskill.CPSkillEvent.Parser));

		private readonly RepeatedField<CPSkillEvent> dataList_ = new RepeatedField<CPSkillEvent>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPSkillEvent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBPSkillEvent.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPSkillEvent> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPSkillEvent()
		{
		}

		[DebuggerNonUserCode]
		public TBPSkillEvent(TBPSkillEvent other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPSkillEvent Clone()
		{
			return new TBPSkillEvent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBPSkillEvent)(this)).Equals((Cfg.Passiveskill.TBPSkillEvent)(other as TBPSkillEvent));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPSkillEvent other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(other.dataList_))) ? 1 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 0 : 3);
					break;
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0053:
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
					((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CPSkillEvent>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CPSkillEvent>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TBPSkillEvent other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CPSkillEvent>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Passiveskill.CPSkillEvent>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CPSkillEvent>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
