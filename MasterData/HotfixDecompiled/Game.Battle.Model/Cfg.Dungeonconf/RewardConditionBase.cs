namespace Cfg.Dungeonconf
{
	public sealed class RewardConditionBase : IMessage<RewardConditionBase>, IMessage, IEquatable<RewardConditionBase>, IDeepCloneable<RewardConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None,
			PveReward
		}

		private static readonly MessageParser<RewardConditionBase> _parser = new MessageParser<RewardConditionBase>(() => new RewardConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int PveRewardFieldNumber = 1;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<RewardConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RewardConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public PveReward PveReward
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 1:
						return (PveReward)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				RewardConditionBase rewardConditionBase3 = default;
				RewardConditionBase rewardConditionBase = default;
				int num2 = default;
				while (true)
				{
					RewardConditionBase rewardConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						rewardConditionBase2 = rewardConditionBase3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0073;
					case 0:
						rewardConditionBase2 = rewardConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							rewardConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						rewardConditionBase = rewardConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardConditionBase3 = this;
						num = 2;
					}
					else
					{
						rewardConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public RewardConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public RewardConditionBase(RewardConditionBase other)
		{
						goto __obf_state_894_default;
			__obf_state_894_default:
				this..ctor();
				if (((RewardConditionBase)(other)).ValueCase == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_894_0;
				}
				goto IL_001a;
			__obf_state_894_0:
				((RewardConditionBase)(this)).PveReward = (PveReward)(((PveReward)(((RewardConditionBase)(other)).PveReward)).Clone());
				goto IL_001a;
			__obf_state_894_2:
				{
					_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001a:
				goto __obf_state_894_2;


		}

		[DebuggerNonUserCode]
		public RewardConditionBase Clone()
		{
			return new RewardConditionBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RewardConditionBase)(this)).Equals((RewardConditionBase)(other as RewardConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(RewardConditionBase other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((RewardConditionBase)(this)).ValueCase == ((RewardConditionBase)(other)).ValueCase) ? 7 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((RewardConditionBase)(this)).PveReward, ((RewardConditionBase)(other)).PveReward) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 7:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((RewardConditionBase)(this)).PveReward.GetHashCode();
					goto IL_002e;
				case 0:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 3;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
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
						goto __obf_state_895_default;
			__obf_state_895_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_895_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RewardConditionBase)(this)).PveReward));
				goto IL_0086;
			__obf_state_895_0:
				if (_unknownFields != null)
				{
					goto __obf_state_895_1;
				}
				return;
			__obf_state_895_default:
				{
					if (valueCase_ == (ValueOneofCase)(1))
					{
						goto __obf_state_895_3;
					}
					goto IL_0086;
				}
			IL_0086:
				goto __obf_state_895_0;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RewardConditionBase)(this)).PveReward));
					goto IL_00a8;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						continue;
					}
					goto IL_00a8;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00a8:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RewardConditionBase other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_896_default;
			__obf_state_896_default:
				if (((RewardConditionBase)(other)).ValueCase == (ValueOneofCase)(1))
				{
					goto __obf_state_896_0;
				}
				goto IL_002c;
			__obf_state_896_2:
				((RewardConditionBase)(this)).PveReward = (PveReward)(new PveReward());
				goto IL_0057;
			__obf_state_896_0:
				if (((RewardConditionBase)(this)).PveReward == null)
				{
					goto __obf_state_896_2;
				}
				goto IL_0057;
			__obf_state_896_3:
				((PveReward)(((RewardConditionBase)(this)).PveReward)).MergeFrom((PveReward)(((RewardConditionBase)(other)).PveReward));
				goto IL_002c;
			__obf_state_896_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_896_4;
			IL_0057:
				goto __obf_state_896_3;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			PveReward pveReward = default;
			uint num2 = default;
			while (true)
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						((PveReward)(pveReward)).MergeFrom((PveReward)(((RewardConditionBase)(this)).PveReward));
						goto IL_0040;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 4);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						pveReward = new PveReward();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 2;
							continue;
						}
						goto IL_0040;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(pveReward));
							((RewardConditionBase)(this)).PveReward = (PveReward)(pveReward);
							break;
						}
						IL_0040:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
