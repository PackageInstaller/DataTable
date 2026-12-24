namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardBriefInfoResp : IMessage<ZoneMemoryCardBriefInfoResp>, IMessage, IEquatable<ZoneMemoryCardBriefInfoResp>, IDeepCloneable<ZoneMemoryCardBriefInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardBriefInfoResp> _parser = new MessageParser<ZoneMemoryCardBriefInfoResp>(() => new ZoneMemoryCardBriefInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TotalCountFieldNumber = 2;

		private int totalCount_;

		public const int MemoryCardDetailListFieldNumber = 11;

		private static readonly FieldCodec<ZoneMemoryCardDetailMsg> _repeated_memoryCardDetailList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneMemoryCardDetailMsg>)(ZoneMemoryCardDetailMsg.Parser));

		private readonly RepeatedField<ZoneMemoryCardDetailMsg> memoryCardDetailList_;

		public const int MemoryCardIndexListFieldNumber = 12;

		private static readonly FieldCodec<ZoneMemoryCardBriefInfo> _repeated_memoryCardIndexList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneMemoryCardBriefInfo>)(ZoneMemoryCardBriefInfo.Parser));

		private readonly RepeatedField<ZoneMemoryCardBriefInfo> memoryCardIndexList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardBriefInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardBriefInfoResp.Descriptor;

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
		public int TotalCount
		{
			get
			{
				return totalCount_;
			}
			set
			{
				totalCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneMemoryCardDetailMsg> MemoryCardDetailList => memoryCardDetailList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneMemoryCardBriefInfo> MemoryCardIndexList => memoryCardIndexList_;

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoResp()
		{
			memoryCardDetailList_ = new RepeatedField<ZoneMemoryCardDetailMsg>();
			memoryCardIndexList_ = new RepeatedField<ZoneMemoryCardBriefInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoResp(ZoneMemoryCardBriefInfoResp other)
		{
			int num = 1;
			ZoneMemoryCardBriefInfoResp zoneMemoryCardBriefInfoResp3 = default;
			ZoneMemoryCardBriefInfoResp zoneMemoryCardBriefInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardBriefInfoResp zoneMemoryCardBriefInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneMemoryCardBriefInfoResp2 = zoneMemoryCardBriefInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneMemoryCardBriefInfoResp2 = zoneMemoryCardBriefInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneMemoryCardBriefInfoResp.retInfo_ = (RetInfo)obj;
						totalCount_ = other.totalCount_;
						memoryCardDetailList_ = ((RepeatedField<ZoneMemoryCardDetailMsg>)(other.memoryCardDetailList_)).Clone();
						memoryCardIndexList_ = ((RepeatedField<ZoneMemoryCardBriefInfo>)(other.memoryCardIndexList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMemoryCardBriefInfoResp = zoneMemoryCardBriefInfoResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMemoryCardBriefInfoResp3 = this;
					num = 3;
				}
				else
				{
					zoneMemoryCardBriefInfoResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoResp Clone()
		{
			return new ZoneMemoryCardBriefInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardBriefInfoResp)(this)).Equals((ZoneMemoryCardBriefInfoResp)(other as ZoneMemoryCardBriefInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardBriefInfoResp other)
		{
			int num = ((other == null) ? 10 : 8);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 8:
					num = ((other != this) ? 7 : 11);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardDetailList_)).Equals((RepeatedField<ZoneMemoryCardDetailMsg>)(other.memoryCardDetailList_))) ? 5 : 2);
					break;
				case 6:
					num = ((((ZoneMemoryCardBriefInfoResp)(this)).TotalCount != ((ZoneMemoryCardBriefInfoResp)(other)).TotalCount) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((ZoneMemoryCardBriefInfoResp)(this)).RetInfo, ((ZoneMemoryCardBriefInfoResp)(other)).RetInfo)) ? 4 : 6);
					break;
				case 2:
					num = ((!((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardIndexList_)).Equals((RepeatedField<ZoneMemoryCardBriefInfo>)(other.memoryCardIndexList_))) ? 3 : 9);
					break;
				case 9:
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
				case 4:
					num2 ^= ((ZoneMemoryCardBriefInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00e4;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (memoryCardDetailList_.GetHashCode()));
					num2 ^= memoryCardIndexList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((ZoneMemoryCardBriefInfoResp)(this)).TotalCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e4;
				case 1:
					{
						num2 ^= ((ZoneMemoryCardBriefInfoResp)(this)).TotalCount.GetHashCode();
						goto IL_0088;
					}
					IL_0088:
					num = 5;
					continue;
					IL_00e4:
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
						goto __obf_state_979_default;
			__obf_state_979_5:
				if (((ZoneMemoryCardBriefInfoResp)(this)).TotalCount != 0)
				{
					goto __obf_state_979_4;
				}
				goto IL_00ee;
			__obf_state_979_default:
				if (retInfo_ != null)
				{
					goto __obf_state_979_3;
				}
				goto IL_0048;
			__obf_state_979_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardBriefInfoResp)(this)).RetInfo));
				goto IL_0048;
			__obf_state_979_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfoResp)(this)).TotalCount));
				goto IL_00ee;
			__obf_state_979_1:
				((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardDetailList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardDetailList_codec));
				((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardIndexList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardIndexList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_979_0;
				}
				return;
			__obf_state_979_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00ee:
				goto __obf_state_979_1;
			IL_0048:
				goto __obf_state_979_5;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfoResp)(this)).TotalCount));
					goto IL_009c;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0122;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardDetailList_)).CalculateSize((FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardDetailList_codec));
					num2 += ((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardIndexList_)).CalculateSize((FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardIndexList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardBriefInfoResp)(this)).RetInfo))));
					goto IL_0122;
				case 5:
					{
						if (((ZoneMemoryCardBriefInfoResp)(this)).TotalCount != 0)
						{
							num = 1;
							continue;
						}
						goto IL_009c;
					}
					IL_0122:
					num = 5;
					continue;
					IL_009c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardBriefInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_980_default;
			__obf_state_980_3:
				if (retInfo_ == null)
				{
					goto __obf_state_980_1;
				}
				goto IL_004f;
			__obf_state_980_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_980_3;
				}
				goto IL_003f;
			__obf_state_980_5:
				if (((ZoneMemoryCardBriefInfoResp)(other)).TotalCount != 0)
				{
					goto __obf_state_980_4;
				}
				goto IL_0037;
			__obf_state_980_0:
				((RetInfo)(((ZoneMemoryCardBriefInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardBriefInfoResp)(other)).RetInfo));
				goto IL_003f;
			__obf_state_980_1:
				((ZoneMemoryCardBriefInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004f;
			__obf_state_980_4:
				((ZoneMemoryCardBriefInfoResp)(this)).TotalCount = (((ZoneMemoryCardBriefInfoResp)(other)).TotalCount);
				goto IL_0037;
			__obf_state_980_6:
				{
					((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardDetailList_)).Add((IEnumerable<ZoneMemoryCardDetailMsg>)(other.memoryCardDetailList_));
					((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardIndexList_)).Add((IEnumerable<ZoneMemoryCardBriefInfo>)(other.memoryCardIndexList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_980_6;
			IL_004f:
				goto __obf_state_980_0;
			IL_003f:
				goto __obf_state_980_5;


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
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_015b;
						}
						num = 11;
						continue;
					case 9:
						((ZoneMemoryCardBriefInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01aa;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 > (uint)16) ? 4 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)(10)) ? 7 : 10);
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardBriefInfoResp)(this)).RetInfo));
						break;
					case 10:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_01aa;
					case 8:
						((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardDetailList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardDetailList_codec));
						break;
					case 11:
						((ZoneMemoryCardBriefInfoResp)(this)).TotalCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardIndexList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardIndexList_codec));
						break;
					case 6:
						if (num2 != (uint)98)
						{
							goto IL_015b;
						}
						num = 12;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							num = ((num2 == (uint)90) ? 8 : 6);
							continue;
						}
						IL_01aa:
						num = 5;
						continue;
						IL_015b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
