namespace Cfg.Presetteam
{
	public sealed class CSelectTacticConf : IMessage<CSelectTacticConf>, IMessage, IEquatable<CSelectTacticConf>, IDeepCloneable<CSelectTacticConf>, IBufferMessage
	{
		private static readonly MessageParser<CSelectTacticConf> _parser = new MessageParser<CSelectTacticConf>(() => new CSelectTacticConf());

		private UnknownFieldSet _unknownFields;

		public const int RoundFieldNumber = 1;

		private int round_;

		public const int TacticIDFieldNumber = 2;

		private int tacticID_;

		public const int ConditionListFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> conditionList_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		[DebuggerNonUserCode]
		public static MessageParser<CSelectTacticConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CSelectTacticConf.Descriptor;

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TacticID
		{
			get
			{
				return tacticID_;
			}
			set
			{
				tacticID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public CSelectTacticConf()
		{
		}

		[DebuggerNonUserCode]
		public CSelectTacticConf(CSelectTacticConf other)
			: this()
		{
			round_ = other.round_;
			tacticID_ = other.tacticID_;
			conditionList_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSelectTacticConf Clone()
		{
			return new CSelectTacticConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CSelectTacticConf)(this)).Equals((Cfg.Presetteam.CSelectTacticConf)(other as CSelectTacticConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSelectTacticConf other)
		{
			int num = ((other != null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Presetteam.CSelectTacticConf)(this)).Round == ((Cfg.Presetteam.CSelectTacticConf)(other)).Round) ? 4 : 5);
					break;
				case 6:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 6 : 2);
					break;
				case 4:
					num = ((((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID != ((Cfg.Presetteam.CSelectTacticConf)(other)).TacticID) ? 0 : 9);
					break;
				case 9:
					num = (((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_)) ? 1 : 3);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= conditionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CSelectTacticConf)(this)).Round.GetHashCode()));
					goto IL_0049;
				case 5:
					if (((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00eb;
				default:
					num2 = 1;
					if (((Cfg.Presetteam.CSelectTacticConf)(this)).Round != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID.GetHashCode()));
						goto IL_00eb;
					}
					IL_00eb:
					num = 2;
					continue;
					IL_0049:
					num = 5;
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
						goto __obf_state_612_default;
			__obf_state_612_1:
				((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_612_2;
				}
				return;
			__obf_state_612_default:
				if (((Cfg.Presetteam.CSelectTacticConf)(this)).Round != 0)
				{
					goto __obf_state_612_4;
				}
				goto IL_0051;
			__obf_state_612_5:
				if (((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID != 0)
				{
					goto __obf_state_612_3;
				}
				goto IL_0069;
			__obf_state_612_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID));
				goto IL_0069;
			__obf_state_612_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_612_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CSelectTacticConf)(this)).Round));
					goto IL_0051;
				}
			IL_0051:
				goto __obf_state_612_5;
			IL_0069:
				goto __obf_state_612_1;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID));
					goto IL_0117;
				case 3:
					num2 += ((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CSelectTacticConf)(this)).Round));
					goto IL_0029;
				case 5:
					if (((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0117;
				default:
					{
						num2 = 0;
						if (((Cfg.Presetteam.CSelectTacticConf)(this)).Round != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0029;
					}
					IL_0117:
					num = 3;
					continue;
					IL_0029:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSelectTacticConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_613_default;
			__obf_state_613_default:
				if (((Cfg.Presetteam.CSelectTacticConf)(other)).Round != 0)
				{
					goto __obf_state_613_2;
				}
				goto IL_002c;
			__obf_state_613_2:
				((Cfg.Presetteam.CSelectTacticConf)(this)).Round = (((Cfg.Presetteam.CSelectTacticConf)(other)).Round);
				goto IL_002c;
			__obf_state_613_3:
				((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID = (((Cfg.Presetteam.CSelectTacticConf)(other)).TacticID);
				goto IL_0024;
			__obf_state_613_0:
				if (((Cfg.Presetteam.CSelectTacticConf)(other)).TacticID != 0)
				{
					goto __obf_state_613_3;
				}
				goto IL_0024;
			__obf_state_613_4:
				{
					((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.conditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_613_0;
			IL_0024:
				goto __obf_state_613_4;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 7 : 0);
						continue;
					case 7:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
						break;
					case 2:
						((Cfg.Presetteam.CSelectTacticConf)(this)).TacticID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Presetteam.CSelectTacticConf)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)(26)) ? 3 : 4);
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
