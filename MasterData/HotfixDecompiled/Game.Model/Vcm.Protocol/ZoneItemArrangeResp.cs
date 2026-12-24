namespace Vcm.Protocol
{
	public sealed class ZoneItemArrangeResp : IMessage<ZoneItemArrangeResp>, IMessage, IEquatable<ZoneItemArrangeResp>, IDeepCloneable<ZoneItemArrangeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneItemArrangeResp> _parser = new MessageParser<ZoneItemArrangeResp>(() => new ZoneItemArrangeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemArrangeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemArrangeResp.Descriptor;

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
		public ZoneItemArrangeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemArrangeResp(ZoneItemArrangeResp other)
		{
			int num = 3;
			ZoneItemArrangeResp zoneItemArrangeResp3 = default;
			ZoneItemArrangeResp zoneItemArrangeResp = default;
			object obj = default;
			while (true)
			{
				ZoneItemArrangeResp zoneItemArrangeResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneItemArrangeResp2 = zoneItemArrangeResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneItemArrangeResp2 = zoneItemArrangeResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneItemArrangeResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneItemArrangeResp = zoneItemArrangeResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneItemArrangeResp3 = this;
					num = 2;
				}
				else
				{
					zoneItemArrangeResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneItemArrangeResp Clone()
		{
			return new ZoneItemArrangeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemArrangeResp)(this)).Equals((ZoneItemArrangeResp)(other as ZoneItemArrangeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemArrangeResp other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (object.Equals(((ZoneItemArrangeResp)(this)).RetInfo, ((ZoneItemArrangeResp)(other)).RetInfo) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 2);
					break;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (((ZoneItemArrangeResp)(this)).RetInfo.GetHashCode()));
					goto IL_0038;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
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
						goto __obf_state_938_default;
			__obf_state_938_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_938_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneItemArrangeResp)(this)).RetInfo));
				goto IL_0031;
			__obf_state_938_default:
				if (retInfo_ != null)
				{
					goto __obf_state_938_1;
				}
				goto IL_0031;
			__obf_state_938_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_938_3;
					}
					return;
				}
			IL_0031:
				goto __obf_state_938_2;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneItemArrangeResp)(this)).RetInfo));
					goto IL_0033;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0033;
					}
					IL_0033:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemArrangeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_939_default;
			__obf_state_939_3:
				((ZoneItemArrangeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_008a;
			__obf_state_939_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_939_1;
				}
				goto IL_005b;
			__obf_state_939_1:
				if (retInfo_ == null)
				{
					goto __obf_state_939_3;
				}
				goto IL_008a;
			__obf_state_939_2:
				((RetInfo)(((ZoneItemArrangeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneItemArrangeResp)(other)).RetInfo));
				goto IL_005b;
			__obf_state_939_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_939_2;
			IL_005b:
				goto __obf_state_939_0;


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
						((ZoneItemArrangeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_005d;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneItemArrangeResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_005d;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_005d:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
