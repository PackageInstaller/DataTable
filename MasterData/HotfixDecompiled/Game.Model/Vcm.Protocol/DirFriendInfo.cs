namespace Vcm.Protocol
{
	public sealed class DirFriendInfo : IMessage<DirFriendInfo>, IMessage, IEquatable<DirFriendInfo>, IDeepCloneable<DirFriendInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirFriendInfo> _parser = new MessageParser<DirFriendInfo>(() => new DirFriendInfo());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int LastLoginZoneIdFieldNumber = 2;

		private uint lastLoginZoneId_;

		public const int LastLoginZoneNameFieldNumber = 3;

		private string lastLoginZoneName_ = "";

		public const int LastLoginTimeFieldNumber = 4;

		private long lastLoginTime_;

		public const int LastLogoutTimeFieldNumber = 5;

		private long lastLogoutTime_;

		public const int LevelFieldNumber = 6;

		private uint level_;

		public const int PicUrlFieldNumber = 7;

		private string picUrl_ = "";

		public const int LastLoginZoneStatusFieldNumber = 8;

		private ZoneStatus lastLoginZoneStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<DirFriendInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirFriendInfo.Descriptor;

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
		public uint LastLoginZoneId
		{
			get
			{
				return lastLoginZoneId_;
			}
			set
			{
				lastLoginZoneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string LastLoginZoneName
		{
			get
			{
				return lastLoginZoneName_;
			}
			set
			{
				lastLoginZoneName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public long LastLoginTime
		{
			get
			{
				return lastLoginTime_;
			}
			set
			{
				lastLoginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastLogoutTime
		{
			get
			{
				return lastLogoutTime_;
			}
			set
			{
				lastLogoutTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint Level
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
		public string PicUrl
		{
			get
			{
				return picUrl_;
			}
			set
			{
				picUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneStatus LastLoginZoneStatus
		{
			get
			{
				return lastLoginZoneStatus_;
			}
			set
			{
				lastLoginZoneStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirFriendInfo()
		{
		}

		[DebuggerNonUserCode]
		public DirFriendInfo(DirFriendInfo other)
			: this()
		{
			name_ = other.name_;
			lastLoginZoneId_ = other.lastLoginZoneId_;
			lastLoginZoneName_ = other.lastLoginZoneName_;
			lastLoginTime_ = other.lastLoginTime_;
			lastLogoutTime_ = other.lastLogoutTime_;
			level_ = other.level_;
			picUrl_ = other.picUrl_;
			lastLoginZoneStatus_ = other.lastLoginZoneStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirFriendInfo Clone()
		{
			return new DirFriendInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirFriendInfo)(this)).Equals((DirFriendInfo)(other as DirFriendInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirFriendInfo other)
		{
			int num = ((other == null) ? 10 : 19);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((!(((DirFriendInfo)(this)).PicUrl != ((DirFriendInfo)(other)).PicUrl)) ? 0 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 17:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 0:
					num = ((((DirFriendInfo)(this)).LastLoginZoneStatus != ((DirFriendInfo)(other)).LastLoginZoneStatus) ? 15 : 2);
					break;
				case 19:
					num = ((other == this) ? 17 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((DirFriendInfo)(this)).LastLogoutTime != ((DirFriendInfo)(other)).LastLogoutTime) ? 16 : 3);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((DirFriendInfo)(this)).LastLoginTime != ((DirFriendInfo)(other)).LastLoginTime) ? 11 : 13);
					break;
				case 12:
					num = ((((DirFriendInfo)(this)).LastLoginZoneId != ((DirFriendInfo)(other)).LastLoginZoneId) ? 18 : 4);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!(((DirFriendInfo)(this)).LastLoginZoneName != ((DirFriendInfo)(other)).LastLoginZoneName)) ? 5 : 8);
					break;
				case 16:
					return (byte)(0) != 0;
				case 3:
					num = ((((DirFriendInfo)(this)).Level != ((DirFriendInfo)(other)).Level) ? 6 : 14);
					break;
				case 1:
					num = ((((DirFriendInfo)(this)).Name != ((DirFriendInfo)(other)).Name) ? 7 : 12);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((DirFriendInfo)(this)).Name.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_023a;
				case 9:
					num2 ^= ((DirFriendInfo)(this)).LastLoginZoneName.GetHashCode();
					goto IL_011d;
				case 17:
					num2 ^= ((DirFriendInfo)(this)).Name.GetHashCode();
					goto IL_023a;
				case 12:
					num2 = ExprUtility.Xor((num2), (((DirFriendInfo)(this)).LastLogoutTime.GetHashCode()));
					goto IL_0090;
				case 11:
					if (((DirFriendInfo)(this)).LastLoginZoneStatus != ZoneStatus.DirZoneNorm)
					{
						num = 4;
						continue;
					}
					goto IL_009c;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((DirFriendInfo)(this)).PicUrl.GetHashCode();
					goto IL_0279;
				case 13:
					if (((DirFriendInfo)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02c4;
				case 7:
					if (((DirFriendInfo)(this)).LastLoginZoneId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0135;
				case 15:
					if (((DirFriendInfo)(this)).PicUrl.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0279;
				case 14:
					num2 ^= ((DirFriendInfo)(this)).LastLoginZoneId.GetHashCode();
					goto IL_0135;
				case 10:
					if (((DirFriendInfo)(this)).LastLoginZoneName.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_011d;
				case 16:
					if (((DirFriendInfo)(this)).LastLoginTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0169;
				case 6:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					num2 ^= ((DirFriendInfo)(this)).LastLoginTime.GetHashCode();
					goto IL_0169;
				case 2:
					num2 ^= ((DirFriendInfo)(this)).Level.GetHashCode();
					goto IL_02c4;
				case 4:
					num2 ^= ((DirFriendInfo)(this)).LastLoginZoneStatus.GetHashCode();
					goto IL_009c;
				case 5:
					{
						if (((DirFriendInfo)(this)).LastLogoutTime != 0L)
						{
							num = 12;
							continue;
						}
						goto IL_0090;
					}
					IL_009c:
					num = 6;
					continue;
					IL_0090:
					num = 13;
					continue;
					IL_0169:
					num = 5;
					continue;
					IL_011d:
					num = 16;
					continue;
					IL_0135:
					num = 10;
					continue;
					IL_02c4:
					num = 15;
					continue;
					IL_0279:
					num = 11;
					continue;
					IL_023a:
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
						goto __obf_state_297_default;
			__obf_state_297_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_297_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirFriendInfo)(this)).Level));
				goto IL_0163;
			__obf_state_297_13:
				if (((DirFriendInfo)(this)).LastLogoutTime != 0L)
				{
					goto __obf_state_297_1;
				}
				goto IL_01a7;
			__obf_state_297_14:
				if (((DirFriendInfo)(this)).LastLoginTime != 0L)
				{
					goto __obf_state_297_9;
				}
				goto IL_0214;
			__obf_state_297_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirFriendInfo)(this)).Name));
				goto IL_02c4;
			__obf_state_297_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((DirFriendInfo)(this)).LastLoginZoneStatus));
				goto IL_02a2;
			__obf_state_297_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((DirFriendInfo)(this)).LastLogoutTime));
				goto IL_01a7;
			__obf_state_297_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirFriendInfo)(this)).LastLoginZoneId));
				goto IL_012d;
			__obf_state_297_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirFriendInfo)(this)).LastLoginZoneName));
				goto IL_019c;
			__obf_state_297_10:
				if (((DirFriendInfo)(this)).Level != 0)
				{
					goto __obf_state_297_16;
				}
				goto IL_0163;
			__obf_state_297_default:
				if (((DirFriendInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_297_2;
				}
				goto IL_02c4;
			__obf_state_297_4:
				if (((DirFriendInfo)(this)).LastLoginZoneStatus != ZoneStatus.DirZoneNorm)
				{
					goto __obf_state_297_0;
				}
				goto IL_02a2;
			__obf_state_297_7:
				if (((DirFriendInfo)(this)).LastLoginZoneId != 0)
				{
					goto __obf_state_297_17;
				}
				goto IL_012d;
			__obf_state_297_6:
				if (((DirFriendInfo)(this)).LastLoginZoneName.Length != 0)
				{
					goto __obf_state_297_8;
				}
				goto IL_019c;
			__obf_state_297_15:
				if (((DirFriendInfo)(this)).PicUrl.Length != 0)
				{
					goto __obf_state_297_12;
				}
				goto IL_0347;
			__obf_state_297_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirFriendInfo)(this)).PicUrl));
				goto IL_0347;
			__obf_state_297_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((DirFriendInfo)(this)).LastLoginTime));
				goto IL_0214;
			__obf_state_297_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_297_11;
					}
					return;
				}
			IL_0163:
				goto __obf_state_297_15;
			IL_0347:
				goto __obf_state_297_4;
			IL_0214:
				goto __obf_state_297_13;
			IL_01a7:
				goto __obf_state_297_10;
			IL_019c:
				goto __obf_state_297_14;
			IL_012d:
				goto __obf_state_297_6;
			IL_02a2:
				goto __obf_state_297_5;
			IL_02c4:
				goto __obf_state_297_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((DirFriendInfo)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01dd;
				case 5:
					if (((DirFriendInfo)(this)).PicUrl.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_020f;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((DirFriendInfo)(this)).LastLoginZoneId))));
					goto IL_02a7;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((DirFriendInfo)(this)).LastLoginTime))))));
					goto IL_01a2;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((DirFriendInfo)(this)).LastLoginZoneStatus));
					goto IL_0366;
				case 7:
					if (((DirFriendInfo)(this)).LastLoginTime != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_01a2;
				case 15:
					if (((DirFriendInfo)(this)).LastLogoutTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 14:
					if (((DirFriendInfo)(this)).LastLoginZoneStatus != ZoneStatus.DirZoneNorm)
					{
						num = 17;
						continue;
					}
					goto IL_0366;
				case 13:
					if (((DirFriendInfo)(this)).Level != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00c2;
				case 2:
					if (((DirFriendInfo)(this)).LastLoginZoneId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02a7;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((DirFriendInfo)(this)).Name));
					goto IL_01dd;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((DirFriendInfo)(this)).PicUrl))));
					goto IL_020f;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DirFriendInfo)(this)).Level));
					goto IL_00c2;
				case 4:
					if (((DirFriendInfo)(this)).LastLoginZoneName.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01c7;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((DirFriendInfo)(this)).LastLogoutTime))));
					goto IL_0056;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((DirFriendInfo)(this)).LastLoginZoneName));
						goto IL_01c7;
					}
					IL_02a7:
					num = 4;
					continue;
					IL_01c7:
					num = 7;
					continue;
					IL_01dd:
					num = 2;
					continue;
					IL_00c2:
					num = 5;
					continue;
					IL_020f:
					num = 14;
					continue;
					IL_0056:
					num = 13;
					continue;
					IL_0366:
					num = 8;
					continue;
					IL_01a2:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirFriendInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_298_default;
			__obf_state_298_13:
				if (((DirFriendInfo)(other)).Level != 0)
				{
					goto __obf_state_298_4;
				}
				goto IL_0285;
			__obf_state_298_14:
				if (((DirFriendInfo)(other)).LastLoginZoneStatus != ZoneStatus.DirZoneNorm)
				{
					goto __obf_state_298_8;
				}
				goto IL_00ea;
			__obf_state_298_6:
				((DirFriendInfo)(this)).PicUrl = (string)(((DirFriendInfo)(other)).PicUrl);
				goto IL_0089;
			__obf_state_298_1:
				if (((DirFriendInfo)(other)).LastLoginTime != 0L)
				{
					goto __obf_state_298_7;
				}
				goto IL_0262;
			__obf_state_298_0:
				if (((DirFriendInfo)(other)).LastLogoutTime != 0L)
				{
					goto __obf_state_298_9;
				}
				goto IL_0100;
			__obf_state_298_11:
				if (((DirFriendInfo)(other)).PicUrl.Length != 0)
				{
					goto __obf_state_298_6;
				}
				goto IL_0089;
			__obf_state_298_10:
				if (((DirFriendInfo)(other)).LastLoginZoneId != 0)
				{
					goto __obf_state_298_3;
				}
				goto IL_01ef;
			__obf_state_298_4:
				((DirFriendInfo)(this)).Level = (((DirFriendInfo)(other)).Level);
				goto IL_0285;
			__obf_state_298_15:
				((DirFriendInfo)(this)).Name = (string)(((DirFriendInfo)(other)).Name);
				goto IL_00d4;
			__obf_state_298_8:
				((DirFriendInfo)(this)).LastLoginZoneStatus = (ZoneStatus)((int)((DirFriendInfo)(other)).LastLoginZoneStatus);
				goto IL_00ea;
			__obf_state_298_16:
				if (((DirFriendInfo)(other)).LastLoginZoneName.Length != 0)
				{
					goto __obf_state_298_2;
				}
				goto IL_0122;
			__obf_state_298_3:
				((DirFriendInfo)(this)).LastLoginZoneId = (((DirFriendInfo)(other)).LastLoginZoneId);
				goto IL_01ef;
			__obf_state_298_default:
				if (((DirFriendInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_298_15;
				}
				goto IL_00d4;
			__obf_state_298_9:
				((DirFriendInfo)(this)).LastLogoutTime = (((DirFriendInfo)(other)).LastLogoutTime);
				goto IL_0100;
			__obf_state_298_2:
				((DirFriendInfo)(this)).LastLoginZoneName = (string)(((DirFriendInfo)(other)).LastLoginZoneName);
				goto IL_0122;
			__obf_state_298_7:
				((DirFriendInfo)(this)).LastLoginTime = (((DirFriendInfo)(other)).LastLoginTime);
				goto IL_0262;
			__obf_state_298_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0089:
				goto __obf_state_298_14;
			IL_0122:
				goto __obf_state_298_1;
			IL_00d4:
				goto __obf_state_298_10;
			IL_01ef:
				goto __obf_state_298_16;
			IL_0285:
				goto __obf_state_298_11;
			IL_00ea:
				goto __obf_state_298_5;
			IL_0100:
				goto __obf_state_298_13;
			IL_0262:
				goto __obf_state_298_0;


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
					case 8:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0161;
						}
						num = 3;
						continue;
					case 9:
						((DirFriendInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						if (num2 != (uint)64)
						{
							goto IL_0161;
						}
						num = 6;
						continue;
					case 13:
						num = ((num2 == (uint)(58)) ? 14 : 4);
						continue;
					case 14:
						((DirFriendInfo)(this)).PicUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 2 : 1);
						continue;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 18:
						((DirFriendInfo)(this)).LastLoginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						((DirFriendInfo)(this)).LastLogoutTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 20:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 12 : 13);
						continue;
					case 17:
						num = ((num2 == (uint)(10)) ? 9 : 19);
						continue;
					case 12:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 7 : 8);
						continue;
					case 3:
						((DirFriendInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					default:
						num = ((num2 > (uint)32) ? 20 : 15);
						continue;
					case 2:
						((DirFriendInfo)(this)).LastLoginZoneName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						if (num2 == (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_0161;
					case 6:
						((DirFriendInfo)(this)).LastLoginZoneStatus = (ZoneStatus)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((DirFriendInfo)(this)).LastLoginZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 1:
						if (num2 != (uint)32)
						{
							goto IL_0161;
						}
						num = 18;
						continue;
					case 15:
						{
							num = ((num2 <= (uint)16) ? 17 : 16);
							continue;
						}
						IL_0161:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
