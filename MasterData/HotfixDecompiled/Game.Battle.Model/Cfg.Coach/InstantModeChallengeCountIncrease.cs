namespace Cfg.Coach
{
	public sealed class InstantModeChallengeCountIncrease : IMessage<InstantModeChallengeCountIncrease>, IMessage, IEquatable<InstantModeChallengeCountIncrease>, IDeepCloneable<InstantModeChallengeCountIncrease>, IBufferMessage
	{
		private static readonly MessageParser<InstantModeChallengeCountIncrease> _parser = new MessageParser<InstantModeChallengeCountIncrease>(() => new InstantModeChallengeCountIncrease());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<InstantModeChallengeCountIncrease> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.InstantModeChallengeCountIncrease.Descriptor;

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
		public InstantModeChallengeCountIncrease()
		{
		}

		[DebuggerNonUserCode]
		public InstantModeChallengeCountIncrease(InstantModeChallengeCountIncrease other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public InstantModeChallengeCountIncrease Clone()
		{
			return new InstantModeChallengeCountIncrease(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).Equals((Cfg.Coach.InstantModeChallengeCountIncrease)(other as InstantModeChallengeCountIncrease));
		}

		[DebuggerNonUserCode]
		public bool Equals(InstantModeChallengeCountIncrease other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint != ((Cfg.Coach.InstantModeChallengeCountIncrease)(other)).AddPoint) ? 2 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 2:
					num2 ^= ((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint.GetHashCode();
					goto IL_0082;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0082:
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
						goto __obf_state_1358_default;
			__obf_state_1358_default:
				if (((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint != 0)
				{
					goto __obf_state_1358_0;
				}
				goto IL_0065;
			__obf_state_1358_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint));
				goto IL_0065;
			__obf_state_1358_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1358_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1358_1;
					}
					return;
				}
			IL_0065:
				goto __obf_state_1358_3;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint));
					goto IL_005c;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint != 0)
						{
							num = 0;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InstantModeChallengeCountIncrease other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1359_default;
			__obf_state_1359_0:
				((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint = (((Cfg.Coach.InstantModeChallengeCountIncrease)(other)).AddPoint);
				goto IL_0041;
			__obf_state_1359_default:
				if (((Cfg.Coach.InstantModeChallengeCountIncrease)(other)).AddPoint != 0)
				{
					goto __obf_state_1359_0;
				}
				goto IL_0041;
			__obf_state_1359_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_1359_1;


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
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
