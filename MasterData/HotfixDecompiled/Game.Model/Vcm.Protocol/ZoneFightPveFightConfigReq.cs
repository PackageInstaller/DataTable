namespace Vcm.Protocol
{
	public sealed class ZoneFightPveFightConfigReq : IMessage<ZoneFightPveFightConfigReq>, IMessage, IEquatable<ZoneFightPveFightConfigReq>, IDeepCloneable<ZoneFightPveFightConfigReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveFightConfigReq> _parser = new MessageParser<ZoneFightPveFightConfigReq>(() => new ZoneFightPveFightConfigReq());

		private UnknownFieldSet _unknownFields;

		public const int ParamFieldNumber = 1;

		private FightConfigParamMsg param_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveFightConfigReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveFightConfigReq.Descriptor;

		[DebuggerNonUserCode]
		public FightConfigParamMsg Param
		{
			get
			{
				return param_;
			}
			set
			{
				param_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightConfigReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightConfigReq(ZoneFightPveFightConfigReq other)
		{
			int num = 3;
			ZoneFightPveFightConfigReq zoneFightPveFightConfigReq3 = default;
			ZoneFightPveFightConfigReq zoneFightPveFightConfigReq = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveFightConfigReq zoneFightPveFightConfigReq2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneFightPveFightConfigReq2 = zoneFightPveFightConfigReq3;
					obj2 = ((FightConfigParamMsg)(other.param_)).Clone();
					goto IL_0060;
				case 2:
					zoneFightPveFightConfigReq2 = zoneFightPveFightConfigReq3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneFightPveFightConfigReq.param_ = (FightConfigParamMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPveFightConfigReq = zoneFightPveFightConfigReq2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.param_ == null)
				{
					zoneFightPveFightConfigReq3 = this;
					num = 2;
				}
				else
				{
					zoneFightPveFightConfigReq3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightConfigReq Clone()
		{
			return new ZoneFightPveFightConfigReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveFightConfigReq)(this)).Equals((ZoneFightPveFightConfigReq)(other as ZoneFightPveFightConfigReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveFightConfigReq other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneFightPveFightConfigReq)(this)).Param, ((ZoneFightPveFightConfigReq)(other)).Param)) ? 2 : 5);
					break;
				case 4:
					num = ((other == this) ? 0 : 1);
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
				case 3:
					num2 ^= ((ZoneFightPveFightConfigReq)(this)).Param.GetHashCode();
					goto IL_001e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (param_ != null)
					{
						num = 3;
						continue;
					}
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
						num2 ^= _unknownFields.GetHashCode();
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
			int num = 0;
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
					return;
				default:
					if (param_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightConfigReq)(this)).Param));
					break;
				}
				num = 1;
			}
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
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightConfigReq)(this)).Param))));
					goto IL_00a0;
				default:
					{
						num2 = 0;
						if (param_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00a0;
					}
					IL_00a0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveFightConfigReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1040_default;
			__obf_state_1040_2:
				((FightConfigParamMsg)(((ZoneFightPveFightConfigReq)(this)).Param)).MergeFrom((FightConfigParamMsg)(((ZoneFightPveFightConfigReq)(other)).Param));
				goto IL_008d;
			__obf_state_1040_3:
				((ZoneFightPveFightConfigReq)(this)).Param = (FightConfigParamMsg)(new FightConfigParamMsg());
				goto IL_007a;
			__obf_state_1040_default:
				if (other.param_ != null)
				{
					goto __obf_state_1040_1;
				}
				goto IL_008d;
			__obf_state_1040_1:
				if (param_ == null)
				{
					goto __obf_state_1040_3;
				}
				goto IL_007a;
			__obf_state_1040_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008d:
				goto __obf_state_1040_0;
			IL_007a:
				goto __obf_state_1040_2;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						if (param_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0053;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightConfigReq)(this)).Param));
						break;
					case 2:
						{
							((ZoneFightPveFightConfigReq)(this)).Param = (FightConfigParamMsg)(new FightConfigParamMsg());
							goto IL_0053;
						}
						IL_0053:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
