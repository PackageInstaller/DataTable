namespace Cfg.Coach
{
	public sealed class AffectionGainBoost : IMessage<AffectionGainBoost>, IMessage, IEquatable<AffectionGainBoost>, IDeepCloneable<AffectionGainBoost>, IBufferMessage
	{
		private static readonly MessageParser<AffectionGainBoost> _parser = new MessageParser<AffectionGainBoost>(() => new AffectionGainBoost());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<AffectionGainBoost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.AffectionGainBoost.Descriptor;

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
		public AffectionGainBoost()
		{
		}

		[DebuggerNonUserCode]
		public AffectionGainBoost(AffectionGainBoost other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AffectionGainBoost Clone()
		{
			return new AffectionGainBoost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.AffectionGainBoost)(this)).Equals((Cfg.Coach.AffectionGainBoost)(other as AffectionGainBoost));
		}

		[DebuggerNonUserCode]
		public bool Equals(AffectionGainBoost other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Coach.AffectionGainBoost)(this)).AddPoint == ((Cfg.Coach.AffectionGainBoost)(other)).AddPoint) ? 2 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.AffectionGainBoost)(this)).AddPoint.GetHashCode()));
					goto IL_00a4;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Coach.AffectionGainBoost)(this)).AddPoint != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00a4:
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
						goto __obf_state_1354_default;
			__obf_state_1354_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1354_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.AffectionGainBoost)(this)).AddPoint));
				goto IL_008d;
			__obf_state_1354_default:
				if (((Cfg.Coach.AffectionGainBoost)(this)).AddPoint != 0)
				{
					goto __obf_state_1354_3;
				}
				goto IL_008d;
			__obf_state_1354_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1354_1;
					}
					return;
				}
			IL_008d:
				goto __obf_state_1354_2;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.AffectionGainBoost)(this)).AddPoint));
					goto IL_009a;
				default:
					{
						num2 = 0;
						if (((Cfg.Coach.AffectionGainBoost)(this)).AddPoint != 0)
						{
							num = 3;
							continue;
						}
						goto IL_009a;
					}
					IL_009a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AffectionGainBoost other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1355_default;
			__obf_state_1355_2:
				((Cfg.Coach.AffectionGainBoost)(this)).AddPoint = (((Cfg.Coach.AffectionGainBoost)(other)).AddPoint);
				goto IL_0053;
			__obf_state_1355_default:
				if (((Cfg.Coach.AffectionGainBoost)(other)).AddPoint != 0)
				{
					goto __obf_state_1355_2;
				}
				goto IL_0053;
			__obf_state_1355_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_1355_0;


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
						num = 3;
						continue;
					case 0:
						((Cfg.Coach.AffectionGainBoost)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
