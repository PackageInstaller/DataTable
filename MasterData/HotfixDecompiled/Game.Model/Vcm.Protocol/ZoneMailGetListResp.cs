namespace Vcm.Protocol
{
	public sealed class ZoneMailGetListResp : IMessage<ZoneMailGetListResp>, IMessage, IEquatable<ZoneMailGetListResp>, IDeepCloneable<ZoneMailGetListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailGetListResp> _parser = new MessageParser<ZoneMailGetListResp>(() => new ZoneMailGetListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailGetListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailGetListResp.Descriptor;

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
		public ZoneMailGetListResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailGetListResp(ZoneMailGetListResp other)
		{
			int num = 2;
			ZoneMailGetListResp zoneMailGetListResp3 = default;
			ZoneMailGetListResp zoneMailGetListResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailGetListResp zoneMailGetListResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMailGetListResp2 = zoneMailGetListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneMailGetListResp2 = zoneMailGetListResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneMailGetListResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMailGetListResp = zoneMailGetListResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMailGetListResp3 = this;
					num = 3;
				}
				else
				{
					zoneMailGetListResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailGetListResp Clone()
		{
			return new ZoneMailGetListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailGetListResp)(this)).Equals((ZoneMailGetListResp)(other as ZoneMailGetListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailGetListResp other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneMailGetListResp)(this)).RetInfo, ((ZoneMailGetListResp)(other)).RetInfo)) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 4:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0028;
				case 1:
					num2 ^= ((ZoneMailGetListResp)(this)).RetInfo.GetHashCode();
					goto IL_0028;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0028:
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
						goto __obf_state_956_default;
			__obf_state_956_1:
				if (_unknownFields != null)
				{
					goto __obf_state_956_3;
				}
				return;
			__obf_state_956_default:
				if (retInfo_ != null)
				{
					goto __obf_state_956_2;
				}
				goto IL_0071;
			__obf_state_956_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailGetListResp)(this)).RetInfo));
				goto IL_0071;
			__obf_state_956_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0071:
				goto __obf_state_956_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailGetListResp)(this)).RetInfo));
					goto IL_0073;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailGetListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_957_default;
			__obf_state_957_0:
				if (retInfo_ == null)
				{
					goto __obf_state_957_1;
				}
				goto IL_0092;
			__obf_state_957_1:
				((ZoneMailGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0092;
			__obf_state_957_4:
				((RetInfo)(((ZoneMailGetListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailGetListResp)(other)).RetInfo));
				goto IL_007f;
			__obf_state_957_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_957_0;
				}
				goto IL_007f;
			__obf_state_957_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_957_4;
			IL_007f:
				goto __obf_state_957_3;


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
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_004c;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailGetListResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneMailGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_004c;
					default:
						{
							num = ((num2 == (uint)(10)) ? 4 : 1);
							continue;
						}
						IL_004c:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
