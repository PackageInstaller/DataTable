namespace Cfg.Script
{
	public sealed class CT_CheckAnyTeamApZero : IMessage<CT_CheckAnyTeamApZero>, IMessage, IEquatable<CT_CheckAnyTeamApZero>, IDeepCloneable<CT_CheckAnyTeamApZero>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckAnyTeamApZero> _parser = new MessageParser<CT_CheckAnyTeamApZero>(() => new CT_CheckAnyTeamApZero());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckAnyTeamApZero> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckAnyTeamApZero.Descriptor;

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
		public CT_CheckAnyTeamApZero()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckAnyTeamApZero(CT_CheckAnyTeamApZero other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckAnyTeamApZero Clone()
		{
			return new CT_CheckAnyTeamApZero(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Equals((Cfg.Script.CT_CheckAnyTeamApZero)(other as CT_CheckAnyTeamApZero));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckAnyTeamApZero other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert == ((Cfg.Script.CT_CheckAnyTeamApZero)(other)).Invert) ? 5 : 3);
					break;
				case 0:
					num = ((other == this) ? 4 : 1);
					break;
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
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert.GetHashCode();
					goto IL_0038;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert)
						{
							num = 1;
							continue;
						}
						goto IL_0038;
					}
					IL_0038:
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
						goto __obf_state_535_default;
			__obf_state_535_1:
				if (_unknownFields != null)
				{
					goto __obf_state_535_3;
				}
				return;
			__obf_state_535_default:
				if (((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert)
				{
					goto __obf_state_535_2;
				}
				goto IL_0037;
			__obf_state_535_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0037;
			__obf_state_535_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0037:
				goto __obf_state_535_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 += 2;
					goto IL_0071;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0071:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckAnyTeamApZero other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_536_default;
			__obf_state_536_1:
				((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert = ((((Cfg.Script.CT_CheckAnyTeamApZero)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_001c;
			__obf_state_536_default:
				if (((Cfg.Script.CT_CheckAnyTeamApZero)(other)).Invert)
				{
					goto __obf_state_536_1;
				}
				goto IL_001c;
			__obf_state_536_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_536_0;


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
					case 3:
						((Cfg.Script.CT_CheckAnyTeamApZero)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
