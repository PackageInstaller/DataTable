namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUnlokcEnergyCostReq : IMessage<ZoneAssistCardUnlokcEnergyCostReq>, IMessage, IEquatable<ZoneAssistCardUnlokcEnergyCostReq>, IDeepCloneable<ZoneAssistCardUnlokcEnergyCostReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUnlokcEnergyCostReq> _parser = new MessageParser<ZoneAssistCardUnlokcEnergyCostReq>(() => new ZoneAssistCardUnlokcEnergyCostReq());

		private UnknownFieldSet _unknownFields;

		public const int TargetEnergyCountFieldNumber = 1;

		private int targetEnergyCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUnlokcEnergyCostReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUnlokcEnergyCostReq.Descriptor;

		[DebuggerNonUserCode]
		public int TargetEnergyCount
		{
			get
			{
				return targetEnergyCount_;
			}
			set
			{
				targetEnergyCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostReq(ZoneAssistCardUnlokcEnergyCostReq other)
			: this()
		{
			targetEnergyCount_ = other.targetEnergyCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostReq Clone()
		{
			return new ZoneAssistCardUnlokcEnergyCostReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUnlokcEnergyCostReq)(this)).Equals((ZoneAssistCardUnlokcEnergyCostReq)(other as ZoneAssistCardUnlokcEnergyCostReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUnlokcEnergyCostReq other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 2 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount == ((ZoneAssistCardUnlokcEnergyCostReq)(other)).TargetEnergyCount) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 2:
					{
						num2 ^= ((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount.GetHashCode();
						goto IL_0040;
					}
					IL_0040:
					num = 0;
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
						goto __obf_state_477_default;
			__obf_state_477_2:
				if (_unknownFields != null)
				{
					goto __obf_state_477_1;
				}
				return;
			__obf_state_477_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_477_default:
				if (((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount != 0)
				{
					goto __obf_state_477_0;
				}
				goto IL_0043;
			__obf_state_477_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount));
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_477_2;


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
				default:
					num2 = 0;
					if (((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount))));
					goto IL_0096;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0096:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUnlokcEnergyCostReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_478_default;
			__obf_state_478_0:
				((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount = (((ZoneAssistCardUnlokcEnergyCostReq)(other)).TargetEnergyCount);
				goto IL_001c;
			__obf_state_478_default:
				if (((ZoneAssistCardUnlokcEnergyCostReq)(other)).TargetEnergyCount != 0)
				{
					goto __obf_state_478_0;
				}
				goto IL_001c;
			__obf_state_478_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_478_1;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((ZoneAssistCardUnlokcEnergyCostReq)(this)).TargetEnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
