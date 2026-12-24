namespace Cfg.Assist
{
	public sealed class CAssistItemExp : IMessage<CAssistItemExp>, IMessage, IEquatable<CAssistItemExp>, IDeepCloneable<CAssistItemExp>, IBufferMessage
	{
		private static readonly MessageParser<CAssistItemExp> _parser = new MessageParser<CAssistItemExp>(() => new CAssistItemExp());

		private UnknownFieldSet _unknownFields;

		public const int ItemIdFieldNumber = 1;

		private int itemId_;

		public const int ExpFieldNumber = 2;

		private int exp_;

		[DebuggerNonUserCode]
		public static MessageParser<CAssistItemExp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistItemExp.Descriptor;

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAssistItemExp()
		{
		}

		[DebuggerNonUserCode]
		public CAssistItemExp(CAssistItemExp other)
			: this()
		{
			itemId_ = other.itemId_;
			exp_ = other.exp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistItemExp Clone()
		{
			return new CAssistItemExp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistItemExp)(this)).Equals((Cfg.Assist.CAssistItemExp)(other as CAssistItemExp));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistItemExp other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Assist.CAssistItemExp)(this)).ItemId != ((Cfg.Assist.CAssistItemExp)(other)).ItemId) ? 0 : 6);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Assist.CAssistItemExp)(this)).Exp != ((Cfg.Assist.CAssistItemExp)(other)).Exp) ? 5 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((Cfg.Assist.CAssistItemExp)(this)).ItemId.GetHashCode();
					goto IL_003e;
				case 0:
					if (((Cfg.Assist.CAssistItemExp)(this)).Exp != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				default:
					num2 = 1;
					if (((Cfg.Assist.CAssistItemExp)(this)).ItemId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 4:
					num2 ^= ((Cfg.Assist.CAssistItemExp)(this)).Exp.GetHashCode();
					goto IL_0056;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0056:
					num = 1;
					continue;
					IL_003e:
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
						goto __obf_state_1430_default;
			__obf_state_1430_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1430_1:
				if (((Cfg.Assist.CAssistItemExp)(this)).Exp != 0)
				{
					goto __obf_state_1430_2;
				}
				goto IL_0060;
			__obf_state_1430_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1430_0;
				}
				return;
			__obf_state_1430_default:
				if (((Cfg.Assist.CAssistItemExp)(this)).ItemId != 0)
				{
					goto __obf_state_1430_3;
				}
				goto IL_00cf;
			__obf_state_1430_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistItemExp)(this)).Exp));
				goto IL_0060;
			__obf_state_1430_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistItemExp)(this)).ItemId));
					goto IL_00cf;
				}
			IL_00cf:
				goto __obf_state_1430_1;
			IL_0060:
				goto __obf_state_1430_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Assist.CAssistItemExp)(this)).ItemId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ca;
				case 1:
					if (((Cfg.Assist.CAssistItemExp)(this)).Exp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00bf;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistItemExp)(this)).ItemId));
					goto IL_00ca;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistItemExp)(this)).Exp));
						goto IL_00bf;
					}
					IL_00ca:
					num = 1;
					continue;
					IL_00bf:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistItemExp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1431_default;
			__obf_state_1431_2:
				((Cfg.Assist.CAssistItemExp)(this)).ItemId = (((Cfg.Assist.CAssistItemExp)(other)).ItemId);
				goto IL_0031;
			__obf_state_1431_4:
				if (((Cfg.Assist.CAssistItemExp)(other)).Exp != 0)
				{
					goto __obf_state_1431_1;
				}
				goto IL_0090;
			__obf_state_1431_1:
				((Cfg.Assist.CAssistItemExp)(this)).Exp = (((Cfg.Assist.CAssistItemExp)(other)).Exp);
				goto IL_0090;
			__obf_state_1431_default:
				if (((Cfg.Assist.CAssistItemExp)(other)).ItemId != 0)
				{
					goto __obf_state_1431_2;
				}
				goto IL_0031;
			__obf_state_1431_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_1431_4;
			IL_0090:
				goto __obf_state_1431_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 4:
						((Cfg.Assist.CAssistItemExp)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((Cfg.Assist.CAssistItemExp)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
