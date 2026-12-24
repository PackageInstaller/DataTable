namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInfoBoardResp : IMessage<ZoneCultivateInfoBoardResp>, IMessage, IEquatable<ZoneCultivateInfoBoardResp>, IDeepCloneable<ZoneCultivateInfoBoardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInfoBoardResp> _parser = new MessageParser<ZoneCultivateInfoBoardResp>(() => new ZoneCultivateInfoBoardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AssistCardListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateInfoBoardAssistCardInfo> _repeated_assistCardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateInfoBoardAssistCardInfo>)(ZoneCultivateInfoBoardAssistCardInfo.Parser));

		private readonly RepeatedField<ZoneCultivateInfoBoardAssistCardInfo> assistCardList_;

		public const int MatchRecordListFieldNumber = 3;

		private static readonly FieldCodec<ZoneMemoryCardBriefInfo> _repeated_matchRecordList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ZoneMemoryCardBriefInfo>)(ZoneMemoryCardBriefInfo.Parser));

		private readonly RepeatedField<ZoneMemoryCardBriefInfo> matchRecordList_;

		public const int ChessCardListFieldNumber = 4;

		private static readonly FieldCodec<ZoneCultivateInfoBoardChessCardInfo> _repeated_chessCardList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ZoneCultivateInfoBoardChessCardInfo>)(ZoneCultivateInfoBoardChessCardInfo.Parser));

		private readonly RepeatedField<ZoneCultivateInfoBoardChessCardInfo> chessCardList_;

		public const int ChessBagIdFieldNumber = 11;

		private int chessBagId_;

		public const int ChessBagInfoFieldNumber = 12;

		private ZoneChessBagBagInfo chessBagInfo_;

		public const int IsPrivilegeChessBagFieldNumber = 13;

		private bool isPrivilegeChessBag_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInfoBoardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-246486711), (-246486657))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInfoBoardResp.Descriptor;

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
		public RepeatedField<ZoneCultivateInfoBoardAssistCardInfo> AssistCardList => assistCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneMemoryCardBriefInfo> MatchRecordList => matchRecordList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateInfoBoardChessCardInfo> ChessCardList => chessCardList_;

		[DebuggerNonUserCode]
		public int ChessBagId
		{
			get
			{
				return chessBagId_;
			}
			set
			{
				chessBagId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagBagInfo ChessBagInfo
		{
			get
			{
				return chessBagInfo_;
			}
			set
			{
				chessBagInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsPrivilegeChessBag
		{
			get
			{
				return isPrivilegeChessBag_;
			}
			set
			{
				isPrivilegeChessBag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardResp()
		{
			assistCardList_ = new RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>();
			matchRecordList_ = new RepeatedField<ZoneMemoryCardBriefInfo>();
			chessCardList_ = new RepeatedField<ZoneCultivateInfoBoardChessCardInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardResp(ZoneCultivateInfoBoardResp other)
		{
			int num = 1;
			ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp5 = default;
			ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp3 = default;
			ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp4 = default;
			object obj3 = default;
			ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp6;
				object obj4;
				ZoneCultivateInfoBoardResp zoneCultivateInfoBoardResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateInfoBoardResp6 = zoneCultivateInfoBoardResp5;
					obj4 = null;
					goto IL_0121;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateInfoBoardResp3 = this;
						num = 5;
					}
					else
					{
						zoneCultivateInfoBoardResp3 = this;
						num = 2;
					}
					break;
				case 2:
					zoneCultivateInfoBoardResp2 = zoneCultivateInfoBoardResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00fa;
				case 6:
					zoneCultivateInfoBoardResp6 = zoneCultivateInfoBoardResp5;
					obj4 = ((ZoneChessBagBagInfo)(other.chessBagInfo_)).Clone();
					goto IL_0121;
				case 4:
					zoneCultivateInfoBoardResp4.retInfo_ = (RetInfo)obj3;
					assistCardList_ = ((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(other.assistCardList_)).Clone();
					matchRecordList_ = ((RepeatedField<ZoneMemoryCardBriefInfo>)(other.matchRecordList_)).Clone();
					chessCardList_ = ((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(other.chessCardList_)).Clone();
					chessBagId_ = other.chessBagId_;
					if (other.chessBagInfo_ == null)
					{
						zoneCultivateInfoBoardResp5 = this;
						num = 3;
					}
					else
					{
						zoneCultivateInfoBoardResp5 = this;
						num = 6;
					}
					break;
				case 5:
					zoneCultivateInfoBoardResp2 = zoneCultivateInfoBoardResp3;
					obj2 = null;
					goto IL_00fa;
				case 0:
					{
						zoneCultivateInfoBoardResp.chessBagInfo_ = (ZoneChessBagBagInfo)obj;
						isPrivilegeChessBag_ = other.isPrivilegeChessBag_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0121:
					obj = obj4;
					zoneCultivateInfoBoardResp = zoneCultivateInfoBoardResp6;
					num = 0;
					break;
					IL_00fa:
					obj3 = obj2;
					zoneCultivateInfoBoardResp4 = zoneCultivateInfoBoardResp2;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardResp Clone()
		{
			return new ZoneCultivateInfoBoardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInfoBoardResp)(this)).Equals((ZoneCultivateInfoBoardResp)(other as ZoneCultivateInfoBoardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInfoBoardResp other)
		{
			int num = ((other == null) ? 9 : 16);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = (object.Equals(((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo, ((ZoneCultivateInfoBoardResp)(other)).ChessBagInfo) ? 0 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 15:
					num = (((RepeatedField<ZoneMemoryCardBriefInfo>)(matchRecordList_)).Equals((RepeatedField<ZoneMemoryCardBriefInfo>)(other.matchRecordList_)) ? 1 : 4);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(chessCardList_)).Equals((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(other.chessCardList_))) ? 14 : 10);
					break;
				case 3:
					num = (object.Equals(((ZoneCultivateInfoBoardResp)(this)).RetInfo, ((ZoneCultivateInfoBoardResp)(other)).RetInfo) ? 8 : 11);
					break;
				case 8:
					num = ((!((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(assistCardList_)).Equals((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(other.assistCardList_))) ? 17 : 15);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((ZoneCultivateInfoBoardResp)(this)).ChessBagId != ((ZoneCultivateInfoBoardResp)(other)).ChessBagId) ? 5 : 13);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag != ((ZoneCultivateInfoBoardResp)(other)).IsPrivilegeChessBag) ? 7 : 12);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((other != this) ? 3 : 6);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= assistCardList_.GetHashCode();
					num2 ^= matchRecordList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (chessCardList_.GetHashCode()));
					if (((ZoneCultivateInfoBoardResp)(this)).ChessBagId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0122;
				case 7:
					num2 ^= ((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag.GetHashCode();
					goto IL_0041;
				case 0:
					if (((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag)
					{
						num = 7;
						continue;
					}
					goto IL_0041;
				case 1:
					if (chessBagInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0049;
				case 9:
					num2 ^= ((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo.GetHashCode();
					goto IL_0049;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_010c;
				case 8:
					num2 ^= ((ZoneCultivateInfoBoardResp)(this)).RetInfo.GetHashCode();
					goto IL_010c;
				case 4:
					num2 ^= ((ZoneCultivateInfoBoardResp)(this)).ChessBagId.GetHashCode();
					goto IL_0122;
				case 2:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0041:
					num = 2;
					continue;
					IL_010c:
					num = 3;
					continue;
					IL_0049:
					num = 0;
					continue;
					IL_0122:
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
						goto __obf_state_696_default;
			__obf_state_696_8:
				((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(assistCardList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateInfoBoardAssistCardInfo>)(_repeated_assistCardList_codec));
				((RepeatedField<ZoneMemoryCardBriefInfo>)(matchRecordList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_matchRecordList_codec));
				((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(chessCardList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateInfoBoardChessCardInfo>)(_repeated_chessCardList_codec));
				if (((ZoneCultivateInfoBoardResp)(this)).ChessBagId != 0)
				{
					goto __obf_state_696_0;
				}
				goto IL_01d6;
			__obf_state_696_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo));
				goto IL_008d;
			__obf_state_696_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoBoardResp)(this)).RetInfo));
				goto IL_0104;
			__obf_state_696_default:
				if (retInfo_ != null)
				{
					goto __obf_state_696_1;
				}
				goto IL_0104;
			__obf_state_696_4:
				if (((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag)
				{
					goto __obf_state_696_7;
				}
				goto IL_01e1;
			__obf_state_696_6:
				if (chessBagInfo_ != null)
				{
					goto __obf_state_696_3;
				}
				goto IL_008d;
			__obf_state_696_5:
				if (_unknownFields != null)
				{
					goto __obf_state_696_9;
				}
				return;
			__obf_state_696_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_696_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01e1;
			__obf_state_696_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfoBoardResp)(this)).ChessBagId));
					goto IL_01d6;
				}
			IL_008d:
				goto __obf_state_696_4;
			IL_01e1:
				goto __obf_state_696_5;
			IL_01d6:
				goto __obf_state_696_6;
			IL_0104:
				goto __obf_state_696_8;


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
				case 0:
					num2 += 2;
					goto IL_00d0;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoBoardResp)(this)).RetInfo));
					goto IL_0069;
				case 5:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					num2 += ((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(assistCardList_)).CalculateSize((FieldCodec<ZoneCultivateInfoBoardAssistCardInfo>)(_repeated_assistCardList_codec));
					num2 += ((RepeatedField<ZoneMemoryCardBriefInfo>)(matchRecordList_)).CalculateSize((FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_matchRecordList_codec));
					num2 += ((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(chessCardList_)).CalculateSize((FieldCodec<ZoneCultivateInfoBoardChessCardInfo>)(_repeated_chessCardList_codec));
					if (((ZoneCultivateInfoBoardResp)(this)).ChessBagId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_004b;
				case 3:
					if (((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag)
					{
						num = 0;
						continue;
					}
					goto IL_00d0;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo));
					goto IL_00db;
				case 2:
					if (chessBagInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00db;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfoBoardResp)(this)).ChessBagId));
						goto IL_004b;
					}
					IL_00db:
					num = 3;
					continue;
					IL_00d0:
					num = 5;
					continue;
					IL_0069:
					num = 6;
					continue;
					IL_004b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInfoBoardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_697_default;
			__obf_state_697_0:
				((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag = ((((ZoneCultivateInfoBoardResp)(other)).IsPrivilegeChessBag ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01d6;
			__obf_state_697_5:
				if (retInfo_ == null)
				{
					goto __obf_state_697_12;
				}
				goto IL_0196;
			__obf_state_697_1:
				((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo = (ZoneChessBagBagInfo)(new ZoneChessBagBagInfo());
				goto IL_005a;
			__obf_state_697_3:
				((ZoneCultivateInfoBoardResp)(this)).ChessBagId = (((ZoneCultivateInfoBoardResp)(other)).ChessBagId);
				goto IL_0202;
			__obf_state_697_2:
				if (other.chessBagInfo_ != null)
				{
					goto __obf_state_697_8;
				}
				goto IL_0052;
			__obf_state_697_11:
				((RetInfo)(((ZoneCultivateInfoBoardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateInfoBoardResp)(other)).RetInfo));
				goto IL_007d;
			__obf_state_697_12:
				((ZoneCultivateInfoBoardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0196;
			__obf_state_697_7:
				if (((ZoneCultivateInfoBoardResp)(other)).IsPrivilegeChessBag)
				{
					goto __obf_state_697_0;
				}
				goto IL_01d6;
			__obf_state_697_10:
				((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(assistCardList_)).Add((IEnumerable<ZoneCultivateInfoBoardAssistCardInfo>)(other.assistCardList_));
				((RepeatedField<ZoneMemoryCardBriefInfo>)(matchRecordList_)).Add((IEnumerable<ZoneMemoryCardBriefInfo>)(other.matchRecordList_));
				((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(chessCardList_)).Add((IEnumerable<ZoneCultivateInfoBoardChessCardInfo>)(other.chessCardList_));
				if (((ZoneCultivateInfoBoardResp)(other)).ChessBagId != 0)
				{
					goto __obf_state_697_3;
				}
				goto IL_0202;
			__obf_state_697_8:
				if (chessBagInfo_ == null)
				{
					goto __obf_state_697_1;
				}
				goto IL_005a;
			__obf_state_697_9:
				((ZoneChessBagBagInfo)(((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo)).MergeFrom((ZoneChessBagBagInfo)(((ZoneCultivateInfoBoardResp)(other)).ChessBagInfo));
				goto IL_0052;
			__obf_state_697_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_697_5;
				}
				goto IL_007d;
			__obf_state_697_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_697_9;
			IL_01d6:
				goto __obf_state_697_6;
			IL_0196:
				goto __obf_state_697_11;
			IL_007d:
				goto __obf_state_697_10;
			IL_0052:
				goto __obf_state_697_7;
			IL_0202:
				goto __obf_state_697_2;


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
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)(26))
						{
							goto IL_0108;
						}
						num = 20;
						continue;
					case 19:
						num = ((num2 > (uint)(88)) ? 13 : 1);
						continue;
					case 18:
						((ZoneCultivateInfoBoardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0290;
					case 10:
						((ZoneCultivateInfoBoardResp)(this)).IsPrivilegeChessBag = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 9:
						num = ((num2 == (uint)18) ? 2 : 0);
						continue;
					case 14:
						if (chessBagInfo_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_02c1;
					case 1:
						num = ((num2 == (uint)34) ? 17 : 7);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoBoardResp)(this)).RetInfo));
						break;
					case 12:
						if (num2 == (uint)104)
						{
							num = 10;
							continue;
						}
						goto IL_0108;
					case 5:
						if (retInfo_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_0290;
					default:
						num = ((num2 > (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 19 : 11);
						continue;
					case 16:
						((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo = (ZoneChessBagBagInfo)(new ZoneChessBagBagInfo());
						goto IL_02c1;
					case 7:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_0108;
						}
						num = 4;
						continue;
					case 17:
						((RepeatedField<ZoneCultivateInfoBoardChessCardInfo>)(chessCardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateInfoBoardChessCardInfo>)(_repeated_chessCardList_codec));
						break;
					case 20:
						((RepeatedField<ZoneMemoryCardBriefInfo>)(matchRecordList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_matchRecordList_codec));
						break;
					case 4:
						((ZoneCultivateInfoBoardResp)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)98) ? 12 : 14);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoBoardResp)(this)).ChessBagInfo));
						break;
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<ZoneCultivateInfoBoardAssistCardInfo>)(assistCardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateInfoBoardAssistCardInfo>)(_repeated_assistCardList_codec));
						break;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 11:
						{
							num = ((num2 == (uint)(10)) ? 5 : 9);
							continue;
						}
						IL_0290:
						num = 6;
						continue;
						IL_02c1:
						num = 8;
						continue;
						IL_0108:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
