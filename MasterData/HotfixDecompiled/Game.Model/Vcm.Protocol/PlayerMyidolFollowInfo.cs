namespace Vcm.Protocol
{
	public sealed class PlayerMyidolFollowInfo : IMessage<PlayerMyidolFollowInfo>, IMessage, IEquatable<PlayerMyidolFollowInfo>, IDeepCloneable<PlayerMyidolFollowInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerMyidolFollowInfo> _parser = new MessageParser<PlayerMyidolFollowInfo>(() => new PlayerMyidolFollowInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int FollowTimestampFieldNumber = 2;

		private long followTimestamp_;

		public const int IsWearingMedalFieldNumber = 3;

		private int isWearingMedal_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerMyidolFollowInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x17CF41DD ^ 399458647];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerMyidolFollowInfo.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long FollowTimestamp
		{
			get
			{
				return followTimestamp_;
			}
			set
			{
				followTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsWearingMedal
		{
			get
			{
				return isWearingMedal_;
			}
			set
			{
				isWearingMedal_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerMyidolFollowInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerMyidolFollowInfo(PlayerMyidolFollowInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			followTimestamp_ = other.followTimestamp_;
			isWearingMedal_ = other.isWearingMedal_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerMyidolFollowInfo Clone()
		{
			return new PlayerMyidolFollowInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerMyidolFollowInfo)(this)).Equals((PlayerMyidolFollowInfo)(other as PlayerMyidolFollowInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerMyidolFollowInfo other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 9 : 1);
					break;
				case 8:
					num = ((((PlayerMyidolFollowInfo)(this)).FollowTimestamp == ((PlayerMyidolFollowInfo)(other)).FollowTimestamp) ? 3 : 6);
					break;
				case 3:
					num = ((((PlayerMyidolFollowInfo)(this)).IsWearingMedal == ((PlayerMyidolFollowInfo)(other)).IsWearingMedal) ? 0 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((PlayerMyidolFollowInfo)(this)).IpId == ((PlayerMyidolFollowInfo)(other)).IpId) ? 8 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((PlayerMyidolFollowInfo)(this)).IsWearingMedal != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00de;
				case 0:
					if (((PlayerMyidolFollowInfo)(this)).FollowTimestamp != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00e9;
				default:
					num2 = 1;
					if (((PlayerMyidolFollowInfo)(this)).IpId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0041;
				case 6:
					num2 ^= ((PlayerMyidolFollowInfo)(this)).IsWearingMedal.GetHashCode();
					goto IL_00de;
				case 5:
					num2 ^= ((PlayerMyidolFollowInfo)(this)).IpId.GetHashCode();
					goto IL_0041;
				case 1:
					num2 ^= ((PlayerMyidolFollowInfo)(this)).FollowTimestamp.GetHashCode();
					goto IL_00e9;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0041:
					num = 0;
					continue;
					IL_00de:
					num = 2;
					continue;
					IL_00e9:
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
						goto __obf_state_267_default;
			__obf_state_267_7:
				if (((PlayerMyidolFollowInfo)(this)).IsWearingMedal != 0)
				{
					goto __obf_state_267_0;
				}
				goto IL_0031;
			__obf_state_267_4:
				if (((PlayerMyidolFollowInfo)(this)).FollowTimestamp != 0L)
				{
					goto __obf_state_267_2;
				}
				goto IL_0092;
			__obf_state_267_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerMyidolFollowInfo)(this)).FollowTimestamp));
				goto IL_0092;
			__obf_state_267_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_267_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolFollowInfo)(this)).IsWearingMedal));
				goto IL_0031;
			__obf_state_267_default:
				if (((PlayerMyidolFollowInfo)(this)).IpId != 0)
				{
					goto __obf_state_267_5;
				}
				goto IL_00fa;
			__obf_state_267_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerMyidolFollowInfo)(this)).IpId));
				goto IL_00fa;
			__obf_state_267_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_267_1;
					}
					return;
				}
			IL_0092:
				goto __obf_state_267_7;
			IL_00fa:
				goto __obf_state_267_4;
			IL_0031:
				goto __obf_state_267_3;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerMyidolFollowInfo)(this)).IpId))));
					goto IL_0031;
				case 6:
					if (((PlayerMyidolFollowInfo)(this)).IsWearingMedal != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0095;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((PlayerMyidolFollowInfo)(this)).FollowTimestamp))))));
					goto IL_007f;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerMyidolFollowInfo)(this)).IsWearingMedal));
					goto IL_0095;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((PlayerMyidolFollowInfo)(this)).FollowTimestamp != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				default:
					{
						num2 = 0;
						if (((PlayerMyidolFollowInfo)(this)).IpId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 2;
					continue;
					IL_0095:
					num = 1;
					continue;
					IL_007f:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerMyidolFollowInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_268_default;
			__obf_state_268_2:
				((PlayerMyidolFollowInfo)(this)).IsWearingMedal = (((PlayerMyidolFollowInfo)(other)).IsWearingMedal);
				goto IL_00a9;
			__obf_state_268_default:
				if (((PlayerMyidolFollowInfo)(other)).IpId != 0)
				{
					goto __obf_state_268_4;
				}
				goto IL_009e;
			__obf_state_268_0:
				((PlayerMyidolFollowInfo)(this)).FollowTimestamp = (((PlayerMyidolFollowInfo)(other)).FollowTimestamp);
				goto IL_0063;
			__obf_state_268_4:
				((PlayerMyidolFollowInfo)(this)).IpId = (((PlayerMyidolFollowInfo)(other)).IpId);
				goto IL_009e;
			__obf_state_268_6:
				if (((PlayerMyidolFollowInfo)(other)).FollowTimestamp != 0L)
				{
					goto __obf_state_268_0;
				}
				goto IL_0063;
			__obf_state_268_3:
				if (((PlayerMyidolFollowInfo)(other)).IsWearingMedal != 0)
				{
					goto __obf_state_268_2;
				}
				goto IL_00a9;
			__obf_state_268_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009e:
				goto __obf_state_268_6;
			IL_0063:
				goto __obf_state_268_3;
			IL_00a9:
				goto __obf_state_268_5;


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
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 1);
						continue;
					case 7:
						((PlayerMyidolFollowInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 4:
						num = ((num2 == (uint)(24)) ? 3 : 2);
						continue;
					case 5:
						((PlayerMyidolFollowInfo)(this)).FollowTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 3:
						((PlayerMyidolFollowInfo)(this)).IsWearingMedal = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
