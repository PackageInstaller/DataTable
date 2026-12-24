namespace Cfg.Coach
{
	public sealed class QuickChallengeTimeReduction : IMessage<QuickChallengeTimeReduction>, IMessage, IEquatable<QuickChallengeTimeReduction>, IDeepCloneable<QuickChallengeTimeReduction>, IBufferMessage
	{
		private static readonly MessageParser<QuickChallengeTimeReduction> _parser = new MessageParser<QuickChallengeTimeReduction>(() => new QuickChallengeTimeReduction());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<QuickChallengeTimeReduction> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.QuickChallengeTimeReduction.Descriptor;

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
		public QuickChallengeTimeReduction()
		{
		}

		[DebuggerNonUserCode]
		public QuickChallengeTimeReduction(QuickChallengeTimeReduction other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public QuickChallengeTimeReduction Clone()
		{
			return new QuickChallengeTimeReduction(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.QuickChallengeTimeReduction)(this)).Equals((Cfg.Coach.QuickChallengeTimeReduction)(other as QuickChallengeTimeReduction));
		}

		[DebuggerNonUserCode]
		public bool Equals(QuickChallengeTimeReduction other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint == ((Cfg.Coach.QuickChallengeTimeReduction)(other)).AddPoint) ? 4 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 ^= ((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint.GetHashCode();
					goto IL_003e;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint));
					break;
				default:
					if (((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint != 0)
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00aa;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint))))));
					goto IL_00aa;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00aa:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(QuickChallengeTimeReduction other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1360_default;
			__obf_state_1360_default:
				if (((Cfg.Coach.QuickChallengeTimeReduction)(other)).AddPoint != 0)
				{
					goto __obf_state_1360_0;
				}
				goto IL_0024;
			__obf_state_1360_0:
				((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint = (((Cfg.Coach.QuickChallengeTimeReduction)(other)).AddPoint);
				goto IL_0024;
			__obf_state_1360_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1360_1;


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
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
