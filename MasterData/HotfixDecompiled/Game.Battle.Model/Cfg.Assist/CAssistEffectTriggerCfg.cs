namespace Cfg.Assist
{
	public sealed class CAssistEffectTriggerCfg : IMessage<CAssistEffectTriggerCfg>, IMessage, IEquatable<CAssistEffectTriggerCfg>, IDeepCloneable<CAssistEffectTriggerCfg>, IBufferMessage
	{
		private static readonly MessageParser<CAssistEffectTriggerCfg> _parser = new MessageParser<CAssistEffectTriggerCfg>(() => new CAssistEffectTriggerCfg());

		private UnknownFieldSet _unknownFields;

		public const int MaxTriggerCountFieldNumber = 1;

		private int maxTriggerCount_;

		public const int WeekTriggerCountFieldNumber = 2;

		private int weekTriggerCount_;

		public const int RatioFieldNumber = 3;

		private int ratio_;

		public const int SkipScheduleListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_skipScheduleList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> skipScheduleList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CAssistEffectTriggerCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistEffectTriggerCfg.Descriptor;

		[DebuggerNonUserCode]
		public int MaxTriggerCount
		{
			get
			{
				return maxTriggerCount_;
			}
			set
			{
				maxTriggerCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WeekTriggerCount
		{
			get
			{
				return weekTriggerCount_;
			}
			set
			{
				weekTriggerCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Ratio
		{
			get
			{
				return ratio_;
			}
			set
			{
				ratio_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SkipScheduleList => skipScheduleList_;

		[DebuggerNonUserCode]
		public CAssistEffectTriggerCfg()
		{
		}

		[DebuggerNonUserCode]
		public CAssistEffectTriggerCfg(CAssistEffectTriggerCfg other)
			: this()
		{
			maxTriggerCount_ = other.maxTriggerCount_;
			weekTriggerCount_ = other.weekTriggerCount_;
			ratio_ = other.ratio_;
			skipScheduleList_ = ((RepeatedField<int>)(other.skipScheduleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistEffectTriggerCfg Clone()
		{
			return new CAssistEffectTriggerCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Equals((Cfg.Assist.CAssistEffectTriggerCfg)(other as CAssistEffectTriggerCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistEffectTriggerCfg other)
		{
			int num = ((other != null) ? 10 : 7);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other == this) ? 5 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount == ((Cfg.Assist.CAssistEffectTriggerCfg)(other)).MaxTriggerCount) ? 0 : 1);
					break;
				case 0:
					num = ((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount != ((Cfg.Assist.CAssistEffectTriggerCfg)(other)).WeekTriggerCount) ? 6 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((!((RepeatedField<int>)(skipScheduleList_)).Equals((RepeatedField<int>)(other.skipScheduleList_))) ? 8 : 9);
					break;
				case 4:
					num = ((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio == ((Cfg.Assist.CAssistEffectTriggerCfg)(other)).Ratio) ? 11 : 2);
					break;
				case 9:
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
				case 4:
					num2 ^= ((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount.GetHashCode();
					goto IL_0102;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (skipScheduleList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount.GetHashCode()));
					goto IL_0031;
				case 7:
					if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio != 0)
					{
						num = 5;
						continue;
					}
					goto IL_010d;
				case 5:
					num2 ^= ((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio.GetHashCode();
					goto IL_010d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 2:
					{
						if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0102;
					}
					IL_0102:
					num = 7;
					continue;
					IL_010d:
					num = 1;
					continue;
					IL_0031:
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
						goto __obf_state_1428_default;
			__obf_state_1428_1:
				((RepeatedField<int>)(skipScheduleList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_skipScheduleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1428_6;
				}
				return;
			__obf_state_1428_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount));
				goto IL_00e8;
			__obf_state_1428_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio));
				goto IL_013c;
			__obf_state_1428_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1428_7:
				if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio != 0)
				{
					goto __obf_state_1428_5;
				}
				goto IL_013c;
			__obf_state_1428_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount));
				goto IL_00fe;
			__obf_state_1428_default:
				if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount != 0)
				{
					goto __obf_state_1428_2;
				}
				goto IL_00fe;
			__obf_state_1428_0:
				{
					if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount != 0)
					{
						goto __obf_state_1428_4;
					}
					goto IL_00e8;
				}
			IL_00e8:
				goto __obf_state_1428_7;
			IL_00fe:
				goto __obf_state_1428_0;
			IL_013c:
				goto __obf_state_1428_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((RepeatedField<int>)(skipScheduleList_)).CalculateSize((FieldCodec<int>)(_repeated_skipScheduleList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount))));
					goto IL_0146;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio))));
					goto IL_0125;
				default:
					num2 = 0;
					if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0146;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount));
					goto IL_0059;
				case 2:
					if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					{
						if (((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0125;
					}
					IL_0146:
					num = 2;
					continue;
					IL_0059:
					num = 4;
					continue;
					IL_0125:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistEffectTriggerCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1429_default;
			__obf_state_1429_6:
				((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount = (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).MaxTriggerCount);
				goto IL_00d7;
			__obf_state_1429_0:
				if (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).WeekTriggerCount != 0)
				{
					goto __obf_state_1429_4;
				}
				goto IL_005a;
			__obf_state_1429_4:
				((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount = (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).WeekTriggerCount);
				goto IL_005a;
			__obf_state_1429_default:
				if (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).MaxTriggerCount != 0)
				{
					goto __obf_state_1429_6;
				}
				goto IL_00d7;
			__obf_state_1429_1:
				((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio = (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).Ratio);
				goto IL_002f;
			__obf_state_1429_2:
				if (((Cfg.Assist.CAssistEffectTriggerCfg)(other)).Ratio != 0)
				{
					goto __obf_state_1429_1;
				}
				goto IL_002f;
			__obf_state_1429_5:
				{
					((RepeatedField<int>)(skipScheduleList_)).Add((IEnumerable<int>)(other.skipScheduleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_1429_2;
			IL_002f:
				goto __obf_state_1429_5;
			IL_00d7:
				goto __obf_state_1429_0;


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
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 3);
						continue;
					case 4:
						((Cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((RepeatedField<int>)(skipScheduleList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_skipScheduleList_codec));
						break;
					case 5:
						num = ((num2 == (uint)8) ? 4 : 8);
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_015e;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 5 : 6);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 2:
						((Cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_0169;
					case 11:
						{
							if (num2 == (uint)34)
							{
								goto IL_015e;
							}
							goto IL_0169;
						}
						IL_0169:
						num = 1;
						continue;
						IL_015e:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
