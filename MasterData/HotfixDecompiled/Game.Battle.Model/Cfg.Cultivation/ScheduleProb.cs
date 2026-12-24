namespace Cfg.Cultivation
{
	public sealed class ScheduleProb : IMessage<ScheduleProb>, IMessage, IEquatable<ScheduleProb>, IDeepCloneable<ScheduleProb>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleProb> _parser = new MessageParser<ScheduleProb>(() => new ScheduleProb());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ProbFieldNumber = 2;

		private int prob_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleProb> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1623632489), (-1807565381))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ScheduleProb.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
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
		public ScheduleProb()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleProb(ScheduleProb other)
			: this()
		{
			iD_ = other.iD_;
			prob_ = other.prob_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleProb Clone()
		{
			return new ScheduleProb(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ScheduleProb)(this)).Equals((ScheduleProb)(other as ScheduleProb));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleProb other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				case 1:
					num = ((((ScheduleProb)(this)).ID == ((ScheduleProb)(other)).ID) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 6);
					break;
				case 3:
					num = ((((ScheduleProb)(this)).Prob != ((ScheduleProb)(other)).Prob) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ScheduleProb)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009c;
				case 2:
					num2 ^= ((ScheduleProb)(this)).ID.GetHashCode();
					goto IL_009c;
				case 3:
					if (((ScheduleProb)(this)).Prob != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b6;
				case 5:
					{
						num2 ^= ((ScheduleProb)(this)).Prob.GetHashCode();
						goto IL_00b6;
					}
					IL_00b6:
					num = 1;
					continue;
					IL_009c:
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
						goto __obf_state_1044_default;
			__obf_state_1044_3:
				if (((ScheduleProb)(this)).Prob != 0)
				{
					goto __obf_state_1044_0;
				}
				goto IL_0026;
			__obf_state_1044_default:
				if (((ScheduleProb)(this)).ID != 0)
				{
					goto __obf_state_1044_2;
				}
				goto IL_00cc;
			__obf_state_1044_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleProb)(this)).Prob));
				goto IL_0026;
			__obf_state_1044_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleProb)(this)).ID));
				goto IL_00cc;
			__obf_state_1044_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1044_5;
				}
				return;
			__obf_state_1044_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0026:
				goto __obf_state_1044_1;
			IL_00cc:
				goto __obf_state_1044_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScheduleProb)(this)).Prob));
					goto IL_007c;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((ScheduleProb)(this)).Prob != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007c;
				default:
					num2 = 0;
					if (((ScheduleProb)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008f;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ScheduleProb)(this)).ID));
						goto IL_008f;
					}
					IL_008f:
					num = 3;
					continue;
					IL_007c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleProb other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1045_default;
			__obf_state_1045_0:
				((ScheduleProb)(this)).Prob = (((ScheduleProb)(other)).Prob);
				goto IL_0072;
			__obf_state_1045_4:
				((ScheduleProb)(this)).ID = (((ScheduleProb)(other)).ID);
				goto IL_0025;
			__obf_state_1045_default:
				if (((ScheduleProb)(other)).ID != 0)
				{
					goto __obf_state_1045_4;
				}
				goto IL_0025;
			__obf_state_1045_2:
				if (((ScheduleProb)(other)).Prob != 0)
				{
					goto __obf_state_1045_0;
				}
				goto IL_0072;
			__obf_state_1045_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0072:
				goto __obf_state_1045_3;
			IL_0025:
				goto __obf_state_1045_2;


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
					case 2:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					case 4:
						((ScheduleProb)(this)).Prob = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 0:
						((ScheduleProb)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
