namespace Vcm.Protocol
{
	public sealed class ZoneFightPvePreSettleResp : IMessage<ZoneFightPvePreSettleResp>, IMessage, IEquatable<ZoneFightPvePreSettleResp>, IDeepCloneable<ZoneFightPvePreSettleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvePreSettleResp> _parser = new MessageParser<ZoneFightPvePreSettleResp>(() => new ZoneFightPvePreSettleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvePreSettleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvePreSettleResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleResp(ZoneFightPvePreSettleResp other)
		{
			int num = 1;
			ZoneFightPvePreSettleResp zoneFightPvePreSettleResp3 = default;
			ZoneFightPvePreSettleResp zoneFightPvePreSettleResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvePreSettleResp zoneFightPvePreSettleResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneFightPvePreSettleResp2 = zoneFightPvePreSettleResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneFightPvePreSettleResp2 = zoneFightPvePreSettleResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneFightPvePreSettleResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvePreSettleResp = zoneFightPvePreSettleResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPvePreSettleResp3 = this;
					num = 3;
				}
				else
				{
					zoneFightPvePreSettleResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleResp Clone()
		{
			return new ZoneFightPvePreSettleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvePreSettleResp)(this)).Equals((ZoneFightPvePreSettleResp)(other as ZoneFightPvePreSettleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvePreSettleResp other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = (object.Equals(((ZoneFightPvePreSettleResp)(this)).RetInfo, ((ZoneFightPvePreSettleResp)(other)).RetInfo) ? 1 : 5);
					break;
				case 1:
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
				case 3:
					num2 ^= ((ZoneFightPvePreSettleResp)(this)).RetInfo.GetHashCode();
					goto IL_007c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007c;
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
						goto __obf_state_1051_default;
			__obf_state_1051_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1051_1;
				}
				return;
			__obf_state_1051_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvePreSettleResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_1051_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1051_3;
				}
				goto IL_001e;
			__obf_state_1051_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1051_2;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0091;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvePreSettleResp)(this)).RetInfo));
						goto IL_0091;
					}
					IL_0091:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvePreSettleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1052_default;
			__obf_state_1052_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1052_2;
				}
				goto IL_0034;
			__obf_state_1052_4:
				((RetInfo)(((ZoneFightPvePreSettleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvePreSettleResp)(other)).RetInfo));
				goto IL_0034;
			__obf_state_1052_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1052_0;
				}
				goto IL_003c;
			__obf_state_1052_0:
				((ZoneFightPvePreSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_003c;
			__obf_state_1052_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1052_3;
			IL_003c:
				goto __obf_state_1052_4;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((ZoneFightPvePreSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0068;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvePreSettleResp)(this)).RetInfo));
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0068;
					default:
						{
							num = ((num2 == (uint)(10)) ? 0 : 5);
							continue;
						}
						IL_0068:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
