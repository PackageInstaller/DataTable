namespace Vcm.Protocol
{
	public sealed class ZoneRoomGetRoomHistoryResp : IMessage<ZoneRoomGetRoomHistoryResp>, IMessage, IEquatable<ZoneRoomGetRoomHistoryResp>, IDeepCloneable<ZoneRoomGetRoomHistoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomGetRoomHistoryResp> _parser = new MessageParser<ZoneRoomGetRoomHistoryResp>(() => new ZoneRoomGetRoomHistoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int HistoryFieldNumber = 2;

		private static readonly FieldCodec<RoomSvrHistoryInfo> _repeated_history_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<RoomSvrHistoryInfo>)(RoomSvrHistoryInfo.Parser));

		private readonly RepeatedField<RoomSvrHistoryInfo> history_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomGetRoomHistoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomGetRoomHistoryResp.Descriptor;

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
		public RepeatedField<RoomSvrHistoryInfo> History => history_;

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryResp()
		{
			history_ = new RepeatedField<RoomSvrHistoryInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryResp(ZoneRoomGetRoomHistoryResp other)
		{
			int num = 2;
			ZoneRoomGetRoomHistoryResp zoneRoomGetRoomHistoryResp3 = default;
			ZoneRoomGetRoomHistoryResp zoneRoomGetRoomHistoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomGetRoomHistoryResp zoneRoomGetRoomHistoryResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneRoomGetRoomHistoryResp2 = zoneRoomGetRoomHistoryResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneRoomGetRoomHistoryResp2 = zoneRoomGetRoomHistoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneRoomGetRoomHistoryResp.retInfo_ = (RetInfo)obj;
						history_ = ((RepeatedField<RoomSvrHistoryInfo>)(other.history_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomGetRoomHistoryResp = zoneRoomGetRoomHistoryResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomGetRoomHistoryResp3 = this;
					num = 1;
				}
				else
				{
					zoneRoomGetRoomHistoryResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryResp Clone()
		{
			return new ZoneRoomGetRoomHistoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomGetRoomHistoryResp)(this)).Equals((ZoneRoomGetRoomHistoryResp)(other as ZoneRoomGetRoomHistoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomGetRoomHistoryResp other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneRoomGetRoomHistoryResp)(this)).RetInfo, ((ZoneRoomGetRoomHistoryResp)(other)).RetInfo)) ? 0 : 5);
					break;
				case 4:
					num = ((other != this) ? 1 : 7);
					break;
				case 5:
					num = ((!((RepeatedField<RoomSvrHistoryInfo>)(history_)).Equals((RepeatedField<RoomSvrHistoryInfo>)(other.history_))) ? 6 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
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
				case 0:
					num2 ^= ((ZoneRoomGetRoomHistoryResp)(this)).RetInfo.GetHashCode();
					goto IL_005a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 1:
					num2 ^= history_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_005a:
					num = 1;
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
						goto __obf_state_1103_default;
			__obf_state_1103_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomGetRoomHistoryResp)(this)).RetInfo));
				goto IL_004c;
			__obf_state_1103_2:
				((RepeatedField<RoomSvrHistoryInfo>)(history_)).WriteTo(ref output, (FieldCodec<RoomSvrHistoryInfo>)(_repeated_history_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1103_1;
				}
				return;
			__obf_state_1103_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1103_0;
				}
				goto IL_004c;
			__obf_state_1103_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004c:
				goto __obf_state_1103_2;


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
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<RoomSvrHistoryInfo>)(history_)).CalculateSize((FieldCodec<RoomSvrHistoryInfo>)(_repeated_history_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomGetRoomHistoryResp)(this)).RetInfo))))));
						goto IL_001e;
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
		public void MergeFrom(ZoneRoomGetRoomHistoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1104_default;
			__obf_state_1104_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1104_1;
				}
				goto IL_0039;
			__obf_state_1104_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1104_2;
				}
				goto IL_004a;
			__obf_state_1104_0:
				((RetInfo)(((ZoneRoomGetRoomHistoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomGetRoomHistoryResp)(other)).RetInfo));
				goto IL_004a;
			__obf_state_1104_1:
				((ZoneRoomGetRoomHistoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0039;
			__obf_state_1104_4:
				{
					((RepeatedField<RoomSvrHistoryInfo>)(history_)).Add((IEnumerable<RoomSvrHistoryInfo>)(other.history_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_1104_0;
			IL_004a:
				goto __obf_state_1104_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomGetRoomHistoryResp)(this)).RetInfo));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0074;
					case 2:
						num = ((num2 != (uint)18) ? 7 : 3);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 2);
						continue;
					case 1:
						((ZoneRoomGetRoomHistoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0074;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 3:
						{
							((RepeatedField<RoomSvrHistoryInfo>)(history_)).AddEntriesFrom(ref input, (FieldCodec<RoomSvrHistoryInfo>)(_repeated_history_codec));
							break;
						}
						IL_0074:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
