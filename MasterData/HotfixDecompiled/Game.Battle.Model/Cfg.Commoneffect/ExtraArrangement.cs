namespace Cfg.Commoneffect
{
	public sealed class ExtraArrangement : IMessage<ExtraArrangement>, IMessage, IEquatable<ExtraArrangement>, IDeepCloneable<ExtraArrangement>, IBufferMessage
	{
		private static readonly MessageParser<ExtraArrangement> _parser = new MessageParser<ExtraArrangement>(() => new ExtraArrangement());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int PoolIdFieldNumber = 2;

		private int poolId_;

		[DebuggerNonUserCode]
		public static MessageParser<ExtraArrangement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((568831901), (568831959))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ExtraArrangement.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PoolId
		{
			get
			{
				return poolId_;
			}
			set
			{
				poolId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ExtraArrangement()
		{
		}

		[DebuggerNonUserCode]
		public ExtraArrangement(ExtraArrangement other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			poolId_ = other.poolId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ExtraArrangement Clone()
		{
			return new ExtraArrangement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ExtraArrangement)(this)).Equals((Cfg.Commoneffect.ExtraArrangement)(other as ExtraArrangement));
		}

		[DebuggerNonUserCode]
		public bool Equals(ExtraArrangement other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType != ((Cfg.Commoneffect.ExtraArrangement)(other)).ScheduleType) ? 4 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId == ((Cfg.Commoneffect.ExtraArrangement)(other)).PoolId) ? 6 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType.GetHashCode()));
					goto IL_004b;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_004b;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId.GetHashCode()));
						goto IL_0097;
					}
					IL_004b:
					num = 3;
					continue;
					IL_0097:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId != 0)
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_0033;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType));
					goto IL_0033;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId));
						break;
					}
					IL_0033:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e4;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_0040;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType));
					goto IL_0040;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId));
						goto IL_00e4;
					}
					IL_00e4:
					num = 2;
					continue;
					IL_0040:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ExtraArrangement other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1163_default;
			__obf_state_1163_2:
				((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId = (((Cfg.Commoneffect.ExtraArrangement)(other)).PoolId);
				goto IL_0029;
			__obf_state_1163_default:
				if (((Cfg.Commoneffect.ExtraArrangement)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1163_1;
				}
				goto IL_0061;
			__obf_state_1163_1:
				((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.ExtraArrangement)(other)).ScheduleType);
				goto IL_0061;
			__obf_state_1163_3:
				if (((Cfg.Commoneffect.ExtraArrangement)(other)).PoolId != 0)
				{
					goto __obf_state_1163_2;
				}
				goto IL_0029;
			__obf_state_1163_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_1163_4;
			IL_0061:
				goto __obf_state_1163_3;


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
					case 1:
						((Cfg.Commoneffect.ExtraArrangement)(this)).PoolId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Commoneffect.ExtraArrangement)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 1);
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
