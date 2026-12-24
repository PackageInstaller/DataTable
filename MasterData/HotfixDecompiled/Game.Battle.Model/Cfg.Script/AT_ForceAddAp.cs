namespace Cfg.Script
{
	public sealed class AT_ForceAddAp : IMessage<AT_ForceAddAp>, IMessage, IEquatable<AT_ForceAddAp>, IDeepCloneable<AT_ForceAddAp>, IBufferMessage
	{
		private static readonly MessageParser<AT_ForceAddAp> _parser = new MessageParser<AT_ForceAddAp>(() => new AT_ForceAddAp());

		private UnknownFieldSet _unknownFields;

		public const int ApFieldNumber = 1;

		private int ap_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_ForceAddAp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_ForceAddAp.Descriptor;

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
		public AT_ForceAddAp()
		{
		}

		[DebuggerNonUserCode]
		public AT_ForceAddAp(AT_ForceAddAp other)
			: this()
		{
			ap_ = other.ap_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_ForceAddAp Clone()
		{
			return new AT_ForceAddAp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_ForceAddAp)(this)).Equals((Cfg.Script.AT_ForceAddAp)(other as AT_ForceAddAp));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_ForceAddAp other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.AT_ForceAddAp)(this)).Ap == ((Cfg.Script.AT_ForceAddAp)(other)).Ap) ? 0 : 1);
					break;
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
					num2 ^= ((Cfg.Script.AT_ForceAddAp)(this)).Ap.GetHashCode();
					goto IL_007c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_ForceAddAp)(this)).Ap != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007c:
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
						goto __obf_state_467_default;
			__obf_state_467_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_ForceAddAp)(this)).Ap));
				goto IL_0056;
			__obf_state_467_1:
				if (_unknownFields != null)
				{
					goto __obf_state_467_2;
				}
				return;
			__obf_state_467_default:
				if (((Cfg.Script.AT_ForceAddAp)(this)).Ap != 0)
				{
					goto __obf_state_467_0;
				}
				goto IL_0056;
			__obf_state_467_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0056:
				goto __obf_state_467_1;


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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_ForceAddAp)(this)).Ap != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 0:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_ForceAddAp)(this)).Ap))));
						goto IL_0040;
					}
					IL_0040:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_ForceAddAp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_468_default;
			__obf_state_468_1:
				((Cfg.Script.AT_ForceAddAp)(this)).Ap = (((Cfg.Script.AT_ForceAddAp)(other)).Ap);
				goto IL_0059;
			__obf_state_468_default:
				if (((Cfg.Script.AT_ForceAddAp)(other)).Ap != 0)
				{
					goto __obf_state_468_1;
				}
				goto IL_0059;
			__obf_state_468_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_468_2;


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
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((Cfg.Script.AT_ForceAddAp)(this)).Ap = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
