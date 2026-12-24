namespace Vcm.Protocol
{
	public sealed class PvpGameResult : IMessage<PvpGameResult>, IMessage, IEquatable<PvpGameResult>, IDeepCloneable<PvpGameResult>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpGameResult> _parser = new MessageParser<PvpGameResult>(() => new PvpGameResult());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int ResultFieldNumber = 2;

		private int result_;

		public const int IsRobotFieldNumber = 3;

		private int isRobot_;

		public const int ErrMsgFieldNumber = 4;

		private ByteString errMsg_;

		public const int StateFieldNumber = 5;

		private int state_;

		public const int FightDetailFieldNumber = 6;

		private FightDetail fightDetail_;

		public const int VerifyResultFieldNumber = 7;

		private int verifyResult_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpGameResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1719841873), (-1719841917))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpGameResult.Descriptor;

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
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
		public int IsRobot
		{
			get
			{
				return isRobot_;
			}
			set
			{
				isRobot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString ErrMsg
		{
			get
			{
				return errMsg_;
			}
			set
			{
				errMsg_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightDetail FightDetail
		{
			get
			{
				return fightDetail_;
			}
			set
			{
				fightDetail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VerifyResult
		{
			get
			{
				return verifyResult_;
			}
			set
			{
				verifyResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpGameResult()
		{
			errMsg_ = ByteString.Empty;
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PvpGameResult(PvpGameResult other)
		{
			int num = 2;
			PvpGameResult pvpGameResult3 = default;
			PvpGameResult pvpGameResult = default;
			object obj = default;
			while (true)
			{
				PvpGameResult pvpGameResult2;
				object obj2;
				switch (num)
				{
				case 1:
					pvpGameResult2 = pvpGameResult3;
					obj2 = null;
					goto IL_00a8;
				case 3:
					pvpGameResult2 = pvpGameResult3;
					obj2 = ((FightDetail)(other.fightDetail_)).Clone();
					goto IL_00a8;
				case 0:
					{
						pvpGameResult.fightDetail_ = (FightDetail)obj;
						verifyResult_ = other.verifyResult_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a8:
					obj = obj2;
					pvpGameResult = pvpGameResult2;
					num = 0;
					continue;
				}
				this..ctor();
				gid_ = other.gid_;
				result_ = other.result_;
				isRobot_ = other.isRobot_;
				errMsg_ = other.errMsg_;
				state_ = other.state_;
				if (other.fightDetail_ == null)
				{
					pvpGameResult3 = this;
					num = 1;
				}
				else
				{
					pvpGameResult3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpGameResult Clone()
		{
			return new PvpGameResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpGameResult)(this)).Equals((PvpGameResult)(other as PvpGameResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpGameResult other)
		{
			int num = ((other != null) ? 12 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (object.Equals(((PvpGameResult)(this)).FightDetail, ((PvpGameResult)(other)).FightDetail) ? 2 : 6);
					break;
				case 2:
					num = ((((PvpGameResult)(this)).VerifyResult == ((PvpGameResult)(other)).VerifyResult) ? 10 : 16);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!(ByteString)(((PvpGameResult)(this)).ErrMsg) != (ByteString)(((PvpGameResult)(other)).ErrMsg)) ? 13 : 8);
					break;
				case 13:
					num = ((((PvpGameResult)(this)).State != ((PvpGameResult)(other)).State) ? 7 : 5);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((other != this) ? 3 : 9);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((PvpGameResult)(this)).Gid != ((PvpGameResult)(other)).Gid) ? 11 : 0);
					break;
				case 16:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 0:
					num = ((((PvpGameResult)(this)).Result != ((PvpGameResult)(other)).Result) ? 17 : 15);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 15:
					num = ((((PvpGameResult)(this)).IsRobot != ((PvpGameResult)(other)).IsRobot) ? 14 : 4);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((PvpGameResult)(this)).Result != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00f9;
				case 7:
					if (((PvpGameResult)(this)).State != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01ac;
				case 3:
					if (((PvpGameResult)(this)).VerifyResult != 0)
					{
						num = 13;
						continue;
					}
					goto IL_008b;
				case 12:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 13:
					num2 ^= ((PvpGameResult)(this)).VerifyResult.GetHashCode();
					goto IL_008b;
				case 10:
					num2 = ExprUtility.Xor((num2), (((PvpGameResult)(this)).Result.GetHashCode()));
					goto IL_00f9;
				case 1:
					num2 ^= ((PvpGameResult)(this)).ErrMsg.GetHashCode();
					goto IL_00b0;
				case 15:
					if (((PvpGameResult)(this)).IsRobot != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0271;
				case 11:
					num2 = ExprUtility.Xor((num2), (((PvpGameResult)(this)).Gid.GetHashCode()));
					goto IL_0078;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((PvpGameResult)(this)).State.GetHashCode();
					goto IL_01ac;
				case 5:
					num2 = ExprUtility.Xor((num2), (((PvpGameResult)(this)).IsRobot.GetHashCode()));
					goto IL_0271;
				case 6:
					num2 ^= ((PvpGameResult)(this)).FightDetail.GetHashCode();
					goto IL_00a5;
				case 14:
					if (fightDetail_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_00a5;
				default:
					num2 = 1;
					if (((PvpGameResult)(this)).Gid != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_0078;
				case 9:
					{
						if (((ByteString)(((PvpGameResult)(this)).ErrMsg)).Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00b0;
					}
					IL_008b:
					num = 12;
					continue;
					IL_00a5:
					num = 3;
					continue;
					IL_0078:
					num = 4;
					continue;
					IL_00f9:
					num = 15;
					continue;
					IL_0271:
					num = 9;
					continue;
					IL_00b0:
					num = 7;
					continue;
					IL_01ac:
					num = 14;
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
						goto __obf_state_109_default;
			__obf_state_109_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameResult)(this)).IsRobot));
				goto IL_00fc;
			__obf_state_109_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PvpGameResult)(this)).Gid));
				goto IL_012f;
			__obf_state_109_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpGameResult)(this)).FightDetail));
				goto IL_0280;
			__obf_state_109_2:
				if (_unknownFields != null)
				{
					goto __obf_state_109_6;
				}
				return;
			__obf_state_109_15:
				if (((PvpGameResult)(this)).IsRobot != 0)
				{
					goto __obf_state_109_11;
				}
				goto IL_00fc;
			__obf_state_109_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameResult)(this)).Result));
				goto IL_02c5;
			__obf_state_109_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_109_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((PvpGameResult)(this)).ErrMsg));
				goto IL_01c4;
			__obf_state_109_3:
				if (((ByteString)(((PvpGameResult)(this)).ErrMsg)).Length != 0)
				{
					goto __obf_state_109_1;
				}
				goto IL_01c4;
			__obf_state_109_14:
				if (((PvpGameResult)(this)).VerifyResult != 0)
				{
					goto __obf_state_109_4;
				}
				goto IL_02db;
			__obf_state_109_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameResult)(this)).State));
				goto IL_02d0;
			__obf_state_109_9:
				if (((PvpGameResult)(this)).Result != 0)
				{
					goto __obf_state_109_5;
				}
				goto IL_02c5;
			__obf_state_109_default:
				if (((PvpGameResult)(this)).Gid != 0L)
				{
					goto __obf_state_109_8;
				}
				goto IL_012f;
			__obf_state_109_0:
				if (fightDetail_ != null)
				{
					goto __obf_state_109_13;
				}
				goto IL_0280;
			__obf_state_109_12:
				if (((PvpGameResult)(this)).State != 0)
				{
					goto __obf_state_109_10;
				}
				goto IL_02d0;
			__obf_state_109_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameResult)(this)).VerifyResult));
					goto IL_02db;
				}
			IL_00fc:
				goto __obf_state_109_3;
			IL_0280:
				goto __obf_state_109_14;
			IL_02d0:
				goto __obf_state_109_0;
			IL_02db:
				goto __obf_state_109_2;
			IL_012f:
				goto __obf_state_109_9;
			IL_01c4:
				goto __obf_state_109_12;
			IL_02c5:
				goto __obf_state_109_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeBytesSize((ByteString)(((PvpGameResult)(this)).ErrMsg))))));
					goto IL_0318;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((PvpGameResult)(this)).FightDetail))));
					goto IL_0302;
				case 12:
					if (((ByteString)(((PvpGameResult)(this)).ErrMsg)).Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0318;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpGameResult)(this)).VerifyResult))))));
					goto IL_0079;
				case 4:
					if (fightDetail_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0302;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((PvpGameResult)(this)).Gid))));
					goto IL_008c;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpGameResult)(this)).State));
					goto IL_030d;
				case 6:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					if (((PvpGameResult)(this)).VerifyResult != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0079;
				case 0:
					if (((PvpGameResult)(this)).State != 0)
					{
						num = 1;
						continue;
					}
					goto IL_030d;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PvpGameResult)(this)).Result));
					goto IL_0069;
				default:
					num2 = 0;
					if (((PvpGameResult)(this)).Gid != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_008c;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpGameResult)(this)).IsRobot))));
					goto IL_0272;
				case 10:
					if (((PvpGameResult)(this)).Result != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 7:
					{
						if (((PvpGameResult)(this)).IsRobot != 0)
						{
							num = 13;
							continue;
						}
						goto IL_0272;
					}
					IL_0079:
					num = 6;
					continue;
					IL_0272:
					num = 12;
					continue;
					IL_0069:
					num = 7;
					continue;
					IL_0302:
					num = 3;
					continue;
					IL_030d:
					num = 4;
					continue;
					IL_008c:
					num = 10;
					continue;
					IL_0318:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpGameResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_110_default;
			__obf_state_110_4:
				if (((PvpGameResult)(other)).IsRobot != 0)
				{
					goto __obf_state_110_1;
				}
				goto IL_0270;
			__obf_state_110_7:
				((PvpGameResult)(this)).ErrMsg = (ByteString)(((PvpGameResult)(other)).ErrMsg);
				goto IL_0057;
			__obf_state_110_default:
				if (((PvpGameResult)(other)).Gid != 0L)
				{
					goto __obf_state_110_9;
				}
				goto IL_016a;
			__obf_state_110_14:
				if (((PvpGameResult)(other)).VerifyResult != 0)
				{
					goto __obf_state_110_8;
				}
				goto IL_009a;
			__obf_state_110_11:
				((FightDetail)(((PvpGameResult)(this)).FightDetail)).MergeFrom((FightDetail)(((PvpGameResult)(other)).FightDetail));
				goto IL_0265;
			__obf_state_110_1:
				((PvpGameResult)(this)).IsRobot = (((PvpGameResult)(other)).IsRobot);
				goto IL_0270;
			__obf_state_110_6:
				if (((PvpGameResult)(other)).Result != 0)
				{
					goto __obf_state_110_12;
				}
				goto IL_018d;
			__obf_state_110_5:
				if (((ByteString)(((PvpGameResult)(other)).ErrMsg)).Length != 0)
				{
					goto __obf_state_110_7;
				}
				goto IL_0057;
			__obf_state_110_3:
				((PvpGameResult)(this)).FightDetail = (FightDetail)(new FightDetail());
				goto IL_0198;
			__obf_state_110_0:
				if (fightDetail_ == null)
				{
					goto __obf_state_110_3;
				}
				goto IL_0198;
			__obf_state_110_13:
				if (((PvpGameResult)(other)).State != 0)
				{
					goto __obf_state_110_15;
				}
				goto IL_0104;
			__obf_state_110_16:
				if (other.fightDetail_ != null)
				{
					goto __obf_state_110_0;
				}
				goto IL_0265;
			__obf_state_110_9:
				((PvpGameResult)(this)).Gid = (((PvpGameResult)(other)).Gid);
				goto IL_016a;
			__obf_state_110_15:
				((PvpGameResult)(this)).State = (((PvpGameResult)(other)).State);
				goto IL_0104;
			__obf_state_110_8:
				((PvpGameResult)(this)).VerifyResult = (((PvpGameResult)(other)).VerifyResult);
				goto IL_009a;
			__obf_state_110_12:
				((PvpGameResult)(this)).Result = (((PvpGameResult)(other)).Result);
				goto IL_018d;
			__obf_state_110_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0270:
				goto __obf_state_110_5;
			IL_0104:
				goto __obf_state_110_16;
			IL_016a:
				goto __obf_state_110_6;
			IL_0198:
				goto __obf_state_110_11;
			IL_0057:
				goto __obf_state_110_13;
			IL_018d:
				goto __obf_state_110_4;
			IL_0265:
				goto __obf_state_110_14;
			IL_009a:
				goto __obf_state_110_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 17:
						((PvpGameResult)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 11:
						if (num2 == (uint)(24))
						{
							num = 5;
							continue;
						}
						goto IL_0289;
					case 19:
						num = ((num2 != (uint)ExprUtility.Multiply((204414885), (71198922))) ? 18 : 10);
						continue;
					case 9:
						num = ((num2 == (uint)34) ? 3 : 14);
						continue;
					case 15:
						num = ((num2 != (uint)8) ? 6 : 17);
						continue;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 15 : 2);
						continue;
					case 5:
						((PvpGameResult)(this)).IsRobot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 13:
						((PvpGameResult)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 <= (uint)(40)) ? 9 : 19);
						continue;
					case 10:
						if (fightDetail_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01c0;
					case 3:
						((PvpGameResult)(this)).ErrMsg = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 4:
						((PvpGameResult)(this)).FightDetail = (FightDetail)(new FightDetail());
						goto IL_01c0;
					case 16:
						((PvpGameResult)(this)).VerifyResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpGameResult)(this)).FightDetail));
						break;
					case 18:
						if (num2 == (uint)56)
						{
							num = 16;
							continue;
						}
						goto IL_0289;
					case 8:
						((PvpGameResult)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)16) ? 11 : 8);
						continue;
					case 14:
						{
							if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
							{
								num = 13;
								continue;
							}
							goto IL_0289;
						}
						IL_01c0:
						num = 7;
						continue;
						IL_0289:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
