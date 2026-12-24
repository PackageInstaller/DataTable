namespace Cfg.Script
{
	public sealed class AT_ForceUseAp : IMessage<AT_ForceUseAp>, IMessage, IEquatable<AT_ForceUseAp>, IDeepCloneable<AT_ForceUseAp>, IBufferMessage
	{
		private static readonly MessageParser<AT_ForceUseAp> _parser = new MessageParser<AT_ForceUseAp>(() => new AT_ForceUseAp());

		private UnknownFieldSet _unknownFields;

		public const int ApFieldNumber = 1;

		private int ap_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_ForceUseAp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_ForceUseAp.Descriptor;

		[DebuggerNonUserCode]
		public int Ap
		{
			get
			{
				return ap_;
			}
			set
			{
				ap_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_ForceUseAp()
		{
		}

		[DebuggerNonUserCode]
		public AT_ForceUseAp(AT_ForceUseAp other)
			: this()
		{
			ap_ = other.ap_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_ForceUseAp Clone()
		{
			return new AT_ForceUseAp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_ForceUseAp)(this)).Equals((Cfg.Script.AT_ForceUseAp)(other as AT_ForceUseAp));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_ForceUseAp other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Script.AT_ForceUseAp)(this)).Ap == ((Cfg.Script.AT_ForceUseAp)(other)).Ap) ? 1 : 2);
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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Script.AT_ForceUseAp)(this)).Ap.GetHashCode();
					goto IL_0050;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.AT_ForceUseAp)(this)).Ap != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 3;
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
						goto __obf_state_465_default;
			__obf_state_465_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_ForceUseAp)(this)).Ap));
				goto IL_001e;
			__obf_state_465_3:
				if (_unknownFields != null)
				{
					goto __obf_state_465_2;
				}
				return;
			__obf_state_465_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_465_default:
				{
					if (((Cfg.Script.AT_ForceUseAp)(this)).Ap != 0)
					{
						goto __obf_state_465_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_465_3;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.AT_ForceUseAp)(this)).Ap != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_ForceUseAp)(this)).Ap))));
					goto IL_0042;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0042:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_ForceUseAp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_466_default;
			__obf_state_466_default:
				if (((Cfg.Script.AT_ForceUseAp)(other)).Ap != 0)
				{
					goto __obf_state_466_2;
				}
				goto IL_002b;
			__obf_state_466_2:
				((Cfg.Script.AT_ForceUseAp)(this)).Ap = (((Cfg.Script.AT_ForceUseAp)(other)).Ap);
				goto IL_002b;
			__obf_state_466_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_466_1;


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
						((Cfg.Script.AT_ForceUseAp)(this)).Ap = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
