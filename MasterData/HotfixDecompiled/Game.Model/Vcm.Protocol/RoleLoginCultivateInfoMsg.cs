namespace Vcm.Protocol
{
	public sealed class RoleLoginCultivateInfoMsg : IMessage<RoleLoginCultivateInfoMsg>, IMessage, IEquatable<RoleLoginCultivateInfoMsg>, IDeepCloneable<RoleLoginCultivateInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginCultivateInfoMsg> _parser = new MessageParser<RoleLoginCultivateInfoMsg>(() => new RoleLoginCultivateInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int SimpleCycleInfoFieldNumber = 1;

		private PlayerCultivateSimpleCycleInfoMsg simpleCycleInfo_;

		public const int TicketInfoFieldNumber = 11;

		private PlayerCultivateTicketInfoMsg ticketInfo_;

		public const int CompleteChessMsgFieldNumber = 12;

		private PlayerCultivateScriptCompleteChessCardsMsg completeChessMsg_;

		public const int ResultInfoFieldNumber = 14;

		private PlayerCultivateResultInfoMsg resultInfo_;

		public const int CommissionClaimableScriptIdListFieldNumber = 21;

		private static readonly FieldCodec<int> _repeated_commissionClaimableScriptIdList_codec = FieldCodec.ForInt32(((uint)170));

		private readonly RepeatedField<int> commissionClaimableScriptIdList_;

		public const int GloryMemoryUnsaveTeamIdListFieldNumber = 22;

		private static readonly FieldCodec<int> _repeated_gloryMemoryUnsaveTeamIdList_codec = FieldCodec.ForInt32(((uint)(178)));

		private readonly RepeatedField<int> gloryMemoryUnsaveTeamIdList_;

		public const int UnlockedScriptIdListFieldNumber = 33;

		private static readonly FieldCodec<int> _repeated_unlockedScriptIdList_codec = FieldCodec.ForInt32(((uint)266));

		private readonly RepeatedField<int> unlockedScriptIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginCultivateInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[78];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginCultivateInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCycleInfoMsg SimpleCycleInfo
		{
			get
			{
				return simpleCycleInfo_;
			}
			set
			{
				simpleCycleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateTicketInfoMsg TicketInfo
		{
			get
			{
				return ticketInfo_;
			}
			set
			{
				ticketInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptCompleteChessCardsMsg CompleteChessMsg
		{
			get
			{
				return completeChessMsg_;
			}
			set
			{
				completeChessMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateResultInfoMsg ResultInfo
		{
			get
			{
				return resultInfo_;
			}
			set
			{
				resultInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CommissionClaimableScriptIdList => commissionClaimableScriptIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> GloryMemoryUnsaveTeamIdList => gloryMemoryUnsaveTeamIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockedScriptIdList => unlockedScriptIdList_;

		[DebuggerNonUserCode]
		public RoleLoginCultivateInfoMsg()
		{
			commissionClaimableScriptIdList_ = new RepeatedField<int>();
			gloryMemoryUnsaveTeamIdList_ = new RepeatedField<int>();
			unlockedScriptIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public RoleLoginCultivateInfoMsg(RoleLoginCultivateInfoMsg other)
		{
			int num = 2;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg8 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg3 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg10 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg12 = default;
			object obj8 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg11 = default;
			object obj7 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg5 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg6 = default;
			object obj4 = default;
			RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg = default;
			object obj = default;
			while (true)
			{
				RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg7;
				object obj5;
				RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg2;
				object obj2;
				RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg9;
				object obj6;
				RoleLoginCultivateInfoMsg roleLoginCultivateInfoMsg4;
				object obj3;
				switch (num)
				{
				case 5:
					roleLoginCultivateInfoMsg7 = roleLoginCultivateInfoMsg8;
					obj5 = ((PlayerCultivateTicketInfoMsg)(other.ticketInfo_)).Clone();
					goto IL_0151;
				case 9:
					roleLoginCultivateInfoMsg2 = roleLoginCultivateInfoMsg3;
					obj2 = null;
					goto IL_012a;
				case 4:
					roleLoginCultivateInfoMsg9 = roleLoginCultivateInfoMsg10;
					obj6 = ((PlayerCultivateResultInfoMsg)(other.resultInfo_)).Clone();
					goto IL_01a3;
				case 11:
					roleLoginCultivateInfoMsg12.simpleCycleInfo_ = (PlayerCultivateSimpleCycleInfoMsg)obj8;
					if (other.ticketInfo_ == null)
					{
						roleLoginCultivateInfoMsg8 = this;
						num = 0;
					}
					else
					{
						roleLoginCultivateInfoMsg8 = this;
						num = 5;
					}
					break;
				default:
					this..ctor();
					if (other.simpleCycleInfo_ == null)
					{
						roleLoginCultivateInfoMsg3 = this;
						num = 9;
					}
					else
					{
						roleLoginCultivateInfoMsg3 = this;
						num = 1;
					}
					break;
				case 12:
					roleLoginCultivateInfoMsg11.completeChessMsg_ = (PlayerCultivateScriptCompleteChessCardsMsg)obj7;
					if (other.resultInfo_ == null)
					{
						roleLoginCultivateInfoMsg10 = this;
						num = 7;
					}
					else
					{
						roleLoginCultivateInfoMsg10 = this;
						num = 4;
					}
					break;
				case 3:
					roleLoginCultivateInfoMsg4 = roleLoginCultivateInfoMsg5;
					obj3 = ((PlayerCultivateScriptCompleteChessCardsMsg)(other.completeChessMsg_)).Clone();
					goto IL_017a;
				case 0:
					roleLoginCultivateInfoMsg7 = roleLoginCultivateInfoMsg8;
					obj5 = null;
					goto IL_0151;
				case 7:
					roleLoginCultivateInfoMsg9 = roleLoginCultivateInfoMsg10;
					obj6 = null;
					goto IL_01a3;
				case 10:
					roleLoginCultivateInfoMsg6.ticketInfo_ = (PlayerCultivateTicketInfoMsg)obj4;
					if (other.completeChessMsg_ == null)
					{
						roleLoginCultivateInfoMsg5 = this;
						num = 8;
					}
					else
					{
						roleLoginCultivateInfoMsg5 = this;
						num = 3;
					}
					break;
				case 8:
					roleLoginCultivateInfoMsg4 = roleLoginCultivateInfoMsg5;
					obj3 = null;
					goto IL_017a;
				case 1:
					roleLoginCultivateInfoMsg2 = roleLoginCultivateInfoMsg3;
					obj2 = ((PlayerCultivateSimpleCycleInfoMsg)(other.simpleCycleInfo_)).Clone();
					goto IL_012a;
				case 6:
					{
						roleLoginCultivateInfoMsg.resultInfo_ = (PlayerCultivateResultInfoMsg)obj;
						commissionClaimableScriptIdList_ = ((RepeatedField<int>)(other.commissionClaimableScriptIdList_)).Clone();
						gloryMemoryUnsaveTeamIdList_ = ((RepeatedField<int>)(other.gloryMemoryUnsaveTeamIdList_)).Clone();
						unlockedScriptIdList_ = ((RepeatedField<int>)(other.unlockedScriptIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0151:
					obj4 = obj5;
					roleLoginCultivateInfoMsg6 = roleLoginCultivateInfoMsg7;
					num = 10;
					break;
					IL_017a:
					obj7 = obj3;
					roleLoginCultivateInfoMsg11 = roleLoginCultivateInfoMsg4;
					num = 12;
					break;
					IL_01a3:
					obj = obj6;
					roleLoginCultivateInfoMsg = roleLoginCultivateInfoMsg9;
					num = 6;
					break;
					IL_012a:
					obj8 = obj2;
					roleLoginCultivateInfoMsg12 = roleLoginCultivateInfoMsg2;
					num = 11;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginCultivateInfoMsg Clone()
		{
			return new RoleLoginCultivateInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginCultivateInfoMsg)(this)).Equals((RoleLoginCultivateInfoMsg)(other as RoleLoginCultivateInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginCultivateInfoMsg other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((!object.Equals(((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg, ((RoleLoginCultivateInfoMsg)(other)).CompleteChessMsg)) ? 11 : 16);
					break;
				case 1:
					num = ((!((RepeatedField<int>)(gloryMemoryUnsaveTeamIdList_)).Equals((RepeatedField<int>)(other.gloryMemoryUnsaveTeamIdList_))) ? 17 : 13);
					break;
				case 13:
					num = (((RepeatedField<int>)(unlockedScriptIdList_)).Equals((RepeatedField<int>)(other.unlockedScriptIdList_)) ? 10 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				case 15:
					num = ((!((RepeatedField<int>)(commissionClaimableScriptIdList_)).Equals((RepeatedField<int>)(other.commissionClaimableScriptIdList_))) ? 8 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo, ((RoleLoginCultivateInfoMsg)(other)).SimpleCycleInfo)) ? 4 : 7);
					break;
				case 16:
					num = (object.Equals(((RoleLoginCultivateInfoMsg)(this)).ResultInfo, ((RoleLoginCultivateInfoMsg)(other)).ResultInfo) ? 15 : 12);
					break;
				case 0:
					num = ((other == this) ? 9 : 3);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = (object.Equals(((RoleLoginCultivateInfoMsg)(this)).TicketInfo, ((RoleLoginCultivateInfoMsg)(other)).TicketInfo) ? 14 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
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
					num2 = ExprUtility.Xor((num2), (commissionClaimableScriptIdList_.GetHashCode()));
					num2 ^= gloryMemoryUnsaveTeamIdList_.GetHashCode();
					num2 ^= unlockedScriptIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((RoleLoginCultivateInfoMsg)(this)).ResultInfo.GetHashCode()));
					goto IL_0192;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (simpleCycleInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_017c;
				case 0:
					if (ticketInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c9;
				case 2:
					num2 = ExprUtility.Xor((num2), (((RoleLoginCultivateInfoMsg)(this)).TicketInfo.GetHashCode()));
					goto IL_00c9;
				case 9:
					num2 ^= ((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg.GetHashCode();
					goto IL_00df;
				case 8:
					num2 ^= ((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo.GetHashCode();
					goto IL_017c;
				case 3:
					if (completeChessMsg_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_00df;
				case 5:
					if (resultInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0192;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_017c:
					num = 0;
					continue;
					IL_00df:
					num = 5;
					continue;
					IL_0192:
					num = 7;
					continue;
					IL_00c9:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (ticketInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 7:
					((RepeatedField<int>)(commissionClaimableScriptIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_commissionClaimableScriptIdList_codec));
					((RepeatedField<int>)(gloryMemoryUnsaveTeamIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_gloryMemoryUnsaveTeamIdList_codec));
					((RepeatedField<int>)(unlockedScriptIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockedScriptIdList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (simpleCycleInfo_ != null)
					{
						num = 8;
						continue;
					}
					break;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).ResultInfo));
					goto IL_011b;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg));
					goto IL_019f;
				case 5:
					if (completeChessMsg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_019f;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo));
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (resultInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_011b;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).TicketInfo));
						goto IL_0046;
					}
					IL_0046:
					num = 5;
					continue;
					IL_019f:
					num = 6;
					continue;
					IL_011b:
					num = 7;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg))))));
					goto IL_021d;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginCultivateInfoMsg)(this)).ResultInfo))));
					goto IL_015d;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo));
					goto IL_0074;
				case 3:
					num2 += ((RepeatedField<int>)(commissionClaimableScriptIdList_)).CalculateSize((FieldCodec<int>)(_repeated_commissionClaimableScriptIdList_codec));
					num2 += ((RepeatedField<int>)(gloryMemoryUnsaveTeamIdList_)).CalculateSize((FieldCodec<int>)(_repeated_gloryMemoryUnsaveTeamIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(unlockedScriptIdList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockedScriptIdList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					if (resultInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_015d;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginCultivateInfoMsg)(this)).TicketInfo));
					goto IL_0147;
				case 1:
					if (ticketInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0147;
				default:
					num2 = 0;
					if (simpleCycleInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0074;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						if (completeChessMsg_ != null)
						{
							num = 7;
							continue;
						}
						goto IL_021d;
					}
					IL_0074:
					num = 1;
					continue;
					IL_015d:
					num = 3;
					continue;
					IL_0147:
					num = 5;
					continue;
					IL_021d:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginCultivateInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_166_default;
			__obf_state_166_13:
				if (other.resultInfo_ != null)
				{
					goto __obf_state_166_15;
				}
				goto IL_0186;
			__obf_state_166_12:
				((RoleLoginCultivateInfoMsg)(this)).TicketInfo = (PlayerCultivateTicketInfoMsg)(new PlayerCultivateTicketInfoMsg());
				goto IL_00f1;
			__obf_state_166_0:
				if (simpleCycleInfo_ == null)
				{
					goto __obf_state_166_10;
				}
				goto IL_01b7;
			__obf_state_166_default:
				if (other.simpleCycleInfo_ != null)
				{
					goto __obf_state_166_0;
				}
				goto IL_00b3;
			__obf_state_166_15:
				if (resultInfo_ == null)
				{
					goto __obf_state_166_5;
				}
				goto IL_019c;
			__obf_state_166_1:
				if (ticketInfo_ == null)
				{
					goto __obf_state_166_12;
				}
				goto IL_00f1;
			__obf_state_166_8:
				((PlayerCultivateTicketInfoMsg)(((RoleLoginCultivateInfoMsg)(this)).TicketInfo)).MergeFrom((PlayerCultivateTicketInfoMsg)(((RoleLoginCultivateInfoMsg)(other)).TicketInfo));
				goto IL_005f;
			__obf_state_166_16:
				if (other.completeChessMsg_ != null)
				{
					goto __obf_state_166_9;
				}
				goto IL_0057;
			__obf_state_166_10:
				((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo = (PlayerCultivateSimpleCycleInfoMsg)(new PlayerCultivateSimpleCycleInfoMsg());
				goto IL_01b7;
			__obf_state_166_4:
				((PlayerCultivateResultInfoMsg)(((RoleLoginCultivateInfoMsg)(this)).ResultInfo)).MergeFrom((PlayerCultivateResultInfoMsg)(((RoleLoginCultivateInfoMsg)(other)).ResultInfo));
				goto IL_0186;
			__obf_state_166_11:
				if (other.ticketInfo_ != null)
				{
					goto __obf_state_166_1;
				}
				goto IL_005f;
			__obf_state_166_9:
				if (completeChessMsg_ == null)
				{
					goto __obf_state_166_14;
				}
				goto IL_00a8;
			__obf_state_166_6:
				((PlayerCultivateScriptCompleteChessCardsMsg)(((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg)).MergeFrom((PlayerCultivateScriptCompleteChessCardsMsg)(((RoleLoginCultivateInfoMsg)(other)).CompleteChessMsg));
				goto IL_0057;
			__obf_state_166_7:
				((PlayerCultivateSimpleCycleInfoMsg)(((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo)).MergeFrom((PlayerCultivateSimpleCycleInfoMsg)(((RoleLoginCultivateInfoMsg)(other)).SimpleCycleInfo));
				goto IL_00b3;
			__obf_state_166_14:
				((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg = (PlayerCultivateScriptCompleteChessCardsMsg)(new PlayerCultivateScriptCompleteChessCardsMsg());
				goto IL_00a8;
			__obf_state_166_5:
				((RoleLoginCultivateInfoMsg)(this)).ResultInfo = (PlayerCultivateResultInfoMsg)(new PlayerCultivateResultInfoMsg());
				goto IL_019c;
			__obf_state_166_3:
				{
					((RepeatedField<int>)(commissionClaimableScriptIdList_)).Add((IEnumerable<int>)(other.commissionClaimableScriptIdList_));
					((RepeatedField<int>)(gloryMemoryUnsaveTeamIdList_)).Add((IEnumerable<int>)(other.gloryMemoryUnsaveTeamIdList_));
					((RepeatedField<int>)(unlockedScriptIdList_)).Add((IEnumerable<int>)(other.unlockedScriptIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a8:
				goto __obf_state_166_6;
			IL_0186:
				goto __obf_state_166_3;
			IL_01b7:
				goto __obf_state_166_7;
			IL_0057:
				goto __obf_state_166_13;
			IL_005f:
				goto __obf_state_166_16;
			IL_00f1:
				goto __obf_state_166_8;
			IL_019c:
				goto __obf_state_166_4;
			IL_00b3:
				goto __obf_state_166_11;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (num2 == (uint)266)
						{
							goto IL_02fa;
						}
						goto IL_0305;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo));
						break;
					default:
						num = ((num2 > (uint)(168)) ? 18 : 4);
						continue;
					case 4:
						num = ((num2 <= (uint)90) ? 2 : 17);
						continue;
					case 22:
						((RoleLoginCultivateInfoMsg)(this)).TicketInfo = (PlayerCultivateTicketInfoMsg)(new PlayerCultivateTicketInfoMsg());
						goto IL_02e4;
					case 11:
						((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg = (PlayerCultivateScriptCompleteChessCardsMsg)(new PlayerCultivateScriptCompleteChessCardsMsg());
						goto IL_009b;
					case 10:
						if (num2 == (uint)176)
						{
							goto IL_00b1;
						}
						goto IL_0305;
					case 27:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).CompleteChessMsg));
						break;
					case 19:
						if (resultInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_0310;
					case 20:
						num = ((num2 != (uint)(114)) ? 5 : 19);
						continue;
					case 13:
						((RoleLoginCultivateInfoMsg)(this)).ResultInfo = (PlayerCultivateResultInfoMsg)(new PlayerCultivateResultInfoMsg());
						goto IL_0310;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).ResultInfo));
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 16:
						if (num2 != (uint)170)
						{
							num = 10;
							continue;
						}
						goto IL_0118;
					case 28:
						((RepeatedField<int>)(commissionClaimableScriptIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_commissionClaimableScriptIdList_codec));
						break;
					case 26:
						((RoleLoginCultivateInfoMsg)(this)).SimpleCycleInfo = (PlayerCultivateSimpleCycleInfoMsg)(new PlayerCultivateSimpleCycleInfoMsg());
						goto IL_0438;
					case 3:
						if (num2 != (uint)90)
						{
							goto IL_0305;
						}
						num = 25;
						continue;
					case 0:
						((RepeatedField<int>)(gloryMemoryUnsaveTeamIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_gloryMemoryUnsaveTeamIdList_codec));
						break;
					case 25:
						if (ticketInfo_ == null)
						{
							num = 22;
							continue;
						}
						goto IL_02e4;
					case 17:
						num = ((num2 == (uint)98) ? 23 : 20);
						continue;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginCultivateInfoMsg)(this)).TicketInfo));
						break;
					case 1:
						if (simpleCycleInfo_ == null)
						{
							num = 26;
							continue;
						}
						goto IL_0438;
					case 23:
						if (completeChessMsg_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_009b;
					case 2:
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 21:
						((RepeatedField<int>)(unlockedScriptIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockedScriptIdList_codec));
						break;
					case 15:
						if (num2 != (uint)ExprUtility.Add((-1325544667), (1325544845)))
						{
							num = 7;
							continue;
						}
						goto IL_00b1;
					case 5:
						if (num2 == (uint)(168))
						{
							goto IL_0118;
						}
						goto IL_0305;
					case 7:
						if (num2 != (uint)(264))
						{
							num = 6;
							continue;
						}
						goto IL_02fa;
					case 18:
						{
							num = ((num2 > (uint)176) ? 15 : 16);
							continue;
						}
						IL_0305:
						num = 8;
						continue;
						IL_02fa:
						num = 21;
						continue;
						IL_0310:
						num = 24;
						continue;
						IL_00b1:
						num = 0;
						continue;
						IL_009b:
						num = 27;
						continue;
						IL_02e4:
						num = 29;
						continue;
						IL_0438:
						num = 12;
						continue;
						IL_0118:
						num = 28;
						continue;
					}
					break;
				}
			}
		}
	}
}
