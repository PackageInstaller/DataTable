namespace Cfg.Logiccondition
{
	public sealed class ConditionScheduleId : IMessage<ConditionScheduleId>, IMessage, IEquatable<ConditionScheduleId>, IDeepCloneable<ConditionScheduleId>, IBufferMessage
	{
		private static readonly MessageParser<ConditionScheduleId> _parser = new MessageParser<ConditionScheduleId>(() => new ConditionScheduleId());

		private UnknownFieldSet _unknownFields;

		public const int MinScheduleIdFieldNumber = 1;

		private int minScheduleId_;

		public const int MaxScheduleIdFieldNumber = 2;

		private int maxScheduleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionScheduleId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionScheduleId.Descriptor;

		[DebuggerNonUserCode]
		public int MinScheduleId
		{
			get
			{
				return minScheduleId_;
			}
			set
			{
				minScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxScheduleId
		{
			get
			{
				return maxScheduleId_;
			}
			set
			{
				maxScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionScheduleId()
		{
		}

		[DebuggerNonUserCode]
		public ConditionScheduleId(ConditionScheduleId other)
			: this()
		{
			minScheduleId_ = other.minScheduleId_;
			maxScheduleId_ = other.maxScheduleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionScheduleId Clone()
		{
			return new ConditionScheduleId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionScheduleId)(this)).Equals((Cfg.Logiccondition.ConditionScheduleId)(other as ConditionScheduleId));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionScheduleId other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId == ((Cfg.Logiccondition.ConditionScheduleId)(other)).MaxScheduleId) ? 3 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other != this) ? 7 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId != ((Cfg.Logiccondition.ConditionScheduleId)(other)).MinScheduleId) ? 6 : 4);
					break;
				case 3:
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
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId.GetHashCode()));
					goto IL_0069;
				case 0:
					num2 ^= ((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId.GetHashCode();
					goto IL_0079;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0069;
					}
					IL_0079:
					num = 4;
					continue;
					IL_0069:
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
						goto __obf_state_740_default;
			__obf_state_740_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId));
				goto IL_0029;
			__obf_state_740_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId));
				goto IL_00b2;
			__obf_state_740_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_740_default:
				if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId != 0)
				{
					goto __obf_state_740_4;
				}
				goto IL_00b2;
			__obf_state_740_0:
				if (_unknownFields != null)
				{
					goto __obf_state_740_5;
				}
				return;
			__obf_state_740_2:
				{
					if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId != 0)
					{
						goto __obf_state_740_1;
					}
					goto IL_0029;
				}
			IL_00b2:
				goto __obf_state_740_2;
			IL_0029:
				goto __obf_state_740_0;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId));
					goto IL_0077;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId));
					goto IL_00b0;
				case 2:
					if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b0;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0077;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0077:
					num = 2;
					continue;
					IL_00b0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionScheduleId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_741_default;
			__obf_state_741_default:
				if (((Cfg.Logiccondition.ConditionScheduleId)(other)).MinScheduleId != 0)
				{
					goto __obf_state_741_0;
				}
				goto IL_005e;
			__obf_state_741_0:
				((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId = (((Cfg.Logiccondition.ConditionScheduleId)(other)).MinScheduleId);
				goto IL_005e;
			__obf_state_741_4:
				((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId = (((Cfg.Logiccondition.ConditionScheduleId)(other)).MaxScheduleId);
				goto IL_008c;
			__obf_state_741_1:
				if (((Cfg.Logiccondition.ConditionScheduleId)(other)).MaxScheduleId != 0)
				{
					goto __obf_state_741_4;
				}
				goto IL_008c;
			__obf_state_741_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_741_1;
			IL_008c:
				goto __obf_state_741_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Logiccondition.ConditionScheduleId)(this)).MaxScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Logiccondition.ConditionScheduleId)(this)).MinScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
