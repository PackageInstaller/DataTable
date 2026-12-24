namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBriefInfoReq : IMessage<ZoneGloryMemoryBriefInfoReq>, IMessage, IEquatable<ZoneGloryMemoryBriefInfoReq>, IDeepCloneable<ZoneGloryMemoryBriefInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBriefInfoReq> _parser = new MessageParser<ZoneGloryMemoryBriefInfoReq>(() => new ZoneGloryMemoryBriefInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int GradeFieldNumber = 1;

		private int grade_;

		public const int WithTempSlotFieldNumber = 2;

		private bool withTempSlot_;

		public const int TeamIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_teamIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> teamIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBriefInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBriefInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool WithTempSlot
		{
			get
			{
				return withTempSlot_;
			}
			set
			{
				withTempSlot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TeamIdList => teamIdList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoReq(ZoneGloryMemoryBriefInfoReq other)
			: this()
		{
			grade_ = other.grade_;
			withTempSlot_ = other.withTempSlot_;
			teamIdList_ = ((RepeatedField<int>)(other.teamIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoReq Clone()
		{
			return new ZoneGloryMemoryBriefInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBriefInfoReq)(this)).Equals((ZoneGloryMemoryBriefInfoReq)(other as ZoneGloryMemoryBriefInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBriefInfoReq other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneGloryMemoryBriefInfoReq)(this)).Grade != ((ZoneGloryMemoryBriefInfoReq)(other)).Grade) ? 3 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (((RepeatedField<int>)(teamIdList_)).Equals((RepeatedField<int>)(other.teamIdList_)) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 9 : 8);
					break;
				case 8:
					return (byte)(1) != 0;
				case 7:
					num = ((((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot != ((ZoneGloryMemoryBriefInfoReq)(other)).WithTempSlot) ? 4 : 6);
					break;
				case 0:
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
					if (((ZoneGloryMemoryBriefInfoReq)(this)).Grade != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0094;
				case 0:
					num2 ^= ((ZoneGloryMemoryBriefInfoReq)(this)).Grade.GetHashCode();
					goto IL_0094;
				case 5:
					num2 ^= ((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot.GetHashCode();
					goto IL_0069;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 2:
					{
						num2 ^= teamIdList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0094:
					num = 4;
					continue;
					IL_0069:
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
						goto __obf_state_892_default;
			__obf_state_892_default:
				if (((ZoneGloryMemoryBriefInfoReq)(this)).Grade != 0)
				{
					goto __obf_state_892_2;
				}
				goto IL_0096;
			__obf_state_892_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_892_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003d;
			__obf_state_892_0:
				((RepeatedField<int>)(teamIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_teamIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_892_5;
				}
				return;
			__obf_state_892_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBriefInfoReq)(this)).Grade));
				goto IL_0096;
			__obf_state_892_4:
				{
					if (((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot)
					{
						goto __obf_state_892_1;
					}
					goto IL_003d;
				}
			IL_0096:
				goto __obf_state_892_4;
			IL_003d:
				goto __obf_state_892_0;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(teamIdList_)).CalculateSize((FieldCodec<int>)(_repeated_teamIdList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += 2;
					goto IL_00a2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemoryBriefInfoReq)(this)).Grade != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0066;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBriefInfoReq)(this)).Grade));
					goto IL_0066;
				case 2:
					{
						if (((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot)
						{
							num = 1;
							continue;
						}
						goto IL_00a2;
					}
					IL_00a2:
					num = 3;
					continue;
					IL_0066:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBriefInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_893_default;
			__obf_state_893_default:
				if (((ZoneGloryMemoryBriefInfoReq)(other)).Grade != 0)
				{
					goto __obf_state_893_2;
				}
				goto IL_0034;
			__obf_state_893_2:
				((ZoneGloryMemoryBriefInfoReq)(this)).Grade = (((ZoneGloryMemoryBriefInfoReq)(other)).Grade);
				goto IL_0034;
			__obf_state_893_0:
				if (((ZoneGloryMemoryBriefInfoReq)(other)).WithTempSlot)
				{
					goto __obf_state_893_3;
				}
				goto IL_002c;
			__obf_state_893_3:
				((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot = ((((ZoneGloryMemoryBriefInfoReq)(other)).WithTempSlot ? ((byte)1) : ((byte)0))) != 0;
				goto IL_002c;
			__obf_state_893_1:
				{
					((RepeatedField<int>)(teamIdList_)).Add((IEnumerable<int>)(other.teamIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_893_0;
			IL_002c:
				goto __obf_state_893_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneGloryMemoryBriefInfoReq)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)90)
						{
							goto IL_0073;
						}
						goto IL_0141;
					case 7:
						if (num2 != (uint)(88))
						{
							num = 6;
							continue;
						}
						goto IL_0141;
					case 5:
						num = ((num2 == (uint)8) ? 4 : 3);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 5 : 7);
						continue;
					case 2:
						((ZoneGloryMemoryBriefInfoReq)(this)).WithTempSlot = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 9:
						((RepeatedField<int>)(teamIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_teamIdList_codec));
						break;
					case 3:
						{
							if (num2 == (uint)16)
							{
								num = 2;
								continue;
							}
							goto IL_0073;
						}
						IL_0141:
						num = 9;
						continue;
						IL_0073:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
