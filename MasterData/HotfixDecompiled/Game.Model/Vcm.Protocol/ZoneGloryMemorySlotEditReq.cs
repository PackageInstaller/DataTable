namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotEditReq : IMessage<ZoneGloryMemorySlotEditReq>, IMessage, IEquatable<ZoneGloryMemorySlotEditReq>, IDeepCloneable<ZoneGloryMemorySlotEditReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotEditReq> _parser = new MessageParser<ZoneGloryMemorySlotEditReq>(() => new ZoneGloryMemorySlotEditReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int SlotIdFieldNumber = 2;

		private int slotId_;

		public const int TagListFieldNumber = 11;

		private static readonly FieldCodec<string> _repeated_tagList_codec = FieldCodec.ForString(((uint)90));

		private readonly RepeatedField<string> tagList_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotEditReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1715253908), (1715253903))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotEditReq.Descriptor;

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
		public int SlotId
		{
			get
			{
				return slotId_;
			}
			set
			{
				slotId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<string> TagList => tagList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotEditReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotEditReq(ZoneGloryMemorySlotEditReq other)
			: this()
		{
			teamId_ = other.teamId_;
			slotId_ = other.slotId_;
			tagList_ = ((RepeatedField<string>)(other.tagList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotEditReq Clone()
		{
			return new ZoneGloryMemorySlotEditReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotEditReq)(this)).Equals((ZoneGloryMemorySlotEditReq)(other as ZoneGloryMemorySlotEditReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotEditReq other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((!((RepeatedField<string>)(tagList_)).Equals((RepeatedField<string>)(other.tagList_))) ? 9 : 5);
					break;
				case 8:
					num = ((((ZoneGloryMemorySlotEditReq)(this)).SlotId == ((ZoneGloryMemorySlotEditReq)(other)).SlotId) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneGloryMemorySlotEditReq)(this)).TeamId == ((ZoneGloryMemorySlotEditReq)(other)).TeamId) ? 8 : 7);
					break;
				case 3:
					num = ((other == this) ? 1 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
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
				case 1:
					num2 ^= ((ZoneGloryMemorySlotEditReq)(this)).SlotId.GetHashCode();
					goto IL_0081;
				case 5:
					num2 ^= ((ZoneGloryMemorySlotEditReq)(this)).TeamId.GetHashCode();
					goto IL_0029;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= tagList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((ZoneGloryMemorySlotEditReq)(this)).SlotId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				default:
					{
						num2 = 1;
						if (((ZoneGloryMemorySlotEditReq)(this)).TeamId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					num = 0;
					continue;
					IL_0081:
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
						goto __obf_state_935_default;
			__obf_state_935_1:
				if (((ZoneGloryMemorySlotEditReq)(this)).SlotId != 0)
				{
					goto __obf_state_935_2;
				}
				goto IL_00a6;
			__obf_state_935_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotEditReq)(this)).SlotId));
				goto IL_00a6;
			__obf_state_935_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotEditReq)(this)).TeamId));
				goto IL_0090;
			__obf_state_935_default:
				if (((ZoneGloryMemorySlotEditReq)(this)).TeamId != 0)
				{
					goto __obf_state_935_0;
				}
				goto IL_0090;
			__obf_state_935_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_935_3:
				{
					((RepeatedField<string>)(tagList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_tagList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_935_5;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_935_3;
			IL_0090:
				goto __obf_state_935_1;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotEditReq)(this)).TeamId));
					goto IL_00c4;
				case 0:
					num2 += ((RepeatedField<string>)(tagList_)).CalculateSize((FieldCodec<string>)(_repeated_tagList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotEditReq)(this)).SlotId));
					goto IL_00cf;
				case 2:
					if (((ZoneGloryMemorySlotEditReq)(this)).SlotId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cf;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneGloryMemorySlotEditReq)(this)).TeamId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00c4;
					}
					IL_00c4:
					num = 2;
					continue;
					IL_00cf:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotEditReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_936_default;
			__obf_state_936_0:
				((ZoneGloryMemorySlotEditReq)(this)).SlotId = (((ZoneGloryMemorySlotEditReq)(other)).SlotId);
				goto IL_0024;
			__obf_state_936_1:
				if (((ZoneGloryMemorySlotEditReq)(other)).SlotId != 0)
				{
					goto __obf_state_936_0;
				}
				goto IL_0024;
			__obf_state_936_4:
				((ZoneGloryMemorySlotEditReq)(this)).TeamId = (((ZoneGloryMemorySlotEditReq)(other)).TeamId);
				goto IL_0071;
			__obf_state_936_default:
				if (((ZoneGloryMemorySlotEditReq)(other)).TeamId != 0)
				{
					goto __obf_state_936_4;
				}
				goto IL_0071;
			__obf_state_936_2:
				{
					((RepeatedField<string>)(tagList_)).Add((IEnumerable<string>)(other.tagList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_936_1;
			IL_0024:
				goto __obf_state_936_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneGloryMemorySlotEditReq)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneGloryMemorySlotEditReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 7);
						continue;
					case 6:
						((RepeatedField<string>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_tagList_codec));
						break;
					case 3:
						num = ((num2 != (uint)90) ? 2 : 6);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 3 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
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
