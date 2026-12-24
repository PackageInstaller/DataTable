namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBadgeEditReq : IMessage<ZoneGloryMemoryBadgeEditReq>, IMessage, IEquatable<ZoneGloryMemoryBadgeEditReq>, IDeepCloneable<ZoneGloryMemoryBadgeEditReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBadgeEditReq> _parser = new MessageParser<ZoneGloryMemoryBadgeEditReq>(() => new ZoneGloryMemoryBadgeEditReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int BadgeIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_badgeIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> badgeIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBadgeEditReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBadgeEditReq.Descriptor;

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
		public RepeatedField<int> BadgeIdList => badgeIdList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeEditReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeEditReq(ZoneGloryMemoryBadgeEditReq other)
			: this()
		{
			teamId_ = other.teamId_;
			badgeIdList_ = ((RepeatedField<int>)(other.badgeIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeEditReq Clone()
		{
			return new ZoneGloryMemoryBadgeEditReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBadgeEditReq)(this)).Equals((ZoneGloryMemoryBadgeEditReq)(other as ZoneGloryMemoryBadgeEditReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBadgeEditReq other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<int>)(badgeIdList_)).Equals((RepeatedField<int>)(other.badgeIdList_)) ? 5 : 7);
					break;
				case 6:
					num = ((other == this) ? 3 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneGloryMemoryBadgeEditReq)(this)).TeamId == ((ZoneGloryMemoryBadgeEditReq)(other)).TeamId) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= badgeIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryBadgeEditReq)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 2:
					num2 ^= ((ZoneGloryMemoryBadgeEditReq)(this)).TeamId.GetHashCode();
					goto IL_0036;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0036:
					num = 1;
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
						goto __obf_state_910_default;
			__obf_state_910_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_910_2:
				((RepeatedField<int>)(badgeIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_910_3;
				}
				return;
			__obf_state_910_default:
				if (((ZoneGloryMemoryBadgeEditReq)(this)).TeamId != 0)
				{
					goto __obf_state_910_1;
				}
				goto IL_0070;
			__obf_state_910_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBadgeEditReq)(this)).TeamId));
					goto IL_0070;
				}
			IL_0070:
				goto __obf_state_910_2;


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
				default:
					num2 = 0;
					if (((ZoneGloryMemoryBadgeEditReq)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009a;
				case 2:
					num2 += ((RepeatedField<int>)(badgeIdList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeIdList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBadgeEditReq)(this)).TeamId))));
					goto IL_009a;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_009a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBadgeEditReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_911_default;
			__obf_state_911_2:
				((ZoneGloryMemoryBadgeEditReq)(this)).TeamId = (((ZoneGloryMemoryBadgeEditReq)(other)).TeamId);
				goto IL_0051;
			__obf_state_911_default:
				if (((ZoneGloryMemoryBadgeEditReq)(other)).TeamId != 0)
				{
					goto __obf_state_911_2;
				}
				goto IL_0051;
			__obf_state_911_1:
				{
					((RepeatedField<int>)(badgeIdList_)).Add((IEnumerable<int>)(other.badgeIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_911_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)(88))
						{
							num = 6;
							continue;
						}
						goto IL_00f1;
					case 1:
						((RepeatedField<int>)(badgeIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeIdList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((ZoneGloryMemoryBadgeEditReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if (num2 != (uint)90)
							{
								num = 5;
								continue;
							}
							goto IL_00f1;
						}
						IL_00f1:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
