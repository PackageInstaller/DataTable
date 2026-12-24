namespace Cfg.Script
{
	public sealed class CT_IsCharacterActive : IMessage<CT_IsCharacterActive>, IMessage, IEquatable<CT_IsCharacterActive>, IDeepCloneable<CT_IsCharacterActive>, IBufferMessage
	{
		private static readonly MessageParser<CT_IsCharacterActive> _parser = new MessageParser<CT_IsCharacterActive>(() => new CT_IsCharacterActive());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_IsCharacterActive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_IsCharacterActive.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_IsCharacterActive()
		{
		}

		[DebuggerNonUserCode]
		public CT_IsCharacterActive(CT_IsCharacterActive other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_IsCharacterActive Clone()
		{
			return new CT_IsCharacterActive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_IsCharacterActive)(this)).Equals((Cfg.Script.CT_IsCharacterActive)(other as CT_IsCharacterActive));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_IsCharacterActive other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Script.CT_IsCharacterActive)(this)).Invert == ((Cfg.Script.CT_IsCharacterActive)(other)).Invert) ? 2 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_IsCharacterActive)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Script.CT_IsCharacterActive)(this)).Invert.GetHashCode();
						goto IL_0051;
					}
					IL_0051:
					num = 1;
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
						goto __obf_state_504_default;
			__obf_state_504_1:
				if (_unknownFields != null)
				{
					goto __obf_state_504_2;
				}
				return;
			__obf_state_504_default:
				if (((Cfg.Script.CT_IsCharacterActive)(this)).Invert)
				{
					goto __obf_state_504_0;
				}
				goto IL_0030;
			__obf_state_504_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_504_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_IsCharacterActive)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_504_1;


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
					if (((Cfg.Script.CT_IsCharacterActive)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 += 2;
					goto IL_001e;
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
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_IsCharacterActive other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_505_default;
			__obf_state_505_default:
				if (((Cfg.Script.CT_IsCharacterActive)(other)).Invert)
				{
					goto __obf_state_505_1;
				}
				goto IL_0059;
			__obf_state_505_1:
				((Cfg.Script.CT_IsCharacterActive)(this)).Invert = ((((Cfg.Script.CT_IsCharacterActive)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0059;
			__obf_state_505_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_505_0;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((Cfg.Script.CT_IsCharacterActive)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
