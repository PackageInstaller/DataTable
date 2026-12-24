namespace Cfg.Commoncondition
{
	public sealed class AssistEffectExist : IMessage<AssistEffectExist>, IMessage, IEquatable<AssistEffectExist>, IDeepCloneable<AssistEffectExist>, IBufferMessage
	{
		private static readonly MessageParser<AssistEffectExist> _parser = new MessageParser<AssistEffectExist>(() => new AssistEffectExist());

		private UnknownFieldSet _unknownFields;

		public const int AssistEffectIdFieldNumber = 1;

		private int assistEffectId_;

		[DebuggerNonUserCode]
		public static MessageParser<AssistEffectExist> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.AssistEffectExist.Descriptor;

		[DebuggerNonUserCode]
		public int AssistEffectId
		{
			get
			{
				return assistEffectId_;
			}
			set
			{
				assistEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AssistEffectExist()
		{
		}

		[DebuggerNonUserCode]
		public AssistEffectExist(AssistEffectExist other)
			: this()
		{
			assistEffectId_ = other.assistEffectId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AssistEffectExist Clone()
		{
			return new AssistEffectExist(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.AssistEffectExist)(this)).Equals((Cfg.Commoncondition.AssistEffectExist)(other as AssistEffectExist));
		}

		[DebuggerNonUserCode]
		public bool Equals(AssistEffectExist other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId == ((Cfg.Commoncondition.AssistEffectExist)(other)).AssistEffectId) ? 0 : 1);
					break;
				case 2:
					num = ((other != this) ? 3 : 4);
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 3:
					num2 ^= ((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId.GetHashCode();
					goto IL_008c;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_008c:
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
						goto __obf_state_1306_default;
			__obf_state_1306_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1306_default:
				if (((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId != 0)
				{
					goto __obf_state_1306_3;
				}
				goto IL_008a;
			__obf_state_1306_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1306_2;
				}
				return;
			__obf_state_1306_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId));
					goto IL_008a;
				}
			IL_008a:
				goto __obf_state_1306_1;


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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId))))));
					goto IL_008b;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008b;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_008b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AssistEffectExist other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1307_default;
			__obf_state_1307_default:
				if (((Cfg.Commoncondition.AssistEffectExist)(other)).AssistEffectId != 0)
				{
					goto __obf_state_1307_0;
				}
				goto IL_0024;
			__obf_state_1307_0:
				((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId = (((Cfg.Commoncondition.AssistEffectExist)(other)).AssistEffectId);
				goto IL_0024;
			__obf_state_1307_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1307_1;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 0:
						((Cfg.Commoncondition.AssistEffectExist)(this)).AssistEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
