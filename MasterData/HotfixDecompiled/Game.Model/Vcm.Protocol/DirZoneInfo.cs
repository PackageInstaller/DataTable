namespace Vcm.Protocol
{
	public sealed class DirZoneInfo : IMessage<DirZoneInfo>, IMessage, IEquatable<DirZoneInfo>, IDeepCloneable<DirZoneInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirZoneInfo> _parser = new MessageParser<DirZoneInfo>(() => new DirZoneInfo());

		private UnknownFieldSet _unknownFields;

		public const int ZoneIdFieldNumber = 1;

		private int zoneId_;

		public const int ZoneNameFieldNumber = 2;

		private string zoneName_ = "";

		public const int ZoneStatusFieldNumber = 3;

		private int zoneStatus_;

		public const int RecommendTypeFieldNumber = 4;

		private int recommendType_;

		public const int ShowTipsFieldNumber = 5;

		private int showTips_;

		public const int LastLoginTimeFieldNumber = 11;

		private uint lastLoginTime_;

		public const int RoleMaxLvlFieldNumber = 12;

		private uint roleMaxLvl_;

		[DebuggerNonUserCode]
		public static MessageParser<DirZoneInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirZoneInfo.Descriptor;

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
		public string ZoneName
		{
			get
			{
				return zoneName_;
			}
			set
			{
				zoneName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ZoneStatus
		{
			get
			{
				return zoneStatus_;
			}
			set
			{
				zoneStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecommendType
		{
			get
			{
				return recommendType_;
			}
			set
			{
				recommendType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowTips
		{
			get
			{
				return showTips_;
			}
			set
			{
				showTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint LastLoginTime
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
		public uint RoleMaxLvl
		{
			get
			{
				return roleMaxLvl_;
			}
			set
			{
				roleMaxLvl_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirZoneInfo()
		{
		}

		[DebuggerNonUserCode]
		public DirZoneInfo(DirZoneInfo other)
			: this()
		{
			zoneId_ = other.zoneId_;
			zoneName_ = other.zoneName_;
			zoneStatus_ = other.zoneStatus_;
			recommendType_ = other.recommendType_;
			showTips_ = other.showTips_;
			lastLoginTime_ = other.lastLoginTime_;
			roleMaxLvl_ = other.roleMaxLvl_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirZoneInfo Clone()
		{
			return new DirZoneInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirZoneInfo)(this)).Equals((DirZoneInfo)(other as DirZoneInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirZoneInfo other)
		{
			int num = ((other == null) ? 13 : 5);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((DirZoneInfo)(this)).ZoneName != ((DirZoneInfo)(other)).ZoneName) ? 10 : 2);
					break;
				case 16:
					return (byte)(0) != 0;
				case 17:
					num = ((((DirZoneInfo)(this)).RoleMaxLvl == ((DirZoneInfo)(other)).RoleMaxLvl) ? 3 : 16);
					break;
				case 2:
					num = ((((DirZoneInfo)(this)).ZoneStatus != ((DirZoneInfo)(other)).ZoneStatus) ? 0 : 11);
					break;
				case 14:
					return (byte)(1) != 0;
				case 11:
					num = ((((DirZoneInfo)(this)).RecommendType == ((DirZoneInfo)(other)).RecommendType) ? 9 : 6);
					break;
				case 15:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((DirZoneInfo)(this)).LastLoginTime == ((DirZoneInfo)(other)).LastLoginTime) ? 17 : 15);
					break;
				case 9:
					num = ((((DirZoneInfo)(this)).ShowTips != ((DirZoneInfo)(other)).ShowTips) ? 4 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((((DirZoneInfo)(this)).ZoneId != ((DirZoneInfo)(other)).ZoneId) ? 1 : 12);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 14 : 8);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((DirZoneInfo)(this)).ShowTips.GetHashCode();
					goto IL_009a;
				default:
					num2 = 1;
					if (((DirZoneInfo)(this)).ZoneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d9;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					num2 = ExprUtility.Xor((num2), (((DirZoneInfo)(this)).RoleMaxLvl.GetHashCode()));
					goto IL_013c;
				case 6:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 9:
					if (((DirZoneInfo)(this)).RecommendType != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0116;
				case 13:
					num2 ^= ((DirZoneInfo)(this)).RecommendType.GetHashCode();
					goto IL_0116;
				case 3:
					num2 ^= ((DirZoneInfo)(this)).ZoneId.GetHashCode();
					goto IL_01d9;
				case 0:
					if (((DirZoneInfo)(this)).ShowTips != 0)
					{
						num = 7;
						continue;
					}
					goto IL_009a;
				case 8:
					if (((DirZoneInfo)(this)).ZoneStatus != 0)
					{
						num = 10;
						continue;
					}
					goto IL_016f;
				case 15:
					if (((DirZoneInfo)(this)).ZoneName.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0152;
				case 10:
					num2 ^= ((DirZoneInfo)(this)).ZoneStatus.GetHashCode();
					goto IL_016f;
				case 4:
					if (((DirZoneInfo)(this)).LastLoginTime != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a5;
				case 11:
					if (((DirZoneInfo)(this)).RoleMaxLvl != 0)
					{
						num = 12;
						continue;
					}
					goto IL_013c;
				case 1:
					num2 ^= ((DirZoneInfo)(this)).LastLoginTime.GetHashCode();
					goto IL_00a5;
				case 5:
					{
						num2 ^= ((DirZoneInfo)(this)).ZoneName.GetHashCode();
						goto IL_0152;
					}
					IL_013c:
					num = 6;
					continue;
					IL_00a5:
					num = 11;
					continue;
					IL_0152:
					num = 8;
					continue;
					IL_016f:
					num = 9;
					continue;
					IL_009a:
					num = 4;
					continue;
					IL_01d9:
					num = 15;
					continue;
					IL_0116:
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
						goto __obf_state_293_default;
			__obf_state_293_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirZoneInfo)(this)).RoleMaxLvl));
				goto IL_0071;
			__obf_state_293_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirZoneInfo)(this)).ZoneName));
				goto IL_0211;
			__obf_state_293_9:
				if (((DirZoneInfo)(this)).ShowTips != 0)
				{
					goto __obf_state_293_14;
				}
				goto IL_021c;
			__obf_state_293_10:
				if (((DirZoneInfo)(this)).LastLoginTime != 0)
				{
					goto __obf_state_293_11;
				}
				goto IL_0167;
			__obf_state_293_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirZoneInfo)(this)).ZoneStatus));
				goto IL_015c;
			__obf_state_293_12:
				if (_unknownFields != null)
				{
					goto __obf_state_293_0;
				}
				return;
			__obf_state_293_4:
				if (((DirZoneInfo)(this)).ZoneStatus != 0)
				{
					goto __obf_state_293_8;
				}
				goto IL_015c;
			__obf_state_293_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_293_default:
				if (((DirZoneInfo)(this)).ZoneId != 0)
				{
					goto __obf_state_293_5;
				}
				goto IL_0059;
			__obf_state_293_7:
				if (((DirZoneInfo)(this)).RecommendType != 0)
				{
					goto __obf_state_293_1;
				}
				goto IL_02a5;
			__obf_state_293_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirZoneInfo)(this)).ShowTips));
				goto IL_021c;
			__obf_state_293_15:
				if (((DirZoneInfo)(this)).ZoneName.Length != 0)
				{
					goto __obf_state_293_13;
				}
				goto IL_0211;
			__obf_state_293_3:
				if (((DirZoneInfo)(this)).RoleMaxLvl != 0)
				{
					goto __obf_state_293_2;
				}
				goto IL_0071;
			__obf_state_293_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirZoneInfo)(this)).ZoneId));
				goto IL_0059;
			__obf_state_293_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirZoneInfo)(this)).RecommendType));
				goto IL_02a5;
			__obf_state_293_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirZoneInfo)(this)).LastLoginTime));
					goto IL_0167;
				}
			IL_0167:
				goto __obf_state_293_3;
			IL_0071:
				goto __obf_state_293_12;
			IL_02a5:
				goto __obf_state_293_9;
			IL_021c:
				goto __obf_state_293_10;
			IL_0059:
				goto __obf_state_293_15;
			IL_0211:
				goto __obf_state_293_4;
			IL_015c:
				goto __obf_state_293_7;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((DirZoneInfo)(this)).ZoneName));
					goto IL_0294;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((DirZoneInfo)(this)).ShowTips))));
					goto IL_02fd;
				case 7:
					if (((DirZoneInfo)(this)).ZoneName.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0294;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeUInt32Size((((DirZoneInfo)(this)).RoleMaxLvl))))));
					goto IL_02be;
				case 12:
					if (((DirZoneInfo)(this)).ZoneStatus != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01bc;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((DirZoneInfo)(this)).ZoneId));
					goto IL_0139;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					if (((DirZoneInfo)(this)).RecommendType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ea;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DirZoneInfo)(this)).RecommendType));
					goto IL_00ea;
				case 1:
					if (((DirZoneInfo)(this)).RoleMaxLvl != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02be;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((DirZoneInfo)(this)).ZoneId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0139;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((DirZoneInfo)(this)).ZoneStatus));
					goto IL_01bc;
				case 15:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((DirZoneInfo)(this)).LastLoginTime != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00df;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DirZoneInfo)(this)).LastLoginTime));
					goto IL_00df;
				case 9:
					{
						if (((DirZoneInfo)(this)).ShowTips != 0)
						{
							num = 2;
							continue;
						}
						goto IL_02fd;
					}
					IL_02be:
					num = 15;
					continue;
					IL_00df:
					num = 1;
					continue;
					IL_0294:
					num = 12;
					continue;
					IL_02fd:
					num = 3;
					continue;
					IL_00ea:
					num = 9;
					continue;
					IL_0139:
					num = 7;
					continue;
					IL_01bc:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirZoneInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_294_default;
			__obf_state_294_2:
				if (((DirZoneInfo)(other)).ZoneStatus != 0)
				{
					goto __obf_state_294_10;
				}
				goto IL_005a;
			__obf_state_294_13:
				((DirZoneInfo)(this)).RoleMaxLvl = (((DirZoneInfo)(other)).RoleMaxLvl);
				goto IL_00fe;
			__obf_state_294_11:
				if (((DirZoneInfo)(other)).ZoneName.Length != 0)
				{
					goto __obf_state_294_4;
				}
				goto IL_00ab;
			__obf_state_294_4:
				((DirZoneInfo)(this)).ZoneName = (string)(((DirZoneInfo)(other)).ZoneName);
				goto IL_00ab;
			__obf_state_294_3:
				if (((DirZoneInfo)(other)).RoleMaxLvl != 0)
				{
					goto __obf_state_294_13;
				}
				goto IL_00fe;
			__obf_state_294_default:
				if (((DirZoneInfo)(other)).ZoneId != 0)
				{
					goto __obf_state_294_0;
				}
				goto IL_019f;
			__obf_state_294_5:
				((DirZoneInfo)(this)).RecommendType = (((DirZoneInfo)(other)).RecommendType);
				goto IL_014c;
			__obf_state_294_6:
				if (((DirZoneInfo)(other)).RecommendType != 0)
				{
					goto __obf_state_294_5;
				}
				goto IL_014c;
			__obf_state_294_12:
				if (((DirZoneInfo)(other)).ShowTips != 0)
				{
					goto __obf_state_294_1;
				}
				goto IL_00f3;
			__obf_state_294_7:
				if (((DirZoneInfo)(other)).LastLoginTime != 0)
				{
					goto __obf_state_294_8;
				}
				goto IL_0052;
			__obf_state_294_0:
				((DirZoneInfo)(this)).ZoneId = (((DirZoneInfo)(other)).ZoneId);
				goto IL_019f;
			__obf_state_294_8:
				((DirZoneInfo)(this)).LastLoginTime = (((DirZoneInfo)(other)).LastLoginTime);
				goto IL_0052;
			__obf_state_294_1:
				((DirZoneInfo)(this)).ShowTips = (((DirZoneInfo)(other)).ShowTips);
				goto IL_00f3;
			__obf_state_294_10:
				((DirZoneInfo)(this)).ZoneStatus = (((DirZoneInfo)(other)).ZoneStatus);
				goto IL_005a;
			__obf_state_294_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_294_6;
			IL_0052:
				goto __obf_state_294_3;
			IL_00ab:
				goto __obf_state_294_2;
			IL_00f3:
				goto __obf_state_294_7;
			IL_014c:
				goto __obf_state_294_12;
			IL_00fe:
				goto __obf_state_294_14;
			IL_019f:
				goto __obf_state_294_11;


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
					case 8:
						((DirZoneInfo)(this)).ZoneStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)(88)) ? 10 : 2);
						continue;
					case 3:
						((DirZoneInfo)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)32) ? 16 : 5);
						continue;
					case 15:
						num = ((num2 != (uint)8) ? 11 : 3);
						continue;
					case 12:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 13 : 0);
						continue;
					case 5:
						if (num2 == (uint)(40))
						{
							num = 17;
							continue;
						}
						goto IL_0158;
					case 9:
						((DirZoneInfo)(this)).RoleMaxLvl = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 1:
						if (num2 == (uint)(24))
						{
							num = 8;
							continue;
						}
						goto IL_0158;
					case 2:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 9;
							continue;
						}
						goto IL_0158;
					default:
						num = ((num2 <= (uint)(24)) ? 15 : 12);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						((DirZoneInfo)(this)).ShowTips = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 10:
						((DirZoneInfo)(this)).LastLoginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 4:
						((DirZoneInfo)(this)).ZoneName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						num = ((num2 == (uint)18) ? 4 : 1);
						continue;
					case 16:
						{
							((DirZoneInfo)(this)).RecommendType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0158:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
