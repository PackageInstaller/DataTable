namespace Cfg.Newbieguideconf
{
	public sealed class GuideFinishedTrigger : IMessage<GuideFinishedTrigger>, IMessage, IEquatable<GuideFinishedTrigger>, IDeepCloneable<GuideFinishedTrigger>, IBufferMessage
	{
		private static readonly MessageParser<GuideFinishedTrigger> _parser = new MessageParser<GuideFinishedTrigger>(() => new GuideFinishedTrigger());

		private UnknownFieldSet _unknownFields;

		public const int GuideIdFieldNumber = 1;

		private int guideId_;

		[DebuggerNonUserCode]
		public static MessageParser<GuideFinishedTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.GuideFinishedTrigger.Descriptor;

		[DebuggerNonUserCode]
		public int GuideId
		{
			get
			{
				return guideId_;
			}
			set
			{
				guideId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GuideFinishedTrigger()
		{
		}

		[DebuggerNonUserCode]
		public GuideFinishedTrigger(GuideFinishedTrigger other)
			: this()
		{
			guideId_ = other.guideId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GuideFinishedTrigger Clone()
		{
			return new GuideFinishedTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).Equals((Cfg.Newbieguideconf.GuideFinishedTrigger)(other as GuideFinishedTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(GuideFinishedTrigger other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId == ((Cfg.Newbieguideconf.GuideFinishedTrigger)(other)).GuideId) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006b;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId.GetHashCode()));
						goto IL_006b;
					}
					IL_006b:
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
						goto __obf_state_677_default;
			__obf_state_677_1:
				if (_unknownFields != null)
				{
					goto __obf_state_677_2;
				}
				return;
			__obf_state_677_default:
				if (((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId != 0)
				{
					goto __obf_state_677_0;
				}
				goto IL_0047;
			__obf_state_677_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_677_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId));
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_677_1;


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
					if (((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId));
					goto IL_0049;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0049:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GuideFinishedTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_678_default;
			__obf_state_678_default:
				if (((Cfg.Newbieguideconf.GuideFinishedTrigger)(other)).GuideId != 0)
				{
					goto __obf_state_678_0;
				}
				goto IL_001c;
			__obf_state_678_0:
				((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId = (((Cfg.Newbieguideconf.GuideFinishedTrigger)(other)).GuideId);
				goto IL_001c;
			__obf_state_678_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_678_2;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Newbieguideconf.GuideFinishedTrigger)(this)).GuideId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
