namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSchedulePreviewMsg : IMessage<ZoneCultivateSchedulePreviewMsg>, IMessage, IEquatable<ZoneCultivateSchedulePreviewMsg>, IDeepCloneable<ZoneCultivateSchedulePreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSchedulePreviewMsg> _parser = new MessageParser<ZoneCultivateSchedulePreviewMsg>(() => new ZoneCultivateSchedulePreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSchedulePreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[119];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSchedulePreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSchedulePreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSchedulePreviewMsg(ZoneCultivateSchedulePreviewMsg other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSchedulePreviewMsg Clone()
		{
			return new ZoneCultivateSchedulePreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSchedulePreviewMsg)(this)).Equals((ZoneCultivateSchedulePreviewMsg)(other as ZoneCultivateSchedulePreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSchedulePreviewMsg other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId == ((ZoneCultivateSchedulePreviewMsg)(other)).ScheduleId) ? 4 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 4:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId.GetHashCode()));
					goto IL_008f;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_008f;
					}
					IL_008f:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId));
					break;
				default:
					if (((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId != 0)
					{
						num = 3;
						continue;
					}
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009d;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId))));
						goto IL_009d;
					}
					IL_009d:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSchedulePreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_783_default;
			__obf_state_783_0:
				((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId = (((ZoneCultivateSchedulePreviewMsg)(other)).ScheduleId);
				goto IL_001c;
			__obf_state_783_default:
				if (((ZoneCultivateSchedulePreviewMsg)(other)).ScheduleId != 0)
				{
					goto __obf_state_783_0;
				}
				goto IL_001c;
			__obf_state_783_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_783_1;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateSchedulePreviewMsg)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
