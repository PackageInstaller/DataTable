namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDateArrangeInfo : IMessage<ZoneCultivateDateArrangeInfo>, IMessage, IEquatable<ZoneCultivateDateArrangeInfo>, IDeepCloneable<ZoneCultivateDateArrangeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDateArrangeInfo> _parser = new MessageParser<ZoneCultivateDateArrangeInfo>(() => new ZoneCultivateDateArrangeInfo());

		private UnknownFieldSet _unknownFields;

		public const int DateIdFieldNumber = 1;

		private int dateId_;

		public const int DatePressureFieldNumber = 2;

		private int datePressure_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDateArrangeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDateArrangeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int DateId
		{
			get
			{
				return dateId_;
			}
			set
			{
				dateId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DatePressure
		{
			get
			{
				return datePressure_;
			}
			set
			{
				datePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDateArrangeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDateArrangeInfo(ZoneCultivateDateArrangeInfo other)
			: this()
		{
			dateId_ = other.dateId_;
			datePressure_ = other.datePressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDateArrangeInfo Clone()
		{
			return new ZoneCultivateDateArrangeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDateArrangeInfo)(this)).Equals((ZoneCultivateDateArrangeInfo)(other as ZoneCultivateDateArrangeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDateArrangeInfo other)
		{
			int num = ((other != null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneCultivateDateArrangeInfo)(this)).DateId == ((ZoneCultivateDateArrangeInfo)(other)).DateId) ? 7 : 3);
					break;
				case 6:
					num = ((other != this) ? 2 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((ZoneCultivateDateArrangeInfo)(this)).DatePressure == ((ZoneCultivateDateArrangeInfo)(other)).DatePressure) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDateArrangeInfo)(this)).DatePressure.GetHashCode()));
					goto IL_004f;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateDateArrangeInfo)(this)).DateId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d1;
				case 4:
					num2 ^= ((ZoneCultivateDateArrangeInfo)(this)).DateId.GetHashCode();
					goto IL_00d1;
				case 1:
					if (((ZoneCultivateDateArrangeInfo)(this)).DatePressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_004f:
					num = 5;
					continue;
					IL_00d1:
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
						goto __obf_state_626_default;
			__obf_state_626_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDateArrangeInfo)(this)).DateId));
				goto IL_00c6;
			__obf_state_626_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDateArrangeInfo)(this)).DatePressure));
				goto IL_008c;
			__obf_state_626_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_626_5:
				if (_unknownFields != null)
				{
					goto __obf_state_626_2;
				}
				return;
			__obf_state_626_1:
				if (((ZoneCultivateDateArrangeInfo)(this)).DatePressure != 0)
				{
					goto __obf_state_626_3;
				}
				goto IL_008c;
			__obf_state_626_default:
				{
					if (((ZoneCultivateDateArrangeInfo)(this)).DateId != 0)
					{
						goto __obf_state_626_4;
					}
					goto IL_00c6;
				}
			IL_008c:
				goto __obf_state_626_5;
			IL_00c6:
				goto __obf_state_626_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDateArrangeInfo)(this)).DateId));
					goto IL_0107;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateDateArrangeInfo)(this)).DatePressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0094;
				default:
					num2 = 0;
					if (((ZoneCultivateDateArrangeInfo)(this)).DateId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0107;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateDateArrangeInfo)(this)).DatePressure))));
						goto IL_0094;
					}
					IL_0107:
					num = 0;
					continue;
					IL_0094:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDateArrangeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_627_default;
			__obf_state_627_2:
				((ZoneCultivateDateArrangeInfo)(this)).DatePressure = (((ZoneCultivateDateArrangeInfo)(other)).DatePressure);
				goto IL_0071;
			__obf_state_627_4:
				((ZoneCultivateDateArrangeInfo)(this)).DateId = (((ZoneCultivateDateArrangeInfo)(other)).DateId);
				goto IL_0024;
			__obf_state_627_default:
				if (((ZoneCultivateDateArrangeInfo)(other)).DateId != 0)
				{
					goto __obf_state_627_4;
				}
				goto IL_0024;
			__obf_state_627_0:
				if (((ZoneCultivateDateArrangeInfo)(other)).DatePressure != 0)
				{
					goto __obf_state_627_2;
				}
				goto IL_0071;
			__obf_state_627_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_627_3;
			IL_0024:
				goto __obf_state_627_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)16) ? 1 : 3);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 2:
						((ZoneCultivateDateArrangeInfo)(this)).DateId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivateDateArrangeInfo)(this)).DatePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
