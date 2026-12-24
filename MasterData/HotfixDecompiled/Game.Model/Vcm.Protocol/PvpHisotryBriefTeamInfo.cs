namespace Vcm.Protocol
{
	public sealed class PvpHisotryBriefTeamInfo : IMessage<PvpHisotryBriefTeamInfo>, IMessage, IEquatable<PvpHisotryBriefTeamInfo>, IDeepCloneable<PvpHisotryBriefTeamInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpHisotryBriefTeamInfo> _parser = new MessageParser<PvpHisotryBriefTeamInfo>(() => new PvpHisotryBriefTeamInfo());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int IpIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_ipIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> ipIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<PvpHisotryBriefTeamInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2142949513), (1299177083))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpHisotryBriefTeamInfo.Descriptor;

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
		public RepeatedField<int> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public PvpHisotryBriefTeamInfo()
		{
		}

		[DebuggerNonUserCode]
		public PvpHisotryBriefTeamInfo(PvpHisotryBriefTeamInfo other)
			: this()
		{
			gid_ = other.gid_;
			ipIdList_ = ((RepeatedField<int>)(other.ipIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PvpHisotryBriefTeamInfo Clone()
		{
			return new PvpHisotryBriefTeamInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpHisotryBriefTeamInfo)(this)).Equals((PvpHisotryBriefTeamInfo)(other as PvpHisotryBriefTeamInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpHisotryBriefTeamInfo other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((PvpHisotryBriefTeamInfo)(this)).Gid == ((PvpHisotryBriefTeamInfo)(other)).Gid) ? 1 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(ipIdList_)).Equals((RepeatedField<int>)(other.ipIdList_))) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 4 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (ipIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((PvpHisotryBriefTeamInfo)(this)).Gid != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_008a;
				case 3:
					{
						num2 ^= ((PvpHisotryBriefTeamInfo)(this)).Gid.GetHashCode();
						goto IL_008a;
					}
					IL_008a:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((RepeatedField<int>)(ipIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIdList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((PvpHisotryBriefTeamInfo)(this)).Gid != 0L)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PvpHisotryBriefTeamInfo)(this)).Gid));
					break;
				}
				num = 2;
			}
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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt64Size((((PvpHisotryBriefTeamInfo)(this)).Gid));
					goto IL_00c3;
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(ipIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ipIdList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((PvpHisotryBriefTeamInfo)(this)).Gid != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_00c3;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00c3:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpHisotryBriefTeamInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_111_default;
			__obf_state_111_0:
				((PvpHisotryBriefTeamInfo)(this)).Gid = (((PvpHisotryBriefTeamInfo)(other)).Gid);
				goto IL_0025;
			__obf_state_111_default:
				if (((PvpHisotryBriefTeamInfo)(other)).Gid != 0L)
				{
					goto __obf_state_111_0;
				}
				goto IL_0025;
			__obf_state_111_1:
				{
					((RepeatedField<int>)(ipIdList_)).Add((IEnumerable<int>)(other.ipIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_111_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						((PvpHisotryBriefTeamInfo)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 2);
						continue;
					case 1:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_00a9;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						((RepeatedField<int>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIdList_codec));
						break;
					case 6:
						if (num2 != (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_00a9;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00a9:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
