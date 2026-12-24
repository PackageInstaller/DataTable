namespace Cfg.Coach
{
	public sealed class PhysicalMaxLimit : IMessage<PhysicalMaxLimit>, IMessage, IEquatable<PhysicalMaxLimit>, IDeepCloneable<PhysicalMaxLimit>, IBufferMessage
	{
		private static readonly MessageParser<PhysicalMaxLimit> _parser = new MessageParser<PhysicalMaxLimit>(() => new PhysicalMaxLimit());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<PhysicalMaxLimit> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.PhysicalMaxLimit.Descriptor;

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
		public PhysicalMaxLimit()
		{
		}

		[DebuggerNonUserCode]
		public PhysicalMaxLimit(PhysicalMaxLimit other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PhysicalMaxLimit Clone()
		{
			return new PhysicalMaxLimit(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.PhysicalMaxLimit)(this)).Equals((Cfg.Coach.PhysicalMaxLimit)(other as PhysicalMaxLimit));
		}

		[DebuggerNonUserCode]
		public bool Equals(PhysicalMaxLimit other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint != ((Cfg.Coach.PhysicalMaxLimit)(other)).AddPoint) ? 0 : 1);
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint.GetHashCode()));
					goto IL_0085;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0085:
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
						goto __obf_state_1344_default;
			__obf_state_1344_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1344_1;
				}
				return;
			__obf_state_1344_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint));
				goto IL_001e;
			__obf_state_1344_default:
				if (((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint != 0)
				{
					goto __obf_state_1344_2;
				}
				goto IL_001e;
			__obf_state_1344_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1344_0;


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
					if (((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint));
						goto IL_001e;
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
		public void MergeFrom(PhysicalMaxLimit other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1345_default;
			__obf_state_1345_1:
				((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint = (((Cfg.Coach.PhysicalMaxLimit)(other)).AddPoint);
				goto IL_001c;
			__obf_state_1345_default:
				if (((Cfg.Coach.PhysicalMaxLimit)(other)).AddPoint != 0)
				{
					goto __obf_state_1345_1;
				}
				goto IL_001c;
			__obf_state_1345_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1345_2;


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
						((Cfg.Coach.PhysicalMaxLimit)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
