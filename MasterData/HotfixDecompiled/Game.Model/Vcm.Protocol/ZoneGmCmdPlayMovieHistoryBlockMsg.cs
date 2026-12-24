namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdPlayMovieHistoryBlockMsg : IMessage<ZoneGmCmdPlayMovieHistoryBlockMsg>, IMessage, IEquatable<ZoneGmCmdPlayMovieHistoryBlockMsg>, IDeepCloneable<ZoneGmCmdPlayMovieHistoryBlockMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdPlayMovieHistoryBlockMsg> _parser = new MessageParser<ZoneGmCmdPlayMovieHistoryBlockMsg>(() => new ZoneGmCmdPlayMovieHistoryBlockMsg());

		private UnknownFieldSet _unknownFields;

		public const int BlockIdFieldNumber = 1;

		private int blockId_;

		public const int StoryIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_storyIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> storyIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdPlayMovieHistoryBlockMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-846042475), (-2037088262))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdPlayMovieHistoryBlockMsg.Descriptor;

		[DebuggerNonUserCode]
		public int BlockId
		{
			get
			{
				return blockId_;
			}
			set
			{
				blockId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> StoryIdList => storyIdList_;

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieHistoryBlockMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieHistoryBlockMsg(ZoneGmCmdPlayMovieHistoryBlockMsg other)
			: this()
		{
			blockId_ = other.blockId_;
			storyIdList_ = ((RepeatedField<int>)(other.storyIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieHistoryBlockMsg Clone()
		{
			return new ZoneGmCmdPlayMovieHistoryBlockMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).Equals((ZoneGmCmdPlayMovieHistoryBlockMsg)(other as ZoneGmCmdPlayMovieHistoryBlockMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdPlayMovieHistoryBlockMsg other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 7 : 5);
					break;
				case 5:
					num = ((((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId != ((ZoneGmCmdPlayMovieHistoryBlockMsg)(other)).BlockId) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 2:
					num = (((RepeatedField<int>)(storyIdList_)).Equals((RepeatedField<int>)(other.storyIdList_)) ? 3 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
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
					if (((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 ^= ((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId.GetHashCode();
					goto IL_0051;
				case 1:
					num2 = ExprUtility.Xor((num2), (storyIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0051:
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
						goto __obf_state_254_default;
			__obf_state_254_default:
				if (((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId != 0)
				{
					goto __obf_state_254_0;
				}
				goto IL_008d;
			__obf_state_254_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId));
				goto IL_008d;
			__obf_state_254_1:
				((RepeatedField<int>)(storyIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_storyIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_254_2;
				}
				return;
			__obf_state_254_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_254_1;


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
				case 2:
					num2 += ((RepeatedField<int>)(storyIdList_)).CalculateSize((FieldCodec<int>)(_repeated_storyIdList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId))));
						goto IL_0071;
					}
					IL_0071:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdPlayMovieHistoryBlockMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_255_default;
			__obf_state_255_default:
				if (((ZoneGmCmdPlayMovieHistoryBlockMsg)(other)).BlockId != 0)
				{
					goto __obf_state_255_1;
				}
				goto IL_0059;
			__obf_state_255_1:
				((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId = (((ZoneGmCmdPlayMovieHistoryBlockMsg)(other)).BlockId);
				goto IL_0059;
			__obf_state_255_2:
				{
					((RepeatedField<int>)(storyIdList_)).Add((IEnumerable<int>)(other.storyIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_255_2;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((ZoneGmCmdPlayMovieHistoryBlockMsg)(this)).BlockId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (num2 != (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_0094;
					case 0:
						if (num2 != (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_0094;
					case 6:
						((RepeatedField<int>)(storyIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_storyIdList_codec));
						break;
					default:
						{
							num = ((num2 != (uint)8) ? 3 : 5);
							continue;
						}
						IL_0094:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
