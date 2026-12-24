namespace Vcm.Protocol
{
	public sealed class RoomSvrRoleInfo : IMessage<RoomSvrRoleInfo>, IMessage, IEquatable<RoomSvrRoleInfo>, IDeepCloneable<RoomSvrRoleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoomSvrRoleInfo> _parser = new MessageParser<RoomSvrRoleInfo>(() => new RoomSvrRoleInfo());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int NameFieldNumber = 1;

		private string name_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int MedalIpIdFieldNumber = 3;

		private int medalIpId_;

		public const int IsShowFieldNumber = 4;

		private bool isShow_;

		public const int IsReadyFieldNumber = 5;

		private bool isReady_;

		public const int PlayerInfoFieldNumber = 6;

		private FightPlayer playerInfo_;

		public const int StreamerIpIdFieldNumber = 7;

		private int streamerIpId_;

		public const int GidFieldNumber = 8;

		private ulong gid_;

		[DebuggerNonUserCode]
		public static MessageParser<RoomSvrRoleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[133];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoomSvrRoleInfo.Descriptor;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				int num = 2;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					default:
						text = name_;
						if (text == null)
						{
							result = text;
							num = 1;
							break;
						}
						goto IL_003f;
					case 1:
						text = "";
						goto IL_003f;
					case 0:
						{
							return (string)result;
						}
						IL_003f:
						result = text;
						num = 0;
						break;
					}
				}
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool HasName => name_ != null;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return level_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & (1)) != 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (1));
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLevel => (uint)(_hasBits0 & ExprUtility.Xor((-2097817526), (-2097817525))) > (uint)(0);

		[DebuggerNonUserCode]
		public int MedalIpId
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return medalIpId_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & 2) == 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 |= 2;
				medalIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasMedalIpId => (uint)(_hasBits0 & 2) > (uint)(0);

		[DebuggerNonUserCode]
		public bool IsShow
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return isShow_;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((ExprUtility.And((_hasBits0), (4)) == 0) ? 2 : 1);
				}
			}
			set
			{
				_hasBits0 |= ExprUtility.Add((2018297415), (-2018297411));
				isShow_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsShow => (uint)(_hasBits0 & (4)) > (uint)(0);

		[DebuggerNonUserCode]
		public bool IsReady
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return isReady_;
					case 0:
						return (byte)(0) != 0;
					}
					num = (((_hasBits0 & 8) == 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (8));
				isReady_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsReady => (uint)(_hasBits0 & 8) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public FightPlayer PlayerInfo
		{
			get
			{
				return playerInfo_;
			}
			set
			{
				playerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StreamerIpId
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return streamerIpId_;
					case 2:
						return 0;
					}
					num = (((_hasBits0 & 16) != 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 |= 16;
				streamerIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasStreamerIpId => (uint)(_hasBits0 & 16) > (uint)(0);

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return gid_;
					case 2:
						return (ulong)(0);
					}
					num = (((_hasBits0 & 32) != 0) ? 0 : 2);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (32));
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasGid => (uint)(_hasBits0 & 32) > (uint)(0);

		[DebuggerNonUserCode]
		public RoomSvrRoleInfo()
		{
		}

		[DebuggerNonUserCode]
		public RoomSvrRoleInfo(RoomSvrRoleInfo other)
		{
			int num = 2;
			RoomSvrRoleInfo roomSvrRoleInfo3 = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			object obj = default;
			while (true)
			{
				RoomSvrRoleInfo roomSvrRoleInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					roomSvrRoleInfo2 = roomSvrRoleInfo3;
					obj2 = null;
					goto IL_00b1;
				case 1:
					roomSvrRoleInfo2 = roomSvrRoleInfo3;
					obj2 = ((FightPlayer)(other.playerInfo_)).Clone();
					goto IL_00b1;
				case 3:
					{
						roomSvrRoleInfo.playerInfo_ = (FightPlayer)obj;
						streamerIpId_ = other.streamerIpId_;
						gid_ = other.gid_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b1:
					obj = obj2;
					roomSvrRoleInfo = roomSvrRoleInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				_hasBits0 = other._hasBits0;
				name_ = other.name_;
				level_ = other.level_;
				medalIpId_ = other.medalIpId_;
				isShow_ = other.isShow_;
				isReady_ = other.isReady_;
				if (other.playerInfo_ == null)
				{
					roomSvrRoleInfo3 = this;
					num = 0;
				}
				else
				{
					roomSvrRoleInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoomSvrRoleInfo Clone()
		{
			return new RoomSvrRoleInfo(this);
		}

		[DebuggerNonUserCode]
		public void ClearName()
		{
			name_ = null;
		}

		[DebuggerNonUserCode]
		public void ClearLevel()
		{
			_hasBits0 &= ExprUtility.Multiply((-996003215), (1729716958));
		}

		[DebuggerNonUserCode]
		public void ClearMedalIpId()
		{
			_hasBits0 &= -3;
		}

		[DebuggerNonUserCode]
		public void ClearIsShow()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (ExprUtility.Xor((256574580), (-256574577))));
		}

		[DebuggerNonUserCode]
		public void ClearIsReady()
		{
			_hasBits0 &= -1440105776 ^ 0x55D64527;
		}

		[DebuggerNonUserCode]
		public void ClearStreamerIpId()
		{
			_hasBits0 &= -17;
		}

		[DebuggerNonUserCode]
		public void ClearGid()
		{
			_hasBits0 &= -33;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoomSvrRoleInfo)(this)).Equals((RoomSvrRoleInfo)(other as RoomSvrRoleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoomSvrRoleInfo other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 10:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 8);
					break;
				case 17:
					num = ((((RoomSvrRoleInfo)(this)).MedalIpId == ((RoomSvrRoleInfo)(other)).MedalIpId) ? 15 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					num = ((((RoomSvrRoleInfo)(this)).Name != ((RoomSvrRoleInfo)(other)).Name) ? 13 : 16);
					break;
				case 6:
					num = ((((RoomSvrRoleInfo)(this)).IsReady == ((RoomSvrRoleInfo)(other)).IsReady) ? 14 : 18);
					break;
				case 16:
					num = ((((RoomSvrRoleInfo)(this)).Level == ((RoomSvrRoleInfo)(other)).Level) ? 17 : 2);
					break;
				case 5:
					num = ((((RoomSvrRoleInfo)(this)).StreamerIpId != ((RoomSvrRoleInfo)(other)).StreamerIpId) ? 11 : 12);
					break;
				case 12:
					num = ((((RoomSvrRoleInfo)(this)).Gid == ((RoomSvrRoleInfo)(other)).Gid) ? 9 : 10);
					break;
				case 14:
					num = ((!object.Equals(((RoomSvrRoleInfo)(this)).PlayerInfo, ((RoomSvrRoleInfo)(other)).PlayerInfo)) ? 19 : 5);
					break;
				case 15:
					num = ((((RoomSvrRoleInfo)(this)).IsShow == ((RoomSvrRoleInfo)(other)).IsShow) ? 6 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 9:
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
				case 7:
					num2 ^= ((RoomSvrRoleInfo)(this)).Gid.GetHashCode();
					goto IL_0142;
				case 0:
					if (((RoomSvrRoleInfo)(this)).HasIsReady)
					{
						num = 12;
						continue;
					}
					goto IL_005b;
				case 10:
					num2 ^= ((RoomSvrRoleInfo)(this)).MedalIpId.GetHashCode();
					goto IL_017b;
				case 12:
					num2 ^= ((RoomSvrRoleInfo)(this)).IsReady.GetHashCode();
					goto IL_005b;
				case 11:
					if (((RoomSvrRoleInfo)(this)).HasLevel)
					{
						num = 13;
						continue;
					}
					goto IL_0267;
				case 9:
					if (((RoomSvrRoleInfo)(this)).HasIsShow)
					{
						num = 8;
						continue;
					}
					goto IL_0091;
				case 13:
					num2 = ExprUtility.Xor((num2), (((RoomSvrRoleInfo)(this)).Level.GetHashCode()));
					goto IL_0267;
				case 3:
					num2 = ExprUtility.Xor((num2), (((RoomSvrRoleInfo)(this)).Name.GetHashCode()));
					goto IL_027f;
				case 4:
					if (((RoomSvrRoleInfo)(this)).HasMedalIpId)
					{
						num = 10;
						continue;
					}
					goto IL_017b;
				case 15:
					num2 ^= ((RoomSvrRoleInfo)(this)).StreamerIpId.GetHashCode();
					goto IL_0273;
				case 2:
					if (((RoomSvrRoleInfo)(this)).HasStreamerIpId)
					{
						num = 15;
						continue;
					}
					goto IL_0273;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 8:
					num2 ^= ((RoomSvrRoleInfo)(this)).IsShow.GetHashCode();
					goto IL_0091;
				case 1:
					num2 ^= ((RoomSvrRoleInfo)(this)).PlayerInfo.GetHashCode();
					goto IL_0199;
				case 17:
					if (playerInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0199;
				default:
					num2 = 1;
					if (((RoomSvrRoleInfo)(this)).HasName)
					{
						num = 3;
						continue;
					}
					goto IL_027f;
				case 14:
					{
						if (((RoomSvrRoleInfo)(this)).HasGid)
						{
							num = 7;
							continue;
						}
						goto IL_0142;
					}
					IL_0267:
					num = 4;
					continue;
					IL_0199:
					num = 2;
					continue;
					IL_017b:
					num = 9;
					continue;
					IL_0273:
					num = 14;
					continue;
					IL_0142:
					num = 6;
					continue;
					IL_027f:
					num = 11;
					continue;
					IL_005b:
					num = 17;
					continue;
					IL_0091:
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
						goto __obf_state_257_default;
			__obf_state_257_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((RoomSvrRoleInfo)(this)).Gid));
				goto IL_00d2;
			__obf_state_257_10:
				if (((RoomSvrRoleInfo)(this)).HasMedalIpId)
				{
					goto __obf_state_257_0;
				}
				goto IL_029d;
			__obf_state_257_17:
				if (((RoomSvrRoleInfo)(this)).HasStreamerIpId)
				{
					goto __obf_state_257_15;
				}
				goto IL_0091;
			__obf_state_257_9:
				if (((RoomSvrRoleInfo)(this)).HasIsReady)
				{
					goto __obf_state_257_8;
				}
				goto IL_02df;
			__obf_state_257_11:
				if (playerInfo_ != null)
				{
					goto __obf_state_257_14;
				}
				goto IL_026c;
			__obf_state_257_16:
				if (((RoomSvrRoleInfo)(this)).HasLevel)
				{
					goto __obf_state_257_12;
				}
				goto IL_0261;
			__obf_state_257_6:
				if (((RoomSvrRoleInfo)(this)).HasIsShow)
				{
					goto __obf_state_257_13;
				}
				goto IL_0277;
			__obf_state_257_default:
				if (((RoomSvrRoleInfo)(this)).HasName)
				{
					goto __obf_state_257_3;
				}
				goto IL_0122;
			__obf_state_257_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_257_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoomSvrRoleInfo)(this)).StreamerIpId));
				goto IL_0091;
			__obf_state_257_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RoomSvrRoleInfo)(this)).Name));
				goto IL_0122;
			__obf_state_257_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrRoleInfo)(this)).PlayerInfo));
				goto IL_026c;
			__obf_state_257_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoomSvrRoleInfo)(this)).MedalIpId));
				goto IL_029d;
			__obf_state_257_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoomSvrRoleInfo)(this)).IsShow ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0277;
			__obf_state_257_5:
				if (_unknownFields != null)
				{
					goto __obf_state_257_7;
				}
				return;
			__obf_state_257_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoomSvrRoleInfo)(this)).IsReady ? ((byte)1) : ((byte)0))) != 0);
				goto IL_02df;
			__obf_state_257_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoomSvrRoleInfo)(this)).Level));
				goto IL_0261;
			__obf_state_257_1:
				{
					if (((RoomSvrRoleInfo)(this)).HasGid)
					{
						goto __obf_state_257_2;
					}
					goto IL_00d2;
				}
			IL_02df:
				goto __obf_state_257_11;
			IL_0122:
				goto __obf_state_257_16;
			IL_0091:
				goto __obf_state_257_1;
			IL_0277:
				goto __obf_state_257_9;
			IL_0261:
				goto __obf_state_257_10;
			IL_00d2:
				goto __obf_state_257_5;
			IL_026c:
				goto __obf_state_257_17;
			IL_029d:
				goto __obf_state_257_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((RoomSvrRoleInfo)(this)).Gid));
					goto IL_00a4;
				case 16:
					if (((RoomSvrRoleInfo)(this)).HasGid)
					{
						num = 12;
						continue;
					}
					goto IL_00a4;
				case 1:
					if (playerInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_02a2;
				case 14:
					if (((RoomSvrRoleInfo)(this)).HasStreamerIpId)
					{
						num = 3;
						continue;
					}
					goto IL_02ad;
				default:
					num2 = 0;
					if (((RoomSvrRoleInfo)(this)).HasName)
					{
						num = 13;
						continue;
					}
					goto IL_00d1;
				case 9:
					if (((RoomSvrRoleInfo)(this)).HasMedalIpId)
					{
						num = 2;
						continue;
					}
					goto IL_01e6;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((RoomSvrRoleInfo)(this)).Level))));
					goto IL_00dc;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((RoomSvrRoleInfo)(this)).HasIsReady)
					{
						num = 15;
						continue;
					}
					goto IL_01f1;
				case 10:
					if (((RoomSvrRoleInfo)(this)).HasIsShow)
					{
						num = 7;
						continue;
					}
					goto IL_028a;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrRoleInfo)(this)).PlayerInfo))));
					goto IL_02a2;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoomSvrRoleInfo)(this)).MedalIpId));
					goto IL_01e6;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoomSvrRoleInfo)(this)).StreamerIpId));
					goto IL_02ad;
				case 15:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_01f1;
				case 17:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((RoomSvrRoleInfo)(this)).Name));
					goto IL_00d1;
				case 7:
					num2 += 2;
					goto IL_028a;
				case 11:
					{
						if (((RoomSvrRoleInfo)(this)).HasLevel)
						{
							num = 8;
							continue;
						}
						goto IL_00dc;
					}
					IL_00a4:
					num = 17;
					continue;
					IL_02ad:
					num = 16;
					continue;
					IL_028a:
					num = 0;
					continue;
					IL_01f1:
					num = 1;
					continue;
					IL_00dc:
					num = 9;
					continue;
					IL_02a2:
					num = 14;
					continue;
					IL_01e6:
					num = 10;
					continue;
					IL_00d1:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoomSvrRoleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_258_default;
			__obf_state_258_18:
				if (((RoomSvrRoleInfo)(other)).HasStreamerIpId)
				{
					goto __obf_state_258_17;
				}
				goto IL_0244;
			__obf_state_258_default:
				if (((RoomSvrRoleInfo)(other)).HasName)
				{
					goto __obf_state_258_11;
				}
				goto IL_010d;
			__obf_state_258_7:
				((RoomSvrRoleInfo)(this)).IsShow = ((((RoomSvrRoleInfo)(other)).IsShow ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0270;
			__obf_state_258_8:
				((RoomSvrRoleInfo)(this)).Level = (((RoomSvrRoleInfo)(other)).Level);
				goto IL_0286;
			__obf_state_258_16:
				if (((RoomSvrRoleInfo)(other)).HasIsShow)
				{
					goto __obf_state_258_7;
				}
				goto IL_0270;
			__obf_state_258_6:
				if (playerInfo_ == null)
				{
					goto __obf_state_258_15;
				}
				goto IL_005f;
			__obf_state_258_13:
				if (other.playerInfo_ != null)
				{
					goto __obf_state_258_6;
				}
				goto IL_027b;
			__obf_state_258_0:
				if (((RoomSvrRoleInfo)(other)).HasMedalIpId)
				{
					goto __obf_state_258_14;
				}
				goto IL_008e;
			__obf_state_258_14:
				((RoomSvrRoleInfo)(this)).MedalIpId = (((RoomSvrRoleInfo)(other)).MedalIpId);
				goto IL_008e;
			__obf_state_258_9:
				if (((RoomSvrRoleInfo)(other)).HasGid)
				{
					goto __obf_state_258_2;
				}
				goto IL_0213;
			__obf_state_258_2:
				((RoomSvrRoleInfo)(this)).Gid = (((RoomSvrRoleInfo)(other)).Gid);
				goto IL_0213;
			__obf_state_258_4:
				((RoomSvrRoleInfo)(this)).IsReady = ((((RoomSvrRoleInfo)(other)).IsReady ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0183;
			__obf_state_258_17:
				((RoomSvrRoleInfo)(this)).StreamerIpId = (((RoomSvrRoleInfo)(other)).StreamerIpId);
				goto IL_0244;
			__obf_state_258_3:
				((FightPlayer)(((RoomSvrRoleInfo)(this)).PlayerInfo)).MergeFrom((FightPlayer)(((RoomSvrRoleInfo)(other)).PlayerInfo));
				goto IL_027b;
			__obf_state_258_12:
				if (((RoomSvrRoleInfo)(other)).HasLevel)
				{
					goto __obf_state_258_8;
				}
				goto IL_0286;
			__obf_state_258_11:
				((RoomSvrRoleInfo)(this)).Name = (string)(((RoomSvrRoleInfo)(other)).Name);
				goto IL_010d;
			__obf_state_258_10:
				if (((RoomSvrRoleInfo)(other)).HasIsReady)
				{
					goto __obf_state_258_4;
				}
				goto IL_0183;
			__obf_state_258_15:
				((RoomSvrRoleInfo)(this)).PlayerInfo = (FightPlayer)(new FightPlayer());
				goto IL_005f;
			__obf_state_258_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0286:
				goto __obf_state_258_0;
			IL_0183:
				goto __obf_state_258_13;
			IL_0270:
				goto __obf_state_258_10;
			IL_0213:
				goto __obf_state_258_1;
			IL_008e:
				goto __obf_state_258_16;
			IL_0244:
				goto __obf_state_258_9;
			IL_027b:
				goto __obf_state_258_18;
			IL_010d:
				goto __obf_state_258_12;
			IL_005f:
				goto __obf_state_258_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0258;
						}
						num = 1;
						continue;
					case 13:
						num = ((num2 == (uint)56) ? 14 : 8);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 != (uint)64)
						{
							goto IL_0258;
						}
						num = 15;
						continue;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_0258;
						}
						num = 6;
						continue;
					case 12:
						((RoomSvrRoleInfo)(this)).IsShow = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 14:
						((RoomSvrRoleInfo)(this)).StreamerIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((RoomSvrRoleInfo)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 3:
						((RoomSvrRoleInfo)(this)).IsReady = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						num = ((num2 != (uint)(40)) ? 0 : 3);
						continue;
					case 21:
						((RoomSvrRoleInfo)(this)).MedalIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 <= (uint)(50)) ? 7 : 13);
						continue;
					case 9:
						((RoomSvrRoleInfo)(this)).PlayerInfo = (FightPlayer)(new FightPlayer());
						goto IL_0155;
					case 11:
						num = ((num2 <= (uint)16) ? 22 : 16);
						continue;
					case 16:
						num = ((num2 != (uint)(24)) ? 18 : 21);
						continue;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrRoleInfo)(this)).PlayerInfo));
						break;
					case 1:
						if (playerInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0155;
					default:
						num = ((num2 > (uint)32) ? 19 : 11);
						continue;
					case 22:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 20 : 10);
						continue;
					case 20:
						((RoomSvrRoleInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						((RoomSvrRoleInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if (num2 != (uint)32)
						{
							goto IL_0258;
						}
						num = 12;
						continue;
					case 5:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_0258:
						num = 2;
						continue;
						IL_0155:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}
