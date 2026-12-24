namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpHistoryListResp : IMessage<ZoneFightPvpHistoryListResp>, IMessage, IEquatable<ZoneFightPvpHistoryListResp>, IDeepCloneable<ZoneFightPvpHistoryListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpHistoryListResp> _parser = new MessageParser<ZoneFightPvpHistoryListResp>(() => new ZoneFightPvpHistoryListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int OffsetFieldNumber = 2;

		private int offset_;

		public const int LimintFieldNumber = 3;

		private int limint_;

		public const int TotalCntFieldNumber = 4;

		private int totalCnt_;

		public const int BriefListFieldNumber = 5;

		private static readonly FieldCodec<PvpHistoryBriefInfo> _repeated_briefList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<PvpHistoryBriefInfo>)(PvpHistoryBriefInfo.Parser));

		private readonly RepeatedField<PvpHistoryBriefInfo> briefList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpHistoryListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpHistoryListResp.Descriptor;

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
		public int Offset
		{
			get
			{
				return offset_;
			}
			set
			{
				offset_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Limint
		{
			get
			{
				return limint_;
			}
			set
			{
				limint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalCnt
		{
			get
			{
				return totalCnt_;
			}
			set
			{
				totalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PvpHistoryBriefInfo> BriefList => briefList_;

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListResp()
		{
			briefList_ = new RepeatedField<PvpHistoryBriefInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListResp(ZoneFightPvpHistoryListResp other)
		{
			int num = 1;
			ZoneFightPvpHistoryListResp zoneFightPvpHistoryListResp2 = default;
			ZoneFightPvpHistoryListResp zoneFightPvpHistoryListResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpHistoryListResp zoneFightPvpHistoryListResp3;
				object obj2;
				switch (num)
				{
				case 3:
					zoneFightPvpHistoryListResp3 = zoneFightPvpHistoryListResp2;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneFightPvpHistoryListResp3 = zoneFightPvpHistoryListResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPvpHistoryListResp2 = this;
						num = 3;
					}
					else
					{
						zoneFightPvpHistoryListResp2 = this;
						num = 2;
					}
					break;
				case 0:
					{
						zoneFightPvpHistoryListResp.retInfo_ = (RetInfo)obj;
						offset_ = other.offset_;
						limint_ = other.limint_;
						totalCnt_ = other.totalCnt_;
						briefList_ = ((RepeatedField<PvpHistoryBriefInfo>)(other.briefList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvpHistoryListResp = zoneFightPvpHistoryListResp3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListResp Clone()
		{
			return new ZoneFightPvpHistoryListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpHistoryListResp)(this)).Equals((ZoneFightPvpHistoryListResp)(other as ZoneFightPvpHistoryListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpHistoryListResp other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneFightPvpHistoryListResp)(this)).Offset == ((ZoneFightPvpHistoryListResp)(other)).Offset) ? 12 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 10);
					break;
				case 7:
					num = ((!((RepeatedField<PvpHistoryBriefInfo>)(briefList_)).Equals((RepeatedField<PvpHistoryBriefInfo>)(other.briefList_))) ? 2 : 11);
					break;
				case 8:
					num = ((((ZoneFightPvpHistoryListResp)(this)).TotalCnt == ((ZoneFightPvpHistoryListResp)(other)).TotalCnt) ? 7 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 12:
					num = ((((ZoneFightPvpHistoryListResp)(this)).Limint != ((ZoneFightPvpHistoryListResp)(other)).Limint) ? 4 : 8);
					break;
				case 5:
					num = ((!object.Equals(((ZoneFightPvpHistoryListResp)(this)).RetInfo, ((ZoneFightPvpHistoryListResp)(other)).RetInfo)) ? 3 : 13);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneFightPvpHistoryListResp)(this)).TotalCnt != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b1;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvpHistoryListResp)(this)).RetInfo.GetHashCode()));
					goto IL_0133;
				case 4:
					num2 ^= ((ZoneFightPvpHistoryListResp)(this)).Limint.GetHashCode();
					goto IL_00d6;
				case 0:
					if (((ZoneFightPvpHistoryListResp)(this)).Offset != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0164;
				case 9:
					if (((ZoneFightPvpHistoryListResp)(this)).Limint != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d6;
				case 3:
					num2 ^= ((ZoneFightPvpHistoryListResp)(this)).Offset.GetHashCode();
					goto IL_0164;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0133;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					num2 ^= ((ZoneFightPvpHistoryListResp)(this)).TotalCnt.GetHashCode();
					goto IL_00b1;
				case 1:
					{
						num2 ^= briefList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0133:
					num = 0;
					continue;
					IL_00b1:
					num = 1;
					continue;
					IL_0164:
					num = 9;
					continue;
					IL_00d6:
					num = 7;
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
						goto __obf_state_1070_default;
			__obf_state_1070_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpHistoryListResp)(this)).Limint));
				goto IL_0041;
			__obf_state_1070_4:
				if (((ZoneFightPvpHistoryListResp)(this)).Limint != 0)
				{
					goto __obf_state_1070_0;
				}
				goto IL_0041;
			__obf_state_1070_1:
				if (((ZoneFightPvpHistoryListResp)(this)).Offset != 0)
				{
					goto __obf_state_1070_3;
				}
				goto IL_014f;
			__obf_state_1070_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpHistoryListResp)(this)).TotalCnt));
				goto IL_008f;
			__obf_state_1070_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpHistoryListResp)(this)).RetInfo));
				goto IL_015a;
			__obf_state_1070_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1070_8:
				if (((ZoneFightPvpHistoryListResp)(this)).TotalCnt != 0)
				{
					goto __obf_state_1070_6;
				}
				goto IL_008f;
			__obf_state_1070_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpHistoryListResp)(this)).Offset));
				goto IL_014f;
			__obf_state_1070_9:
				((RepeatedField<PvpHistoryBriefInfo>)(briefList_)).WriteTo(ref output, (FieldCodec<PvpHistoryBriefInfo>)(_repeated_briefList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1070_7;
				}
				return;
			__obf_state_1070_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_1070_5;
					}
					goto IL_015a;
				}
			IL_014f:
				goto __obf_state_1070_4;
			IL_0041:
				goto __obf_state_1070_8;
			IL_015a:
				goto __obf_state_1070_1;
			IL_008f:
				goto __obf_state_1070_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneFightPvpHistoryListResp)(this)).Offset != 0)
					{
						num = 5;
						continue;
					}
					goto IL_017e;
				case 0:
					if (((ZoneFightPvpHistoryListResp)(this)).Limint != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0142;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpHistoryListResp)(this)).TotalCnt));
					goto IL_00c5;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpHistoryListResp)(this)).RetInfo));
					goto IL_008b;
				case 6:
					if (((ZoneFightPvpHistoryListResp)(this)).TotalCnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c5;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpHistoryListResp)(this)).Offset))));
					goto IL_017e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpHistoryListResp)(this)).Limint));
					goto IL_0142;
				case 9:
					num2 += ((RepeatedField<PvpHistoryBriefInfo>)(briefList_)).CalculateSize((FieldCodec<PvpHistoryBriefInfo>)(_repeated_briefList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_008b;
					}
					IL_017e:
					num = 0;
					continue;
					IL_0142:
					num = 6;
					continue;
					IL_008b:
					num = 7;
					continue;
					IL_00c5:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpHistoryListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1071_default;
			__obf_state_1071_8:
				if (((ZoneFightPvpHistoryListResp)(other)).Limint != 0)
				{
					goto __obf_state_1071_4;
				}
				goto IL_00e9;
			__obf_state_1071_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1071_9;
				}
				goto IL_0084;
			__obf_state_1071_2:
				if (((ZoneFightPvpHistoryListResp)(other)).Offset != 0)
				{
					goto __obf_state_1071_0;
				}
				goto IL_0111;
			__obf_state_1071_9:
				if (retInfo_ == null)
				{
					goto __obf_state_1071_3;
				}
				goto IL_0132;
			__obf_state_1071_4:
				((ZoneFightPvpHistoryListResp)(this)).Limint = (((ZoneFightPvpHistoryListResp)(other)).Limint);
				goto IL_00e9;
			__obf_state_1071_6:
				((ZoneFightPvpHistoryListResp)(this)).TotalCnt = (((ZoneFightPvpHistoryListResp)(other)).TotalCnt);
				goto IL_007c;
			__obf_state_1071_3:
				((ZoneFightPvpHistoryListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0132;
			__obf_state_1071_1:
				if (((ZoneFightPvpHistoryListResp)(other)).TotalCnt != 0)
				{
					goto __obf_state_1071_6;
				}
				goto IL_007c;
			__obf_state_1071_7:
				((RetInfo)(((ZoneFightPvpHistoryListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpHistoryListResp)(other)).RetInfo));
				goto IL_0084;
			__obf_state_1071_0:
				((ZoneFightPvpHistoryListResp)(this)).Offset = (((ZoneFightPvpHistoryListResp)(other)).Offset);
				goto IL_0111;
			__obf_state_1071_10:
				{
					((RepeatedField<PvpHistoryBriefInfo>)(briefList_)).Add((IEnumerable<PvpHistoryBriefInfo>)(other.briefList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e9:
				goto __obf_state_1071_1;
			IL_007c:
				goto __obf_state_1071_10;
			IL_0084:
				goto __obf_state_1071_2;
			IL_0132:
				goto __obf_state_1071_7;
			IL_0111:
				goto __obf_state_1071_8;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneFightPvpHistoryListResp)(this)).Limint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneFightPvpHistoryListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01be;
					default:
						num = ((num2 > (uint)16) ? 10 : 11);
						continue;
					case 13:
						((RepeatedField<PvpHistoryBriefInfo>)(briefList_)).AddEntriesFrom(ref input, (FieldCodec<PvpHistoryBriefInfo>)(_repeated_briefList_codec));
						break;
					case 10:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_00b0;
						}
						num = 0;
						continue;
					case 14:
						((ZoneFightPvpHistoryListResp)(this)).TotalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpHistoryListResp)(this)).RetInfo));
						break;
					case 0:
						((ZoneFightPvpHistoryListResp)(this)).Offset = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 9 : 5);
						continue;
					case 3:
						if (num2 == (uint)(42))
						{
							num = 13;
							continue;
						}
						goto IL_00b0;
					case 9:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_01be;
					case 6:
						{
							num = ((num2 != (uint)32) ? 3 : 14);
							continue;
						}
						IL_01be:
						num = 7;
						continue;
						IL_00b0:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
