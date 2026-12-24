namespace Cfg.Coach
{
	public sealed class InsightCardPrivilegeBagUnlocked : IMessage<InsightCardPrivilegeBagUnlocked>, IMessage, IEquatable<InsightCardPrivilegeBagUnlocked>, IDeepCloneable<InsightCardPrivilegeBagUnlocked>, IBufferMessage
	{
		private static readonly MessageParser<InsightCardPrivilegeBagUnlocked> _parser = new MessageParser<InsightCardPrivilegeBagUnlocked>(() => new InsightCardPrivilegeBagUnlocked());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<InsightCardPrivilegeBagUnlocked> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.InsightCardPrivilegeBagUnlocked.Descriptor;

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
		public InsightCardPrivilegeBagUnlocked()
		{
		}

		[DebuggerNonUserCode]
		public InsightCardPrivilegeBagUnlocked(InsightCardPrivilegeBagUnlocked other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public InsightCardPrivilegeBagUnlocked Clone()
		{
			return new InsightCardPrivilegeBagUnlocked(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).Equals((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(other as InsightCardPrivilegeBagUnlocked));
		}

		[DebuggerNonUserCode]
		public bool Equals(InsightCardPrivilegeBagUnlocked other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint == ((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(other)).AddPoint) ? 2 : 3);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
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
					if (((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0038;
				case 0:
					{
						num2 ^= ((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint.GetHashCode();
						goto IL_0038;
					}
					IL_0038:
					num = 2;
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
						goto __obf_state_1352_default;
			__obf_state_1352_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1352_2;
				}
				return;
			__obf_state_1352_default:
				if (((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint != 0)
				{
					goto __obf_state_1352_0;
				}
				goto IL_0028;
			__obf_state_1352_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1352_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_1352_1;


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
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint));
					goto IL_004d;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_004d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InsightCardPrivilegeBagUnlocked other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1353_default;
			__obf_state_1353_1:
				((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint = (((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(other)).AddPoint);
				goto IL_0034;
			__obf_state_1353_default:
				if (((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(other)).AddPoint != 0)
				{
					goto __obf_state_1353_1;
				}
				goto IL_0034;
			__obf_state_1353_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1353_2;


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
						((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
