namespace Cfg.Coach
{
	public sealed class ProtocolCardExpGainBoost : IMessage<ProtocolCardExpGainBoost>, IMessage, IEquatable<ProtocolCardExpGainBoost>, IDeepCloneable<ProtocolCardExpGainBoost>, IBufferMessage
	{
		private static readonly MessageParser<ProtocolCardExpGainBoost> _parser = new MessageParser<ProtocolCardExpGainBoost>(() => new ProtocolCardExpGainBoost());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<ProtocolCardExpGainBoost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.ProtocolCardExpGainBoost.Descriptor;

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
		public ProtocolCardExpGainBoost()
		{
		}

		[DebuggerNonUserCode]
		public ProtocolCardExpGainBoost(ProtocolCardExpGainBoost other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ProtocolCardExpGainBoost Clone()
		{
			return new ProtocolCardExpGainBoost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.ProtocolCardExpGainBoost)(this)).Equals((Cfg.Coach.ProtocolCardExpGainBoost)(other as ProtocolCardExpGainBoost));
		}

		[DebuggerNonUserCode]
		public bool Equals(ProtocolCardExpGainBoost other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint != ((Cfg.Coach.ProtocolCardExpGainBoost)(other)).AddPoint) ? 0 : 4);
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 3:
					{
						num2 ^= ((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint.GetHashCode();
						goto IL_006c;
					}
					IL_006c:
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
						goto __obf_state_1356_default;
			__obf_state_1356_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1356_1;
				}
				return;
			__obf_state_1356_default:
				if (((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint != 0)
				{
					goto __obf_state_1356_3;
				}
				goto IL_0028;
			__obf_state_1356_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1356_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_1356_0;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint));
					goto IL_00a5;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00a5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ProtocolCardExpGainBoost other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1357_default;
			__obf_state_1357_default:
				if (((Cfg.Coach.ProtocolCardExpGainBoost)(other)).AddPoint != 0)
				{
					goto __obf_state_1357_1;
				}
				goto IL_001c;
			__obf_state_1357_1:
				((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint = (((Cfg.Coach.ProtocolCardExpGainBoost)(other)).AddPoint);
				goto IL_001c;
			__obf_state_1357_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1357_2;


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
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
