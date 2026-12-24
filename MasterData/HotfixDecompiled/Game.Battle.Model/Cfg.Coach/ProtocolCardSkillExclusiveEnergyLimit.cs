namespace Cfg.Coach
{
	public sealed class ProtocolCardSkillExclusiveEnergyLimit : IMessage<ProtocolCardSkillExclusiveEnergyLimit>, IMessage, IEquatable<ProtocolCardSkillExclusiveEnergyLimit>, IDeepCloneable<ProtocolCardSkillExclusiveEnergyLimit>, IBufferMessage
	{
		private static readonly MessageParser<ProtocolCardSkillExclusiveEnergyLimit> _parser = new MessageParser<ProtocolCardSkillExclusiveEnergyLimit>(() => new ProtocolCardSkillExclusiveEnergyLimit());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<ProtocolCardSkillExclusiveEnergyLimit> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit.Descriptor;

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
		public ProtocolCardSkillExclusiveEnergyLimit()
		{
		}

		[DebuggerNonUserCode]
		public ProtocolCardSkillExclusiveEnergyLimit(ProtocolCardSkillExclusiveEnergyLimit other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ProtocolCardSkillExclusiveEnergyLimit Clone()
		{
			return new ProtocolCardSkillExclusiveEnergyLimit(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).Equals((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(other as ProtocolCardSkillExclusiveEnergyLimit));
		}

		[DebuggerNonUserCode]
		public bool Equals(ProtocolCardSkillExclusiveEnergyLimit other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint == ((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(other)).AddPoint) ? 1 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 5 : 3);
					break;
				case 1:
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
				case 2:
					num2 ^= ((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_001e:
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
						goto __obf_state_1361_default;
			__obf_state_1361_default:
				if (((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint != 0)
				{
					goto __obf_state_1361_0;
				}
				goto IL_001e;
			__obf_state_1361_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1361_2;
				}
				return;
			__obf_state_1361_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint));
				goto IL_001e;
			__obf_state_1361_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1361_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint));
						goto IL_0026;
					}
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ProtocolCardSkillExclusiveEnergyLimit other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1362_default;
			__obf_state_1362_default:
				if (((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(other)).AddPoint != 0)
				{
					goto __obf_state_1362_2;
				}
				goto IL_0038;
			__obf_state_1362_2:
				((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint = (((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(other)).AddPoint);
				goto IL_0038;
			__obf_state_1362_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_1362_0;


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
						((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
