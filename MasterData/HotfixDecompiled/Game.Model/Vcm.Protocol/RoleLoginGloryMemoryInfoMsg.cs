namespace Vcm.Protocol
{
	public sealed class RoleLoginGloryMemoryInfoMsg : IMessage<RoleLoginGloryMemoryInfoMsg>, IMessage, IEquatable<RoleLoginGloryMemoryInfoMsg>, IDeepCloneable<RoleLoginGloryMemoryInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginGloryMemoryInfoMsg> _parser = new MessageParser<RoleLoginGloryMemoryInfoMsg>(() => new RoleLoginGloryMemoryInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int TmpTeamRedIdsFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_tmpTeamRedIds_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> tmpTeamRedIds_ = new RepeatedField<int>();

		public const int BadgeRedIdsFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_badgeRedIds_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> badgeRedIds_ = new RepeatedField<int>();

		public const int ChapterRedIdsFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_chapterRedIds_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> chapterRedIds_ = new RepeatedField<int>();

		public const int GloryMemorySaveStateFieldNumber = 11;

		private bool gloryMemorySaveState_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginGloryMemoryInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[145];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginGloryMemoryInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> TmpTeamRedIds => tmpTeamRedIds_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BadgeRedIds => badgeRedIds_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ChapterRedIds => chapterRedIds_;

		[DebuggerNonUserCode]
		public bool GloryMemorySaveState
		{
			get
			{
				return gloryMemorySaveState_;
			}
			set
			{
				gloryMemorySaveState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginGloryMemoryInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginGloryMemoryInfoMsg(RoleLoginGloryMemoryInfoMsg other)
			: this()
		{
			tmpTeamRedIds_ = ((RepeatedField<int>)(other.tmpTeamRedIds_)).Clone();
			badgeRedIds_ = ((RepeatedField<int>)(other.badgeRedIds_)).Clone();
			chapterRedIds_ = ((RepeatedField<int>)(other.chapterRedIds_)).Clone();
			gloryMemorySaveState_ = other.gloryMemorySaveState_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginGloryMemoryInfoMsg Clone()
		{
			return new RoleLoginGloryMemoryInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginGloryMemoryInfoMsg)(this)).Equals((RoleLoginGloryMemoryInfoMsg)(other as RoleLoginGloryMemoryInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginGloryMemoryInfoMsg other)
		{
			int num = ((other != null) ? 8 : 11);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((RepeatedField<int>)(tmpTeamRedIds_)).Equals((RepeatedField<int>)(other.tmpTeamRedIds_)) ? 10 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<int>)(badgeRedIds_)).Equals((RepeatedField<int>)(other.badgeRedIds_)) ? 5 : 0);
					break;
				case 5:
					num = (((RepeatedField<int>)(chapterRedIds_)).Equals((RepeatedField<int>)(other.chapterRedIds_)) ? 2 : 7);
					break;
				case 2:
					num = ((((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState == ((RoleLoginGloryMemoryInfoMsg)(other)).GloryMemorySaveState) ? 6 : 1);
					break;
				case 8:
					num = ((other != this) ? 4 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState.GetHashCode();
					goto IL_0053;
				default:
					num2 = 1;
					num2 ^= tmpTeamRedIds_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (badgeRedIds_.GetHashCode()));
					num2 ^= chapterRedIds_.GetHashCode();
					if (((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState)
					{
						num = 2;
						continue;
					}
					goto IL_0053;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0053:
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
						goto __obf_state_281_default;
			__obf_state_281_2:
				if (_unknownFields != null)
				{
					goto __obf_state_281_1;
				}
				return;
			__obf_state_281_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003b;
			__obf_state_281_default:
				((RepeatedField<int>)(tmpTeamRedIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_tmpTeamRedIds_codec));
				((RepeatedField<int>)(badgeRedIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeRedIds_codec));
				((RepeatedField<int>)(chapterRedIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_chapterRedIds_codec));
				if (((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState)
				{
					goto __obf_state_281_0;
				}
				goto IL_003b;
			__obf_state_281_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003b:
				goto __obf_state_281_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(tmpTeamRedIds_)).CalculateSize((FieldCodec<int>)(_repeated_tmpTeamRedIds_codec));
					num2 += ((RepeatedField<int>)(badgeRedIds_)).CalculateSize((FieldCodec<int>)(_repeated_badgeRedIds_codec));
					num2 += ((RepeatedField<int>)(chapterRedIds_)).CalculateSize((FieldCodec<int>)(_repeated_chapterRedIds_codec));
					if (((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 2:
					{
						num2 += 2;
						goto IL_0043;
					}
					IL_0043:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginGloryMemoryInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_282_default;
			__obf_state_282_0:
				((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState = ((((RoleLoginGloryMemoryInfoMsg)(other)).GloryMemorySaveState ? ((byte)1) : ((byte)0))) != 0;
				goto IL_003f;
			__obf_state_282_default:
				((RepeatedField<int>)(tmpTeamRedIds_)).Add((IEnumerable<int>)(other.tmpTeamRedIds_));
				((RepeatedField<int>)(badgeRedIds_)).Add((IEnumerable<int>)(other.badgeRedIds_));
				((RepeatedField<int>)(chapterRedIds_)).Add((IEnumerable<int>)(other.chapterRedIds_));
				if (((RoleLoginGloryMemoryInfoMsg)(other)).GloryMemorySaveState)
				{
					goto __obf_state_282_0;
				}
				goto IL_003f;
			__obf_state_282_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_282_2;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = ((num2 > (uint)(24)) ? 7 : 9);
						continue;
					case 1:
						((RepeatedField<int>)(chapterRedIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_chapterRedIds_codec));
						break;
					case 5:
						if (num2 == (uint)(88))
						{
							num = 14;
							continue;
						}
						goto IL_0230;
					case 7:
						if (num2 != (uint)(26))
						{
							num = 5;
							continue;
						}
						goto IL_013b;
					case 13:
						if (num2 == (uint)(24))
						{
							goto IL_013b;
						}
						goto IL_0230;
					case 2:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 0;
							continue;
						}
						goto IL_0225;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 14:
						((RoleLoginGloryMemoryInfoMsg)(this)).GloryMemorySaveState = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						if (num2 != (uint)8)
						{
							num = 2;
							continue;
						}
						goto IL_0225;
					case 9:
						if (num2 != (uint)18)
						{
							num = 13;
							continue;
						}
						goto IL_0093;
					case 10:
						((RepeatedField<int>)(badgeRedIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeRedIds_codec));
						break;
					case 0:
						if (num2 == (uint)16)
						{
							goto IL_0093;
						}
						goto IL_0230;
					default:
						num = ((num2 > (uint)16) ? 6 : 4);
						continue;
					case 8:
						{
							((RepeatedField<int>)(tmpTeamRedIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_tmpTeamRedIds_codec));
							break;
						}
						IL_013b:
						num = 1;
						continue;
						IL_0093:
						num = 10;
						continue;
						IL_0230:
						num = 12;
						continue;
						IL_0225:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
