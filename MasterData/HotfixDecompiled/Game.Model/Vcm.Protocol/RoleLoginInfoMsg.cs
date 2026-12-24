namespace Vcm.Protocol
{
	public sealed class RoleLoginInfoMsg : IMessage<RoleLoginInfoMsg>, IMessage, IEquatable<RoleLoginInfoMsg>, IDeepCloneable<RoleLoginInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginInfoMsg> _parser = new MessageParser<RoleLoginInfoMsg>(() => new RoleLoginInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int NameFieldNumber = 2;

		private string name_;

		public const int RegistDateFieldNumber = 3;

		private long registDate_;

		public const int LevelFieldNumber = 4;

		private int level_;

		public const int ExpFieldNumber = 5;

		private int exp_;

		public const int GenderFieldNumber = 6;

		private int gender_;

		public const int SvrTimeFieldNumber = 7;

		private long svrTime_;

		public const int NewbieGuideCompeteFlagFieldNumber = 11;

		private ByteString newbieGuideCompeteFlag_;

		public const int NewbieGuideListFieldNumber = 12;

		private static readonly FieldCodec<NewbieGuideMsg> _repeated_newbieGuideList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<NewbieGuideMsg>)(NewbieGuideMsg.Parser));

		private readonly RepeatedField<NewbieGuideMsg> newbieGuideList_;

		public const int PlayerPhysicalInfoFieldNumber = 13;

		private PlayerPhysicalInfo playerPhysicalInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginInfoMsg.Descriptor;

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
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public long RegistDate
		{
			get
			{
				return registDate_;
			}
			set
			{
				registDate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Gender
		{
			get
			{
				return gender_;
			}
			set
			{
				gender_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long SvrTime
		{
			get
			{
				return svrTime_;
			}
			set
			{
				svrTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString NewbieGuideCompeteFlag
		{
			get
			{
				return newbieGuideCompeteFlag_;
			}
			set
			{
				newbieGuideCompeteFlag_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NewbieGuideMsg> NewbieGuideList => newbieGuideList_;

		[DebuggerNonUserCode]
		public PlayerPhysicalInfo PlayerPhysicalInfo
		{
			get
			{
				return playerPhysicalInfo_;
			}
			set
			{
				playerPhysicalInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginInfoMsg()
		{
			name_ = "";
			newbieGuideCompeteFlag_ = ByteString.Empty;
			newbieGuideList_ = new RepeatedField<NewbieGuideMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public RoleLoginInfoMsg(RoleLoginInfoMsg other)
		{
			int num = 3;
			RoleLoginInfoMsg roleLoginInfoMsg3 = default;
			RoleLoginInfoMsg roleLoginInfoMsg = default;
			object obj = default;
			while (true)
			{
				RoleLoginInfoMsg roleLoginInfoMsg2;
				object obj2;
				switch (num)
				{
				case 0:
					roleLoginInfoMsg2 = roleLoginInfoMsg3;
					obj2 = ((Vcm.Protocol.PlayerPhysicalInfo)(other.playerPhysicalInfo_)).Clone();
					goto IL_00df;
				case 1:
					roleLoginInfoMsg2 = roleLoginInfoMsg3;
					obj2 = null;
					goto IL_00df;
				case 2:
					{
						roleLoginInfoMsg.playerPhysicalInfo_ = (PlayerPhysicalInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00df:
					obj = obj2;
					roleLoginInfoMsg = roleLoginInfoMsg2;
					num = 2;
					continue;
				}
				this..ctor();
				gid_ = other.gid_;
				name_ = other.name_;
				registDate_ = other.registDate_;
				level_ = other.level_;
				exp_ = other.exp_;
				gender_ = other.gender_;
				svrTime_ = other.svrTime_;
				newbieGuideCompeteFlag_ = other.newbieGuideCompeteFlag_;
				newbieGuideList_ = ((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)).Clone();
				if (other.playerPhysicalInfo_ == null)
				{
					roleLoginInfoMsg3 = this;
					num = 1;
				}
				else
				{
					roleLoginInfoMsg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginInfoMsg Clone()
		{
			return new RoleLoginInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginInfoMsg)(this)).Equals((RoleLoginInfoMsg)(other as RoleLoginInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginInfoMsg other)
		{
			int num = ((other != null) ? 1 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((RoleLoginInfoMsg)(this)).Name != ((RoleLoginInfoMsg)(other)).Name) ? 15 : 16);
					break;
				case 17:
					num = ((((RoleLoginInfoMsg)(this)).Gid != ((RoleLoginInfoMsg)(other)).Gid) ? 23 : 10);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Equals((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_))) ? 2 : 21);
					break;
				case 13:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 22:
					num = ((((RoleLoginInfoMsg)(this)).Level == ((RoleLoginInfoMsg)(other)).Level) ? 20 : 19);
					break;
				case 1:
					num = ((other != this) ? 17 : 18);
					break;
				case 9:
					num = ((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag) != (ByteString)(((RoleLoginInfoMsg)(other)).NewbieGuideCompeteFlag) ? 3 : 5);
					break;
				case 12:
					return (byte)(0) != 0;
				case 20:
					num = ((((RoleLoginInfoMsg)(this)).Exp != ((RoleLoginInfoMsg)(other)).Exp) ? 12 : 4);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = (object.Equals(((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo, ((RoleLoginInfoMsg)(other)).PlayerPhysicalInfo) ? 14 : 0);
					break;
				case 11:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 18:
					return (byte)(1) != 0;
				case 8:
					num = ((((RoleLoginInfoMsg)(this)).SvrTime != ((RoleLoginInfoMsg)(other)).SvrTime) ? 6 : 9);
					break;
				case 19:
					return (byte)(0) != 0;
				case 16:
					num = ((((RoleLoginInfoMsg)(this)).RegistDate == ((RoleLoginInfoMsg)(other)).RegistDate) ? 22 : 11);
					break;
				case 4:
					num = ((((RoleLoginInfoMsg)(this)).Gender == ((RoleLoginInfoMsg)(other)).Gender) ? 8 : 13);
					break;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((RoleLoginInfoMsg)(this)).Exp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_024e;
				case 8:
					if (((RoleLoginInfoMsg)(this)).SvrTime != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_00e7;
				case 4:
					num2 ^= ((RoleLoginInfoMsg)(this)).Name.GetHashCode();
					goto IL_00ff;
				case 18:
					if (((RoleLoginInfoMsg)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ff;
				case 17:
					num2 ^= newbieGuideList_.GetHashCode();
					if (playerPhysicalInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_010b;
				case 12:
					if (((RoleLoginInfoMsg)(this)).Gender != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0063;
				case 7:
					if (((RoleLoginInfoMsg)(this)).RegistDate != 0L)
					{
						num = 19;
						continue;
					}
					goto IL_0147;
				case 2:
					num2 ^= ((RoleLoginInfoMsg)(this)).Exp.GetHashCode();
					goto IL_024e;
				case 16:
					num2 ^= ((RoleLoginInfoMsg)(this)).Gid.GetHashCode();
					goto IL_02a5;
				case 3:
					num2 ^= ((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag.GetHashCode();
					goto IL_00a0;
				case 0:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 10:
					num2 ^= ((RoleLoginInfoMsg)(this)).Level.GetHashCode();
					goto IL_027b;
				case 15:
					if (((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag)).Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((RoleLoginInfoMsg)(this)).Gid != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_02a5;
				case 5:
					num2 = ExprUtility.Xor((num2), (((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo.GetHashCode()));
					goto IL_010b;
				case 11:
					if (((RoleLoginInfoMsg)(this)).Level != 0)
					{
						num = 10;
						continue;
					}
					goto IL_027b;
				case 6:
					num2 ^= ((RoleLoginInfoMsg)(this)).Gender.GetHashCode();
					goto IL_0063;
				case 19:
					num2 ^= ((RoleLoginInfoMsg)(this)).RegistDate.GetHashCode();
					goto IL_0147;
				case 9:
					{
						num2 ^= ((RoleLoginInfoMsg)(this)).SvrTime.GetHashCode();
						goto IL_00e7;
					}
					IL_00ff:
					num = 7;
					continue;
					IL_027b:
					num = 1;
					continue;
					IL_00a0:
					num = 17;
					continue;
					IL_02a5:
					num = 18;
					continue;
					IL_024e:
					num = 12;
					continue;
					IL_0147:
					num = 11;
					continue;
					IL_00e7:
					num = 15;
					continue;
					IL_0063:
					num = 8;
					continue;
					IL_010b:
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
						goto __obf_state_50_default;
			__obf_state_50_18:
				if (((RoleLoginInfoMsg)(this)).Level != 0)
				{
					goto __obf_state_50_9;
				}
				goto IL_00cf;
			__obf_state_50_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginInfoMsg)(this)).Gender));
				goto IL_0272;
			__obf_state_50_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag));
				goto IL_01f1;
			__obf_state_50_default:
				if (((RoleLoginInfoMsg)(this)).Gid != 0L)
				{
					goto __obf_state_50_8;
				}
				goto IL_030b;
			__obf_state_50_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RoleLoginInfoMsg)(this)).Name));
				goto IL_0239;
			__obf_state_50_10:
				if (((RoleLoginInfoMsg)(this)).Gender != 0)
				{
					goto __obf_state_50_2;
				}
				goto IL_0272;
			__obf_state_50_11:
				if (((RoleLoginInfoMsg)(this)).Name.Length != 0)
				{
					goto __obf_state_50_16;
				}
				goto IL_0239;
			__obf_state_50_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((RoleLoginInfoMsg)(this)).Gid));
				goto IL_030b;
			__obf_state_50_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_50_4:
				if (_unknownFields != null)
				{
					goto __obf_state_50_6;
				}
				return;
			__obf_state_50_7:
				if (((RoleLoginInfoMsg)(this)).RegistDate != 0L)
				{
					goto __obf_state_50_1;
				}
				goto IL_0288;
			__obf_state_50_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((RoleLoginInfoMsg)(this)).SvrTime));
				goto IL_00f0;
			__obf_state_50_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((RoleLoginInfoMsg)(this)).RegistDate));
				goto IL_0288;
			__obf_state_50_13:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).WriteTo(ref output, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
				if (playerPhysicalInfo_ != null)
				{
					goto __obf_state_50_19;
				}
				goto IL_0071;
			__obf_state_50_15:
				if (((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_50_0;
				}
				goto IL_01f1;
			__obf_state_50_17:
				if (((RoleLoginInfoMsg)(this)).SvrTime != 0L)
				{
					goto __obf_state_50_5;
				}
				goto IL_00f0;
			__obf_state_50_14:
				if (((RoleLoginInfoMsg)(this)).Exp != 0)
				{
					goto __obf_state_50_3;
				}
				goto IL_0081;
			__obf_state_50_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo));
				goto IL_0071;
			__obf_state_50_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginInfoMsg)(this)).Level));
				goto IL_00cf;
			__obf_state_50_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginInfoMsg)(this)).Exp));
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_50_10;
			IL_00cf:
				goto __obf_state_50_14;
			IL_030b:
				goto __obf_state_50_11;
			IL_0071:
				goto __obf_state_50_4;
			IL_00f0:
				goto __obf_state_50_15;
			IL_01f1:
				goto __obf_state_50_13;
			IL_0288:
				goto __obf_state_50_18;
			IL_0272:
				goto __obf_state_50_17;
			IL_0239:
				goto __obf_state_50_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((RoleLoginInfoMsg)(this)).Gid))));
					goto IL_036d;
				case 12:
					if (((RoleLoginInfoMsg)(this)).RegistDate != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0132;
				case 9:
					if (((RoleLoginInfoMsg)(this)).Gender != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0383;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginInfoMsg)(this)).Gender));
					goto IL_0383;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((RoleLoginInfoMsg)(this)).SvrTime));
					goto IL_0378;
				case 15:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((RoleLoginInfoMsg)(this)).RegistDate))));
					goto IL_0132;
				case 0:
					if (((RoleLoginInfoMsg)(this)).Exp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02c5;
				case 4:
					if (((RoleLoginInfoMsg)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03c2;
				case 13:
					num2 = ExprUtility.Add((num2), (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).CalculateSize((FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec))));
					if (playerPhysicalInfo_ != null)
					{
						num = 19;
						continue;
					}
					goto IL_02f9;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((RoleLoginInfoMsg)(this)).Name));
					goto IL_0304;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo))));
					goto IL_02f9;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginInfoMsg)(this)).Level));
					goto IL_03c2;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RoleLoginInfoMsg)(this)).Exp))));
					goto IL_02c5;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag));
					goto IL_0262;
				case 14:
					if (((ByteString)(((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag)).Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0262;
				case 18:
					if (((RoleLoginInfoMsg)(this)).Name.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0304;
				case 17:
					if (((RoleLoginInfoMsg)(this)).SvrTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_0378;
				default:
					num2 = 0;
					if (((RoleLoginInfoMsg)(this)).Gid != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_036d;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0378:
					num = 14;
					continue;
					IL_0262:
					num = 13;
					continue;
					IL_0304:
					num = 12;
					continue;
					IL_0383:
					num = 17;
					continue;
					IL_02f9:
					num = 15;
					continue;
					IL_03c2:
					num = 0;
					continue;
					IL_036d:
					num = 18;
					continue;
					IL_02c5:
					num = 9;
					continue;
					IL_0132:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_51_default;
			__obf_state_51_1:
				((RoleLoginInfoMsg)(this)).Exp = (((RoleLoginInfoMsg)(other)).Exp);
				goto IL_011f;
			__obf_state_51_default:
				if (((RoleLoginInfoMsg)(other)).Gid != 0L)
				{
					goto __obf_state_51_16;
				}
				goto IL_030a;
			__obf_state_51_19:
				if (playerPhysicalInfo_ == null)
				{
					goto __obf_state_51_4;
				}
				goto IL_02c0;
			__obf_state_51_4:
				((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo = (Vcm.Protocol.PlayerPhysicalInfo)(new PlayerPhysicalInfo());
				goto IL_02c0;
			__obf_state_51_14:
				if (((ByteString)(((RoleLoginInfoMsg)(other)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_51_6;
				}
				goto IL_020d;
			__obf_state_51_13:
				if (((RoleLoginInfoMsg)(other)).Name.Length != 0)
				{
					goto __obf_state_51_0;
				}
				goto IL_0067;
			__obf_state_51_16:
				((RoleLoginInfoMsg)(this)).Gid = (((RoleLoginInfoMsg)(other)).Gid);
				goto IL_030a;
			__obf_state_51_8:
				((RoleLoginInfoMsg)(this)).Level = (((RoleLoginInfoMsg)(other)).Level);
				goto IL_0218;
			__obf_state_51_17:
				if (((RoleLoginInfoMsg)(other)).Exp != 0)
				{
					goto __obf_state_51_1;
				}
				goto IL_011f;
			__obf_state_51_10:
				((Vcm.Protocol.PlayerPhysicalInfo)(((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo)).MergeFrom((Vcm.Protocol.PlayerPhysicalInfo)(((RoleLoginInfoMsg)(other)).PlayerPhysicalInfo));
				goto IL_00c8;
			__obf_state_51_7:
				if (((RoleLoginInfoMsg)(other)).SvrTime != 0L)
				{
					goto __obf_state_51_15;
				}
				goto IL_028f;
			__obf_state_51_12:
				if (((RoleLoginInfoMsg)(other)).Gender != 0)
				{
					goto __obf_state_51_11;
				}
				goto IL_0336;
			__obf_state_51_0:
				((RoleLoginInfoMsg)(this)).Name = (string)(((RoleLoginInfoMsg)(other)).Name);
				goto IL_0067;
			__obf_state_51_18:
				((RoleLoginInfoMsg)(this)).RegistDate = (((RoleLoginInfoMsg)(other)).RegistDate);
				goto IL_0095;
			__obf_state_51_6:
				((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag = (ByteString)(((RoleLoginInfoMsg)(other)).NewbieGuideCompeteFlag);
				goto IL_020d;
			__obf_state_51_15:
				((RoleLoginInfoMsg)(this)).SvrTime = (((RoleLoginInfoMsg)(other)).SvrTime);
				goto IL_028f;
			__obf_state_51_5:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Add((IEnumerable<NewbieGuideMsg>)(other.newbieGuideList_));
				if (other.playerPhysicalInfo_ != null)
				{
					goto __obf_state_51_19;
				}
				goto IL_00c8;
			__obf_state_51_9:
				if (((RoleLoginInfoMsg)(other)).Level != 0)
				{
					goto __obf_state_51_8;
				}
				goto IL_0218;
			__obf_state_51_11:
				((RoleLoginInfoMsg)(this)).Gender = (((RoleLoginInfoMsg)(other)).Gender);
				goto IL_0336;
			__obf_state_51_20:
				if (((RoleLoginInfoMsg)(other)).RegistDate != 0L)
				{
					goto __obf_state_51_18;
				}
				goto IL_0095;
			__obf_state_51_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_020d:
				goto __obf_state_51_5;
			IL_0095:
				goto __obf_state_51_9;
			IL_0336:
				goto __obf_state_51_7;
			IL_02c0:
				goto __obf_state_51_10;
			IL_028f:
				goto __obf_state_51_14;
			IL_00c8:
				goto __obf_state_51_3;
			IL_0218:
				goto __obf_state_51_17;
			IL_011f:
				goto __obf_state_51_12;
			IL_0067:
				goto __obf_state_51_20;
			IL_030a:
				goto __obf_state_51_13;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 != (uint)18)
						{
							goto IL_01c6;
						}
						num = 3;
						continue;
					case 23:
						if (playerPhysicalInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0188;
					case 8:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 2 : 25);
						continue;
					case 24:
						if (num2 != (uint)(40))
						{
							goto IL_01c6;
						}
						num = 12;
						continue;
					case 6:
						if (num2 == (uint)106)
						{
							num = 23;
							continue;
						}
						goto IL_01c6;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RoleLoginInfoMsg)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 0:
						num = ((num2 == (uint)98) ? 7 : 6);
						continue;
					case 14:
						num = ((num2 <= (uint)18) ? 20 : 18);
						continue;
					case 25:
						if (num2 != (uint)56)
						{
							goto IL_01c6;
						}
						num = 22;
						continue;
					case 2:
						((RoleLoginInfoMsg)(this)).Gender = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 != (uint)90) ? 0 : 13);
						continue;
					case 9:
						((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo = (Vcm.Protocol.PlayerPhysicalInfo)(new PlayerPhysicalInfo());
						goto IL_0188;
					case 21:
						num = ((num2 <= (uint)56) ? 8 : 15);
						continue;
					case 13:
						((RoleLoginInfoMsg)(this)).NewbieGuideCompeteFlag = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginInfoMsg)(this)).PlayerPhysicalInfo));
						break;
					case 26:
						num = ((num2 != (uint)32) ? 24 : 19);
						continue;
					case 7:
						((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).AddEntriesFrom(ref input, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
						break;
					case 12:
						((RoleLoginInfoMsg)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 != (uint)(24)) ? 26 : 10);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 14 : 21);
						continue;
					case 10:
						((RoleLoginInfoMsg)(this)).RegistDate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 17:
						((RoleLoginInfoMsg)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 20:
						num = ((num2 == (uint)8) ? 17 : 4);
						continue;
					case 22:
						((RoleLoginInfoMsg)(this)).SvrTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 19:
						{
							((RoleLoginInfoMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01c6:
						num = 16;
						continue;
						IL_0188:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
