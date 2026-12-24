namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRepairReq : IMessage<ZoneMemoryCardRepairReq>, IMessage, IEquatable<ZoneMemoryCardRepairReq>, IDeepCloneable<ZoneMemoryCardRepairReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRepairReq> _parser = new MessageParser<ZoneMemoryCardRepairReq>(() => new ZoneMemoryCardRepairReq());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int RepairCountFieldNumber = 2;

		private int repairCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRepairReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRepairReq.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RepairCount
		{
			get
			{
				return repairCount_;
			}
			set
			{
				repairCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairReq(ZoneMemoryCardRepairReq other)
			: this()
		{
			cardId_ = other.cardId_;
			repairCount_ = other.repairCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairReq Clone()
		{
			return new ZoneMemoryCardRepairReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRepairReq)(this)).Equals((ZoneMemoryCardRepairReq)(other as ZoneMemoryCardRepairReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRepairReq other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 6 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneMemoryCardRepairReq)(this)).RepairCount != ((ZoneMemoryCardRepairReq)(other)).RepairCount) ? 2 : 0);
					break;
				case 6:
					num = ((((ZoneMemoryCardRepairReq)(this)).CardId == ((ZoneMemoryCardRepairReq)(other)).CardId) ? 7 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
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
				case 5:
					num2 ^= ((ZoneMemoryCardRepairReq)(this)).RepairCount.GetHashCode();
					goto IL_005a;
				case 3:
					if (((ZoneMemoryCardRepairReq)(this)).RepairCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneMemoryCardRepairReq)(this)).CardId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006a;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardRepairReq)(this)).CardId.GetHashCode()));
					goto IL_006a;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005a:
					num = 4;
					continue;
					IL_006a:
					num = 3;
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
						goto __obf_state_983_default;
			__obf_state_983_3:
				if (((ZoneMemoryCardRepairReq)(this)).RepairCount != 0)
				{
					goto __obf_state_983_2;
				}
				goto IL_0048;
			__obf_state_983_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardRepairReq)(this)).RepairCount));
				goto IL_0048;
			__obf_state_983_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_983_4:
				if (_unknownFields != null)
				{
					goto __obf_state_983_0;
				}
				return;
			__obf_state_983_default:
				if (((ZoneMemoryCardRepairReq)(this)).CardId != 0)
				{
					goto __obf_state_983_5;
				}
				goto IL_0040;
			__obf_state_983_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardRepairReq)(this)).CardId));
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_983_3;
			IL_0048:
				goto __obf_state_983_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneMemoryCardRepairReq)(this)).CardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004e;
				case 3:
					if (((ZoneMemoryCardRepairReq)(this)).RepairCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardRepairReq)(this)).CardId));
					goto IL_004e;
				case 5:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardRepairReq)(this)).RepairCount))));
						goto IL_0093;
					}
					IL_004e:
					num = 3;
					continue;
					IL_0093:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRepairReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_984_default;
			__obf_state_984_3:
				((ZoneMemoryCardRepairReq)(this)).CardId = (((ZoneMemoryCardRepairReq)(other)).CardId);
				goto IL_0024;
			__obf_state_984_0:
				((ZoneMemoryCardRepairReq)(this)).RepairCount = (((ZoneMemoryCardRepairReq)(other)).RepairCount);
				goto IL_0051;
			__obf_state_984_default:
				if (((ZoneMemoryCardRepairReq)(other)).CardId != 0)
				{
					goto __obf_state_984_3;
				}
				goto IL_0024;
			__obf_state_984_2:
				if (((ZoneMemoryCardRepairReq)(other)).RepairCount != 0)
				{
					goto __obf_state_984_0;
				}
				goto IL_0051;
			__obf_state_984_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_984_2;
			IL_0051:
				goto __obf_state_984_4;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneMemoryCardRepairReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneMemoryCardRepairReq)(this)).RepairCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
