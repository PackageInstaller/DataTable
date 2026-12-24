namespace Vcm.Protocol
{
	public sealed class ZoneActGetListResp : IMessage<ZoneActGetListResp>, IMessage, IEquatable<ZoneActGetListResp>, IDeepCloneable<ZoneActGetListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneActGetListResp> _parser = new MessageParser<ZoneActGetListResp>(() => new ZoneActGetListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ActBriefListFieldNumber = 2;

		private static readonly FieldCodec<ZoneActBriefInfo> _repeated_actBriefList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneActBriefInfo>)(ZoneActBriefInfo.Parser));

		private readonly RepeatedField<ZoneActBriefInfo> actBriefList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActGetListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActGetListResp.Descriptor;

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
		public RepeatedField<ZoneActBriefInfo> ActBriefList => actBriefList_;

		[DebuggerNonUserCode]
		public ZoneActGetListResp()
		{
			actBriefList_ = new RepeatedField<ZoneActBriefInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneActGetListResp(ZoneActGetListResp other)
		{
			int num = 2;
			ZoneActGetListResp zoneActGetListResp3 = default;
			ZoneActGetListResp zoneActGetListResp = default;
			object obj = default;
			while (true)
			{
				ZoneActGetListResp zoneActGetListResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneActGetListResp2 = zoneActGetListResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneActGetListResp2 = zoneActGetListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneActGetListResp.retInfo_ = (RetInfo)obj;
						actBriefList_ = ((RepeatedField<ZoneActBriefInfo>)(other.actBriefList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneActGetListResp = zoneActGetListResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneActGetListResp3 = this;
					num = 3;
				}
				else
				{
					zoneActGetListResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActGetListResp Clone()
		{
			return new ZoneActGetListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActGetListResp)(this)).Equals((ZoneActGetListResp)(other as ZoneActGetListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActGetListResp other)
		{
			int num = ((other == null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneActGetListResp)(this)).RetInfo, ((ZoneActGetListResp)(other)).RetInfo) ? 0 : 4);
					break;
				case 0:
					num = ((!((RepeatedField<ZoneActBriefInfo>)(actBriefList_)).Equals((RepeatedField<ZoneActBriefInfo>)(other.actBriefList_))) ? 2 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((other == this) ? 1 : 3);
					break;
				case 7:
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
				case 3:
					num2 ^= actBriefList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneActGetListResp)(this)).RetInfo.GetHashCode()));
					goto IL_0064;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0064;
					}
					IL_0064:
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
						goto __obf_state_337_default;
			__obf_state_337_3:
				((RepeatedField<ZoneActBriefInfo>)(actBriefList_)).WriteTo(ref output, (FieldCodec<ZoneActBriefInfo>)(_repeated_actBriefList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_337_0;
				}
				return;
			__obf_state_337_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActGetListResp)(this)).RetInfo));
				goto IL_0080;
			__obf_state_337_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_337_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_337_2;
					}
					goto IL_0080;
				}
			IL_0080:
				goto __obf_state_337_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActGetListResp)(this)).RetInfo));
					goto IL_0054;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0054;
				case 3:
					{
						num2 += ((RepeatedField<ZoneActBriefInfo>)(actBriefList_)).CalculateSize((FieldCodec<ZoneActBriefInfo>)(_repeated_actBriefList_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0054:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActGetListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_338_default;
			__obf_state_338_1:
				((ZoneActGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0054;
			__obf_state_338_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_338_0;
				}
				goto IL_005c;
			__obf_state_338_0:
				if (retInfo_ == null)
				{
					goto __obf_state_338_1;
				}
				goto IL_0054;
			__obf_state_338_3:
				((RetInfo)(((ZoneActGetListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneActGetListResp)(other)).RetInfo));
				goto IL_005c;
			__obf_state_338_2:
				{
					((RepeatedField<ZoneActBriefInfo>)(actBriefList_)).Add((IEnumerable<ZoneActBriefInfo>)(other.actBriefList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_338_3;
			IL_005c:
				goto __obf_state_338_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneActGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00c0;
					case 0:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00c0;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 4:
						num = ((num2 != (uint)18) ? 3 : 1);
						continue;
					case 1:
						((RepeatedField<ZoneActBriefInfo>)(actBriefList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActBriefInfo>)(_repeated_actBriefList_codec));
						break;
					case 5:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActGetListResp)(this)).RetInfo));
							break;
						}
						IL_00c0:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
