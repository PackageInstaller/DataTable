namespace Cfg.Coach
{
	public sealed class PhysicalRecoverSpeed : IMessage<PhysicalRecoverSpeed>, IMessage, IEquatable<PhysicalRecoverSpeed>, IDeepCloneable<PhysicalRecoverSpeed>, IBufferMessage
	{
		private static readonly MessageParser<PhysicalRecoverSpeed> _parser = new MessageParser<PhysicalRecoverSpeed>(() => new PhysicalRecoverSpeed());

		private UnknownFieldSet _unknownFields;

		public const int SpeedParamFieldNumber = 1;

		private int speedParam_;

		[DebuggerNonUserCode]
		public static MessageParser<PhysicalRecoverSpeed> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.PhysicalRecoverSpeed.Descriptor;

		[DebuggerNonUserCode]
		public int SpeedParam
		{
			get
			{
				return speedParam_;
			}
			set
			{
				speedParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PhysicalRecoverSpeed()
		{
		}

		[DebuggerNonUserCode]
		public PhysicalRecoverSpeed(PhysicalRecoverSpeed other)
			: this()
		{
			speedParam_ = other.speedParam_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PhysicalRecoverSpeed Clone()
		{
			return new PhysicalRecoverSpeed(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.PhysicalRecoverSpeed)(this)).Equals((Cfg.Coach.PhysicalRecoverSpeed)(other as PhysicalRecoverSpeed));
		}

		[DebuggerNonUserCode]
		public bool Equals(PhysicalRecoverSpeed other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam != ((Cfg.Coach.PhysicalRecoverSpeed)(other)).SpeedParam) ? 3 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam.GetHashCode();
					goto IL_0030;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0030;
					}
					IL_0030:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam));
					break;
				default:
					if (((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam != 0)
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam));
					goto IL_003b;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_003b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PhysicalRecoverSpeed other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1343_default;
			__obf_state_1343_default:
				if (((Cfg.Coach.PhysicalRecoverSpeed)(other)).SpeedParam != 0)
				{
					goto __obf_state_1343_0;
				}
				goto IL_0059;
			__obf_state_1343_0:
				((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam = (((Cfg.Coach.PhysicalRecoverSpeed)(other)).SpeedParam);
				goto IL_0059;
			__obf_state_1343_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1343_2;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
