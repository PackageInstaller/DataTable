namespace Cfg.Passiveskill
{
	public sealed class CPSkillEvent : IMessage<CPSkillEvent>, IMessage, IEquatable<CPSkillEvent>, IDeepCloneable<CPSkillEvent>, IBufferMessage
	{
		private static readonly MessageParser<CPSkillEvent> _parser = new MessageParser<CPSkillEvent>(() => new CPSkillEvent());

		private UnknownFieldSet _unknownFields;

		public const int EvtFieldNumber = 1;

		private global::Cfg.Passive.EPSkillEvent evt_;

		public const int TagsFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.Passive.EPSkillEventTag> _repeated_tags_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.Passive.EPSkillEventTag, int>)((Func<global::Cfg.Passive.EPSkillEventTag, int>)((global::Cfg.Passive.EPSkillEventTag x) => (int)x)), (Func<int, Cfg.Passive.EPSkillEventTag>)((Func<int, global::Cfg.Passive.EPSkillEventTag>)((int x) => (global::Cfg.Passive.EPSkillEventTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EPSkillEventTag> tags_ = new RepeatedField<global::Cfg.Passive.EPSkillEventTag>();

		[DebuggerNonUserCode]
		public static MessageParser<CPSkillEvent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CPSkillEvent.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillEvent Evt
		{
			get
			{
				return evt_;
			}
			set
			{
				evt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Passive.EPSkillEventTag> Tags => tags_;

		[DebuggerNonUserCode]
		public CPSkillEvent()
		{
		}

		[DebuggerNonUserCode]
		public CPSkillEvent(CPSkillEvent other)
			: this()
		{
			evt_ = other.evt_;
			tags_ = ((RepeatedField<Cfg.Passive.EPSkillEventTag>)(other.tags_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPSkillEvent Clone()
		{
			return new CPSkillEvent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CPSkillEvent)(this)).Equals((Cfg.Passiveskill.CPSkillEvent)(other as CPSkillEvent));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPSkillEvent other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Passiveskill.CPSkillEvent)(this)).Evt == ((Cfg.Passiveskill.CPSkillEvent)(other)).Evt) ? 1 : 6);
					break;
				case 1:
					num = (((RepeatedField<Cfg.Passive.EPSkillEventTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillEventTag>)(other.tags_)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 5 : 7);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.CPSkillEvent)(this)).Evt != global::Cfg.Passive.EPSkillEvent.None)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 ^= tags_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Passiveskill.CPSkillEvent)(this)).Evt.GetHashCode();
					goto IL_0041;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0041:
					num = 0;
					continue;
				}
				break;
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
						goto __obf_state_658_default;
			__obf_state_658_default:
				if (((Cfg.Passiveskill.CPSkillEvent)(this)).Evt != global::Cfg.Passive.EPSkillEvent.None)
				{
					goto __obf_state_658_2;
				}
				goto IL_0065;
			__obf_state_658_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CPSkillEvent)(this)).Evt));
				goto IL_0065;
			__obf_state_658_0:
				((RepeatedField<Cfg.Passive.EPSkillEventTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillEventTag>)(_repeated_tags_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_658_1;
				}
				return;
			__obf_state_658_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_658_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.CPSkillEvent)(this)).Evt != global::Cfg.Passive.EPSkillEvent.None)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ((RepeatedField<Cfg.Passive.EPSkillEventTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillEventTag>)(_repeated_tags_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CPSkillEvent)(this)).Evt))));
						goto IL_004e;
					}
					IL_004e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPSkillEvent other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_659_default;
			__obf_state_659_default:
				if (((Cfg.Passiveskill.CPSkillEvent)(other)).Evt != global::Cfg.Passive.EPSkillEvent.None)
				{
					goto __obf_state_659_2;
				}
				goto IL_001c;
			__obf_state_659_2:
				((Cfg.Passiveskill.CPSkillEvent)(this)).Evt = (Cfg.Passive.EPSkillEvent)((int)((Cfg.Passiveskill.CPSkillEvent)(other)).Evt);
				goto IL_001c;
			__obf_state_659_1:
				{
					((RepeatedField<Cfg.Passive.EPSkillEventTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillEventTag>)(other.tags_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_659_1;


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
					case 6:
						if (num2 != (uint)(24))
						{
							num = 1;
							continue;
						}
						goto IL_002f;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					case 2:
						((Cfg.Passiveskill.CPSkillEvent)(this)).Evt = (Cfg.Passive.EPSkillEvent)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((RepeatedField<Cfg.Passive.EPSkillEventTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillEventTag>)(_repeated_tags_codec));
						break;
					case 1:
						if (num2 != (uint)(26))
						{
							num = 0;
							continue;
						}
						goto IL_002f;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_002f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
