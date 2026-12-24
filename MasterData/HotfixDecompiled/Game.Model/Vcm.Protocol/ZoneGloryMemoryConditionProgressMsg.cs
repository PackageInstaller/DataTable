namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryConditionProgressMsg : IMessage<ZoneGloryMemoryConditionProgressMsg>, IMessage, IEquatable<ZoneGloryMemoryConditionProgressMsg>, IDeepCloneable<ZoneGloryMemoryConditionProgressMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryConditionProgressMsg> _parser = new MessageParser<ZoneGloryMemoryConditionProgressMsg>(() => new ZoneGloryMemoryConditionProgressMsg());

		private UnknownFieldSet _unknownFields;

		public const int ConditionIdFieldNumber = 1;

		private int conditionId_;

		public const int IsSatisfiedFieldNumber = 2;

		private bool isSatisfied_;

		public const int CurrentValueFieldNumber = 3;

		private int currentValue_;

		public const int TargetValueFieldNumber = 4;

		private int targetValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryConditionProgressMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryConditionProgressMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ConditionId
		{
			get
			{
				return conditionId_;
			}
			set
			{
				conditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsSatisfied
		{
			get
			{
				return isSatisfied_;
			}
			set
			{
				isSatisfied_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentValue
		{
			get
			{
				return currentValue_;
			}
			set
			{
				currentValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TargetValue
		{
			get
			{
				return targetValue_;
			}
			set
			{
				targetValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryConditionProgressMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryConditionProgressMsg(ZoneGloryMemoryConditionProgressMsg other)
			: this()
		{
			conditionId_ = other.conditionId_;
			isSatisfied_ = other.isSatisfied_;
			currentValue_ = other.currentValue_;
			targetValue_ = other.targetValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryConditionProgressMsg Clone()
		{
			return new ZoneGloryMemoryConditionProgressMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryConditionProgressMsg)(this)).Equals((ZoneGloryMemoryConditionProgressMsg)(other as ZoneGloryMemoryConditionProgressMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryConditionProgressMsg other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId == ((ZoneGloryMemoryConditionProgressMsg)(other)).ConditionId) ? 5 : 9);
					break;
				case 5:
					num = ((((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied != ((ZoneGloryMemoryConditionProgressMsg)(other)).IsSatisfied) ? 10 : 7);
					break;
				case 10:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue != ((ZoneGloryMemoryConditionProgressMsg)(other)).CurrentValue) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 2 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 3:
					num = ((((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue == ((ZoneGloryMemoryConditionProgressMsg)(other)).TargetValue) ? 8 : 11);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied.GetHashCode();
					goto IL_0081;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0039;
				case 6:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b1;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014d;
				case 3:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied)
					{
						num = 7;
						continue;
					}
					goto IL_0081;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue.GetHashCode()));
					goto IL_00b1;
				case 1:
					num2 ^= ((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId.GetHashCode();
					goto IL_014d;
				case 9:
					{
						num2 ^= ((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue.GetHashCode();
						goto IL_0039;
					}
					IL_0081:
					num = 5;
					continue;
					IL_0039:
					num = 6;
					continue;
					IL_014d:
					num = 3;
					continue;
					IL_00b1:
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
						goto __obf_state_919_default;
			__obf_state_919_default:
				if (((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId != 0)
				{
					goto __obf_state_919_1;
				}
				goto IL_00e9;
			__obf_state_919_3:
				if (_unknownFields != null)
				{
					goto __obf_state_919_2;
				}
				return;
			__obf_state_919_4:
				if (((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue != 0)
				{
					goto __obf_state_919_0;
				}
				goto IL_006d;
			__obf_state_919_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_919_6:
				if (((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue != 0)
				{
					goto __obf_state_919_9;
				}
				goto IL_0169;
			__obf_state_919_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId));
				goto IL_00e9;
			__obf_state_919_8:
				if (((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied)
				{
					goto __obf_state_919_7;
				}
				goto IL_0127;
			__obf_state_919_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0127;
			__obf_state_919_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue));
				goto IL_0169;
			__obf_state_919_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue));
					goto IL_006d;
				}
			IL_0127:
				goto __obf_state_919_6;
			IL_00e9:
				goto __obf_state_919_8;
			IL_0169:
				goto __obf_state_919_4;
			IL_006d:
				goto __obf_state_919_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 0:
					num2 += 2;
					goto IL_0063;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue))));
					goto IL_0130;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId))))));
					goto IL_0083;
				case 5:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0130;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue));
					goto IL_0039;
				case 3:
					if (((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0083;
					}
					IL_0063:
					num = 5;
					continue;
					IL_0083:
					num = 3;
					continue;
					IL_0130:
					num = 4;
					continue;
					IL_0039:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryConditionProgressMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_920_default;
			__obf_state_920_6:
				if (((ZoneGloryMemoryConditionProgressMsg)(other)).IsSatisfied)
				{
					goto __obf_state_920_2;
				}
				goto IL_0046;
			__obf_state_920_8:
				if (((ZoneGloryMemoryConditionProgressMsg)(other)).CurrentValue != 0)
				{
					goto __obf_state_920_0;
				}
				goto IL_0056;
			__obf_state_920_1:
				((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue = (((ZoneGloryMemoryConditionProgressMsg)(other)).TargetValue);
				goto IL_004e;
			__obf_state_920_default:
				if (((ZoneGloryMemoryConditionProgressMsg)(other)).ConditionId != 0)
				{
					goto __obf_state_920_3;
				}
				goto IL_00f8;
			__obf_state_920_3:
				((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId = (((ZoneGloryMemoryConditionProgressMsg)(other)).ConditionId);
				goto IL_00f8;
			__obf_state_920_0:
				((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue = (((ZoneGloryMemoryConditionProgressMsg)(other)).CurrentValue);
				goto IL_0056;
			__obf_state_920_2:
				((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied = ((((ZoneGloryMemoryConditionProgressMsg)(other)).IsSatisfied ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0046;
			__obf_state_920_4:
				if (((ZoneGloryMemoryConditionProgressMsg)(other)).TargetValue != 0)
				{
					goto __obf_state_920_1;
				}
				goto IL_004e;
			__obf_state_920_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0056:
				goto __obf_state_920_4;
			IL_00f8:
				goto __obf_state_920_6;
			IL_004e:
				goto __obf_state_920_7;
			IL_0046:
				goto __obf_state_920_8;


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
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 1);
						continue;
					case 8:
						((ZoneGloryMemoryConditionProgressMsg)(this)).IsSatisfied = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 5 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneGloryMemoryConditionProgressMsg)(this)).TargetValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneGloryMemoryConditionProgressMsg)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)32)
						{
							goto IL_0063;
						}
						num = 4;
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_0063;
						}
						num = 8;
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 7 : 9);
						continue;
					case 1:
						{
							((ZoneGloryMemoryConditionProgressMsg)(this)).CurrentValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0063:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
