namespace Cfg.Script
{
	public sealed class CT_CheckFirstAttack : IMessage<CT_CheckFirstAttack>, IMessage, IEquatable<CT_CheckFirstAttack>, IDeepCloneable<CT_CheckFirstAttack>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckFirstAttack> _parser = new MessageParser<CT_CheckFirstAttack>(() => new CT_CheckFirstAttack());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckFirstAttack> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckFirstAttack.Descriptor;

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
		public CT_CheckFirstAttack()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckFirstAttack(CT_CheckFirstAttack other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckFirstAttack Clone()
		{
			return new CT_CheckFirstAttack(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckFirstAttack)(this)).Equals((Cfg.Script.CT_CheckFirstAttack)(other as CT_CheckFirstAttack));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckFirstAttack other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Script.CT_CheckFirstAttack)(this)).Invert == ((Cfg.Script.CT_CheckFirstAttack)(other)).Invert) ? 5 : 2);
					break;
				case 0:
					num = ((other == this) ? 3 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckFirstAttack)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_0030;
				case 3:
					num2 ^= ((Cfg.Script.CT_CheckFirstAttack)(this)).Invert.GetHashCode();
					goto IL_0030;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0030:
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
						goto __obf_state_524_default;
			__obf_state_524_1:
				if (_unknownFields != null)
				{
					goto __obf_state_524_2;
				}
				return;
			__obf_state_524_default:
				if (((Cfg.Script.CT_CheckFirstAttack)(this)).Invert)
				{
					goto __obf_state_524_3;
				}
				goto IL_0030;
			__obf_state_524_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_524_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckFirstAttack)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_524_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += 2;
					goto IL_007a;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckFirstAttack)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_007a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckFirstAttack other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_525_default;
			__obf_state_525_2:
				((Cfg.Script.CT_CheckFirstAttack)(this)).Invert = ((((Cfg.Script.CT_CheckFirstAttack)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0042;
			__obf_state_525_default:
				if (((Cfg.Script.CT_CheckFirstAttack)(other)).Invert)
				{
					goto __obf_state_525_2;
				}
				goto IL_0042;
			__obf_state_525_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_525_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((Cfg.Script.CT_CheckFirstAttack)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
