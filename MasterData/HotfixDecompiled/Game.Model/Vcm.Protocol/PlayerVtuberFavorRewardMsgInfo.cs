namespace Vcm.Protocol
{
	public sealed class PlayerVtuberFavorRewardMsgInfo : IMessage<PlayerVtuberFavorRewardMsgInfo>, IMessage, IEquatable<PlayerVtuberFavorRewardMsgInfo>, IDeepCloneable<PlayerVtuberFavorRewardMsgInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberFavorRewardMsgInfo> _parser = new MessageParser<PlayerVtuberFavorRewardMsgInfo>(() => new PlayerVtuberFavorRewardMsgInfo());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int RewardStatusFieldNumber = 2;

		private int rewardStatus_;

		public const int CRewradConfFieldNumber = 10;

		private CRewradConf cRewradConf_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberFavorRewardMsgInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[85];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberFavorRewardMsgInfo.Descriptor;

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
		public int RewardStatus
		{
			get
			{
				return rewardStatus_;
			}
			set
			{
				rewardStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRewradConf CRewradConf
		{
			get
			{
				return cRewradConf_;
			}
			set
			{
				cRewradConf_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsgInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsgInfo(PlayerVtuberFavorRewardMsgInfo other)
		{
			int num = 2;
			PlayerVtuberFavorRewardMsgInfo playerVtuberFavorRewardMsgInfo3 = default;
			PlayerVtuberFavorRewardMsgInfo playerVtuberFavorRewardMsgInfo = default;
			object obj = default;
			while (true)
			{
				PlayerVtuberFavorRewardMsgInfo playerVtuberFavorRewardMsgInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					playerVtuberFavorRewardMsgInfo2 = playerVtuberFavorRewardMsgInfo3;
					obj2 = null;
					goto IL_0078;
				case 1:
					playerVtuberFavorRewardMsgInfo2 = playerVtuberFavorRewardMsgInfo3;
					obj2 = ((CRewradConf)(other.cRewradConf_)).Clone();
					goto IL_0078;
				case 3:
					{
						playerVtuberFavorRewardMsgInfo.cRewradConf_ = (CRewradConf)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					playerVtuberFavorRewardMsgInfo = playerVtuberFavorRewardMsgInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				level_ = other.level_;
				rewardStatus_ = other.rewardStatus_;
				if (other.cRewradConf_ == null)
				{
					playerVtuberFavorRewardMsgInfo3 = this;
					num = 0;
				}
				else
				{
					playerVtuberFavorRewardMsgInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsgInfo Clone()
		{
			return new PlayerVtuberFavorRewardMsgInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberFavorRewardMsgInfo)(this)).Equals((PlayerVtuberFavorRewardMsgInfo)(other as PlayerVtuberFavorRewardMsgInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberFavorRewardMsgInfo other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus != ((PlayerVtuberFavorRewardMsgInfo)(other)).RewardStatus) ? 5 : 7);
					break;
				case 7:
					num = ((!object.Equals(((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf, ((PlayerVtuberFavorRewardMsgInfo)(other)).CRewradConf)) ? 3 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((PlayerVtuberFavorRewardMsgInfo)(this)).Level != ((PlayerVtuberFavorRewardMsgInfo)(other)).Level) ? 4 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 1 : 8);
					break;
				case 3:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus != 0)
					{
						num = 7;
						continue;
					}
					goto IL_003e;
				case 0:
					num2 ^= ((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf.GetHashCode();
					goto IL_0102;
				case 6:
					num2 ^= ((PlayerVtuberFavorRewardMsgInfo)(this)).Level.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((PlayerVtuberFavorRewardMsgInfo)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 7:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus.GetHashCode()));
					goto IL_003e;
				case 4:
					if (cRewradConf_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0102;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_003e:
					num = 4;
					continue;
					IL_0046:
					num = 1;
					continue;
					IL_0102:
					num = 2;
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
						goto __obf_state_179_default;
			__obf_state_179_4:
				if (cRewradConf_ != null)
				{
					goto __obf_state_179_2;
				}
				goto IL_00ab;
			__obf_state_179_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_179_5:
				if (((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus != 0)
				{
					goto __obf_state_179_7;
				}
				goto IL_00e9;
			__obf_state_179_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberFavorRewardMsgInfo)(this)).Level));
				goto IL_005c;
			__obf_state_179_1:
				if (_unknownFields != null)
				{
					goto __obf_state_179_3;
				}
				return;
			__obf_state_179_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus));
				goto IL_00e9;
			__obf_state_179_default:
				if (((PlayerVtuberFavorRewardMsgInfo)(this)).Level != 0)
				{
					goto __obf_state_179_6;
				}
				goto IL_005c;
			__obf_state_179_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf));
					goto IL_00ab;
				}
			IL_005c:
				goto __obf_state_179_5;
			IL_00ab:
				goto __obf_state_179_1;
			IL_00e9:
				goto __obf_state_179_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus))))));
					goto IL_0168;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					if (cRewradConf_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0031;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberFavorRewardMsgInfo)(this)).Level));
					goto IL_0173;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf))));
					goto IL_0031;
				default:
					num2 = 0;
					if (((PlayerVtuberFavorRewardMsgInfo)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0173;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						if (((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0168;
					}
					IL_0168:
					num = 5;
					continue;
					IL_0173:
					num = 1;
					continue;
					IL_0031:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberFavorRewardMsgInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_180_default;
			__obf_state_180_2:
				if (other.cRewradConf_ != null)
				{
					goto __obf_state_180_4;
				}
				goto IL_0131;
			__obf_state_180_4:
				if (cRewradConf_ == null)
				{
					goto __obf_state_180_5;
				}
				goto IL_0062;
			__obf_state_180_8:
				((PlayerVtuberFavorRewardMsgInfo)(this)).Level = (((PlayerVtuberFavorRewardMsgInfo)(other)).Level);
				goto IL_0050;
			__obf_state_180_0:
				((CRewradConf)(((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf)).MergeFrom((CRewradConf)(((PlayerVtuberFavorRewardMsgInfo)(other)).CRewradConf));
				goto IL_0131;
			__obf_state_180_default:
				if (((PlayerVtuberFavorRewardMsgInfo)(other)).Level != 0)
				{
					goto __obf_state_180_8;
				}
				goto IL_0050;
			__obf_state_180_7:
				if (((PlayerVtuberFavorRewardMsgInfo)(other)).RewardStatus != 0)
				{
					goto __obf_state_180_3;
				}
				goto IL_00e7;
			__obf_state_180_3:
				((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus = (((PlayerVtuberFavorRewardMsgInfo)(other)).RewardStatus);
				goto IL_00e7;
			__obf_state_180_5:
				((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf = (CRewradConf)(new CRewradConf());
				goto IL_0062;
			__obf_state_180_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0062:
				goto __obf_state_180_0;
			IL_00e7:
				goto __obf_state_180_2;
			IL_0050:
				goto __obf_state_180_7;
			IL_0131:
				goto __obf_state_180_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (cRewradConf_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 7:
						num = ((num2 != (uint)82) ? 2 : 4);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf));
						break;
					case 1:
						((PlayerVtuberFavorRewardMsgInfo)(this)).RewardStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((PlayerVtuberFavorRewardMsgInfo)(this)).CRewradConf = (CRewradConf)(new CRewradConf());
						goto IL_0072;
					case 9:
						num = ((num2 != (uint)16) ? 7 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((PlayerVtuberFavorRewardMsgInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 == (uint)8) ? 5 : 9);
							continue;
						}
						IL_0072:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
