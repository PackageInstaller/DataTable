namespace Vcm.Protocol
{
	public sealed class PvpExtraData : IMessage<PvpExtraData>, IMessage, IEquatable<PvpExtraData>, IDeepCloneable<PvpExtraData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpExtraData> _parser = new MessageParser<PvpExtraData>(() => new PvpExtraData());

		private UnknownFieldSet _unknownFields;

		public const int StreamerIpidFieldNumber = 1;

		private int streamerIpid_;

		public const int EquipFansIpidFieldNumber = 2;

		private int equipFansIpid_;

		public const int MatchScoreFieldNumber = 3;

		private int matchScore_;

		public const int TeamIdFieldNumber = 4;

		private int teamId_;

		public const int BadgeDisplayListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_badgeDisplayList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> badgeDisplayList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<PvpExtraData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpExtraData.Descriptor;

		[DebuggerNonUserCode]
		public int StreamerIpid
		{
			get
			{
				return streamerIpid_;
			}
			set
			{
				streamerIpid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EquipFansIpid
		{
			get
			{
				return equipFansIpid_;
			}
			set
			{
				equipFansIpid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MatchScore
		{
			get
			{
				return matchScore_;
			}
			set
			{
				matchScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> BadgeDisplayList => badgeDisplayList_;

		[DebuggerNonUserCode]
		public PvpExtraData()
		{
		}

		[DebuggerNonUserCode]
		public PvpExtraData(PvpExtraData other)
			: this()
		{
			streamerIpid_ = other.streamerIpid_;
			equipFansIpid_ = other.equipFansIpid_;
			matchScore_ = other.matchScore_;
			teamId_ = other.teamId_;
			badgeDisplayList_ = ((RepeatedField<int>)(other.badgeDisplayList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PvpExtraData Clone()
		{
			return new PvpExtraData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpExtraData)(this)).Equals((PvpExtraData)(other as PvpExtraData));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpExtraData other)
		{
			int num = ((other != null) ? 12 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((PvpExtraData)(this)).EquipFansIpid != ((PvpExtraData)(other)).EquipFansIpid) ? 10 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 12:
					num = ((other != this) ? 7 : 8);
					break;
				case 2:
					num = ((((PvpExtraData)(this)).TeamId != ((PvpExtraData)(other)).TeamId) ? 4 : 11);
					break;
				case 1:
					num = ((((PvpExtraData)(this)).MatchScore == ((PvpExtraData)(other)).MatchScore) ? 2 : 0);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((PvpExtraData)(this)).StreamerIpid == ((PvpExtraData)(other)).StreamerIpid) ? 5 : 9);
					break;
				case 8:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = (((RepeatedField<int>)(badgeDisplayList_)).Equals((RepeatedField<int>)(other.badgeDisplayList_)) ? 13 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((PvpExtraData)(this)).EquipFansIpid != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0125;
				default:
					num2 = 1;
					if (((PvpExtraData)(this)).StreamerIpid != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0102;
				case 8:
					num2 ^= ((PvpExtraData)(this)).EquipFansIpid.GetHashCode();
					goto IL_0125;
				case 2:
					num2 ^= ((PvpExtraData)(this)).TeamId.GetHashCode();
					goto IL_0146;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (badgeDisplayList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((PvpExtraData)(this)).MatchScore.GetHashCode();
					goto IL_0130;
				case 4:
					num2 ^= ((PvpExtraData)(this)).StreamerIpid.GetHashCode();
					goto IL_0102;
				case 0:
					if (((PvpExtraData)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0146;
				case 6:
					{
						if (((PvpExtraData)(this)).MatchScore != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0130;
					}
					IL_0125:
					num = 6;
					continue;
					IL_0102:
					num = 7;
					continue;
					IL_0130:
					num = 0;
					continue;
					IL_0146:
					num = 5;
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
						goto __obf_state_86_default;
			__obf_state_86_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpExtraData)(this)).EquipFansIpid));
				goto IL_00a7;
			__obf_state_86_6:
				((RepeatedField<int>)(badgeDisplayList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_86_5;
				}
				return;
			__obf_state_86_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpExtraData)(this)).TeamId));
				goto IL_0150;
			__obf_state_86_9:
				if (((PvpExtraData)(this)).TeamId != 0)
				{
					goto __obf_state_86_4;
				}
				goto IL_0150;
			__obf_state_86_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpExtraData)(this)).StreamerIpid));
				goto IL_015b;
			__obf_state_86_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpExtraData)(this)).MatchScore));
				goto IL_0039;
			__obf_state_86_7:
				if (((PvpExtraData)(this)).EquipFansIpid != 0)
				{
					goto __obf_state_86_3;
				}
				goto IL_00a7;
			__obf_state_86_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_86_1:
				if (((PvpExtraData)(this)).MatchScore != 0)
				{
					goto __obf_state_86_0;
				}
				goto IL_0039;
			__obf_state_86_default:
				{
					if (((PvpExtraData)(this)).StreamerIpid != 0)
					{
						goto __obf_state_86_8;
					}
					goto IL_015b;
				}
			IL_0150:
				goto __obf_state_86_6;
			IL_00a7:
				goto __obf_state_86_1;
			IL_0039:
				goto __obf_state_86_9;
			IL_015b:
				goto __obf_state_86_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((PvpExtraData)(this)).EquipFansIpid != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PvpExtraData)(this)).TeamId));
					goto IL_0087;
				case 9:
					if (((PvpExtraData)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0087;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((PvpExtraData)(this)).StreamerIpid != 0)
					{
						num = 5;
						continue;
					}
					goto IL_015a;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpExtraData)(this)).EquipFansIpid));
					goto IL_0092;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpExtraData)(this)).MatchScore));
					goto IL_0165;
				case 6:
					if (((PvpExtraData)(this)).MatchScore != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0165;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpExtraData)(this)).StreamerIpid));
					goto IL_015a;
				case 7:
					{
						num2 += ((RepeatedField<int>)(badgeDisplayList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeDisplayList_codec));
						if (_unknownFields != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_0087:
					num = 7;
					continue;
					IL_0165:
					num = 9;
					continue;
					IL_015a:
					num = 2;
					continue;
					IL_0092:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpExtraData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_87_default;
			__obf_state_87_7:
				if (((PvpExtraData)(other)).TeamId != 0)
				{
					goto __obf_state_87_1;
				}
				goto IL_009a;
			__obf_state_87_3:
				if (((PvpExtraData)(other)).MatchScore != 0)
				{
					goto __obf_state_87_0;
				}
				goto IL_00bb;
			__obf_state_87_1:
				((PvpExtraData)(this)).TeamId = (((PvpExtraData)(other)).TeamId);
				goto IL_009a;
			__obf_state_87_2:
				if (((PvpExtraData)(other)).EquipFansIpid != 0)
				{
					goto __obf_state_87_8;
				}
				goto IL_00a5;
			__obf_state_87_0:
				((PvpExtraData)(this)).MatchScore = (((PvpExtraData)(other)).MatchScore);
				goto IL_00bb;
			__obf_state_87_6:
				((PvpExtraData)(this)).StreamerIpid = (((PvpExtraData)(other)).StreamerIpid);
				goto IL_011b;
			__obf_state_87_default:
				if (((PvpExtraData)(other)).StreamerIpid != 0)
				{
					goto __obf_state_87_6;
				}
				goto IL_011b;
			__obf_state_87_8:
				((PvpExtraData)(this)).EquipFansIpid = (((PvpExtraData)(other)).EquipFansIpid);
				goto IL_00a5;
			__obf_state_87_4:
				{
					((RepeatedField<int>)(badgeDisplayList_)).Add((IEnumerable<int>)(other.badgeDisplayList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bb:
				goto __obf_state_87_7;
			IL_011b:
				goto __obf_state_87_2;
			IL_00a5:
				goto __obf_state_87_3;
			IL_009a:
				goto __obf_state_87_4;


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
					case 6:
						((RepeatedField<int>)(badgeDisplayList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
						break;
					case 10:
						num = ((num2 != (uint)8) ? 8 : 4);
						continue;
					case 7:
						num = ((num2 == (uint)32) ? 2 : 3);
						continue;
					case 11:
						((PvpExtraData)(this)).EquipFansIpid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((PvpExtraData)(this)).StreamerIpid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((PvpExtraData)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							num = 9;
							continue;
						}
						goto IL_018b;
					case 12:
						if (num2 != (uint)(24))
						{
							goto IL_00d2;
						}
						num = 13;
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 7 : 10);
						continue;
					case 9:
						if (num2 != (uint)90)
						{
							goto IL_00d2;
						}
						goto IL_018b;
					case 8:
						num = ((num2 != (uint)16) ? 12 : 11);
						continue;
					case 13:
						((PvpExtraData)(this)).MatchScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00d2:
						num = 0;
						continue;
						IL_018b:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
