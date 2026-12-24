namespace Cfg.Numeric
{
	public sealed class CExpression : IMessage<CExpression>, IMessage, IEquatable<CExpression>, IDeepCloneable<CExpression>, IBufferMessage
	{
		private static readonly MessageParser<CExpression> _parser = new MessageParser<CExpression>(() => new CExpression());

		private UnknownFieldSet _unknownFields;

		public const int ExpressionTypeFieldNumber = 1;

		private EExpression expressionType_;

		public const int RandRangeFieldNumber = 2;

		private EExpressionRange randRange_;

		public const int ConditionExpressionFieldNumber = 3;

		private static readonly FieldCodec<CConditionExpression> _repeated_conditionExpression_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Numeric.CConditionExpression>)(Cfg.Numeric.CConditionExpression.Parser));

		private readonly RepeatedField<CConditionExpression> conditionExpression_ = new RepeatedField<CConditionExpression>();

		[DebuggerNonUserCode]
		public static MessageParser<CExpression> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.CExpression.Descriptor;

		[DebuggerNonUserCode]
		public EExpression ExpressionType
		{
			get
			{
				return expressionType_;
			}
			set
			{
				expressionType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EExpressionRange RandRange
		{
			get
			{
				return randRange_;
			}
			set
			{
				randRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CConditionExpression> ConditionExpression => conditionExpression_;

		[DebuggerNonUserCode]
		public CExpression()
		{
		}

		[DebuggerNonUserCode]
		public CExpression(CExpression other)
			: this()
		{
			expressionType_ = other.expressionType_;
			randRange_ = other.randRange_;
			conditionExpression_ = ((RepeatedField<Cfg.Numeric.CConditionExpression>)(other.conditionExpression_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CExpression Clone()
		{
			return new CExpression(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.CExpression)(this)).Equals((Cfg.Numeric.CExpression)(other as CExpression));
		}

		[DebuggerNonUserCode]
		public bool Equals(CExpression other)
		{
			int num = ((other == null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 7 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Numeric.CExpression)(this)).RandRange != ((Cfg.Numeric.CExpression)(other)).RandRange) ? 9 : 2);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Numeric.CConditionExpression>)(conditionExpression_)).Equals((RepeatedField<Cfg.Numeric.CConditionExpression>)(other.conditionExpression_))) ? 4 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Numeric.CExpression)(this)).ExpressionType != ((Cfg.Numeric.CExpression)(other)).ExpressionType) ? 6 : 5);
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Numeric.CExpression)(this)).ExpressionType != EExpression.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_007d;
				case 3:
					num2 ^= conditionExpression_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Numeric.CExpression)(this)).ExpressionType.GetHashCode();
					goto IL_007d;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Numeric.CExpression)(this)).RandRange.GetHashCode()));
					goto IL_006d;
				case 0:
					{
						if (((Cfg.Numeric.CExpression)(this)).RandRange != EExpressionRange.Character)
						{
							num = 1;
							continue;
						}
						goto IL_006d;
					}
					IL_006d:
					num = 3;
					continue;
					IL_007d:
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
						goto __obf_state_663_default;
			__obf_state_663_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_663_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.CExpression)(this)).RandRange));
				goto IL_0086;
			__obf_state_663_2:
				if (((Cfg.Numeric.CExpression)(this)).RandRange != EExpressionRange.Character)
				{
					goto __obf_state_663_1;
				}
				goto IL_0086;
			__obf_state_663_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.CExpression)(this)).ExpressionType));
				goto IL_00c4;
			__obf_state_663_default:
				if (((Cfg.Numeric.CExpression)(this)).ExpressionType != EExpression.Nan)
				{
					goto __obf_state_663_5;
				}
				goto IL_00c4;
			__obf_state_663_0:
				{
					((RepeatedField<Cfg.Numeric.CConditionExpression>)(conditionExpression_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.CConditionExpression>)(_repeated_conditionExpression_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_663_4;
					}
					return;
				}
			IL_0086:
				goto __obf_state_663_0;
			IL_00c4:
				goto __obf_state_663_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.CExpression)(this)).RandRange));
					goto IL_009a;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.CExpression)(this)).ExpressionType));
					goto IL_00e5;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Numeric.CExpression)(this)).RandRange != EExpressionRange.Character)
					{
						num = 4;
						continue;
					}
					goto IL_009a;
				default:
					num2 = 0;
					if (((Cfg.Numeric.CExpression)(this)).ExpressionType != EExpression.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_00e5;
				case 1:
					{
						num2 += ((RepeatedField<Cfg.Numeric.CConditionExpression>)(conditionExpression_)).CalculateSize((FieldCodec<Cfg.Numeric.CConditionExpression>)(_repeated_conditionExpression_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00e5:
					num = 2;
					continue;
					IL_009a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CExpression other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_664_default;
			__obf_state_664_3:
				if (((Cfg.Numeric.CExpression)(other)).RandRange != EExpressionRange.Character)
				{
					goto __obf_state_664_1;
				}
				goto IL_0093;
			__obf_state_664_4:
				((Cfg.Numeric.CExpression)(this)).ExpressionType = (Cfg.Numeric.EExpression)((int)((Cfg.Numeric.CExpression)(other)).ExpressionType);
				goto IL_0065;
			__obf_state_664_default:
				if (((Cfg.Numeric.CExpression)(other)).ExpressionType != EExpression.Nan)
				{
					goto __obf_state_664_4;
				}
				goto IL_0065;
			__obf_state_664_1:
				((Cfg.Numeric.CExpression)(this)).RandRange = (Cfg.Numeric.EExpressionRange)((int)((Cfg.Numeric.CExpression)(other)).RandRange);
				goto IL_0093;
			__obf_state_664_2:
				{
					((RepeatedField<Cfg.Numeric.CConditionExpression>)(conditionExpression_)).Add((IEnumerable<Cfg.Numeric.CConditionExpression>)(other.conditionExpression_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0093:
				goto __obf_state_664_2;
			IL_0065:
				goto __obf_state_664_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						((Cfg.Numeric.CExpression)(this)).RandRange = (Cfg.Numeric.EExpressionRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 0 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 7);
						continue;
					case 4:
						((RepeatedField<Cfg.Numeric.CConditionExpression>)(conditionExpression_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.CConditionExpression>)(_repeated_conditionExpression_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Numeric.CExpression)(this)).ExpressionType = (Cfg.Numeric.EExpression)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 3 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}
