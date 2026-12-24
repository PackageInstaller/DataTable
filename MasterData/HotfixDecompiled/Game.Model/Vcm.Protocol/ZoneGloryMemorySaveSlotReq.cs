namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySaveSlotReq : IMessage<ZoneGloryMemorySaveSlotReq>, IMessage, IEquatable<ZoneGloryMemorySaveSlotReq>, IDeepCloneable<ZoneGloryMemorySaveSlotReq>, IBufferMessage, IMsg
	{
		[DebuggerNonUserCode]
		public static class Types
		{
			public enum Action
			{
				[OriginalName("ACTION_NONE")]
				None,
				[OriginalName("ACTION_CONFIRM")]
				Confirm,
				[OriginalName("ACTION_DISCARD")]
				Discard
			}
		}

		private static readonly MessageParser<ZoneGloryMemorySaveSlotReq> _parser = new MessageParser<ZoneGloryMemorySaveSlotReq>(() => new ZoneGloryMemorySaveSlotReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int ActionFieldNumber = 2;

		private Types.Action action_;

		public const int ReplaceSlotShowPositionFieldNumber = 3;

		private int replaceSlotShowPosition_;

		public const int SlotByShowPositionFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_slotByShowPosition_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> slotByShowPosition_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySaveSlotReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySaveSlotReq.Descriptor;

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
		public Types.Action Action
		{
			get
			{
				return action_;
			}
			set
			{
				action_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReplaceSlotShowPosition
		{
			get
			{
				return replaceSlotShowPosition_;
			}
			set
			{
				replaceSlotShowPosition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SlotByShowPosition => slotByShowPosition_;

		[DebuggerNonUserCode]
		public ZoneGloryMemorySaveSlotReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySaveSlotReq(ZoneGloryMemorySaveSlotReq other)
			: this()
		{
			teamId_ = other.teamId_;
			action_ = other.action_;
			replaceSlotShowPosition_ = other.replaceSlotShowPosition_;
			slotByShowPosition_ = ((RepeatedField<int>)(other.slotByShowPosition_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySaveSlotReq Clone()
		{
			return new ZoneGloryMemorySaveSlotReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySaveSlotReq)(this)).Equals((ZoneGloryMemorySaveSlotReq)(other as ZoneGloryMemorySaveSlotReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySaveSlotReq other)
		{
			int num = ((other != null) ? 10 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneGloryMemorySaveSlotReq)(this)).TeamId == ((ZoneGloryMemorySaveSlotReq)(other)).TeamId) ? 11 : 7);
					break;
				case 11:
					num = ((((ZoneGloryMemorySaveSlotReq)(this)).Action == ((ZoneGloryMemorySaveSlotReq)(other)).Action) ? 3 : 8);
					break;
				case 4:
					num = ((!((RepeatedField<int>)(slotByShowPosition_)).Equals((RepeatedField<int>)(other.slotByShowPosition_))) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition != ((ZoneGloryMemorySaveSlotReq)(other)).ReplaceSlotShowPosition) ? 0 : 4);
					break;
				case 10:
					num = ((other == this) ? 2 : 9);
					break;
				case 1:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySaveSlotReq)(this)).Action.GetHashCode()));
					goto IL_0085;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0140;
				case 0:
					if (((ZoneGloryMemorySaveSlotReq)(this)).Action != Types.Action.None)
					{
						num = 4;
						continue;
					}
					goto IL_0085;
				case 7:
					num2 ^= ((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition.GetHashCode();
					goto IL_0140;
				default:
					num2 = 1;
					if (((ZoneGloryMemorySaveSlotReq)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c8;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySaveSlotReq)(this)).TeamId.GetHashCode()));
					goto IL_00c8;
				case 2:
					{
						num2 ^= slotByShowPosition_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0140:
					num = 2;
					continue;
					IL_00c8:
					num = 0;
					continue;
					IL_0085:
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
						goto __obf_state_929_default;
			__obf_state_929_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySaveSlotReq)(this)).TeamId));
				goto IL_0169;
			__obf_state_929_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition));
				goto IL_00ff;
			__obf_state_929_5:
				if (((ZoneGloryMemorySaveSlotReq)(this)).Action != Types.Action.None)
				{
					goto __obf_state_929_1;
				}
				goto IL_015e;
			__obf_state_929_0:
				((RepeatedField<int>)(slotByShowPosition_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_slotByShowPosition_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_929_4;
				}
				return;
			__obf_state_929_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_929_2:
				if (((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition != 0)
				{
					goto __obf_state_929_7;
				}
				goto IL_00ff;
			__obf_state_929_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((ZoneGloryMemorySaveSlotReq)(this)).Action));
				goto IL_015e;
			__obf_state_929_default:
				{
					if (((ZoneGloryMemorySaveSlotReq)(this)).TeamId != 0)
					{
						goto __obf_state_929_3;
					}
					goto IL_0169;
				}
			IL_00ff:
				goto __obf_state_929_0;
			IL_0169:
				goto __obf_state_929_5;
			IL_015e:
				goto __obf_state_929_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((RepeatedField<int>)(slotByShowPosition_)).CalculateSize((FieldCodec<int>)(_repeated_slotByShowPosition_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemorySaveSlotReq)(this)).TeamId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00c9;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition));
					goto IL_0056;
				case 6:
					if (((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((ZoneGloryMemorySaveSlotReq)(this)).Action));
					goto IL_0066;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySaveSlotReq)(this)).TeamId));
					goto IL_00c9;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (((ZoneGloryMemorySaveSlotReq)(this)).Action != Types.Action.None)
						{
							num = 1;
							continue;
						}
						goto IL_0066;
					}
					IL_0066:
					num = 6;
					continue;
					IL_00c9:
					num = 2;
					continue;
					IL_0056:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySaveSlotReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_930_default;
			__obf_state_930_3:
				if (((ZoneGloryMemorySaveSlotReq)(other)).ReplaceSlotShowPosition != 0)
				{
					goto __obf_state_930_1;
				}
				goto IL_0079;
			__obf_state_930_0:
				((ZoneGloryMemorySaveSlotReq)(this)).Action = (ZoneGloryMemorySaveSlotReq.Types.Action)((int)((ZoneGloryMemorySaveSlotReq)(other)).Action);
				goto IL_00ca;
			__obf_state_930_1:
				((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition = (((ZoneGloryMemorySaveSlotReq)(other)).ReplaceSlotShowPosition);
				goto IL_0079;
			__obf_state_930_default:
				if (((ZoneGloryMemorySaveSlotReq)(other)).TeamId != 0)
				{
					goto __obf_state_930_6;
				}
				goto IL_00a7;
			__obf_state_930_2:
				if (((ZoneGloryMemorySaveSlotReq)(other)).Action != Types.Action.None)
				{
					goto __obf_state_930_0;
				}
				goto IL_00ca;
			__obf_state_930_6:
				((ZoneGloryMemorySaveSlotReq)(this)).TeamId = (((ZoneGloryMemorySaveSlotReq)(other)).TeamId);
				goto IL_00a7;
			__obf_state_930_5:
				{
					((RepeatedField<int>)(slotByShowPosition_)).Add((IEnumerable<int>)(other.slotByShowPosition_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_930_5;
			IL_00a7:
				goto __obf_state_930_2;
			IL_00ca:
				goto __obf_state_930_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)16) ? 1 : 7);
						continue;
					case 6:
						((RepeatedField<int>)(slotByShowPosition_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_slotByShowPosition_codec));
						break;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_00b4;
						}
						num = 10;
						continue;
					case 10:
						((ZoneGloryMemorySaveSlotReq)(this)).Action = (ZoneGloryMemorySaveSlotReq.Types.Action)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if (num2 == (uint)90)
						{
							goto IL_005f;
						}
						goto IL_00b4;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 5:
						if (num2 != (uint)(88))
						{
							num = 3;
							continue;
						}
						goto IL_005f;
					case 4:
						((ZoneGloryMemorySaveSlotReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((ZoneGloryMemorySaveSlotReq)(this)).ReplaceSlotShowPosition = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 1:
						{
							num = ((num2 != (uint)(24)) ? 5 : 9);
							continue;
						}
						IL_005f:
						num = 6;
						continue;
						IL_00b4:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
