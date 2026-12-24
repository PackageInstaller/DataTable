namespace Vcm.Protocol
{
	public sealed class ZoneRoomGetRoomHistoryDetailResp : IMessage<ZoneRoomGetRoomHistoryDetailResp>, IMessage, IEquatable<ZoneRoomGetRoomHistoryDetailResp>, IDeepCloneable<ZoneRoomGetRoomHistoryDetailResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomGetRoomHistoryDetailResp> _parser = new MessageParser<ZoneRoomGetRoomHistoryDetailResp>(() => new ZoneRoomGetRoomHistoryDetailResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DetailFieldNumber = 2;

		private RoomSvrHistoryInfo detail_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomGetRoomHistoryDetailResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomGetRoomHistoryDetailResp.Descriptor;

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
		public RoomSvrHistoryInfo Detail
		{
			get
			{
				return detail_;
			}
			set
			{
				detail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailResp(ZoneRoomGetRoomHistoryDetailResp other)
		{
			int num = 2;
			ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp3 = default;
			ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp5 = default;
			ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp4 = default;
			object obj3 = default;
			ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp6;
				object obj4;
				ZoneRoomGetRoomHistoryDetailResp zoneRoomGetRoomHistoryDetailResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneRoomGetRoomHistoryDetailResp3 = this;
						num = 4;
					}
					else
					{
						zoneRoomGetRoomHistoryDetailResp3 = this;
						num = 1;
					}
					break;
				case 6:
					zoneRoomGetRoomHistoryDetailResp6 = zoneRoomGetRoomHistoryDetailResp5;
					obj4 = null;
					goto IL_00c4;
				case 4:
					zoneRoomGetRoomHistoryDetailResp2 = zoneRoomGetRoomHistoryDetailResp3;
					obj2 = null;
					goto IL_009d;
				case 5:
					zoneRoomGetRoomHistoryDetailResp6 = zoneRoomGetRoomHistoryDetailResp5;
					obj4 = ((RoomSvrHistoryInfo)(other.detail_)).Clone();
					goto IL_00c4;
				case 3:
					zoneRoomGetRoomHistoryDetailResp4.retInfo_ = (RetInfo)obj3;
					if (other.detail_ == null)
					{
						zoneRoomGetRoomHistoryDetailResp5 = this;
						num = 6;
					}
					else
					{
						zoneRoomGetRoomHistoryDetailResp5 = this;
						num = 5;
					}
					break;
				case 1:
					zoneRoomGetRoomHistoryDetailResp2 = zoneRoomGetRoomHistoryDetailResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					{
						zoneRoomGetRoomHistoryDetailResp.detail_ = (RoomSvrHistoryInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj4;
					zoneRoomGetRoomHistoryDetailResp = zoneRoomGetRoomHistoryDetailResp6;
					num = 0;
					break;
					IL_009d:
					obj3 = obj2;
					zoneRoomGetRoomHistoryDetailResp4 = zoneRoomGetRoomHistoryDetailResp2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailResp Clone()
		{
			return new ZoneRoomGetRoomHistoryDetailResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomGetRoomHistoryDetailResp)(this)).Equals((ZoneRoomGetRoomHistoryDetailResp)(other as ZoneRoomGetRoomHistoryDetailResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomGetRoomHistoryDetailResp other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (object.Equals(((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail, ((ZoneRoomGetRoomHistoryDetailResp)(other)).Detail) ? 3 : 0);
					break;
				case 6:
					num = (object.Equals(((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo, ((ZoneRoomGetRoomHistoryDetailResp)(other)).RetInfo) ? 4 : 2);
					break;
				case 5:
					num = ((other != this) ? 6 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo.GetHashCode();
					goto IL_0026;
				case 2:
					if (detail_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b6;
				case 4:
					num2 ^= ((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail.GetHashCode();
					goto IL_00b6;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00b6:
					num = 5;
					continue;
					IL_0026:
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
						goto __obf_state_1112_default;
			__obf_state_1112_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo));
				goto IL_005d;
			__obf_state_1112_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1112_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1112_0;
				}
				return;
			__obf_state_1112_1:
				if (detail_ != null)
				{
					goto __obf_state_1112_2;
				}
				goto IL_00a1;
			__obf_state_1112_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1112_3;
				}
				goto IL_005d;
			__obf_state_1112_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail));
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_1112_5;
			IL_005d:
				goto __obf_state_1112_1;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail))));
					goto IL_0026;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo));
					goto IL_002e;
				case 0:
					{
						if (detail_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
					num = 5;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomGetRoomHistoryDetailResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1113_default;
			__obf_state_1113_3:
				((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_012e;
			__obf_state_1113_4:
				((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail = (RoomSvrHistoryInfo)(new RoomSvrHistoryInfo());
				goto IL_008b;
			__obf_state_1113_7:
				((RetInfo)(((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomGetRoomHistoryDetailResp)(other)).RetInfo));
				goto IL_0123;
			__obf_state_1113_2:
				((RoomSvrHistoryInfo)(((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail)).MergeFrom((RoomSvrHistoryInfo)(((ZoneRoomGetRoomHistoryDetailResp)(other)).Detail));
				goto IL_00c3;
			__obf_state_1113_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1113_8;
				}
				goto IL_0123;
			__obf_state_1113_5:
				if (detail_ == null)
				{
					goto __obf_state_1113_4;
				}
				goto IL_008b;
			__obf_state_1113_8:
				if (retInfo_ == null)
				{
					goto __obf_state_1113_3;
				}
				goto IL_012e;
			__obf_state_1113_1:
				if (other.detail_ != null)
				{
					goto __obf_state_1113_5;
				}
				goto IL_00c3;
			__obf_state_1113_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008b:
				goto __obf_state_1113_2;
			IL_012e:
				goto __obf_state_1113_7;
			IL_00c3:
				goto __obf_state_1113_0;
			IL_0123:
				goto __obf_state_1113_1;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (detail_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_005a;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail));
						break;
					case 5:
						((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00f3;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomGetRoomHistoryDetailResp)(this)).RetInfo));
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00f3;
					case 1:
						num = ((num2 != (uint)18) ? 6 : 8);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 4:
						{
							((ZoneRoomGetRoomHistoryDetailResp)(this)).Detail = (RoomSvrHistoryInfo)(new RoomSvrHistoryInfo());
							goto IL_005a;
						}
						IL_00f3:
						num = 2;
						continue;
						IL_005a:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
