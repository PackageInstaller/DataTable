namespace Cfg.IpCharacter
{
	public sealed class CFavorLevelReward : IMessage<CFavorLevelReward>, IMessage, IEquatable<CFavorLevelReward>, IDeepCloneable<CFavorLevelReward>, IBufferMessage
	{
		private static readonly MessageParser<CFavorLevelReward> _parser = new MessageParser<CFavorLevelReward>(() => new CFavorLevelReward());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int IPIDFieldNumber = 2;

		private IPCharacterEnum iPID_;

		public const int LevelIDFieldNumber = 3;

		private int levelID_;

		public const int RewardIDFieldNumber = 4;

		private int rewardID_;

		[DebuggerNonUserCode]
		public static MessageParser<CFavorLevelReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CFavorLevelReward.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LevelID
		{
			get
			{
				return levelID_;
			}
			set
			{
				levelID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardID
		{
			get
			{
				return rewardID_;
			}
			set
			{
				rewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CFavorLevelReward()
		{
		}

		[DebuggerNonUserCode]
		public CFavorLevelReward(CFavorLevelReward other)
			: this()
		{
			iD_ = other.iD_;
			iPID_ = other.iPID_;
			levelID_ = other.levelID_;
			rewardID_ = other.rewardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFavorLevelReward Clone()
		{
			return new CFavorLevelReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CFavorLevelReward)(this)).Equals((Cfg.IpCharacter.CFavorLevelReward)(other as CFavorLevelReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFavorLevelReward other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID == ((Cfg.IpCharacter.CFavorLevelReward)(other)).RewardID) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID != ((Cfg.IpCharacter.CFavorLevelReward)(other)).IPID) ? 6 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.IpCharacter.CFavorLevelReward)(this)).ID != ((Cfg.IpCharacter.CFavorLevelReward)(other)).ID) ? 8 : 3);
					break;
				case 11:
					num = ((((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID == ((Cfg.IpCharacter.CFavorLevelReward)(other)).LevelID) ? 9 : 5);
					break;
				case 7:
					return (byte)(1) != 0;
				case 4:
					num = ((other == this) ? 7 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.IpCharacter.CFavorLevelReward)(this)).ID.GetHashCode();
					goto IL_004e;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID != IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00c4;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004e;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00de;
				case 1:
					num2 ^= ((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID.GetHashCode();
					goto IL_00de;
				case 5:
					num2 ^= ((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID.GetHashCode();
					goto IL_00c4;
				case 8:
					num2 ^= ((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID.GetHashCode();
					goto IL_0117;
				case 2:
					{
						if (((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0117;
					}
					IL_004e:
					num = 9;
					continue;
					IL_0117:
					num = 7;
					continue;
					IL_00c4:
					num = 2;
					continue;
					IL_00de:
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
						goto __obf_state_812_default;
			__obf_state_812_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_812_4:
				if (((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID != IPCharacterEnum.None)
				{
					goto __obf_state_812_5;
				}
				goto IL_00c0;
			__obf_state_812_2:
				if (_unknownFields != null)
				{
					goto __obf_state_812_7;
				}
				return;
			__obf_state_812_default:
				if (((Cfg.IpCharacter.CFavorLevelReward)(this)).ID != 0)
				{
					goto __obf_state_812_0;
				}
				goto IL_00cb;
			__obf_state_812_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CFavorLevelReward)(this)).ID));
				goto IL_00cb;
			__obf_state_812_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID));
				goto IL_0131;
			__obf_state_812_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID));
				goto IL_00c0;
			__obf_state_812_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID));
				goto IL_0147;
			__obf_state_812_8:
				if (((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID != 0)
				{
					goto __obf_state_812_3;
				}
				goto IL_0147;
			__obf_state_812_9:
				{
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID != 0)
					{
						goto __obf_state_812_6;
					}
					goto IL_0131;
				}
			IL_00c0:
				goto __obf_state_812_8;
			IL_0147:
				goto __obf_state_812_9;
			IL_0131:
				goto __obf_state_812_2;
			IL_00cb:
				goto __obf_state_812_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID));
					goto IL_008d;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ca;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID));
					goto IL_015b;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID));
					goto IL_0113;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CFavorLevelReward)(this)).ID));
					goto IL_00ca;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008d;
				case 9:
					if (((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID != IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0113;
				case 6:
					{
						if (((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID != 0)
						{
							num = 8;
							continue;
						}
						goto IL_015b;
					}
					IL_008d:
					num = 6;
					continue;
					IL_00ca:
					num = 9;
					continue;
					IL_0113:
					num = 3;
					continue;
					IL_015b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFavorLevelReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_813_default;
			__obf_state_813_0:
				((Cfg.IpCharacter.CFavorLevelReward)(this)).ID = (((Cfg.IpCharacter.CFavorLevelReward)(other)).ID);
				goto IL_0057;
			__obf_state_813_default:
				if (((Cfg.IpCharacter.CFavorLevelReward)(other)).ID != 0)
				{
					goto __obf_state_813_0;
				}
				goto IL_0057;
			__obf_state_813_8:
				if (((Cfg.IpCharacter.CFavorLevelReward)(other)).RewardID != 0)
				{
					goto __obf_state_813_7;
				}
				goto IL_00a8;
			__obf_state_813_7:
				((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID = (((Cfg.IpCharacter.CFavorLevelReward)(other)).RewardID);
				goto IL_00a8;
			__obf_state_813_6:
				if (((Cfg.IpCharacter.CFavorLevelReward)(other)).IPID != IPCharacterEnum.None)
				{
					goto __obf_state_813_1;
				}
				goto IL_0116;
			__obf_state_813_1:
				((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CFavorLevelReward)(other)).IPID);
				goto IL_0116;
			__obf_state_813_4:
				if (((Cfg.IpCharacter.CFavorLevelReward)(other)).LevelID != 0)
				{
					goto __obf_state_813_5;
				}
				goto IL_0071;
			__obf_state_813_5:
				((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID = (((Cfg.IpCharacter.CFavorLevelReward)(other)).LevelID);
				goto IL_0071;
			__obf_state_813_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_813_8;
			IL_0057:
				goto __obf_state_813_6;
			IL_0116:
				goto __obf_state_813_4;
			IL_00a8:
				goto __obf_state_813_3;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0066;
						}
						num = 9;
						continue;
					case 2:
						if (num2 == (uint)32)
						{
							num = 4;
							continue;
						}
						goto IL_0066;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 1);
						continue;
					case 9:
						((Cfg.IpCharacter.CFavorLevelReward)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.IpCharacter.CFavorLevelReward)(this)).RewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 8 : 0);
						continue;
					case 3:
						((Cfg.IpCharacter.CFavorLevelReward)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						{
							((Cfg.IpCharacter.CFavorLevelReward)(this)).LevelID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0066:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
