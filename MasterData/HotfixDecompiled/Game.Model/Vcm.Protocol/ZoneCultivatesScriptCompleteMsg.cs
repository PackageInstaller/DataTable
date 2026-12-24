namespace Vcm.Protocol
{
	public sealed class ZoneCultivatesScriptCompleteMsg : IMessage<ZoneCultivatesScriptCompleteMsg>, IMessage, IEquatable<ZoneCultivatesScriptCompleteMsg>, IDeepCloneable<ZoneCultivatesScriptCompleteMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatesScriptCompleteMsg> _parser = new MessageParser<ZoneCultivatesScriptCompleteMsg>(() => new ZoneCultivatesScriptCompleteMsg());

		private UnknownFieldSet _unknownFields;

		public const int TeamNameFieldNumber = 1;

		private int teamName_;

		public const int ResultTypeFieldNumber = 2;

		private int resultType_;

		public const int ScriptStateFieldNumber = 3;

		private int scriptState_;

		public const int CardTextIdFieldNumber = 4;

		private int cardTextId_;

		public const int IsFinalSuccessFieldNumber = 5;

		private int isFinalSuccess_;

		public const int ScriptResultIdFieldNumber = 6;

		private int scriptResultId_;

		public const int ChessCardInfoFieldNumber = 11;

		private PlayerCultivateScriptCompleteChessCardsMsg chessCardInfo_;

		public const int CycleSettleInfoFieldNumber = 12;

		private ZoneCultivatesCycleSettleMsg cycleSettleInfo_;

		public const int AwardItemFieldNumber = 13;

		private static readonly FieldCodec<ItemMsg> _repeated_awardItem_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> awardItem_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatesScriptCompleteMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[135];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatesScriptCompleteMsg.Descriptor;

		[DebuggerNonUserCode]
		public int TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResultType
		{
			get
			{
				return resultType_;
			}
			set
			{
				resultType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptState
		{
			get
			{
				return scriptState_;
			}
			set
			{
				scriptState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardTextId
		{
			get
			{
				return cardTextId_;
			}
			set
			{
				cardTextId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsFinalSuccess
		{
			get
			{
				return isFinalSuccess_;
			}
			set
			{
				isFinalSuccess_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptResultId
		{
			get
			{
				return scriptResultId_;
			}
			set
			{
				scriptResultId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptCompleteChessCardsMsg ChessCardInfo
		{
			get
			{
				return chessCardInfo_;
			}
			set
			{
				chessCardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesCycleSettleMsg CycleSettleInfo
		{
			get
			{
				return cycleSettleInfo_;
			}
			set
			{
				cycleSettleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> AwardItem => awardItem_;

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteMsg()
		{
			awardItem_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteMsg(ZoneCultivatesScriptCompleteMsg other)
		{
			int num = 1;
			ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg3 = default;
			ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg5 = default;
			ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg6 = default;
			object obj4 = default;
			ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg2;
				object obj2;
				ZoneCultivatesScriptCompleteMsg zoneCultivatesScriptCompleteMsg4;
				object obj3;
				switch (num)
				{
				case 0:
					zoneCultivatesScriptCompleteMsg2 = zoneCultivatesScriptCompleteMsg3;
					obj2 = ((PlayerCultivateScriptCompleteChessCardsMsg)(other.chessCardInfo_)).Clone();
					goto IL_00eb;
				case 6:
					zoneCultivatesScriptCompleteMsg4 = zoneCultivatesScriptCompleteMsg5;
					obj3 = null;
					goto IL_0112;
				case 5:
					zoneCultivatesScriptCompleteMsg6.chessCardInfo_ = (PlayerCultivateScriptCompleteChessCardsMsg)obj4;
					if (other.cycleSettleInfo_ == null)
					{
						zoneCultivatesScriptCompleteMsg5 = this;
						num = 6;
					}
					else
					{
						zoneCultivatesScriptCompleteMsg5 = this;
						num = 3;
					}
					continue;
				case 3:
					zoneCultivatesScriptCompleteMsg4 = zoneCultivatesScriptCompleteMsg5;
					obj3 = ((ZoneCultivatesCycleSettleMsg)(other.cycleSettleInfo_)).Clone();
					goto IL_0112;
				case 4:
					zoneCultivatesScriptCompleteMsg2 = zoneCultivatesScriptCompleteMsg3;
					obj2 = null;
					goto IL_00eb;
				case 2:
					{
						zoneCultivatesScriptCompleteMsg.cycleSettleInfo_ = (ZoneCultivatesCycleSettleMsg)obj;
						awardItem_ = ((RepeatedField<ItemMsg>)(other.awardItem_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00eb:
					obj4 = obj2;
					zoneCultivatesScriptCompleteMsg6 = zoneCultivatesScriptCompleteMsg2;
					num = 5;
					continue;
					IL_0112:
					obj = obj3;
					zoneCultivatesScriptCompleteMsg = zoneCultivatesScriptCompleteMsg4;
					num = 2;
					continue;
				}
				this..ctor();
				teamName_ = other.teamName_;
				resultType_ = other.resultType_;
				scriptState_ = other.scriptState_;
				cardTextId_ = other.cardTextId_;
				isFinalSuccess_ = other.isFinalSuccess_;
				scriptResultId_ = other.scriptResultId_;
				if (other.chessCardInfo_ == null)
				{
					zoneCultivatesScriptCompleteMsg3 = this;
					num = 4;
				}
				else
				{
					zoneCultivatesScriptCompleteMsg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteMsg Clone()
		{
			return new ZoneCultivatesScriptCompleteMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatesScriptCompleteMsg)(this)).Equals((ZoneCultivatesScriptCompleteMsg)(other as ZoneCultivatesScriptCompleteMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatesScriptCompleteMsg other)
		{
			int num = ((other == null) ? 16 : 10);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).TeamName != ((ZoneCultivatesScriptCompleteMsg)(other)).TeamName) ? 12 : 19);
					break;
				case 6:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = ((other == this) ? 9 : 11);
					break;
				case 13:
					num = (object.Equals(((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo, ((ZoneCultivatesScriptCompleteMsg)(other)).CycleSettleInfo) ? 2 : 15);
					break;
				case 20:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState != ((ZoneCultivatesScriptCompleteMsg)(other)).ScriptState) ? 6 : 5);
					break;
				case 19:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).ResultType == ((ZoneCultivatesScriptCompleteMsg)(other)).ResultType) ? 20 : 7);
					break;
				case 5:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId != ((ZoneCultivatesScriptCompleteMsg)(other)).CardTextId) ? 0 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((!object.Equals(((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo, ((ZoneCultivatesScriptCompleteMsg)(other)).ChessCardInfo)) ? 17 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess == ((ZoneCultivatesScriptCompleteMsg)(other)).IsFinalSuccess) ? 4 : 14);
					break;
				case 2:
					num = (((RepeatedField<ItemMsg>)(awardItem_)).Equals((RepeatedField<ItemMsg>)(other.awardItem_)) ? 1 : 21);
					break;
				case 4:
					num = ((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId != ((ZoneCultivatesScriptCompleteMsg)(other)).ScriptResultId) ? 8 : 18);
					break;
				case 9:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (chessCardInfo_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_0076;
				case 10:
					num2 ^= awardItem_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneCultivatesScriptCompleteMsg)(this)).ResultType.GetHashCode();
					goto IL_010c;
				case 0:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007e;
				case 15:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0205;
				case 5:
					num2 ^= ((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState.GetHashCode();
					goto IL_007e;
				case 4:
					if (cycleSettleInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00d6;
				case 16:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ResultType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010c;
				case 6:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_013d;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo.GetHashCode()));
					goto IL_00d6;
				case 11:
					num2 ^= ((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId.GetHashCode();
					goto IL_013d;
				case 7:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0117;
				default:
					num2 = 1;
					if (((ZoneCultivatesScriptCompleteMsg)(this)).TeamName != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01b2;
				case 8:
					num2 ^= ((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess.GetHashCode();
					goto IL_0205;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId.GetHashCode()));
					goto IL_0117;
				case 17:
					num2 ^= ((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo.GetHashCode();
					goto IL_0076;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteMsg)(this)).TeamName.GetHashCode()));
					goto IL_01b2;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_01b2:
					num = 16;
					continue;
					IL_007e:
					num = 7;
					continue;
					IL_0117:
					num = 15;
					continue;
					IL_013d:
					num = 14;
					continue;
					IL_010c:
					num = 0;
					continue;
					IL_00d6:
					num = 10;
					continue;
					IL_0076:
					num = 4;
					continue;
					IL_0205:
					num = 6;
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
						goto __obf_state_806_default;
			__obf_state_806_0:
				if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState != 0)
				{
					goto __obf_state_806_9;
				}
				goto IL_028a;
			__obf_state_806_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).ResultType));
				goto IL_0295;
			__obf_state_806_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_806_1:
				if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId != 0)
				{
					goto __obf_state_806_5;
				}
				goto IL_0086;
			__obf_state_806_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).TeamName));
				goto IL_0076;
			__obf_state_806_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo));
				goto IL_0323;
			__obf_state_806_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState));
				goto IL_028a;
			__obf_state_806_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo));
				goto IL_00e8;
			__obf_state_806_8:
				if (cycleSettleInfo_ != null)
				{
					goto __obf_state_806_7;
				}
				goto IL_0323;
			__obf_state_806_11:
				((RepeatedField<ItemMsg>)(awardItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_806_2;
				}
				return;
			__obf_state_806_13:
				if (((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId != 0)
				{
					goto __obf_state_806_16;
				}
				goto IL_007e;
			__obf_state_806_3:
				if (chessCardInfo_ != null)
				{
					goto __obf_state_806_14;
				}
				goto IL_00e8;
			__obf_state_806_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId));
				goto IL_0086;
			__obf_state_806_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId));
				goto IL_007e;
			__obf_state_806_10:
				if (((ZoneCultivatesScriptCompleteMsg)(this)).ResultType != 0)
				{
					goto __obf_state_806_4;
				}
				goto IL_0295;
			__obf_state_806_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess));
				goto IL_01a2;
			__obf_state_806_15:
				if (((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess != 0)
				{
					goto __obf_state_806_6;
				}
				goto IL_01a2;
			__obf_state_806_default:
				{
					if (((ZoneCultivatesScriptCompleteMsg)(this)).TeamName != 0)
					{
						goto __obf_state_806_17;
					}
					goto IL_0076;
				}
			IL_028a:
				goto __obf_state_806_13;
			IL_01a2:
				goto __obf_state_806_1;
			IL_0086:
				goto __obf_state_806_3;
			IL_007e:
				goto __obf_state_806_15;
			IL_0295:
				goto __obf_state_806_0;
			IL_00e8:
				goto __obf_state_806_8;
			IL_0323:
				goto __obf_state_806_11;
			IL_0076:
				goto __obf_state_806_10;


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
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess))));
					goto IL_0093;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).ResultType));
					goto IL_009e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo));
					goto IL_020d;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).TeamName))));
					goto IL_0167;
				case 15:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0318;
				case 13:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ResultType != 0)
					{
						num = 16;
						continue;
					}
					goto IL_009e;
				case 5:
					if (chessCardInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_017d;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId));
					goto IL_0323;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo));
					goto IL_017d;
				case 11:
					if (cycleSettleInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_020d;
				case 10:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState));
					goto IL_0318;
				default:
					num2 = 0;
					if (((ZoneCultivatesScriptCompleteMsg)(this)).TeamName != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0167;
				case 12:
					num2 += ((RepeatedField<ItemMsg>)(awardItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0218;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId));
					goto IL_0218;
				case 6:
					{
						if (((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0323;
					}
					IL_0318:
					num = 6;
					continue;
					IL_0218:
					num = 5;
					continue;
					IL_0167:
					num = 13;
					continue;
					IL_020d:
					num = 12;
					continue;
					IL_0323:
					num = 10;
					continue;
					IL_009e:
					num = 15;
					continue;
					IL_017d:
					num = 11;
					continue;
					IL_0093:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatesScriptCompleteMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_807_default;
			__obf_state_807_15:
				if (other.cycleSettleInfo_ != null)
				{
					goto __obf_state_807_2;
				}
				goto IL_01a9;
			__obf_state_807_1:
				if (other.chessCardInfo_ != null)
				{
					goto __obf_state_807_12;
				}
				goto IL_02f4;
			__obf_state_807_4:
				((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo = (PlayerCultivateScriptCompleteChessCardsMsg)(new PlayerCultivateScriptCompleteChessCardsMsg());
				goto IL_02ff;
			__obf_state_807_11:
				((ZoneCultivatesScriptCompleteMsg)(this)).TeamName = (((ZoneCultivatesScriptCompleteMsg)(other)).TeamName);
				goto IL_006a;
			__obf_state_807_0:
				((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess = (((ZoneCultivatesScriptCompleteMsg)(other)).IsFinalSuccess);
				goto IL_00b2;
			__obf_state_807_13:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).ScriptResultId != 0)
				{
					goto __obf_state_807_14;
				}
				goto IL_01fa;
			__obf_state_807_18:
				((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo = (ZoneCultivatesCycleSettleMsg)(new ZoneCultivatesCycleSettleMsg());
				goto IL_02e9;
			__obf_state_807_16:
				((ZoneCultivatesCycleSettleMsg)(((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo)).MergeFrom((ZoneCultivatesCycleSettleMsg)(((ZoneCultivatesScriptCompleteMsg)(other)).CycleSettleInfo));
				goto IL_01a9;
			__obf_state_807_default:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).TeamName != 0)
				{
					goto __obf_state_807_11;
				}
				goto IL_006a;
			__obf_state_807_20:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).CardTextId != 0)
				{
					goto __obf_state_807_19;
				}
				goto IL_01b4;
			__obf_state_807_9:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).ScriptState != 0)
				{
					goto __obf_state_807_7;
				}
				goto IL_00a7;
			__obf_state_807_19:
				((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId = (((ZoneCultivatesScriptCompleteMsg)(other)).CardTextId);
				goto IL_01b4;
			__obf_state_807_5:
				((PlayerCultivateScriptCompleteChessCardsMsg)(((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo)).MergeFrom((PlayerCultivateScriptCompleteChessCardsMsg)(((ZoneCultivatesScriptCompleteMsg)(other)).ChessCardInfo));
				goto IL_02f4;
			__obf_state_807_2:
				if (cycleSettleInfo_ == null)
				{
					goto __obf_state_807_18;
				}
				goto IL_02e9;
			__obf_state_807_10:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).ResultType != 0)
				{
					goto __obf_state_807_8;
				}
				goto IL_0205;
			__obf_state_807_14:
				((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId = (((ZoneCultivatesScriptCompleteMsg)(other)).ScriptResultId);
				goto IL_01fa;
			__obf_state_807_8:
				((ZoneCultivatesScriptCompleteMsg)(this)).ResultType = (((ZoneCultivatesScriptCompleteMsg)(other)).ResultType);
				goto IL_0205;
			__obf_state_807_7:
				((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState = (((ZoneCultivatesScriptCompleteMsg)(other)).ScriptState);
				goto IL_00a7;
			__obf_state_807_3:
				if (((ZoneCultivatesScriptCompleteMsg)(other)).IsFinalSuccess != 0)
				{
					goto __obf_state_807_0;
				}
				goto IL_00b2;
			__obf_state_807_12:
				if (chessCardInfo_ == null)
				{
					goto __obf_state_807_4;
				}
				goto IL_02ff;
			__obf_state_807_6:
				{
					((RepeatedField<ItemMsg>)(awardItem_)).Add((IEnumerable<ItemMsg>)(other.awardItem_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006a:
				goto __obf_state_807_10;
			IL_0205:
				goto __obf_state_807_9;
			IL_02ff:
				goto __obf_state_807_5;
			IL_00a7:
				goto __obf_state_807_20;
			IL_01a9:
				goto __obf_state_807_6;
			IL_01b4:
				goto __obf_state_807_3;
			IL_02f4:
				goto __obf_state_807_15;
			IL_02e9:
				goto __obf_state_807_16;
			IL_01fa:
				goto __obf_state_807_1;
			IL_00b2:
				goto __obf_state_807_13;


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
				int num = 23;
				while (true)
				{
					switch (num)
					{
					case 20:
						num = ((num2 <= (uint)16) ? 22 : 21);
						continue;
					case 26:
						((ZoneCultivatesScriptCompleteMsg)(this)).ScriptResultId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						if (chessCardInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0366;
					case 0:
						((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo = (ZoneCultivatesCycleSettleMsg)(new ZoneCultivatesCycleSettleMsg());
						goto IL_0294;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_00b8;
						}
						num = 13;
						continue;
					case 14:
						((RepeatedField<ItemMsg>)(awardItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
						break;
					case 5:
						num = ((num2 == (uint)90) ? 24 : 7);
						continue;
					case 22:
						num = ((num2 == (uint)8) ? 4 : 9);
						continue;
					case 19:
						((ZoneCultivatesScriptCompleteMsg)(this)).CardTextId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (cycleSettleInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0294;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).CycleSettleInfo));
						break;
					case 10:
						((ZoneCultivatesScriptCompleteMsg)(this)).ScriptState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo));
						break;
					case 13:
						((ZoneCultivatesScriptCompleteMsg)(this)).ResultType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 17:
						num = ((num2 == (uint)(40)) ? 15 : 25);
						continue;
					case 12:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 5 : 17);
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((ZoneCultivatesScriptCompleteMsg)(this)).IsFinalSuccess = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 == (uint)32)
						{
							num = 19;
							continue;
						}
						goto IL_00b8;
					case 3:
						if (num2 != (uint)106)
						{
							goto IL_00b8;
						}
						num = 14;
						continue;
					case 6:
						((ZoneCultivatesScriptCompleteMsg)(this)).ChessCardInfo = (PlayerCultivateScriptCompleteChessCardsMsg)(new PlayerCultivateScriptCompleteChessCardsMsg());
						goto IL_0366;
					default:
						num = ((num2 <= (uint)32) ? 20 : 12);
						continue;
					case 7:
						num = ((num2 == (uint)98) ? 2 : 3);
						continue;
					case 25:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00b8;
						}
						num = 26;
						continue;
					case 4:
						((ZoneCultivatesScriptCompleteMsg)(this)).TeamName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						{
							num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 16 : 10);
							continue;
						}
						IL_0294:
						num = 11;
						continue;
						IL_0366:
						num = 18;
						continue;
						IL_00b8:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
