namespace Cfg.Script
{
	public sealed class CT_LastTurnPerform : IMessage<CT_LastTurnPerform>, IMessage, IEquatable<CT_LastTurnPerform>, IDeepCloneable<CT_LastTurnPerform>, IBufferMessage
	{
		private static readonly MessageParser<CT_LastTurnPerform> _parser = new MessageParser<CT_LastTurnPerform>(() => new CT_LastTurnPerform());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_LastTurnPerform> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_LastTurnPerform.Descriptor;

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
		public CT_LastTurnPerform()
		{
		}

		[DebuggerNonUserCode]
		public CT_LastTurnPerform(CT_LastTurnPerform other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_LastTurnPerform Clone()
		{
			return new CT_LastTurnPerform(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_LastTurnPerform)(this)).Equals((Cfg.Script.CT_LastTurnPerform)(other as CT_LastTurnPerform));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_LastTurnPerform other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.CT_LastTurnPerform)(this)).Invert == ((Cfg.Script.CT_LastTurnPerform)(other)).Invert) ? 5 : 1);
					break;
				case 0:
					num = ((other != this) ? 4 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Script.CT_LastTurnPerform)(this)).Invert.GetHashCode();
					goto IL_0069;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.CT_LastTurnPerform)(this)).Invert)
						{
							num = 1;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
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
						goto __obf_state_518_default;
			__obf_state_518_default:
				if (((Cfg.Script.CT_LastTurnPerform)(this)).Invert)
				{
					goto __obf_state_518_1;
				}
				goto IL_006f;
			__obf_state_518_2:
				if (_unknownFields != null)
				{
					goto __obf_state_518_3;
				}
				return;
			__obf_state_518_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_LastTurnPerform)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006f;
			__obf_state_518_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006f:
				goto __obf_state_518_2;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0026;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_LastTurnPerform)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_LastTurnPerform other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_519_default;
			__obf_state_519_1:
				((Cfg.Script.CT_LastTurnPerform)(this)).Invert = ((((Cfg.Script.CT_LastTurnPerform)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_001c;
			__obf_state_519_default:
				if (((Cfg.Script.CT_LastTurnPerform)(other)).Invert)
				{
					goto __obf_state_519_1;
				}
				goto IL_001c;
			__obf_state_519_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_519_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.Script.CT_LastTurnPerform)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
