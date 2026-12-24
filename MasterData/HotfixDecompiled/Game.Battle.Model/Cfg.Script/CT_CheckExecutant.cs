namespace Cfg.Script
{
	public sealed class CT_CheckExecutant : IMessage<CT_CheckExecutant>, IMessage, IEquatable<CT_CheckExecutant>, IDeepCloneable<CT_CheckExecutant>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckExecutant> _parser = new MessageParser<CT_CheckExecutant>(() => new CT_CheckExecutant());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckExecutant> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckExecutant.Descriptor;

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
		public CT_CheckExecutant()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckExecutant(CT_CheckExecutant other)
			: this()
		{
			invert_ = other.invert_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckExecutant Clone()
		{
			return new CT_CheckExecutant(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckExecutant)(this)).Equals((Cfg.Script.CT_CheckExecutant)(other as CT_CheckExecutant));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckExecutant other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Script.CT_CheckExecutant)(this)).Invert == ((Cfg.Script.CT_CheckExecutant)(other)).Invert) ? 0 : 1);
					break;
				case 5:
					num = ((other == this) ? 3 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckExecutant)(this)).Invert.GetHashCode()));
					goto IL_004f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckExecutant)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_004f;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_004f:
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
						goto __obf_state_506_default;
			__obf_state_506_2:
				if (_unknownFields != null)
				{
					goto __obf_state_506_1;
				}
				return;
			__obf_state_506_default:
				if (((Cfg.Script.CT_CheckExecutant)(this)).Invert)
				{
					goto __obf_state_506_0;
				}
				goto IL_003f;
			__obf_state_506_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckExecutant)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003f;
			__obf_state_506_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003f:
				goto __obf_state_506_2;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckExecutant)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					{
						num2 += 2;
						goto IL_001e;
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
		public void MergeFrom(CT_CheckExecutant other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_507_default;
			__obf_state_507_default:
				if (((Cfg.Script.CT_CheckExecutant)(other)).Invert)
				{
					goto __obf_state_507_1;
				}
				goto IL_004c;
			__obf_state_507_1:
				((Cfg.Script.CT_CheckExecutant)(this)).Invert = ((((Cfg.Script.CT_CheckExecutant)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004c;
			__obf_state_507_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_507_2;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((Cfg.Script.CT_CheckExecutant)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
