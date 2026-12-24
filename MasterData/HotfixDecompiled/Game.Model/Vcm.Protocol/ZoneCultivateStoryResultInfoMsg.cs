namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryResultInfoMsg : IMessage<ZoneCultivateStoryResultInfoMsg>, IMessage, IEquatable<ZoneCultivateStoryResultInfoMsg>, IDeepCloneable<ZoneCultivateStoryResultInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryResultInfoMsg> _parser = new MessageParser<ZoneCultivateStoryResultInfoMsg>(() => new ZoneCultivateStoryResultInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int LogicIdFieldNumber = 2;

		private int logicId_;

		public const int InstanceIdFieldNumber = 3;

		private int instanceId_;

		public const int EndTypeFieldNumber = 4;

		private int endType_;

		public const int DiaryIdFieldNumber = 5;

		private int diaryId_;

		public const int StoryCmdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_storyCmdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> storyCmdList_ = new RepeatedField<int>();

		public const int SelectChoicesListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_selectChoicesList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> selectChoicesList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryResultInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[99];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryResultInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicId
		{
			get
			{
				return logicId_;
			}
			set
			{
				logicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndType
		{
			get
			{
				return endType_;
			}
			set
			{
				endType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DiaryId
		{
			get
			{
				return diaryId_;
			}
			set
			{
				diaryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> StoryCmdList => storyCmdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> SelectChoicesList => selectChoicesList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryResultInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryResultInfoMsg(ZoneCultivateStoryResultInfoMsg other)
			: this()
		{
			storyId_ = other.storyId_;
			logicId_ = other.logicId_;
			instanceId_ = other.instanceId_;
			endType_ = other.endType_;
			diaryId_ = other.diaryId_;
			storyCmdList_ = ((RepeatedField<int>)(other.storyCmdList_)).Clone();
			selectChoicesList_ = ((RepeatedField<int>)(other.selectChoicesList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryResultInfoMsg Clone()
		{
			return new ZoneCultivateStoryResultInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryResultInfoMsg)(this)).Equals((ZoneCultivateStoryResultInfoMsg)(other as ZoneCultivateStoryResultInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryResultInfoMsg other)
		{
			int num = ((other != null) ? 10 : 7);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other == this) ? 13 : 0);
					break;
				case 6:
					num = ((((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId != ((ZoneCultivateStoryResultInfoMsg)(other)).InstanceId) ? 5 : 12);
					break;
				case 3:
					num = ((!((RepeatedField<int>)(storyCmdList_)).Equals((RepeatedField<int>)(other.storyCmdList_))) ? 1 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (((RepeatedField<int>)(selectChoicesList_)).Equals((RepeatedField<int>)(other.selectChoicesList_)) ? 17 : 14);
					break;
				case 16:
					num = ((((ZoneCultivateStoryResultInfoMsg)(this)).LogicId != ((ZoneCultivateStoryResultInfoMsg)(other)).LogicId) ? 15 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId != ((ZoneCultivateStoryResultInfoMsg)(other)).DiaryId) ? 11 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					num = ((((ZoneCultivateStoryResultInfoMsg)(this)).EndType != ((ZoneCultivateStoryResultInfoMsg)(other)).EndType) ? 9 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateStoryResultInfoMsg)(this)).StoryId != ((ZoneCultivateStoryResultInfoMsg)(other)).StoryId) ? 2 : 16);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId.GetHashCode();
					goto IL_00c2;
				case 11:
					num2 ^= ((ZoneCultivateStoryResultInfoMsg)(this)).LogicId.GetHashCode();
					goto IL_0106;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00c2;
				case 10:
					num2 ^= ((ZoneCultivateStoryResultInfoMsg)(this)).EndType.GetHashCode();
					goto IL_0123;
				case 4:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00cd;
				case 2:
					num2 ^= storyCmdList_.GetHashCode();
					num2 ^= selectChoicesList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).LogicId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0106;
				case 3:
					num2 ^= ((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId.GetHashCode();
					goto IL_00cd;
				case 0:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).EndType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0123;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateStoryResultInfoMsg)(this)).StoryId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a5;
				case 8:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateStoryResultInfoMsg)(this)).StoryId.GetHashCode()));
						goto IL_00a5;
					}
					IL_00c2:
					num = 0;
					continue;
					IL_00a5:
					num = 7;
					continue;
					IL_0106:
					num = 5;
					continue;
					IL_00cd:
					num = 2;
					continue;
					IL_0123:
					num = 4;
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
						goto __obf_state_754_default;
			__obf_state_754_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryResultInfoMsg)(this)).LogicId));
				goto IL_0218;
			__obf_state_754_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryResultInfoMsg)(this)).StoryId));
				goto IL_0185;
			__obf_state_754_5:
				if (((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_754_3;
				}
				goto IL_01cb;
			__obf_state_754_8:
				if (((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId != 0)
				{
					goto __obf_state_754_9;
				}
				goto IL_01b1;
			__obf_state_754_1:
				((RepeatedField<int>)(storyCmdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_storyCmdList_codec));
				((RepeatedField<int>)(selectChoicesList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_selectChoicesList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_754_0;
				}
				return;
			__obf_state_754_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryResultInfoMsg)(this)).EndType));
				goto IL_01d6;
			__obf_state_754_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId));
				goto IL_01b1;
			__obf_state_754_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_754_2:
				if (((ZoneCultivateStoryResultInfoMsg)(this)).EndType != 0)
				{
					goto __obf_state_754_11;
				}
				goto IL_01d6;
			__obf_state_754_7:
				if (((ZoneCultivateStoryResultInfoMsg)(this)).LogicId != 0)
				{
					goto __obf_state_754_6;
				}
				goto IL_0218;
			__obf_state_754_default:
				if (((ZoneCultivateStoryResultInfoMsg)(this)).StoryId != 0)
				{
					goto __obf_state_754_4;
				}
				goto IL_0185;
			__obf_state_754_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId));
					goto IL_01cb;
				}
			IL_0218:
				goto __obf_state_754_5;
			IL_01cb:
				goto __obf_state_754_2;
			IL_01d6:
				goto __obf_state_754_8;
			IL_0185:
				goto __obf_state_754_7;
			IL_01b1:
				goto __obf_state_754_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0094;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryResultInfoMsg)(this)).EndType));
					goto IL_005b;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId));
					goto IL_0041;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId));
					goto IL_0094;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryResultInfoMsg)(this)).LogicId))));
					goto IL_015a;
				case 7:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).EndType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_005b;
				default:
					num2 = 0;
					if (((ZoneCultivateStoryResultInfoMsg)(this)).StoryId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0165;
				case 5:
					num2 += ((RepeatedField<int>)(storyCmdList_)).CalculateSize((FieldCodec<int>)(_repeated_storyCmdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(selectChoicesList_)).CalculateSize((FieldCodec<int>)(_repeated_selectChoicesList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateStoryResultInfoMsg)(this)).StoryId));
					goto IL_0165;
				case 8:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).LogicId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_015a;
				case 6:
					if (((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0041:
					num = 7;
					continue;
					IL_005b:
					num = 2;
					continue;
					IL_0165:
					num = 8;
					continue;
					IL_0094:
					num = 5;
					continue;
					IL_015a:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryResultInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_755_default;
			__obf_state_755_2:
				((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId = (((ZoneCultivateStoryResultInfoMsg)(other)).InstanceId);
				goto IL_00b5;
			__obf_state_755_1:
				((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId = (((ZoneCultivateStoryResultInfoMsg)(other)).DiaryId);
				goto IL_010b;
			__obf_state_755_3:
				if (((ZoneCultivateStoryResultInfoMsg)(other)).LogicId != 0)
				{
					goto __obf_state_755_8;
				}
				goto IL_012c;
			__obf_state_755_7:
				if (((ZoneCultivateStoryResultInfoMsg)(other)).DiaryId != 0)
				{
					goto __obf_state_755_1;
				}
				goto IL_010b;
			__obf_state_755_5:
				if (((ZoneCultivateStoryResultInfoMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_755_2;
				}
				goto IL_00b5;
			__obf_state_755_default:
				if (((ZoneCultivateStoryResultInfoMsg)(other)).StoryId != 0)
				{
					goto __obf_state_755_4;
				}
				goto IL_0121;
			__obf_state_755_10:
				if (((ZoneCultivateStoryResultInfoMsg)(other)).EndType != 0)
				{
					goto __obf_state_755_9;
				}
				goto IL_00aa;
			__obf_state_755_4:
				((ZoneCultivateStoryResultInfoMsg)(this)).StoryId = (((ZoneCultivateStoryResultInfoMsg)(other)).StoryId);
				goto IL_0121;
			__obf_state_755_9:
				((ZoneCultivateStoryResultInfoMsg)(this)).EndType = (((ZoneCultivateStoryResultInfoMsg)(other)).EndType);
				goto IL_00aa;
			__obf_state_755_8:
				((ZoneCultivateStoryResultInfoMsg)(this)).LogicId = (((ZoneCultivateStoryResultInfoMsg)(other)).LogicId);
				goto IL_012c;
			__obf_state_755_0:
				{
					((RepeatedField<int>)(storyCmdList_)).Add((IEnumerable<int>)(other.storyCmdList_));
					((RepeatedField<int>)(selectChoicesList_)).Add((IEnumerable<int>)(other.selectChoicesList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012c:
				goto __obf_state_755_5;
			IL_00aa:
				goto __obf_state_755_7;
			IL_0121:
				goto __obf_state_755_3;
			IL_010b:
				goto __obf_state_755_0;
			IL_00b5:
				goto __obf_state_755_10;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 9:
						((RepeatedField<int>)(selectChoicesList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_selectChoicesList_codec));
						break;
					case 3:
						((ZoneCultivateStoryResultInfoMsg)(this)).EndType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 > (uint)(88)) ? 18 : 4);
						continue;
					case 13:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 17);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						if (num2 != (uint)16)
						{
							goto IL_0128;
						}
						num = 20;
						continue;
					default:
						num = ((num2 > (uint)32) ? 11 : 5);
						continue;
					case 8:
						((ZoneCultivateStoryResultInfoMsg)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 2 : 1);
						continue;
					case 0:
						if (num2 == (uint)98)
						{
							goto IL_00e3;
						}
						goto IL_0128;
					case 5:
						num = ((num2 > (uint)16) ? 13 : 10);
						continue;
					case 12:
						((RepeatedField<int>)(storyCmdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_storyCmdList_codec));
						break;
					case 18:
						if (num2 != (uint)90)
						{
							num = 14;
							continue;
						}
						goto IL_026d;
					case 7:
						if (num2 == (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_0128;
					case 10:
						num = ((num2 == (uint)8) ? 8 : 16);
						continue;
					case 1:
						if (num2 != (uint)(88))
						{
							goto IL_0128;
						}
						goto IL_026d;
					case 2:
						((ZoneCultivateStoryResultInfoMsg)(this)).DiaryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((ZoneCultivateStoryResultInfoMsg)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 15;
							continue;
						}
						return;
					case 17:
						((ZoneCultivateStoryResultInfoMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							if (num2 != (uint)(537900291 ^ 0x200FB563))
							{
								num = 0;
								continue;
							}
							goto IL_00e3;
						}
						IL_026d:
						num = 12;
						continue;
						IL_0128:
						num = 6;
						continue;
						IL_00e3:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
