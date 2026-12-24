namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardEquipReq : IMessage<ZoneAssistCardEquipReq>, IMessage, IEquatable<ZoneAssistCardEquipReq>, IDeepCloneable<ZoneAssistCardEquipReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardEquipReq> _parser = new MessageParser<ZoneAssistCardEquipReq>(() => new ZoneAssistCardEquipReq());

		private UnknownFieldSet _unknownFields;

		public const int AssistIdFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_assistId_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> assistId_ = new RepeatedField<int>();

		public const int EquipTypeFieldNumber = 2;

		private int equipType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardEquipReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardEquipReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistId => assistId_;

		[DebuggerNonUserCode]
		public int EquipType
		{
			get
			{
				return equipType_;
			}
			set
			{
				equipType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardEquipReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardEquipReq(ZoneAssistCardEquipReq other)
			: this()
		{
			assistId_ = ((RepeatedField<int>)(other.assistId_)).Clone();
			equipType_ = other.equipType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardEquipReq Clone()
		{
			return new ZoneAssistCardEquipReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardEquipReq)(this)).Equals((ZoneAssistCardEquipReq)(other as ZoneAssistCardEquipReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardEquipReq other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneAssistCardEquipReq)(this)).EquipType != ((ZoneAssistCardEquipReq)(other)).EquipType) ? 3 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(assistId_)).Equals((RepeatedField<int>)(other.assistId_))) ? 6 : 2);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= assistId_.GetHashCode();
					if (((ZoneAssistCardEquipReq)(this)).EquipType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						num2 ^= ((ZoneAssistCardEquipReq)(this)).EquipType.GetHashCode();
						goto IL_0065;
					}
					IL_0065:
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
						goto __obf_state_469_default;
			__obf_state_469_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_469_default:
				((RepeatedField<int>)(assistId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistId_codec));
				if (((ZoneAssistCardEquipReq)(this)).EquipType != 0)
				{
					goto __obf_state_469_1;
				}
				goto IL_0059;
			__obf_state_469_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardEquipReq)(this)).EquipType));
				goto IL_0059;
			__obf_state_469_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_469_3;
					}
					return;
				}
			IL_0059:
				goto __obf_state_469_0;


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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(assistId_)).CalculateSize((FieldCodec<int>)(_repeated_assistId_codec));
					if (((ZoneAssistCardEquipReq)(this)).EquipType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009b;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardEquipReq)(this)).EquipType))));
					goto IL_009b;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_009b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardEquipReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_470_default;
			__obf_state_470_1:
				((ZoneAssistCardEquipReq)(this)).EquipType = (((ZoneAssistCardEquipReq)(other)).EquipType);
				goto IL_003d;
			__obf_state_470_default:
				((RepeatedField<int>)(assistId_)).Add((IEnumerable<int>)(other.assistId_));
				if (((ZoneAssistCardEquipReq)(other)).EquipType != 0)
				{
					goto __obf_state_470_1;
				}
				goto IL_003d;
			__obf_state_470_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_470_0;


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
						((RepeatedField<int>)(assistId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistId_codec));
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						if (num2 != (uint)8)
						{
							num = 5;
							continue;
						}
						goto IL_00c2;
					case 5:
						if (num2 != (uint)(10))
						{
							num = 3;
							continue;
						}
						goto IL_00c2;
					case 3:
						num = ((num2 != (uint)16) ? 6 : 4);
						continue;
					case 4:
						{
							((ZoneAssistCardEquipReq)(this)).EquipType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00c2:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
