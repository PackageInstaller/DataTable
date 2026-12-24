namespace Cfg.Passiveskill
{
	public sealed class CInsightCardLogicCurve : IMessage<CInsightCardLogicCurve>, IMessage, IEquatable<CInsightCardLogicCurve>, IDeepCloneable<CInsightCardLogicCurve>, IBufferMessage
	{
		private static readonly MessageParser<CInsightCardLogicCurve> _parser = new MessageParser<CInsightCardLogicCurve>(() => new CInsightCardLogicCurve());

		private UnknownFieldSet _unknownFields;

		public const int PassiveIdFieldNumber = 1;

		private int passiveId_;

		public const int ArgsNameFieldNumber = 2;

		private string argsName_ = "";

		public const int StepFieldNumber = 3;

		private int step_;

		public const int ValuesFieldNumber = 4;

		private static readonly FieldCodec<global::Cfg.Common.BParam> _repeated_values_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Common.BParam>)(Cfg.Common.BParam.Parser));

		private readonly RepeatedField<global::Cfg.Common.BParam> values_ = new RepeatedField<global::Cfg.Common.BParam>();

		[DebuggerNonUserCode]
		public static MessageParser<CInsightCardLogicCurve> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CInsightCardLogicCurve.Descriptor;

		[DebuggerNonUserCode]
		public int PassiveId
		{
			get
			{
				return passiveId_;
			}
			set
			{
				passiveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ArgsName
		{
			get
			{
				return argsName_;
			}
			set
			{
				argsName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Step
		{
			get
			{
				return step_;
			}
			set
			{
				step_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Common.BParam> Values => values_;

		[DebuggerNonUserCode]
		public CInsightCardLogicCurve()
		{
		}

		[DebuggerNonUserCode]
		public CInsightCardLogicCurve(CInsightCardLogicCurve other)
			: this()
		{
			passiveId_ = other.passiveId_;
			argsName_ = other.argsName_;
			step_ = other.step_;
			values_ = ((RepeatedField<Cfg.Common.BParam>)(other.values_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CInsightCardLogicCurve Clone()
		{
			return new CInsightCardLogicCurve(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Equals((Cfg.Passiveskill.CInsightCardLogicCurve)(other as CInsightCardLogicCurve));
		}

		[DebuggerNonUserCode]
		public bool Equals(CInsightCardLogicCurve other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId != ((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).PassiveId) ? 0 : 10);
					break;
				case 5:
					num = ((other != this) ? 7 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step != ((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).Step) ? 1 : 4);
					break;
				case 10:
					num = ((!(((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName != ((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).ArgsName)) ? 2 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Common.BParam>)(values_)).Equals((RepeatedField<Cfg.Common.BParam>)(other.values_)) ? 8 : 11);
					break;
				case 8:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (values_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName.GetHashCode()));
					goto IL_0055;
				case 0:
					num2 ^= ((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step.GetHashCode();
					goto IL_00fd;
				case 2:
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fd;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0055;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId.GetHashCode()));
						goto IL_0065;
					}
					IL_0065:
					num = 3;
					continue;
					IL_0055:
					num = 2;
					continue;
					IL_00fd:
					num = 7;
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
						goto __obf_state_643_default;
			__obf_state_643_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step));
				goto IL_0106;
			__obf_state_643_7:
				((RepeatedField<Cfg.Common.BParam>)(values_)).WriteTo(ref output, (FieldCodec<Cfg.Common.BParam>)(_repeated_values_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_643_0;
				}
				return;
			__obf_state_643_4:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName.Length != 0)
				{
					goto __obf_state_643_6;
				}
				goto IL_00fb;
			__obf_state_643_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName));
				goto IL_00fb;
			__obf_state_643_default:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId != 0)
				{
					goto __obf_state_643_2;
				}
				goto IL_0073;
			__obf_state_643_3:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step != 0)
				{
					goto __obf_state_643_5;
				}
				goto IL_0106;
			__obf_state_643_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_643_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId));
					goto IL_0073;
				}
			IL_0106:
				goto __obf_state_643_7;
			IL_0073:
				goto __obf_state_643_4;
			IL_00fb:
				goto __obf_state_643_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0116;
				case 7:
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step))));
					goto IL_0116;
				case 3:
					num2 += ((RepeatedField<Cfg.Common.BParam>)(values_)).CalculateSize((FieldCodec<Cfg.Common.BParam>)(_repeated_values_codec));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f5;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId));
					goto IL_00f5;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName));
						goto IL_0046;
					}
					IL_0046:
					num = 1;
					continue;
					IL_00f5:
					num = 7;
					continue;
					IL_0116:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CInsightCardLogicCurve other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_644_default;
			__obf_state_644_3:
				((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId = (((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).PassiveId);
				goto IL_008d;
			__obf_state_644_5:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).ArgsName.Length != 0)
				{
					goto __obf_state_644_0;
				}
				goto IL_00ee;
			__obf_state_644_default:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).PassiveId != 0)
				{
					goto __obf_state_644_3;
				}
				goto IL_008d;
			__obf_state_644_4:
				((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step = (((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).Step);
				goto IL_002f;
			__obf_state_644_0:
				((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName = (string)(((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).ArgsName);
				goto IL_00ee;
			__obf_state_644_6:
				if (((Cfg.Passiveskill.CInsightCardLogicCurve)(other)).Step != 0)
				{
					goto __obf_state_644_4;
				}
				goto IL_002f;
			__obf_state_644_1:
				{
					((RepeatedField<Cfg.Common.BParam>)(values_)).Add((IEnumerable<Cfg.Common.BParam>)(other.values_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ee:
				goto __obf_state_644_6;
			IL_002f:
				goto __obf_state_644_1;
			IL_008d:
				goto __obf_state_644_5;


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
					case 9:
						((RepeatedField<Cfg.Common.BParam>)(values_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Common.BParam>)(_repeated_values_codec));
						break;
					case 8:
						num = ((num2 == (uint)(24)) ? 0 : 1);
						continue;
					case 6:
						if (num2 == (uint)18)
						{
							num = 7;
							continue;
						}
						goto IL_0119;
					case 7:
						((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).ArgsName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 == (uint)34)
						{
							num = 9;
							continue;
						}
						goto IL_0119;
					case 0:
						((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).Step = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)18) ? 10 : 8);
						continue;
					case 10:
						num = ((num2 == (uint)8) ? 4 : 6);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						((Cfg.Passiveskill.CInsightCardLogicCurve)(this)).PassiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0119:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
