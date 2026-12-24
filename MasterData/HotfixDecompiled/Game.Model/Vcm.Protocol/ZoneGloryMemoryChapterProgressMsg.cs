namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryChapterProgressMsg : IMessage<ZoneGloryMemoryChapterProgressMsg>, IMessage, IEquatable<ZoneGloryMemoryChapterProgressMsg>, IDeepCloneable<ZoneGloryMemoryChapterProgressMsg>, IBufferMessage, IMsg
	{
		[DebuggerNonUserCode]
		public static class Types
		{
			public enum ChapterState
			{
				[OriginalName("CHAPTER_STATE_LOCKED")]
				Locked,
				[OriginalName("CHAPTER_STATE_CLAIMABLE")]
				Claimable,
				[OriginalName("CHAPTER_STATE_CLAIMED")]
				Claimed
			}
		}

		private static readonly MessageParser<ZoneGloryMemoryChapterProgressMsg> _parser = new MessageParser<ZoneGloryMemoryChapterProgressMsg>(() => new ZoneGloryMemoryChapterProgressMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChapterIdFieldNumber = 1;

		private int chapterId_;

		public const int StateFieldNumber = 2;

		private Types.ChapterState state_;

		public const int ConditionListFieldNumber = 11;

		private static readonly FieldCodec<ZoneGloryMemoryConditionProgressMsg> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneGloryMemoryConditionProgressMsg>)(ZoneGloryMemoryConditionProgressMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemoryConditionProgressMsg> conditionList_ = new RepeatedField<ZoneGloryMemoryConditionProgressMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryChapterProgressMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryChapterProgressMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ChapterId
		{
			get
			{
				return chapterId_;
			}
			set
			{
				chapterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Types.ChapterState State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemoryConditionProgressMsg> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterProgressMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterProgressMsg(ZoneGloryMemoryChapterProgressMsg other)
			: this()
		{
			chapterId_ = other.chapterId_;
			state_ = other.state_;
			conditionList_ = ((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(other.conditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterProgressMsg Clone()
		{
			return new ZoneGloryMemoryChapterProgressMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryChapterProgressMsg)(this)).Equals((ZoneGloryMemoryChapterProgressMsg)(other as ZoneGloryMemoryChapterProgressMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryChapterProgressMsg other)
		{
			int num = ((other == null) ? 9 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId == ((ZoneGloryMemoryChapterProgressMsg)(other)).ChapterId) ? 5 : 4);
					break;
				case 6:
					num = (((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(conditionList_)).Equals((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(other.conditionList_)) ? 8 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneGloryMemoryChapterProgressMsg)(this)).State == ((ZoneGloryMemoryChapterProgressMsg)(other)).State) ? 6 : 7);
					break;
				case 0:
					num = ((other == this) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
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
				case 4:
					num2 ^= ((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId.GetHashCode();
					goto IL_00db;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryChapterProgressMsg)(this)).State.GetHashCode()));
					goto IL_0068;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00db;
				case 1:
					num2 ^= conditionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((ZoneGloryMemoryChapterProgressMsg)(this)).State != Types.ChapterState.Locked)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0068:
					num = 1;
					continue;
					IL_00db:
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
						goto __obf_state_921_default;
			__obf_state_921_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((ZoneGloryMemoryChapterProgressMsg)(this)).State));
				goto IL_00e8;
			__obf_state_921_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_921_5:
				((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(conditionList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemoryConditionProgressMsg>)(_repeated_conditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_921_2;
				}
				return;
			__obf_state_921_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId));
				goto IL_00fe;
			__obf_state_921_1:
				if (((ZoneGloryMemoryChapterProgressMsg)(this)).State != Types.ChapterState.Locked)
				{
					goto __obf_state_921_3;
				}
				goto IL_00e8;
			__obf_state_921_default:
				{
					if (((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId != 0)
					{
						goto __obf_state_921_4;
					}
					goto IL_00fe;
				}
			IL_00fe:
				goto __obf_state_921_1;
			IL_00e8:
				goto __obf_state_921_5;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((ZoneGloryMemoryChapterProgressMsg)(this)).State))));
					goto IL_00bf;
				case 2:
					if (((ZoneGloryMemoryChapterProgressMsg)(this)).State != Types.ChapterState.Locked)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 5:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(conditionList_)).CalculateSize((FieldCodec<ZoneGloryMemoryConditionProgressMsg>)(_repeated_conditionList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_013d;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId));
					goto IL_013d;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00bf:
					num = 5;
					continue;
					IL_013d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryChapterProgressMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_922_default;
			__obf_state_922_1:
				((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId = (((ZoneGloryMemoryChapterProgressMsg)(other)).ChapterId);
				goto IL_0096;
			__obf_state_922_0:
				((ZoneGloryMemoryChapterProgressMsg)(this)).State = (ZoneGloryMemoryChapterProgressMsg.Types.ChapterState)((int)((ZoneGloryMemoryChapterProgressMsg)(other)).State);
				goto IL_0047;
			__obf_state_922_default:
				if (((ZoneGloryMemoryChapterProgressMsg)(other)).ChapterId != 0)
				{
					goto __obf_state_922_1;
				}
				goto IL_0096;
			__obf_state_922_4:
				if (((ZoneGloryMemoryChapterProgressMsg)(other)).State != Types.ChapterState.Locked)
				{
					goto __obf_state_922_0;
				}
				goto IL_0047;
			__obf_state_922_3:
				{
					((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(conditionList_)).Add((IEnumerable<ZoneGloryMemoryConditionProgressMsg>)(other.conditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_922_4;
			IL_0047:
				goto __obf_state_922_3;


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
					case 7:
						num = ((num2 != (uint)16) ? 6 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 7);
						continue;
					case 1:
						((ZoneGloryMemoryChapterProgressMsg)(this)).State = (ZoneGloryMemoryChapterProgressMsg.Types.ChapterState)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((RepeatedField<ZoneGloryMemoryConditionProgressMsg>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemoryConditionProgressMsg>)(_repeated_conditionList_codec));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneGloryMemoryChapterProgressMsg)(this)).ChapterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)90) ? 3 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
