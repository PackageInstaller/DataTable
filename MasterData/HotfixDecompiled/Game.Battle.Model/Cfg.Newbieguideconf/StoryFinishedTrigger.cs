namespace Cfg.Newbieguideconf
{
	public sealed class StoryFinishedTrigger : IMessage<StoryFinishedTrigger>, IMessage, IEquatable<StoryFinishedTrigger>, IDeepCloneable<StoryFinishedTrigger>, IBufferMessage
	{
		private static readonly MessageParser<StoryFinishedTrigger> _parser = new MessageParser<StoryFinishedTrigger>(() => new StoryFinishedTrigger());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryFinishedTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.StoryFinishedTrigger.Descriptor;

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryFinishedTrigger()
		{
		}

		[DebuggerNonUserCode]
		public StoryFinishedTrigger(StoryFinishedTrigger other)
			: this()
		{
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryFinishedTrigger Clone()
		{
			return new StoryFinishedTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).Equals((Cfg.Newbieguideconf.StoryFinishedTrigger)(other as StoryFinishedTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryFinishedTrigger other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId != ((Cfg.Newbieguideconf.StoryFinishedTrigger)(other)).StoryId) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 1 : 4);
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
				case 3:
					num2 ^= ((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId.GetHashCode();
					goto IL_008f;
				default:
					num2 = 1;
					if (((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008f;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_008f:
					num = 2;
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
						goto __obf_state_673_default;
			__obf_state_673_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId));
				goto IL_008d;
			__obf_state_673_2:
				if (_unknownFields != null)
				{
					goto __obf_state_673_1;
				}
				return;
			__obf_state_673_default:
				if (((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId != 0)
				{
					goto __obf_state_673_3;
				}
				goto IL_008d;
			__obf_state_673_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_673_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId))))));
					goto IL_0086;
				default:
					num2 = 0;
					if (((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0086;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0086:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryFinishedTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_674_default;
			__obf_state_674_default:
				if (((Cfg.Newbieguideconf.StoryFinishedTrigger)(other)).StoryId != 0)
				{
					goto __obf_state_674_1;
				}
				goto IL_0059;
			__obf_state_674_1:
				((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId = (((Cfg.Newbieguideconf.StoryFinishedTrigger)(other)).StoryId);
				goto IL_0059;
			__obf_state_674_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_674_2;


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
					case 0:
						((Cfg.Newbieguideconf.StoryFinishedTrigger)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
