namespace Cfg.Coach
{
	public sealed class GloryMemoryTeamSlotLimitIncrease : IMessage<GloryMemoryTeamSlotLimitIncrease>, IMessage, IEquatable<GloryMemoryTeamSlotLimitIncrease>, IDeepCloneable<GloryMemoryTeamSlotLimitIncrease>, IBufferMessage
	{
		private static readonly MessageParser<GloryMemoryTeamSlotLimitIncrease> _parser = new MessageParser<GloryMemoryTeamSlotLimitIncrease>(() => new GloryMemoryTeamSlotLimitIncrease());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<GloryMemoryTeamSlotLimitIncrease> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.GloryMemoryTeamSlotLimitIncrease.Descriptor;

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
		public GloryMemoryTeamSlotLimitIncrease()
		{
		}

		[DebuggerNonUserCode]
		public GloryMemoryTeamSlotLimitIncrease(GloryMemoryTeamSlotLimitIncrease other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GloryMemoryTeamSlotLimitIncrease Clone()
		{
			return new GloryMemoryTeamSlotLimitIncrease(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).Equals((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(other as GloryMemoryTeamSlotLimitIncrease));
		}

		[DebuggerNonUserCode]
		public bool Equals(GloryMemoryTeamSlotLimitIncrease other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = ((((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint == ((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(other)).AddPoint) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint.GetHashCode();
					goto IL_004e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_004e:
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
						goto __obf_state_1350_default;
			__obf_state_1350_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1350_default:
				if (((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint != 0)
				{
					goto __obf_state_1350_0;
				}
				goto IL_0041;
			__obf_state_1350_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint));
				goto IL_0041;
			__obf_state_1350_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1350_1;
					}
					return;
				}
			IL_0041:
				goto __obf_state_1350_3;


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
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint))));
					goto IL_0072;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					}
					IL_0072:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GloryMemoryTeamSlotLimitIncrease other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1351_default;
			__obf_state_1351_1:
				((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint = (((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(other)).AddPoint);
				goto IL_001c;
			__obf_state_1351_default:
				if (((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(other)).AddPoint != 0)
				{
					goto __obf_state_1351_1;
				}
				goto IL_001c;
			__obf_state_1351_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1351_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
