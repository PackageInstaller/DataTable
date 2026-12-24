namespace Vcm.Protocol
{
	public sealed class ClientValidRoleResult : IMessage<ClientValidRoleResult>, IMessage, IEquatable<ClientValidRoleResult>, IDeepCloneable<ClientValidRoleResult>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidRoleResult> _parser = new MessageParser<ClientValidRoleResult>(() => new ClientValidRoleResult());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int ZoneIdFieldNumber = 2;

		private int zoneId_;

		public const int GroupIdFieldNumber = 3;

		private int groupId_;

		public const int ClientWinGroupFieldNumber = 4;

		private int clientWinGroup_;

		public const int ValidWinGroupFieldNumber = 5;

		private int validWinGroup_;

		public const int OpenidFieldNumber = 6;

		private string openid_ = "";

		public const int ResultFieldNumber = 7;

		private int result_;

		public const int IsRobotFieldNumber = 8;

		private bool isRobot_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidRoleResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidRoleResult.Descriptor;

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
		public int ZoneId
		{
			get
			{
				return zoneId_;
			}
			set
			{
				zoneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GroupId
		{
			get
			{
				return groupId_;
			}
			set
			{
				groupId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ClientWinGroup
		{
			get
			{
				return clientWinGroup_;
			}
			set
			{
				clientWinGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ValidWinGroup
		{
			get
			{
				return validWinGroup_;
			}
			set
			{
				validWinGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Openid
		{
			get
			{
				return openid_;
			}
			set
			{
				openid_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public bool IsRobot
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
		public ClientValidRoleResult()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidRoleResult(ClientValidRoleResult other)
			: this()
		{
			gid_ = other.gid_;
			zoneId_ = other.zoneId_;
			groupId_ = other.groupId_;
			clientWinGroup_ = other.clientWinGroup_;
			validWinGroup_ = other.validWinGroup_;
			openid_ = other.openid_;
			result_ = other.result_;
			isRobot_ = other.isRobot_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientValidRoleResult Clone()
		{
			return new ClientValidRoleResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidRoleResult)(this)).Equals((ClientValidRoleResult)(other as ClientValidRoleResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidRoleResult other)
		{
			int num = ((other != null) ? 1 : 9);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 12:
					num = ((((ClientValidRoleResult)(this)).IsRobot == ((ClientValidRoleResult)(other)).IsRobot) ? 5 : 6);
					break;
				case 15:
					num = ((((ClientValidRoleResult)(this)).ClientWinGroup == ((ClientValidRoleResult)(other)).ClientWinGroup) ? 2 : 0);
					break;
				case 1:
					num = ((other == this) ? 4 : 7);
					break;
				case 18:
					return (byte)(0) != 0;
				case 7:
					num = ((((ClientValidRoleResult)(this)).Gid == ((ClientValidRoleResult)(other)).Gid) ? 11 : 10);
					break;
				case 4:
					return (byte)(1) != 0;
				case 17:
					num = ((((ClientValidRoleResult)(this)).GroupId != ((ClientValidRoleResult)(other)).GroupId) ? 16 : 15);
					break;
				case 2:
					num = ((((ClientValidRoleResult)(this)).ValidWinGroup == ((ClientValidRoleResult)(other)).ValidWinGroup) ? 3 : 13);
					break;
				case 14:
					num = ((((ClientValidRoleResult)(this)).Result != ((ClientValidRoleResult)(other)).Result) ? 18 : 12);
					break;
				case 3:
					num = ((!(((ClientValidRoleResult)(this)).Openid != ((ClientValidRoleResult)(other)).Openid)) ? 14 : 8);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)(0) != 0;
				case 11:
					num = ((((ClientValidRoleResult)(this)).ZoneId != ((ClientValidRoleResult)(other)).ZoneId) ? 19 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 = ExprUtility.Xor((num2), (((ClientValidRoleResult)(this)).IsRobot.GetHashCode()));
					goto IL_005b;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ClientValidRoleResult)(this)).ValidWinGroup.GetHashCode()));
					goto IL_0278;
				case 8:
					num2 ^= ((ClientValidRoleResult)(this)).Result.GetHashCode();
					goto IL_00aa;
				case 3:
					num2 ^= ((ClientValidRoleResult)(this)).ZoneId.GetHashCode();
					goto IL_0162;
				case 10:
					if (((ClientValidRoleResult)(this)).GroupId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 16:
					if (((ClientValidRoleResult)(this)).ClientWinGroup != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b0;
				case 9:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 17:
					if (((ClientValidRoleResult)(this)).ValidWinGroup != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0278;
				case 1:
					num2 ^= ((ClientValidRoleResult)(this)).GroupId.GetHashCode();
					goto IL_006d;
				case 14:
					if (((ClientValidRoleResult)(this)).ZoneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0162;
				case 7:
					num2 ^= ((ClientValidRoleResult)(this)).Gid.GetHashCode();
					goto IL_01c8;
				case 2:
					if (((ClientValidRoleResult)(this)).Result != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00aa;
				case 5:
					if (((ClientValidRoleResult)(this)).Openid.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0210;
				case 6:
					num2 ^= ((ClientValidRoleResult)(this)).ClientWinGroup.GetHashCode();
					goto IL_01b0;
				default:
					num2 = 1;
					if (((ClientValidRoleResult)(this)).Gid != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_01c8;
				case 4:
					if (((ClientValidRoleResult)(this)).IsRobot)
					{
						num = 15;
						continue;
					}
					goto IL_005b;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ClientValidRoleResult)(this)).Openid.GetHashCode()));
						goto IL_0210;
					}
					IL_0162:
					num = 10;
					continue;
					IL_0210:
					num = 2;
					continue;
					IL_00aa:
					num = 4;
					continue;
					IL_01c8:
					num = 14;
					continue;
					IL_0278:
					num = 5;
					continue;
					IL_01b0:
					num = 17;
					continue;
					IL_005b:
					num = 9;
					continue;
					IL_006d:
					num = 16;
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
						goto __obf_state_25_default;
			__obf_state_25_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_25_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidRoleResult)(this)).ValidWinGroup));
				goto IL_02d5;
			__obf_state_25_11:
				if (((ClientValidRoleResult)(this)).GroupId != 0)
				{
					goto __obf_state_25_16;
				}
				goto IL_02bf;
			__obf_state_25_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ClientValidRoleResult)(this)).IsRobot ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006f;
			__obf_state_25_12:
				if (((ClientValidRoleResult)(this)).ClientWinGroup != 0)
				{
					goto __obf_state_25_2;
				}
				goto IL_0248;
			__obf_state_25_3:
				if (((ClientValidRoleResult)(this)).ValidWinGroup != 0)
				{
					goto __obf_state_25_13;
				}
				goto IL_02d5;
			__obf_state_25_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidRoleResult)(this)).ClientWinGroup));
				goto IL_0248;
			__obf_state_25_10:
				if (_unknownFields != null)
				{
					goto __obf_state_25_4;
				}
				return;
			__obf_state_25_17:
				if (((ClientValidRoleResult)(this)).Openid.Length != 0)
				{
					goto __obf_state_25_9;
				}
				goto IL_00ed;
			__obf_state_25_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidRoleResult)(this)).Result));
				goto IL_022b;
			__obf_state_25_0:
				if (((ClientValidRoleResult)(this)).ZoneId != 0)
				{
					goto __obf_state_25_8;
				}
				goto IL_02b4;
			__obf_state_25_default:
				if (((ClientValidRoleResult)(this)).Gid != 0L)
				{
					goto __obf_state_25_7;
				}
				goto IL_0103;
			__obf_state_25_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidRoleResult)(this)).Gid));
				goto IL_0103;
			__obf_state_25_5:
				if (((ClientValidRoleResult)(this)).IsRobot)
				{
					goto __obf_state_25_15;
				}
				goto IL_006f;
			__obf_state_25_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidRoleResult)(this)).GroupId));
				goto IL_02bf;
			__obf_state_25_14:
				if (((ClientValidRoleResult)(this)).Result != 0)
				{
					goto __obf_state_25_6;
				}
				goto IL_022b;
			__obf_state_25_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientValidRoleResult)(this)).Openid));
				goto IL_00ed;
			__obf_state_25_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidRoleResult)(this)).ZoneId));
					goto IL_02b4;
				}
			IL_0248:
				goto __obf_state_25_3;
			IL_006f:
				goto __obf_state_25_10;
			IL_0103:
				goto __obf_state_25_0;
			IL_02b4:
				goto __obf_state_25_11;
			IL_022b:
				goto __obf_state_25_5;
			IL_00ed:
				goto __obf_state_25_14;
			IL_02bf:
				goto __obf_state_25_12;
			IL_02d5:
				goto __obf_state_25_17;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientValidRoleResult)(this)).ZoneId))));
					goto IL_0221;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_020b;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientValidRoleResult)(this)).GroupId));
					goto IL_01c3;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ClientValidRoleResult)(this)).Openid))));
					goto IL_0216;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt64Size((((ClientValidRoleResult)(this)).Gid));
					goto IL_01d9;
				case 17:
					if (((ClientValidRoleResult)(this)).Result != 0)
					{
						num = 0;
						continue;
					}
					goto IL_015e;
				case 8:
					if (((ClientValidRoleResult)(this)).Openid.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0216;
				case 10:
					if (((ClientValidRoleResult)(this)).ZoneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0221;
				default:
					num2 = 0;
					if (((ClientValidRoleResult)(this)).Gid != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_01d9;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					if (((ClientValidRoleResult)(this)).GroupId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01c3;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientValidRoleResult)(this)).ValidWinGroup));
					goto IL_0252;
				case 1:
					if (((ClientValidRoleResult)(this)).ValidWinGroup != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0252;
				case 14:
					if (((ClientValidRoleResult)(this)).IsRobot)
					{
						num = 2;
						continue;
					}
					goto IL_020b;
				case 9:
					if (((ClientValidRoleResult)(this)).ClientWinGroup != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0298;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientValidRoleResult)(this)).Result))));
					goto IL_015e;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientValidRoleResult)(this)).ClientWinGroup));
						goto IL_0298;
					}
					IL_01d9:
					num = 10;
					continue;
					IL_0298:
					num = 1;
					continue;
					IL_0216:
					num = 17;
					continue;
					IL_0252:
					num = 8;
					continue;
					IL_01c3:
					num = 9;
					continue;
					IL_020b:
					num = 7;
					continue;
					IL_0221:
					num = 11;
					continue;
					IL_015e:
					num = 14;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidRoleResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_26_default;
			__obf_state_26_13:
				((ClientValidRoleResult)(this)).ZoneId = (((ClientValidRoleResult)(other)).ZoneId);
				goto IL_01af;
			__obf_state_26_0:
				((ClientValidRoleResult)(this)).IsRobot = ((((ClientValidRoleResult)(other)).IsRobot ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01e7;
			__obf_state_26_2:
				if (((ClientValidRoleResult)(other)).Openid.Length != 0)
				{
					goto __obf_state_26_10;
				}
				goto IL_018f;
			__obf_state_26_8:
				((ClientValidRoleResult)(this)).ClientWinGroup = (((ClientValidRoleResult)(other)).ClientWinGroup);
				goto IL_0062;
			__obf_state_26_5:
				((ClientValidRoleResult)(this)).Result = (((ClientValidRoleResult)(other)).Result);
				goto IL_0239;
			__obf_state_26_9:
				if (((ClientValidRoleResult)(other)).ZoneId != 0)
				{
					goto __obf_state_26_13;
				}
				goto IL_01af;
			__obf_state_26_16:
				if (((ClientValidRoleResult)(other)).Result != 0)
				{
					goto __obf_state_26_5;
				}
				goto IL_0239;
			__obf_state_26_default:
				if (((ClientValidRoleResult)(other)).Gid != 0L)
				{
					goto __obf_state_26_1;
				}
				goto IL_01fd;
			__obf_state_26_10:
				((ClientValidRoleResult)(this)).Openid = (string)(((ClientValidRoleResult)(other)).Openid);
				goto IL_018f;
			__obf_state_26_12:
				if (((ClientValidRoleResult)(other)).GroupId != 0)
				{
					goto __obf_state_26_11;
				}
				goto IL_00c2;
			__obf_state_26_3:
				if (((ClientValidRoleResult)(other)).ClientWinGroup != 0)
				{
					goto __obf_state_26_8;
				}
				goto IL_0062;
			__obf_state_26_1:
				((ClientValidRoleResult)(this)).Gid = (((ClientValidRoleResult)(other)).Gid);
				goto IL_01fd;
			__obf_state_26_14:
				((ClientValidRoleResult)(this)).ValidWinGroup = (((ClientValidRoleResult)(other)).ValidWinGroup);
				goto IL_005a;
			__obf_state_26_7:
				if (((ClientValidRoleResult)(other)).IsRobot)
				{
					goto __obf_state_26_0;
				}
				goto IL_01e7;
			__obf_state_26_6:
				if (((ClientValidRoleResult)(other)).ValidWinGroup != 0)
				{
					goto __obf_state_26_14;
				}
				goto IL_005a;
			__obf_state_26_11:
				((ClientValidRoleResult)(this)).GroupId = (((ClientValidRoleResult)(other)).GroupId);
				goto IL_00c2;
			__obf_state_26_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0062:
				goto __obf_state_26_6;
			IL_005a:
				goto __obf_state_26_2;
			IL_01af:
				goto __obf_state_26_12;
			IL_018f:
				goto __obf_state_26_16;
			IL_00c2:
				goto __obf_state_26_3;
			IL_01fd:
				goto __obf_state_26_9;
			IL_01e7:
				goto __obf_state_26_15;
			IL_0239:
				goto __obf_state_26_7;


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
					case 10:
						num = ((num2 != (uint)8) ? 5 : 14);
						continue;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 14:
						((ClientValidRoleResult)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 17:
						if (num2 != (uint)32)
						{
							goto IL_0112;
						}
						num = 13;
						continue;
					case 9:
						num = ((num2 != (uint)(24)) ? 17 : 19);
						continue;
					case 8:
						((ClientValidRoleResult)(this)).Openid = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 > (uint)(50)) ? 2 : 3);
						continue;
					case 13:
						((ClientValidRoleResult)(this)).ClientWinGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_0112;
						}
						num = 7;
						continue;
					case 0:
						((ClientValidRoleResult)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((ClientValidRoleResult)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ClientValidRoleResult)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)32) ? 4 : 6);
						continue;
					case 4:
						num = ((num2 > (uint)16) ? 9 : 10);
						continue;
					case 20:
						((ClientValidRoleResult)(this)).ValidWinGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ClientValidRoleResult)(this)).IsRobot = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 16 : 20);
						continue;
					case 16:
						if (num2 != (uint)(50))
						{
							goto IL_0112;
						}
						num = 8;
						continue;
					case 11:
						if (num2 == (uint)64)
						{
							num = 18;
							continue;
						}
						goto IL_0112;
					case 2:
						{
							num = ((num2 != (uint)56) ? 11 : 0);
							continue;
						}
						IL_0112:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
