namespace Vcm.Protocol
{
	public sealed class ZoneLoginReq : IMessage<ZoneLoginReq>, IMessage, IEquatable<ZoneLoginReq>, IDeepCloneable<ZoneLoginReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneLoginReq> _parser = new MessageParser<ZoneLoginReq>(() => new ZoneLoginReq());

		private UnknownFieldSet _unknownFields;

		public const int LoginTypeFieldNumber = 1;

		private int loginType_;

		public const int RegNameFieldNumber = 2;

		private string regName_;

		public const int GenderFieldNumber = 3;

		private int gender_;

		public const int OssMsgFieldNumber = 4;

		private OssInfo ossMsg_;

		public const int PayMsgFieldNumber = 5;

		private ClientPayMsg payMsg_;

		public const int ClientVersionFieldNumber = 6;

		private ClientVersionMsg clientVersion_;

		public const int LoginUniqIdFieldNumber = 7;

		private long loginUniqId_;

		public const int LoginSrcPlatFieldNumber = 8;

		private int loginSrcPlat_;

		public const int ClientTypeFieldNumber = 9;

		private int clientType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLoginReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLoginReq.Descriptor;

		[DebuggerNonUserCode]
		public int LoginType
		{
			get
			{
				return loginType_;
			}
			set
			{
				loginType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string RegName
		{
			get
			{
				return regName_;
			}
			set
			{
				regName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public OssInfo OssMsg
		{
			get
			{
				return ossMsg_;
			}
			set
			{
				ossMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientPayMsg PayMsg
		{
			get
			{
				return payMsg_;
			}
			set
			{
				payMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LoginUniqId
		{
			get
			{
				return loginUniqId_;
			}
			set
			{
				loginUniqId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LoginSrcPlat
		{
			get
			{
				return loginSrcPlat_;
			}
			set
			{
				loginSrcPlat_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ClientType
		{
			get
			{
				return clientType_;
			}
			set
			{
				clientType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginReq()
		{
			regName_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneLoginReq(ZoneLoginReq other)
		{
			int num = 8;
			ZoneLoginReq zoneLoginReq7 = default;
			ZoneLoginReq zoneLoginReq5 = default;
			object obj4 = default;
			ZoneLoginReq zoneLoginReq9 = default;
			ZoneLoginReq zoneLoginReq3 = default;
			ZoneLoginReq zoneLoginReq4 = default;
			object obj3 = default;
			ZoneLoginReq zoneLoginReq = default;
			object obj = default;
			while (true)
			{
				ZoneLoginReq zoneLoginReq8;
				object obj6;
				ZoneLoginReq zoneLoginReq6;
				object obj5;
				ZoneLoginReq zoneLoginReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneLoginReq8 = zoneLoginReq7;
					obj6 = null;
					goto IL_0133;
				case 9:
					zoneLoginReq5.ossMsg_ = (OssInfo)obj4;
					if (other.payMsg_ == null)
					{
						zoneLoginReq7 = this;
						num = 3;
					}
					else
					{
						zoneLoginReq7 = this;
						num = 6;
					}
					continue;
				case 4:
					zoneLoginReq6 = zoneLoginReq9;
					obj5 = null;
					goto IL_010c;
				case 0:
					zoneLoginReq6 = zoneLoginReq9;
					obj5 = ((OssInfo)(other.ossMsg_)).Clone();
					goto IL_010c;
				case 1:
					zoneLoginReq2 = zoneLoginReq3;
					obj2 = ((ClientVersionMsg)(other.clientVersion_)).Clone();
					goto IL_015c;
				case 6:
					zoneLoginReq8 = zoneLoginReq7;
					obj6 = ((ClientPayMsg)(other.payMsg_)).Clone();
					goto IL_0133;
				case 7:
					zoneLoginReq4.payMsg_ = (ClientPayMsg)obj3;
					if (other.clientVersion_ == null)
					{
						zoneLoginReq3 = this;
						num = 5;
					}
					else
					{
						zoneLoginReq3 = this;
						num = 1;
					}
					continue;
				case 5:
					zoneLoginReq2 = zoneLoginReq3;
					obj2 = null;
					goto IL_015c;
				case 2:
					{
						zoneLoginReq.clientVersion_ = (ClientVersionMsg)obj;
						loginUniqId_ = other.loginUniqId_;
						loginSrcPlat_ = other.loginSrcPlat_;
						clientType_ = other.clientType_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_010c:
					obj4 = obj5;
					zoneLoginReq5 = zoneLoginReq6;
					num = 9;
					continue;
					IL_015c:
					obj = obj2;
					zoneLoginReq = zoneLoginReq2;
					num = 2;
					continue;
					IL_0133:
					obj3 = obj6;
					zoneLoginReq4 = zoneLoginReq8;
					num = 7;
					continue;
				}
				this..ctor();
				loginType_ = other.loginType_;
				regName_ = other.regName_;
				gender_ = other.gender_;
				if (other.ossMsg_ == null)
				{
					zoneLoginReq9 = this;
					num = 4;
				}
				else
				{
					zoneLoginReq9 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginReq Clone()
		{
			return new ZoneLoginReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLoginReq)(this)).Equals((ZoneLoginReq)(other as ZoneLoginReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLoginReq other)
		{
			int num = ((other != null) ? 12 : 13);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)(1) != 0;
				case 3:
					num = ((!object.Equals(((ZoneLoginReq)(this)).PayMsg, ((ZoneLoginReq)(other)).PayMsg)) ? 11 : 6);
					break;
				case 19:
					num = ((((ZoneLoginReq)(this)).LoginType == ((ZoneLoginReq)(other)).LoginType) ? 20 : 10);
					break;
				case 21:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 17 : 19);
					break;
				case 8:
					num = ((!object.Equals(((ZoneLoginReq)(this)).OssMsg, ((ZoneLoginReq)(other)).OssMsg)) ? 7 : 3);
					break;
				case 1:
					num = ((((ZoneLoginReq)(this)).Gender != ((ZoneLoginReq)(other)).Gender) ? 0 : 8);
					break;
				case 14:
					num = ((((ZoneLoginReq)(this)).LoginSrcPlat == ((ZoneLoginReq)(other)).LoginSrcPlat) ? 2 : 21);
					break;
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneLoginReq)(this)).LoginUniqId != ((ZoneLoginReq)(other)).LoginUniqId) ? 9 : 14);
					break;
				case 2:
					num = ((((ZoneLoginReq)(this)).ClientType != ((ZoneLoginReq)(other)).ClientType) ? 18 : 15);
					break;
				case 16:
					return (byte)(0) != 0;
				case 6:
					num = ((!object.Equals(((ZoneLoginReq)(this)).ClientVersion, ((ZoneLoginReq)(other)).ClientVersion)) ? 16 : 4);
					break;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					num = ((!(((ZoneLoginReq)(this)).RegName != ((ZoneLoginReq)(other)).RegName)) ? 1 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 15:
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
				case 1:
					if (((ZoneLoginReq)(this)).LoginUniqId != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_01a3;
				case 15:
					num2 ^= ((ZoneLoginReq)(this)).PayMsg.GetHashCode();
					goto IL_018d;
				case 10:
					if (payMsg_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_018d;
				case 17:
					num2 ^= ((ZoneLoginReq)(this)).LoginSrcPlat.GetHashCode();
					goto IL_0274;
				case 16:
					num2 ^= ((ZoneLoginReq)(this)).ClientType.GetHashCode();
					goto IL_02ea;
				case 11:
					num2 ^= ((ZoneLoginReq)(this)).LoginType.GetHashCode();
					goto IL_00b6;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginReq)(this)).LoginUniqId.GetHashCode()));
					goto IL_01a3;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((ZoneLoginReq)(this)).LoginSrcPlat != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0274;
				case 14:
					if (((ZoneLoginReq)(this)).Gender != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0269;
				case 18:
					if (((ZoneLoginReq)(this)).ClientType != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02ea;
				case 12:
					num2 ^= ((ZoneLoginReq)(this)).ClientVersion.GetHashCode();
					goto IL_0061;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (clientVersion_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0061;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginReq)(this)).RegName.GetHashCode()));
					goto IL_0143;
				case 4:
					num2 ^= ((ZoneLoginReq)(this)).Gender.GetHashCode();
					goto IL_0269;
				case 19:
					if (((ZoneLoginReq)(this)).RegName.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0143;
				default:
					num2 = 1;
					if (((ZoneLoginReq)(this)).LoginType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00b6;
				case 8:
					num2 ^= ((ZoneLoginReq)(this)).OssMsg.GetHashCode();
					goto IL_00f7;
				case 13:
					{
						if (ossMsg_ != null)
						{
							num = 8;
							continue;
						}
						goto IL_00f7;
					}
					IL_02ea:
					num = 5;
					continue;
					IL_00f7:
					num = 10;
					continue;
					IL_0274:
					num = 18;
					continue;
					IL_0143:
					num = 14;
					continue;
					IL_01a3:
					num = 9;
					continue;
					IL_0061:
					num = 1;
					continue;
					IL_018d:
					num = 3;
					continue;
					IL_0269:
					num = 13;
					continue;
					IL_00b6:
					num = 19;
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
						goto __obf_state_481_default;
			__obf_state_481_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginReq)(this)).ClientType));
				goto IL_0079;
			__obf_state_481_9:
				if (payMsg_ != null)
				{
					goto __obf_state_481_15;
				}
				goto IL_0071;
			__obf_state_481_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginReq)(this)).ClientVersion));
				goto IL_0069;
			__obf_state_481_16:
				if (((ZoneLoginReq)(this)).RegName.Length != 0)
				{
					goto __obf_state_481_7;
				}
				goto IL_0257;
			__obf_state_481_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneLoginReq)(this)).RegName));
				goto IL_0257;
			__obf_state_481_2:
				if (((ZoneLoginReq)(this)).LoginUniqId != 0L)
				{
					goto __obf_state_481_6;
				}
				goto IL_02c2;
			__obf_state_481_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginReq)(this)).LoginSrcPlat));
				goto IL_023c;
			__obf_state_481_5:
				if (((ZoneLoginReq)(this)).Gender != 0)
				{
					goto __obf_state_481_11;
				}
				goto IL_0369;
			__obf_state_481_14:
				if (((ZoneLoginReq)(this)).ClientType != 0)
				{
					goto __obf_state_481_8;
				}
				goto IL_0079;
			__obf_state_481_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginReq)(this)).OssMsg));
				goto IL_0061;
			__obf_state_481_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_481_1:
				if (((ZoneLoginReq)(this)).LoginSrcPlat != 0)
				{
					goto __obf_state_481_12;
				}
				goto IL_023c;
			__obf_state_481_default:
				if (((ZoneLoginReq)(this)).LoginType != 0)
				{
					goto __obf_state_481_17;
				}
				goto IL_00be;
			__obf_state_481_0:
				if (ossMsg_ != null)
				{
					goto __obf_state_481_3;
				}
				goto IL_0061;
			__obf_state_481_19:
				if (clientVersion_ != null)
				{
					goto __obf_state_481_4;
				}
				goto IL_0069;
			__obf_state_481_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginReq)(this)).PayMsg));
				goto IL_0071;
			__obf_state_481_18:
				if (_unknownFields != null)
				{
					goto __obf_state_481_10;
				}
				return;
			__obf_state_481_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneLoginReq)(this)).LoginUniqId));
				goto IL_02c2;
			__obf_state_481_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginReq)(this)).LoginType));
				goto IL_00be;
			__obf_state_481_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginReq)(this)).Gender));
					goto IL_0369;
				}
			IL_0257:
				goto __obf_state_481_5;
			IL_00be:
				goto __obf_state_481_16;
			IL_0069:
				goto __obf_state_481_2;
			IL_0061:
				goto __obf_state_481_9;
			IL_0079:
				goto __obf_state_481_18;
			IL_0369:
				goto __obf_state_481_0;
			IL_023c:
				goto __obf_state_481_14;
			IL_0071:
				goto __obf_state_481_19;
			IL_02c2:
				goto __obf_state_481_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginReq)(this)).ClientVersion));
					goto IL_0300;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneLoginReq)(this)).Gender))));
					goto IL_01b2;
				case 16:
					if (ossMsg_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_02c0;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginReq)(this)).PayMsg));
					goto IL_00fc;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneLoginReq)(this)).RegName));
					goto IL_0274;
				case 8:
					if (((ZoneLoginReq)(this)).Gender != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01b2;
				case 19:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (payMsg_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00fc;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneLoginReq)(this)).LoginSrcPlat))));
					goto IL_02b5;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginReq)(this)).OssMsg))));
					goto IL_02c0;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneLoginReq)(this)).ClientType));
					goto IL_0181;
				case 13:
					if (((ZoneLoginReq)(this)).ClientType != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0181;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 18:
					if (clientVersion_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0300;
				case 2:
					if (((ZoneLoginReq)(this)).LoginSrcPlat != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02b5;
				default:
					num2 = 0;
					if (((ZoneLoginReq)(this)).LoginType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00d6;
				case 9:
					if (((ZoneLoginReq)(this)).RegName.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0274;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneLoginReq)(this)).LoginUniqId))));
					goto IL_01a7;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneLoginReq)(this)).LoginType));
					goto IL_00d6;
				case 10:
					{
						if (((ZoneLoginReq)(this)).LoginUniqId != 0L)
						{
							num = 15;
							continue;
						}
						goto IL_01a7;
					}
					IL_0274:
					num = 8;
					continue;
					IL_01a7:
					num = 2;
					continue;
					IL_00fc:
					num = 18;
					continue;
					IL_00d6:
					num = 9;
					continue;
					IL_0300:
					num = 10;
					continue;
					IL_02c0:
					num = 1;
					continue;
					IL_0181:
					num = 19;
					continue;
					IL_02b5:
					num = 13;
					continue;
					IL_01b2:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLoginReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_482_default;
			__obf_state_482_default:
				if (((ZoneLoginReq)(other)).LoginType != 0)
				{
					goto __obf_state_482_15;
				}
				goto IL_0141;
			__obf_state_482_6:
				if (ossMsg_ == null)
				{
					goto __obf_state_482_22;
				}
				goto IL_0270;
			__obf_state_482_17:
				((ClientVersionMsg)(((ZoneLoginReq)(this)).ClientVersion)).MergeFrom((ClientVersionMsg)(((ZoneLoginReq)(other)).ClientVersion));
				goto IL_011e;
			__obf_state_482_22:
				((ZoneLoginReq)(this)).OssMsg = (OssInfo)(new OssInfo());
				goto IL_0270;
			__obf_state_482_12:
				((ZoneLoginReq)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
				goto IL_0108;
			__obf_state_482_3:
				if (other.clientVersion_ != null)
				{
					goto __obf_state_482_24;
				}
				goto IL_011e;
			__obf_state_482_2:
				if (((ZoneLoginReq)(other)).Gender != 0)
				{
					goto __obf_state_482_16;
				}
				goto IL_017f;
			__obf_state_482_0:
				if (other.payMsg_ != null)
				{
					goto __obf_state_482_8;
				}
				goto IL_00fd;
			__obf_state_482_4:
				if (other.ossMsg_ != null)
				{
					goto __obf_state_482_6;
				}
				goto IL_02b7;
			__obf_state_482_24:
				if (clientVersion_ == null)
				{
					goto __obf_state_482_12;
				}
				goto IL_0108;
			__obf_state_482_19:
				((ZoneLoginReq)(this)).RegName = (string)(((ZoneLoginReq)(other)).RegName);
				goto IL_02c2;
			__obf_state_482_7:
				((ZoneLoginReq)(this)).LoginUniqId = (((ZoneLoginReq)(other)).LoginUniqId);
				goto IL_0174;
			__obf_state_482_11:
				((ZoneLoginReq)(this)).PayMsg = (ClientPayMsg)(new ClientPayMsg());
				goto IL_0375;
			__obf_state_482_20:
				((ClientPayMsg)(((ZoneLoginReq)(this)).PayMsg)).MergeFrom((ClientPayMsg)(((ZoneLoginReq)(other)).PayMsg));
				goto IL_00fd;
			__obf_state_482_5:
				((OssInfo)(((ZoneLoginReq)(this)).OssMsg)).MergeFrom((OssInfo)(((ZoneLoginReq)(other)).OssMsg));
				goto IL_02b7;
			__obf_state_482_9:
				((ZoneLoginReq)(this)).LoginSrcPlat = (((ZoneLoginReq)(other)).LoginSrcPlat);
				goto IL_007f;
			__obf_state_482_10:
				if (((ZoneLoginReq)(other)).ClientType != 0)
				{
					goto __obf_state_482_18;
				}
				goto IL_0169;
			__obf_state_482_1:
				if (((ZoneLoginReq)(other)).RegName.Length != 0)
				{
					goto __obf_state_482_19;
				}
				goto IL_02c2;
			__obf_state_482_21:
				if (((ZoneLoginReq)(other)).LoginSrcPlat != 0)
				{
					goto __obf_state_482_9;
				}
				goto IL_007f;
			__obf_state_482_14:
				if (((ZoneLoginReq)(other)).LoginUniqId != 0L)
				{
					goto __obf_state_482_7;
				}
				goto IL_0174;
			__obf_state_482_15:
				((ZoneLoginReq)(this)).LoginType = (((ZoneLoginReq)(other)).LoginType);
				goto IL_0141;
			__obf_state_482_8:
				if (payMsg_ == null)
				{
					goto __obf_state_482_11;
				}
				goto IL_0375;
			__obf_state_482_16:
				((ZoneLoginReq)(this)).Gender = (((ZoneLoginReq)(other)).Gender);
				goto IL_017f;
			__obf_state_482_18:
				((ZoneLoginReq)(this)).ClientType = (((ZoneLoginReq)(other)).ClientType);
				goto IL_0169;
			__obf_state_482_23:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0108:
				goto __obf_state_482_17;
			IL_0169:
				goto __obf_state_482_23;
			IL_007f:
				goto __obf_state_482_10;
			IL_0375:
				goto __obf_state_482_20;
			IL_0174:
				goto __obf_state_482_21;
			IL_02c2:
				goto __obf_state_482_2;
			IL_011e:
				goto __obf_state_482_14;
			IL_02b7:
				goto __obf_state_482_0;
			IL_0141:
				goto __obf_state_482_1;
			IL_00fd:
				goto __obf_state_482_3;
			IL_0270:
				goto __obf_state_482_5;
			IL_017f:
				goto __obf_state_482_4;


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
					case 21:
						num = ((num2 == (uint)(42)) ? 26 : 10);
						continue;
					case 16:
						num = ((num2 == (uint)64) ? 12 : 23);
						continue;
					case 13:
						((ZoneLoginReq)(this)).OssMsg = (OssInfo)(new OssInfo());
						goto IL_03d2;
					case 3:
						if (ossMsg_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_03d2;
					default:
						num = ((num2 > (uint)34) ? 7 : 11);
						continue;
					case 24:
						num = ((num2 != (uint)(24)) ? 28 : 5);
						continue;
					case 28:
						if (num2 != (uint)34)
						{
							goto IL_012a;
						}
						num = 3;
						continue;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginReq)(this)).ClientVersion));
						break;
					case 11:
						num = ((num2 <= (uint)18) ? 6 : 24);
						continue;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 12:
						((ZoneLoginReq)(this)).LoginSrcPlat = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						if (payMsg_ == null)
						{
							num = 20;
							continue;
						}
						goto IL_00b7;
					case 1:
						if (num2 != (uint)18)
						{
							goto IL_012a;
						}
						num = 27;
						continue;
					case 10:
						if (num2 != (uint)(50))
						{
							goto IL_012a;
						}
						num = 8;
						continue;
					case 19:
						((ZoneLoginReq)(this)).ClientType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 > (uint)(50)) ? 17 : 21);
						continue;
					case 17:
						num = ((num2 == (uint)56) ? 4 : 16);
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 20:
						((ZoneLoginReq)(this)).PayMsg = (ClientPayMsg)(new ClientPayMsg());
						goto IL_00b7;
					case 8:
						if (clientVersion_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0163;
					case 0:
						((ZoneLoginReq)(this)).LoginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneLoginReq)(this)).Gender = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneLoginReq)(this)).LoginUniqId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 27:
						((ZoneLoginReq)(this)).RegName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginReq)(this)).PayMsg));
						break;
					case 25:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginReq)(this)).OssMsg));
						break;
					case 9:
						((ZoneLoginReq)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						goto IL_0163;
					case 23:
						{
							if (num2 == (uint)72)
							{
								num = 19;
								continue;
							}
							goto IL_012a;
						}
						IL_0163:
						num = 22;
						continue;
						IL_03d2:
						num = 18;
						continue;
						IL_012a:
						num = 25;
						continue;
						IL_00b7:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
