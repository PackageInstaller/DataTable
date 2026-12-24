namespace Cfg.Commoneffect
{
	public sealed class HealingMeeting : IMessage<HealingMeeting>, IMessage, IEquatable<HealingMeeting>, IDeepCloneable<HealingMeeting>, IBufferMessage
	{
		private static readonly MessageParser<HealingMeeting> _parser = new MessageParser<HealingMeeting>(() => new HealingMeeting());

		private UnknownFieldSet _unknownFields;

		public const int PressureValueFieldNumber = 1;

		private int pressureValue_;

		public const int ProbFieldNumber = 2;

		private int prob_;

		public const int ProbNumFieldNumber = 3;

		private int probNum_;

		public const int ProbPressureValueFieldNumber = 4;

		private int probPressureValue_;

		[DebuggerNonUserCode]
		public static MessageParser<HealingMeeting> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.HealingMeeting.Descriptor;

		[DebuggerNonUserCode]
		public int PressureValue
		{
			get
			{
				return pressureValue_;
			}
			set
			{
				pressureValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Prob
		{
			get
			{
				return prob_;
			}
			set
			{
				prob_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ProbNum
		{
			get
			{
				return probNum_;
			}
			set
			{
				probNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ProbPressureValue
		{
			get
			{
				return probPressureValue_;
			}
			set
			{
				probPressureValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public HealingMeeting()
		{
		}

		[DebuggerNonUserCode]
		public HealingMeeting(HealingMeeting other)
			: this()
		{
			pressureValue_ = other.pressureValue_;
			prob_ = other.prob_;
			probNum_ = other.probNum_;
			probPressureValue_ = other.probPressureValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public HealingMeeting Clone()
		{
			return new HealingMeeting(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.HealingMeeting)(this)).Equals((Cfg.Commoneffect.HealingMeeting)(other as HealingMeeting));
		}

		[DebuggerNonUserCode]
		public bool Equals(HealingMeeting other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Commoneffect.HealingMeeting)(this)).Prob != ((Cfg.Commoneffect.HealingMeeting)(other)).Prob) ? 8 : 5);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue != ((Cfg.Commoneffect.HealingMeeting)(other)).PressureValue) ? 1 : 0);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue == ((Cfg.Commoneffect.HealingMeeting)(other)).ProbPressureValue) ? 2 : 9);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum != ((Cfg.Commoneffect.HealingMeeting)(other)).ProbNum) ? 10 : 6);
					break;
				case 4:
					num = ((other == this) ? 11 : 7);
					break;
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
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00dc;
				case 9:
					num2 ^= ((Cfg.Commoneffect.HealingMeeting)(this)).Prob.GetHashCode();
					goto IL_0061;
				case 6:
					num2 ^= ((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue.GetHashCode();
					goto IL_0059;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum.GetHashCode()));
					goto IL_00dc;
				case 1:
					if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				case 8:
					if (((Cfg.Commoneffect.HealingMeeting)(this)).Prob != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0061;
				case 2:
					num2 ^= ((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue.GetHashCode();
					goto IL_0098;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0098;
					}
					IL_0098:
					num = 8;
					continue;
					IL_00dc:
					num = 1;
					continue;
					IL_0059:
					num = 5;
					continue;
					IL_0061:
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
						goto __obf_state_1147_default;
			__obf_state_1147_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue));
				goto IL_0061;
			__obf_state_1147_5:
				if (((Cfg.Commoneffect.HealingMeeting)(this)).Prob != 0)
				{
					goto __obf_state_1147_0;
				}
				goto IL_0152;
			__obf_state_1147_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum));
				goto IL_01b0;
			__obf_state_1147_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue));
				goto IL_0069;
			__obf_state_1147_6:
				if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum != 0)
				{
					goto __obf_state_1147_7;
				}
				goto IL_01b0;
			__obf_state_1147_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.HealingMeeting)(this)).Prob));
				goto IL_0152;
			__obf_state_1147_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1147_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1147_9;
				}
				return;
			__obf_state_1147_1:
				if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue != 0)
				{
					goto __obf_state_1147_4;
				}
				goto IL_0061;
			__obf_state_1147_default:
				{
					if (((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue != 0)
					{
						goto __obf_state_1147_2;
					}
					goto IL_0069;
				}
			IL_0061:
				goto __obf_state_1147_3;
			IL_0152:
				goto __obf_state_1147_6;
			IL_0069:
				goto __obf_state_1147_5;
			IL_01b0:
				goto __obf_state_1147_1;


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
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum))));
					goto IL_00a4;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01d3;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01c8;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue))));
					goto IL_01d3;
				case 0:
					if (((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a4;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue))));
					goto IL_01c8;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.HealingMeeting)(this)).Prob))));
					goto IL_0079;
				case 8:
					{
						if (((Cfg.Commoneffect.HealingMeeting)(this)).Prob != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0079;
					}
					IL_01d3:
					num = 6;
					continue;
					IL_0079:
					num = 0;
					continue;
					IL_00a4:
					num = 5;
					continue;
					IL_01c8:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(HealingMeeting other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1148_default;
			__obf_state_1148_default:
				if (((Cfg.Commoneffect.HealingMeeting)(other)).PressureValue != 0)
				{
					goto __obf_state_1148_6;
				}
				goto IL_0137;
			__obf_state_1148_0:
				((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue = (((Cfg.Commoneffect.HealingMeeting)(other)).ProbPressureValue);
				goto IL_00dd;
			__obf_state_1148_5:
				if (((Cfg.Commoneffect.HealingMeeting)(other)).ProbNum != 0)
				{
					goto __obf_state_1148_4;
				}
				goto IL_012b;
			__obf_state_1148_3:
				if (((Cfg.Commoneffect.HealingMeeting)(other)).ProbPressureValue != 0)
				{
					goto __obf_state_1148_0;
				}
				goto IL_00dd;
			__obf_state_1148_2:
				if (((Cfg.Commoneffect.HealingMeeting)(other)).Prob != 0)
				{
					goto __obf_state_1148_8;
				}
				goto IL_0095;
			__obf_state_1148_8:
				((Cfg.Commoneffect.HealingMeeting)(this)).Prob = (((Cfg.Commoneffect.HealingMeeting)(other)).Prob);
				goto IL_0095;
			__obf_state_1148_6:
				((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue = (((Cfg.Commoneffect.HealingMeeting)(other)).PressureValue);
				goto IL_0137;
			__obf_state_1148_4:
				((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum = (((Cfg.Commoneffect.HealingMeeting)(other)).ProbNum);
				goto IL_012b;
			__obf_state_1148_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00dd:
				goto __obf_state_1148_1;
			IL_0095:
				goto __obf_state_1148_5;
			IL_0137:
				goto __obf_state_1148_2;
			IL_012b:
				goto __obf_state_1148_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0082;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Commoneffect.HealingMeeting)(this)).PressureValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Commoneffect.HealingMeeting)(this)).ProbPressureValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 4 : 0);
						continue;
					case 9:
						((Cfg.Commoneffect.HealingMeeting)(this)).ProbNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoneffect.HealingMeeting)(this)).Prob = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 8);
						continue;
					case 8:
						if (num2 == (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_0082;
					case 10:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0082:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
