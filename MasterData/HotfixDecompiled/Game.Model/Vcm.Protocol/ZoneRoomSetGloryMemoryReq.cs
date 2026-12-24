namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetGloryMemoryReq : IMessage<ZoneRoomSetGloryMemoryReq>, IMessage, IEquatable<ZoneRoomSetGloryMemoryReq>, IDeepCloneable<ZoneRoomSetGloryMemoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetGloryMemoryReq> _parser = new MessageParser<ZoneRoomSetGloryMemoryReq>(() => new ZoneRoomSetGloryMemoryReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int SlotIdFieldNumber = 2;

		private int slotId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetGloryMemoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetGloryMemoryReq.Descriptor;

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
		public ZoneRoomSetGloryMemoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetGloryMemoryReq(ZoneRoomSetGloryMemoryReq other)
			: this()
		{
			teamId_ = other.teamId_;
			slotId_ = other.slotId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetGloryMemoryReq Clone()
		{
			return new ZoneRoomSetGloryMemoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetGloryMemoryReq)(this)).Equals((ZoneRoomSetGloryMemoryReq)(other as ZoneRoomSetGloryMemoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetGloryMemoryReq other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneRoomSetGloryMemoryReq)(this)).TeamId == ((ZoneRoomSetGloryMemoryReq)(other)).TeamId) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneRoomSetGloryMemoryReq)(this)).SlotId != ((ZoneRoomSetGloryMemoryReq)(other)).SlotId) ? 7 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 1 : 6);
					break;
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
				case 4:
					if (((ZoneRoomSetGloryMemoryReq)(this)).SlotId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0058;
				case 1:
					num2 ^= ((ZoneRoomSetGloryMemoryReq)(this)).SlotId.GetHashCode();
					goto IL_0058;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneRoomSetGloryMemoryReq)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneRoomSetGloryMemoryReq)(this)).TeamId.GetHashCode()));
						goto IL_0026;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0058:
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
						goto __obf_state_1087_default;
			__obf_state_1087_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomSetGloryMemoryReq)(this)).SlotId));
				goto IL_0075;
			__obf_state_1087_default:
				if (((ZoneRoomSetGloryMemoryReq)(this)).TeamId != 0)
				{
					goto __obf_state_1087_3;
				}
				goto IL_0065;
			__obf_state_1087_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1087_2;
				}
				return;
			__obf_state_1087_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomSetGloryMemoryReq)(this)).TeamId));
				goto IL_0065;
			__obf_state_1087_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1087_5:
				{
					if (((ZoneRoomSetGloryMemoryReq)(this)).SlotId != 0)
					{
						goto __obf_state_1087_4;
					}
					goto IL_0075;
				}
			IL_0065:
				goto __obf_state_1087_5;
			IL_0075:
				goto __obf_state_1087_1;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneRoomSetGloryMemoryReq)(this)).TeamId));
					goto IL_010f;
				case 1:
					if (((ZoneRoomSetGloryMemoryReq)(this)).SlotId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_011a;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneRoomSetGloryMemoryReq)(this)).SlotId))))));
					goto IL_011a;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneRoomSetGloryMemoryReq)(this)).TeamId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_010f;
					}
					IL_010f:
					num = 1;
					continue;
					IL_011a:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetGloryMemoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1088_default;
			__obf_state_1088_0:
				if (((ZoneRoomSetGloryMemoryReq)(other)).SlotId != 0)
				{
					goto __obf_state_1088_2;
				}
				goto IL_0059;
			__obf_state_1088_2:
				((ZoneRoomSetGloryMemoryReq)(this)).SlotId = (((ZoneRoomSetGloryMemoryReq)(other)).SlotId);
				goto IL_0059;
			__obf_state_1088_default:
				if (((ZoneRoomSetGloryMemoryReq)(other)).TeamId != 0)
				{
					goto __obf_state_1088_1;
				}
				goto IL_0080;
			__obf_state_1088_1:
				((ZoneRoomSetGloryMemoryReq)(this)).TeamId = (((ZoneRoomSetGloryMemoryReq)(other)).TeamId);
				goto IL_0080;
			__obf_state_1088_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1088_4;
			IL_0080:
				goto __obf_state_1088_0;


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
					case 1:
						((ZoneRoomSetGloryMemoryReq)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((ZoneRoomSetGloryMemoryReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
