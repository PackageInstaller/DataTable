namespace Cfg.Logiccondition
{
	public sealed class ConditionTeamIpidNum : IMessage<ConditionTeamIpidNum>, IMessage, IEquatable<ConditionTeamIpidNum>, IDeepCloneable<ConditionTeamIpidNum>, IBufferMessage
	{
		private static readonly MessageParser<ConditionTeamIpidNum> _parser = new MessageParser<ConditionTeamIpidNum>(() => new ConditionTeamIpidNum());

		private UnknownFieldSet _unknownFields;

		public const int MinValueFieldNumber = 1;

		private int minValue_;

		public const int MaxValueFieldNumber = 2;

		private int maxValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionTeamIpidNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionTeamIpidNum.Descriptor;

		[DebuggerNonUserCode]
		public int MinValue
		{
			get
			{
				return minValue_;
			}
			set
			{
				minValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxValue
		{
			get
			{
				return maxValue_;
			}
			set
			{
				maxValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionTeamIpidNum()
		{
		}

		[DebuggerNonUserCode]
		public ConditionTeamIpidNum(ConditionTeamIpidNum other)
			: this()
		{
			minValue_ = other.minValue_;
			maxValue_ = other.maxValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionTeamIpidNum Clone()
		{
			return new ConditionTeamIpidNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).Equals((Cfg.Logiccondition.ConditionTeamIpidNum)(other as ConditionTeamIpidNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionTeamIpidNum other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue != ((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MaxValue) ? 2 : 4);
					break;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue == ((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MinValue) ? 7 : 6);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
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
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue.GetHashCode();
					goto IL_005e;
				case 3:
					num2 ^= ((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue.GetHashCode();
					goto IL_00d1;
				case 5:
					if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d1;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005e;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00d1:
					num = 4;
					continue;
					IL_005e:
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
						goto __obf_state_748_default;
			__obf_state_748_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue));
				goto IL_00e5;
			__obf_state_748_5:
				if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue != 0)
				{
					goto __obf_state_748_3;
				}
				goto IL_007d;
			__obf_state_748_2:
				if (_unknownFields != null)
				{
					goto __obf_state_748_1;
				}
				return;
			__obf_state_748_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_748_default:
				if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue != 0)
				{
					goto __obf_state_748_4;
				}
				goto IL_00e5;
			__obf_state_748_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue));
					goto IL_007d;
				}
			IL_007d:
				goto __obf_state_748_2;
			IL_00e5:
				goto __obf_state_748_5;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue));
					goto IL_008d;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue));
					goto IL_00ef;
				case 5:
					if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ef;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00ef:
					num = 5;
					continue;
					IL_008d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionTeamIpidNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_749_default;
			__obf_state_749_1:
				if (((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MaxValue != 0)
				{
					goto __obf_state_749_0;
				}
				goto IL_0048;
			__obf_state_749_default:
				if (((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MinValue != 0)
				{
					goto __obf_state_749_4;
				}
				goto IL_0040;
			__obf_state_749_0:
				((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue = (((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MaxValue);
				goto IL_0048;
			__obf_state_749_4:
				((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue = (((Cfg.Logiccondition.ConditionTeamIpidNum)(other)).MinValue);
				goto IL_0040;
			__obf_state_749_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_749_3;
			IL_0040:
				goto __obf_state_749_1;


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
					case 3:
						((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MaxValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 3);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((Cfg.Logiccondition.ConditionTeamIpidNum)(this)).MinValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
