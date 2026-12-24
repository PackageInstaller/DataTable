namespace Cfg.Numeric
{
	public sealed class CConditionExpression : IMessage<CConditionExpression>, IMessage, IEquatable<CConditionExpression>, IDeepCloneable<CConditionExpression>, IBufferMessage
	{
		private static readonly MessageParser<CConditionExpression> _parser = new MessageParser<CConditionExpression>(() => new CConditionExpression());

		private UnknownFieldSet _unknownFields;

		public const int ExpressionFieldNumber = 1;

		private string expression_ = "";

		public const int ConditionListFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> conditionList_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		[DebuggerNonUserCode]
		public static MessageParser<CConditionExpression> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.CConditionExpression.Descriptor;

		[DebuggerNonUserCode]
		public string Expression
		{
			get
			{
				return expression_;
			}
			set
			{
				expression_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public CConditionExpression()
		{
		}

		[DebuggerNonUserCode]
		public CConditionExpression(CConditionExpression other)
			: this()
		{
			expression_ = other.expression_;
			conditionList_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CConditionExpression Clone()
		{
			return new CConditionExpression(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.CConditionExpression)(this)).Equals((Cfg.Numeric.CConditionExpression)(other as CConditionExpression));
		}

		[DebuggerNonUserCode]
		public bool Equals(CConditionExpression other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((!(((Cfg.Numeric.CConditionExpression)(this)).Expression != ((Cfg.Numeric.CConditionExpression)(other)).Expression)) ? 7 : 4);
					break;
				case 7:
					num = ((!((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_))) ? 2 : 6);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Numeric.CConditionExpression)(this)).Expression.GetHashCode()));
					goto IL_0074;
				case 2:
					num2 ^= conditionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Numeric.CConditionExpression)(this)).Expression.Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0074;
					}
					IL_0074:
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
						goto __obf_state_665_default;
			__obf_state_665_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_665_default:
				if (((Cfg.Numeric.CConditionExpression)(this)).Expression.Length != 0)
				{
					goto __obf_state_665_1;
				}
				goto IL_00a9;
			__obf_state_665_0:
				((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_665_3;
				}
				return;
			__obf_state_665_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Numeric.CConditionExpression)(this)).Expression));
					goto IL_00a9;
				}
			IL_00a9:
				goto __obf_state_665_0;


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
				case 2:
					num2 += ((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Numeric.CConditionExpression)(this)).Expression));
					goto IL_00a0;
				default:
					{
						num2 = 0;
						if (((Cfg.Numeric.CConditionExpression)(this)).Expression.Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00a0;
					}
					IL_00a0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CConditionExpression other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_666_default;
			__obf_state_666_default:
				if (((Cfg.Numeric.CConditionExpression)(other)).Expression.Length != 0)
				{
					goto __obf_state_666_2;
				}
				goto IL_002d;
			__obf_state_666_2:
				((Cfg.Numeric.CConditionExpression)(this)).Expression = (string)(((Cfg.Numeric.CConditionExpression)(other)).Expression);
				goto IL_002d;
			__obf_state_666_0:
				{
					((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.conditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002d:
				goto __obf_state_666_0;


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
					case 0:
						((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
						break;
					case 5:
						num = ((num2 != (uint)18) ? 4 : 0);
						continue;
					case 3:
						((Cfg.Numeric.CConditionExpression)(this)).Expression = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
