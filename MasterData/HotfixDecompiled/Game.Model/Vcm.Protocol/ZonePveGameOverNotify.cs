namespace Vcm.Protocol
{
	public sealed class ZonePveGameOverNotify : IMessage<ZonePveGameOverNotify>, IMessage, IEquatable<ZonePveGameOverNotify>, IDeepCloneable<ZonePveGameOverNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZonePveGameOverNotify> _parser = new MessageParser<ZonePveGameOverNotify>(() => new ZonePveGameOverNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ResultFieldNumber = 2;

		private int result_;

		public const int GameIdFieldNumber = 3;

		private uint gameId_;

		public const int GameSidFieldNumber = 4;

		private ulong gameSid_;

		public const int PlayerFightDetailsFieldNumber = 5;

		private static readonly FieldCodec<PlayerFightDetail> _repeated_playerFightDetails_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-890109571), (890109613))), (MessageParser<PlayerFightDetail>)(PlayerFightDetail.Parser));

		private readonly RepeatedField<PlayerFightDetail> playerFightDetails_;

		public const int ExtraParamFieldNumber = 23;

		private PveEndRespExtraParam extraParam_;

		[DebuggerNonUserCode]
		public static MessageParser<ZonePveGameOverNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZonePveGameOverNotify.Descriptor;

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
		public int Result
		{
			get
			{
				return result_;
			}
			set
			{
				result_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint GameId
		{
			get
			{
				return gameId_;
			}
			set
			{
				gameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong GameSid
		{
			get
			{
				return gameSid_;
			}
			set
			{
				gameSid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerFightDetail> PlayerFightDetails => playerFightDetails_;

		[DebuggerNonUserCode]
		public PveEndRespExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZonePveGameOverNotify()
		{
			playerFightDetails_ = new RepeatedField<PlayerFightDetail>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZonePveGameOverNotify(ZonePveGameOverNotify other)
		{
			int num = 1;
			ZonePveGameOverNotify zonePveGameOverNotify5 = default;
			ZonePveGameOverNotify zonePveGameOverNotify3 = default;
			ZonePveGameOverNotify zonePveGameOverNotify2 = default;
			object obj2 = default;
			ZonePveGameOverNotify zonePveGameOverNotify = default;
			object obj = default;
			while (true)
			{
				ZonePveGameOverNotify zonePveGameOverNotify4;
				object obj3;
				ZonePveGameOverNotify zonePveGameOverNotify6;
				object obj4;
				switch (num)
				{
				case 0:
					zonePveGameOverNotify4 = zonePveGameOverNotify5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e6;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zonePveGameOverNotify5 = this;
						num = 3;
					}
					else
					{
						zonePveGameOverNotify5 = this;
						num = 0;
					}
					break;
				case 4:
					zonePveGameOverNotify6 = zonePveGameOverNotify3;
					obj4 = null;
					goto IL_010d;
				case 6:
					zonePveGameOverNotify6 = zonePveGameOverNotify3;
					obj4 = ((PveEndRespExtraParam)(other.extraParam_)).Clone();
					goto IL_010d;
				case 3:
					zonePveGameOverNotify4 = zonePveGameOverNotify5;
					obj3 = null;
					goto IL_00e6;
				case 5:
					zonePveGameOverNotify2.retInfo_ = (RetInfo)obj2;
					result_ = other.result_;
					gameId_ = other.gameId_;
					gameSid_ = other.gameSid_;
					playerFightDetails_ = ((RepeatedField<PlayerFightDetail>)(other.playerFightDetails_)).Clone();
					if (other.extraParam_ == null)
					{
						zonePveGameOverNotify3 = this;
						num = 4;
					}
					else
					{
						zonePveGameOverNotify3 = this;
						num = 6;
					}
					break;
				case 2:
					{
						zonePveGameOverNotify.extraParam_ = (PveEndRespExtraParam)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e6:
					obj2 = obj3;
					zonePveGameOverNotify2 = zonePveGameOverNotify4;
					num = 5;
					break;
					IL_010d:
					obj = obj4;
					zonePveGameOverNotify = zonePveGameOverNotify6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZonePveGameOverNotify Clone()
		{
			return new ZonePveGameOverNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZonePveGameOverNotify)(this)).Equals((ZonePveGameOverNotify)(other as ZonePveGameOverNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZonePveGameOverNotify other)
		{
			int num = ((other != null) ? 4 : 12);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZonePveGameOverNotify)(this)).GameSid != ((ZonePveGameOverNotify)(other)).GameSid) ? 2 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<PlayerFightDetail>)(playerFightDetails_)).Equals((RepeatedField<PlayerFightDetail>)(other.playerFightDetails_))) ? 5 : 10);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZonePveGameOverNotify)(this)).GameId == ((ZonePveGameOverNotify)(other)).GameId) ? 9 : 0);
					break;
				case 11:
					return (byte)(1) != 0;
				case 10:
					num = (object.Equals(((ZonePveGameOverNotify)(this)).ExtraParam, ((ZonePveGameOverNotify)(other)).ExtraParam) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((ZonePveGameOverNotify)(this)).RetInfo, ((ZonePveGameOverNotify)(other)).RetInfo)) ? 13 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZonePveGameOverNotify)(this)).Result != ((ZonePveGameOverNotify)(other)).Result) ? 14 : 15);
					break;
				case 4:
					num = ((other != this) ? 7 : 11);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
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
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZonePveGameOverNotify)(this)).Result.GetHashCode()));
					goto IL_010e;
				case 4:
					num2 ^= ((ZonePveGameOverNotify)(this)).RetInfo.GetHashCode();
					goto IL_0177;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((ZonePveGameOverNotify)(this)).Result != 0)
					{
						num = 10;
						continue;
					}
					goto IL_010e;
				case 2:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (playerFightDetails_.GetHashCode()));
					if (extraParam_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0043;
				case 3:
					if (((ZonePveGameOverNotify)(this)).GameId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0088;
				case 9:
					num2 ^= ((ZonePveGameOverNotify)(this)).GameId.GetHashCode();
					goto IL_0088;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZonePveGameOverNotify)(this)).ExtraParam.GetHashCode()));
					goto IL_0043;
				case 7:
					if (((ZonePveGameOverNotify)(this)).GameSid != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_016b;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0177;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZonePveGameOverNotify)(this)).GameSid.GetHashCode()));
						goto IL_016b;
					}
					IL_010e:
					num = 3;
					continue;
					IL_016b:
					num = 5;
					continue;
					IL_0088:
					num = 7;
					continue;
					IL_0177:
					num = 8;
					continue;
					IL_0043:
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
						goto __obf_state_1026_default;
			__obf_state_1026_7:
				if (((ZonePveGameOverNotify)(this)).GameSid != 0L)
				{
					goto __obf_state_1026_3;
				}
				goto IL_01db;
			__obf_state_1026_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1026_11;
				}
				return;
			__obf_state_1026_2:
				if (((ZonePveGameOverNotify)(this)).GameId != 0)
				{
					goto __obf_state_1026_0;
				}
				goto IL_00f5;
			__obf_state_1026_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePveGameOverNotify)(this)).ExtraParam));
				goto IL_01d0;
			__obf_state_1026_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePveGameOverNotify)(this)).RetInfo));
				goto IL_0148;
			__obf_state_1026_5:
				if (((ZonePveGameOverNotify)(this)).Result != 0)
				{
					goto __obf_state_1026_4;
				}
				goto IL_0224;
			__obf_state_1026_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZonePveGameOverNotify)(this)).GameSid));
				goto IL_01db;
			__obf_state_1026_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZonePveGameOverNotify)(this)).GameId));
				goto IL_00f5;
			__obf_state_1026_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1026_8;
				}
				goto IL_0148;
			__obf_state_1026_6:
				((RepeatedField<PlayerFightDetail>)(playerFightDetails_)).WriteTo(ref output, (FieldCodec<PlayerFightDetail>)(_repeated_playerFightDetails_codec));
				if (extraParam_ != null)
				{
					goto __obf_state_1026_9;
				}
				goto IL_01d0;
			__obf_state_1026_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZonePveGameOverNotify)(this)).Result));
				goto IL_0224;
			__obf_state_1026_11:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00f5:
				goto __obf_state_1026_7;
			IL_01db:
				goto __obf_state_1026_6;
			IL_0224:
				goto __obf_state_1026_2;
			IL_0148:
				goto __obf_state_1026_5;
			IL_01d0:
				goto __obf_state_1026_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 7:
					if (((ZonePveGameOverNotify)(this)).Result != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0163;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZonePveGameOverNotify)(this)).Result))))));
					goto IL_0163;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_01bc;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePveGameOverNotify)(this)).RetInfo));
					goto IL_01bc;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((ZonePveGameOverNotify)(this)).GameId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_019b;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((ZonePveGameOverNotify)(this)).GameId));
					goto IL_019b;
				case 0:
					num2 += ((RepeatedField<PlayerFightDetail>)(playerFightDetails_)).CalculateSize((FieldCodec<PlayerFightDetail>)(_repeated_playerFightDetails_codec));
					if (extraParam_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_01e4;
				case 8:
					if (((ZonePveGameOverNotify)(this)).GameSid != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0158;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeUInt64Size((((ZonePveGameOverNotify)(this)).GameSid))));
					goto IL_0158;
				case 9:
					{
						num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePveGameOverNotify)(this)).ExtraParam))));
						goto IL_01e4;
					}
					IL_0158:
					num = 0;
					continue;
					IL_01e4:
					num = 6;
					continue;
					IL_019b:
					num = 8;
					continue;
					IL_0163:
					num = 3;
					continue;
					IL_01bc:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZonePveGameOverNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1027_default;
			__obf_state_1027_8:
				((ZonePveGameOverNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0111;
			__obf_state_1027_3:
				if (extraParam_ == null)
				{
					goto __obf_state_1027_10;
				}
				goto IL_016d;
			__obf_state_1027_13:
				if (((ZonePveGameOverNotify)(other)).Result != 0)
				{
					goto __obf_state_1027_9;
				}
				goto IL_0141;
			__obf_state_1027_5:
				((PveEndRespExtraParam)(((ZonePveGameOverNotify)(this)).ExtraParam)).MergeFrom((PveEndRespExtraParam)(((ZonePveGameOverNotify)(other)).ExtraParam));
				goto IL_014c;
			__obf_state_1027_10:
				((ZonePveGameOverNotify)(this)).ExtraParam = (PveEndRespExtraParam)(new PveEndRespExtraParam());
				goto IL_016d;
			__obf_state_1027_2:
				((ZonePveGameOverNotify)(this)).GameSid = (((ZonePveGameOverNotify)(other)).GameSid);
				goto IL_0162;
			__obf_state_1027_4:
				((ZonePveGameOverNotify)(this)).GameId = (((ZonePveGameOverNotify)(other)).GameId);
				goto IL_0184;
			__obf_state_1027_11:
				((RetInfo)(((ZonePveGameOverNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZonePveGameOverNotify)(other)).RetInfo));
				goto IL_0231;
			__obf_state_1027_0:
				if (((ZonePveGameOverNotify)(other)).GameSid != 0L)
				{
					goto __obf_state_1027_2;
				}
				goto IL_0162;
			__obf_state_1027_1:
				if (retInfo_ == null)
				{
					goto __obf_state_1027_8;
				}
				goto IL_0111;
			__obf_state_1027_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1027_1;
				}
				goto IL_0231;
			__obf_state_1027_9:
				((ZonePveGameOverNotify)(this)).Result = (((ZonePveGameOverNotify)(other)).Result);
				goto IL_0141;
			__obf_state_1027_14:
				if (((ZonePveGameOverNotify)(other)).GameId != 0)
				{
					goto __obf_state_1027_4;
				}
				goto IL_0184;
			__obf_state_1027_7:
				((RepeatedField<PlayerFightDetail>)(playerFightDetails_)).Add((IEnumerable<PlayerFightDetail>)(other.playerFightDetails_));
				if (other.extraParam_ != null)
				{
					goto __obf_state_1027_3;
				}
				goto IL_014c;
			__obf_state_1027_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0141:
				goto __obf_state_1027_14;
			IL_0111:
				goto __obf_state_1027_11;
			IL_016d:
				goto __obf_state_1027_5;
			IL_0231:
				goto __obf_state_1027_13;
			IL_0184:
				goto __obf_state_1027_0;
			IL_0162:
				goto __obf_state_1027_7;
			IL_014c:
				goto __obf_state_1027_6;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<PlayerFightDetail>)(playerFightDetails_)).AddEntriesFrom(ref input, (FieldCodec<PlayerFightDetail>)(_repeated_playerFightDetails_codec));
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePveGameOverNotify)(this)).RetInfo));
						break;
					case 10:
						if (num2 != (uint)(24))
						{
							goto IL_016d;
						}
						num = 4;
						continue;
					case 4:
						((ZonePveGameOverNotify)(this)).GameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 8:
						num = ((num2 == (uint)16) ? 13 : 10);
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 7 : 14);
						continue;
					case 12:
						((ZonePveGameOverNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_023b;
					case 16:
						if (retInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_023b;
					case 9:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 0 : 17);
						continue;
					case 7:
						num = ((num2 != (uint)32) ? 9 : 3);
						continue;
					case 13:
						((ZonePveGameOverNotify)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)(10)) ? 16 : 8);
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePveGameOverNotify)(this)).ExtraParam));
						break;
					case 2:
						if (extraParam_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_01c5;
					case 5:
						((ZonePveGameOverNotify)(this)).ExtraParam = (PveEndRespExtraParam)(new PveEndRespExtraParam());
						goto IL_01c5;
					case 17:
						if (num2 == (uint)186)
						{
							num = 2;
							continue;
						}
						goto IL_016d;
					case 3:
						((ZonePveGameOverNotify)(this)).GameSid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_023b:
						num = 1;
						continue;
						IL_01c5:
						num = 11;
						continue;
						IL_016d:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
