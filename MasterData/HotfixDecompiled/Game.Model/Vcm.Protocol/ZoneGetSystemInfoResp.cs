namespace Vcm.Protocol
{
	public sealed class ZoneGetSystemInfoResp : IMessage<ZoneGetSystemInfoResp>, IMessage, IEquatable<ZoneGetSystemInfoResp>, IDeepCloneable<ZoneGetSystemInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGetSystemInfoResp> _parser = new MessageParser<ZoneGetSystemInfoResp>(() => new ZoneGetSystemInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SystemInfoListFieldNumber = 2;

		private static readonly FieldCodec<PlayerSystemStatusInfoMsg> _repeated_systemInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PlayerSystemStatusInfoMsg>)(PlayerSystemStatusInfoMsg.Parser));

		private readonly RepeatedField<PlayerSystemStatusInfoMsg> systemInfoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetSystemInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Add((582985239), (-582985187))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetSystemInfoResp.Descriptor;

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
		public RepeatedField<PlayerSystemStatusInfoMsg> SystemInfoList => systemInfoList_;

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoResp()
		{
			systemInfoList_ = new RepeatedField<PlayerSystemStatusInfoMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoResp(ZoneGetSystemInfoResp other)
		{
			int num = 1;
			ZoneGetSystemInfoResp zoneGetSystemInfoResp3 = default;
			ZoneGetSystemInfoResp zoneGetSystemInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneGetSystemInfoResp zoneGetSystemInfoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneGetSystemInfoResp2 = zoneGetSystemInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneGetSystemInfoResp2 = zoneGetSystemInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneGetSystemInfoResp.retInfo_ = (RetInfo)obj;
						systemInfoList_ = ((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGetSystemInfoResp = zoneGetSystemInfoResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGetSystemInfoResp3 = this;
					num = 2;
				}
				else
				{
					zoneGetSystemInfoResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoResp Clone()
		{
			return new ZoneGetSystemInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetSystemInfoResp)(this)).Equals((ZoneGetSystemInfoResp)(other as ZoneGetSystemInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetSystemInfoResp other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = (((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Equals((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_)) ? 4 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneGetSystemInfoResp)(this)).RetInfo, ((ZoneGetSystemInfoResp)(other)).RetInfo) ? 7 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneGetSystemInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_001e;
				case 0:
					{
						num2 ^= systemInfoList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_569_default;
			__obf_state_569_0:
				((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).WriteTo(ref output, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_569_3;
				}
				return;
			__obf_state_569_default:
				if (retInfo_ != null)
				{
					goto __obf_state_569_1;
				}
				goto IL_00a5;
			__obf_state_569_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGetSystemInfoResp)(this)).RetInfo));
				goto IL_00a5;
			__obf_state_569_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a5:
				goto __obf_state_569_0;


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
					num2 += ((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).CalculateSize((FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGetSystemInfoResp)(this)).RetInfo));
					goto IL_009d;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_009d;
					}
					IL_009d:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGetSystemInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_570_default;
			__obf_state_570_2:
				((RetInfo)(((ZoneGetSystemInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGetSystemInfoResp)(other)).RetInfo));
				goto IL_0092;
			__obf_state_570_0:
				((ZoneGetSystemInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0076;
			__obf_state_570_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_570_3;
				}
				goto IL_0092;
			__obf_state_570_3:
				if (retInfo_ == null)
				{
					goto __obf_state_570_0;
				}
				goto IL_0076;
			__obf_state_570_1:
				{
					((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Add((IEnumerable<PlayerSystemStatusInfoMsg>)(other.systemInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_570_1;
			IL_0076:
				goto __obf_state_570_2;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00b8;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 0);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGetSystemInfoResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneGetSystemInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b8;
					case 5:
						((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							num = ((num2 == (uint)18) ? 5 : 4);
							continue;
						}
						IL_00b8:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
