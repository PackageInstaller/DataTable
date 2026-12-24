namespace Cfg.Coach
{
	public sealed class SupplyDeliveryLimitIncrease : IMessage<SupplyDeliveryLimitIncrease>, IMessage, IEquatable<SupplyDeliveryLimitIncrease>, IDeepCloneable<SupplyDeliveryLimitIncrease>, IBufferMessage
	{
		private static readonly MessageParser<SupplyDeliveryLimitIncrease> _parser = new MessageParser<SupplyDeliveryLimitIncrease>(() => new SupplyDeliveryLimitIncrease());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<SupplyDeliveryLimitIncrease> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.SupplyDeliveryLimitIncrease.Descriptor;

		[DebuggerNonUserCode]
		public int AddPoint
		{
			get
			{
				return addPoint_;
			}
			set
			{
				addPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public SupplyDeliveryLimitIncrease()
		{
		}

		[DebuggerNonUserCode]
		public SupplyDeliveryLimitIncrease(SupplyDeliveryLimitIncrease other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SupplyDeliveryLimitIncrease Clone()
		{
			return new SupplyDeliveryLimitIncrease(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).Equals((Cfg.Coach.SupplyDeliveryLimitIncrease)(other as SupplyDeliveryLimitIncrease));
		}

		[DebuggerNonUserCode]
		public bool Equals(SupplyDeliveryLimitIncrease other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint == ((Cfg.Coach.SupplyDeliveryLimitIncrease)(other)).AddPoint) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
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
				default:
					num2 = 1;
					if (((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint.GetHashCode()));
					goto IL_0051;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0051:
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
						goto __obf_state_1346_default;
			__obf_state_1346_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint));
				goto IL_001e;
			__obf_state_1346_default:
				if (((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint != 0)
				{
					goto __obf_state_1346_2;
				}
				goto IL_001e;
			__obf_state_1346_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1346_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1346_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1346_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint))));
					goto IL_001e;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint != 0)
						{
							num = 2;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SupplyDeliveryLimitIncrease other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1347_default;
			__obf_state_1347_default:
				if (((Cfg.Coach.SupplyDeliveryLimitIncrease)(other)).AddPoint != 0)
				{
					goto __obf_state_1347_0;
				}
				goto IL_0024;
			__obf_state_1347_0:
				((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint = (((Cfg.Coach.SupplyDeliveryLimitIncrease)(other)).AddPoint);
				goto IL_0024;
			__obf_state_1347_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1347_2;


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
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((Cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
