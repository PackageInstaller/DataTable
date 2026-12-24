namespace Cfg.Script
{
	public sealed class CT_CheckRecovery : IMessage<CT_CheckRecovery>, IMessage, IEquatable<CT_CheckRecovery>, IDeepCloneable<CT_CheckRecovery>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRecovery> _parser = new MessageParser<CT_CheckRecovery>(() => new CT_CheckRecovery());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int TargetFieldNumber = 2;

		private ECheckUnitTarget target_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRecovery> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRecovery.Descriptor;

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
		public ECheckUnitTarget Target
		{
			get
			{
				return target_;
			}
			set
			{
				target_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRecovery()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRecovery(CT_CheckRecovery other)
			: this()
		{
			invert_ = other.invert_;
			target_ = other.target_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRecovery Clone()
		{
			return new CT_CheckRecovery(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRecovery)(this)).Equals((Cfg.Script.CT_CheckRecovery)(other as CT_CheckRecovery));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRecovery other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 7 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CheckRecovery)(this)).Target == ((Cfg.Script.CT_CheckRecovery)(other)).Target) ? 3 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckRecovery)(this)).Invert == ((Cfg.Script.CT_CheckRecovery)(other)).Invert) ? 4 : 6);
					break;
				case 3:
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
				case 4:
					if (((Cfg.Script.CT_CheckRecovery)(this)).Target != ECheckUnitTarget.Self)
					{
						num = 5;
						continue;
					}
					goto IL_0048;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckRecovery)(this)).Target.GetHashCode();
					goto IL_0048;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckRecovery)(this)).Invert.GetHashCode();
					goto IL_007e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.CT_CheckRecovery)(this)).Invert)
						{
							num = 0;
							continue;
						}
						goto IL_007e;
					}
					IL_0048:
					num = 1;
					continue;
					IL_007e:
					num = 4;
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
						goto __obf_state_514_default;
			__obf_state_514_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRecovery)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00a8;
			__obf_state_514_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckRecovery)(this)).Target));
				goto IL_0036;
			__obf_state_514_default:
				if (((Cfg.Script.CT_CheckRecovery)(this)).Invert)
				{
					goto __obf_state_514_0;
				}
				goto IL_00a8;
			__obf_state_514_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_514_2:
				if (((Cfg.Script.CT_CheckRecovery)(this)).Target != ECheckUnitTarget.Self)
				{
					goto __obf_state_514_1;
				}
				goto IL_0036;
			__obf_state_514_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_514_5;
					}
					return;
				}
			IL_0036:
				goto __obf_state_514_3;
			IL_00a8:
				goto __obf_state_514_2;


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
					if (((Cfg.Script.CT_CheckRecovery)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 5:
					num2 += 2;
					goto IL_002e;
				case 4:
					if (((Cfg.Script.CT_CheckRecovery)(this)).Target != ECheckUnitTarget.Self)
					{
						num = 1;
						continue;
					}
					goto IL_009b;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckRecovery)(this)).Target));
					goto IL_009b;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_002e:
					num = 4;
					continue;
					IL_009b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRecovery other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_515_default;
			__obf_state_515_2:
				if (((Cfg.Script.CT_CheckRecovery)(other)).Target != ECheckUnitTarget.Self)
				{
					goto __obf_state_515_3;
				}
				goto IL_0033;
			__obf_state_515_3:
				((Cfg.Script.CT_CheckRecovery)(this)).Target = (Cfg.Script.ECheckUnitTarget)((int)((Cfg.Script.CT_CheckRecovery)(other)).Target);
				goto IL_0033;
			__obf_state_515_default:
				if (((Cfg.Script.CT_CheckRecovery)(other)).Invert)
				{
					goto __obf_state_515_4;
				}
				goto IL_0098;
			__obf_state_515_4:
				((Cfg.Script.CT_CheckRecovery)(this)).Invert = ((((Cfg.Script.CT_CheckRecovery)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0098;
			__obf_state_515_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_515_0;
			IL_0098:
				goto __obf_state_515_2;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Script.CT_CheckRecovery)(this)).Target = (Cfg.Script.ECheckUnitTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Script.CT_CheckRecovery)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
