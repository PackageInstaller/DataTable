namespace Cfg.Newbieguideconf
{
	public sealed class GuideNotifyTrigger : IMessage<GuideNotifyTrigger>, IMessage, IEquatable<GuideNotifyTrigger>, IDeepCloneable<GuideNotifyTrigger>, IBufferMessage
	{
		private static readonly MessageParser<GuideNotifyTrigger> _parser = new MessageParser<GuideNotifyTrigger>(() => new GuideNotifyTrigger());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<GuideNotifyTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.GuideNotifyTrigger.Descriptor;

		[DebuggerNonUserCode]
		public GuideNotifyTrigger()
		{
		}

		[DebuggerNonUserCode]
		public GuideNotifyTrigger(GuideNotifyTrigger other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GuideNotifyTrigger Clone()
		{
			return new GuideNotifyTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.GuideNotifyTrigger)(this)).Equals((Cfg.Newbieguideconf.GuideNotifyTrigger)(other as GuideNotifyTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(GuideNotifyTrigger other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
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
					num2 = 1;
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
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
		public void MergeFrom(GuideNotifyTrigger other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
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
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() == 0)
						{
							return;
						}
						num = 0;
						continue;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
