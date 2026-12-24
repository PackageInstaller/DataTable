namespace Cfg.Storyreward
{
	public sealed class RewardBase : IMessage<RewardBase>, IMessage, IEquatable<RewardBase>, IDeepCloneable<RewardBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			ChangeRelation = 3,
			AddOrRemoveStatus = 4,
			RewardNone = 1,
			ChangeFans = 6,
			ChangePT = 5,
			ChangePressure = 2
		}

		private static readonly MessageParser<RewardBase> _parser = new MessageParser<RewardBase>(() => new RewardBase());

		private UnknownFieldSet _unknownFields;

		public const int ChangeRelationFieldNumber = 3;

		public const int AddOrRemoveStatusFieldNumber = 4;

		public const int RewardNoneFieldNumber = 1;

		public const int ChangeFansFieldNumber = 6;

		public const int ChangePTFieldNumber = 5;

		public const int ChangePressureFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<RewardBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.RewardBase.Descriptor;

		[DebuggerNonUserCode]
		public ChangeRelation ChangeRelation
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (ChangeRelation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 2:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 3;
						goto IL_005b;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus AddOrRemoveStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 0:
						return (AddOrRemoveStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 4;
						goto IL_0061;
					case 2:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public RewardNone RewardNone
		{
			get
			{
				int num = 1;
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
					case 0:
						return (RewardNone)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 0:
						rewardBase2 = rewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						rewardBase2 = rewardBase3;
						num3 = 1;
						goto IL_006a;
					case 2:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 1;
					}
					else
					{
						rewardBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChangeFans ChangeFans
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 0:
						return (ChangeFans)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 1:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 6;
						goto IL_005b;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChangePT ChangePT
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 0:
						return (ChangePT)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 1:
						rewardBase2 = rewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 5;
						goto IL_0064;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChangePressure ChangePressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (ChangePressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 2:
						rewardBase2 = rewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 2;
						goto IL_0064;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public RewardBase()
		{
		}

		[DebuggerNonUserCode]
		public RewardBase(RewardBase other)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Storyreward.RewardBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.None:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.ChangePT:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.ChangeRelation:
						num = 3;
						goto end_IL_0007;
					case ValueOneofCase.AddOrRemoveStatus:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.RewardNone:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.ChangePressure:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_0185;
				}
				case 7:
					((Cfg.Storyreward.RewardBase)(this)).ChangePressure = (Cfg.Storyreward.ChangePressure)(((Cfg.Storyreward.ChangePressure)(((Cfg.Storyreward.RewardBase)(other)).ChangePressure)).Clone());
					goto IL_0185;
				case 0:
					((Cfg.Storyreward.RewardBase)(this)).ChangeRelation = (Cfg.Storyreward.ChangeRelation)(((Cfg.Storyreward.ChangeRelation)(((Cfg.Storyreward.RewardBase)(other)).ChangeRelation)).Clone());
					goto IL_0185;
				case 6:
					((Cfg.Storyreward.RewardBase)(this)).RewardNone = (Cfg.Storyreward.RewardNone)(((Cfg.Storyreward.RewardNone)(((Cfg.Storyreward.RewardBase)(other)).RewardNone)).Clone());
					goto IL_0185;
				case 5:
					((Cfg.Storyreward.RewardBase)(this)).ChangePT = (Cfg.Storyreward.ChangePT)(((Cfg.Storyreward.ChangePT)(((Cfg.Storyreward.RewardBase)(other)).ChangePT)).Clone());
					goto IL_0185;
				case 3:
					((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus = (Cfg.Storyreward.AddOrRemoveStatus)(((Cfg.Storyreward.AddOrRemoveStatus)(((Cfg.Storyreward.RewardBase)(other)).AddOrRemoveStatus)).Clone());
					goto IL_0185;
				case 1:
					((Cfg.Storyreward.RewardBase)(this)).ChangeFans = (Cfg.Storyreward.ChangeFans)(((Cfg.Storyreward.ChangeFans)(((Cfg.Storyreward.RewardBase)(other)).ChangeFans)).Clone());
					goto IL_0185;
				case 4:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0185:
					num = 4;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public RewardBase Clone()
		{
			return new RewardBase(this);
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
			return ((Cfg.Storyreward.RewardBase)(this)).Equals((Cfg.Storyreward.RewardBase)(other as RewardBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(RewardBase other)
		{
			int num = ((other == null) ? 3 : 14);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 16:
					num = (object.Equals(((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus, ((Cfg.Storyreward.RewardBase)(other)).AddOrRemoveStatus) ? 11 : 4);
					break;
				case 8:
					num = ((!object.Equals(((Cfg.Storyreward.RewardBase)(this)).ChangeRelation, ((Cfg.Storyreward.RewardBase)(other)).ChangeRelation)) ? 2 : 16);
					break;
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((Cfg.Storyreward.RewardBase)(this)).ChangePressure, ((Cfg.Storyreward.RewardBase)(other)).ChangePressure) ? 5 : 10);
					break;
				case 13:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Storyreward.RewardBase)(this)).ValueCase == ((Cfg.Storyreward.RewardBase)(other)).ValueCase) ? 17 : 1);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((other != this) ? 8 : 7);
					break;
				case 0:
					num = (object.Equals(((Cfg.Storyreward.RewardBase)(this)).ChangePT, ((Cfg.Storyreward.RewardBase)(other)).ChangePT) ? 9 : 15);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 12:
					num = (object.Equals(((Cfg.Storyreward.RewardBase)(this)).ChangeFans, ((Cfg.Storyreward.RewardBase)(other)).ChangeFans) ? 0 : 13);
					break;
				case 11:
					num = (object.Equals(((Cfg.Storyreward.RewardBase)(this)).RewardNone, ((Cfg.Storyreward.RewardBase)(other)).RewardNone) ? 12 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 9:
					num2 ^= ((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus.GetHashCode();
					goto IL_00d6;
				case 13:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 0;
						continue;
					}
					goto IL_00ec;
				case 12:
					num2 ^= ((Cfg.Storyreward.RewardBase)(this)).ChangeRelation.GetHashCode();
					goto IL_00e1;
				case 0:
					num2 ^= ((Cfg.Storyreward.RewardBase)(this)).ChangePressure.GetHashCode();
					goto IL_00ec;
				case 6:
					num2 ^= ((Cfg.Storyreward.RewardBase)(this)).RewardNone.GetHashCode();
					goto IL_01c8;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.RewardBase)(this)).ChangePT.GetHashCode()));
					goto IL_01b2;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 1;
						continue;
					}
					goto IL_01b2;
				case 11:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						continue;
					}
					goto IL_00d6;
				case 10:
					num2 ^= ((Cfg.Storyreward.RewardBase)(this)).ChangeFans.GetHashCode();
					goto IL_01bd;
				case 2:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 6;
						continue;
					}
					goto IL_01c8;
				case 8:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 10;
						continue;
					}
					goto IL_01bd;
				default:
					{
						num2 = 1;
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 12;
							continue;
						}
						goto IL_00e1;
					}
					IL_00ec:
					num = 3;
					continue;
					IL_01bd:
					num = 7;
					continue;
					IL_00d6:
					num = 2;
					continue;
					IL_01b2:
					num = 13;
					continue;
					IL_01c8:
					num = 8;
					continue;
					IL_00e1:
					num = 11;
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
						goto __obf_state_408_default;
			__obf_state_408_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus));
				goto IL_0186;
			__obf_state_408_6:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_408_9;
				}
				goto IL_0096;
			__obf_state_408_2:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_408_4;
				}
				goto IL_01d1;
			__obf_state_408_5:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_408_7;
				}
				goto IL_008b;
			__obf_state_408_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangePressure));
				goto IL_01d1;
			__obf_state_408_13:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_408_8;
				}
				goto IL_0186;
			__obf_state_408_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_408_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_408_3;
				}
				goto IL_017b;
			__obf_state_408_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangePT));
				goto IL_0216;
			__obf_state_408_10:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_408_1;
				}
				goto IL_0216;
			__obf_state_408_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangeRelation));
				goto IL_0096;
			__obf_state_408_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).RewardNone));
				goto IL_017b;
			__obf_state_408_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangeFans));
				goto IL_008b;
			__obf_state_408_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_408_11;
					}
					return;
				}
			IL_01d1:
				goto __obf_state_408_6;
			IL_0216:
				goto __obf_state_408_5;
			IL_017b:
				goto __obf_state_408_2;
			IL_0186:
				goto __obf_state_408_10;
			IL_0096:
				goto __obf_state_408_13;
			IL_008b:
				goto __obf_state_408_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 7;
						continue;
					}
					goto IL_0090;
				case 1:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 6;
						continue;
					}
					goto IL_0151;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangePressure));
					goto IL_0090;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).RewardNone))));
					goto IL_0068;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus))));
					goto IL_0085;
				case 8:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 10:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						continue;
					}
					goto IL_0085;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangeRelation));
					goto IL_01e5;
				case 2:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 12;
						continue;
					}
					goto IL_0058;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangeFans));
					goto IL_0058;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyreward.RewardBase)(this)).ChangePT));
					goto IL_0151;
				default:
					{
						num2 = 0;
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 4;
							continue;
						}
						goto IL_01e5;
					}
					IL_0058:
					num = 1;
					continue;
					IL_01e5:
					num = 10;
					continue;
					IL_0090:
					num = 8;
					continue;
					IL_0151:
					num = 11;
					continue;
					IL_0085:
					num = 5;
					continue;
					IL_0068:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RewardBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 19;
			while (true)
			{
				switch (num)
				{
				case 9:
					((Cfg.Storyreward.RewardBase)(this)).ChangePressure = (Cfg.Storyreward.ChangePressure)(new ChangePressure());
					goto IL_0317;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Storyreward.RewardBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 0:
						num = 7;
						goto end_IL_0009;
					case 2:
						num = 4;
						goto end_IL_0009;
					case 1:
						num = 10;
						goto end_IL_0009;
					case 5:
						num = 1;
						goto end_IL_0009;
					case 4:
						num = 3;
						goto end_IL_0009;
					case 3:
						num = 12;
						goto end_IL_0009;
					}
					goto IL_034d;
				}
				case 0:
					((Cfg.Storyreward.ChangeFans)(((Cfg.Storyreward.RewardBase)(this)).ChangeFans)).MergeFrom((Cfg.Storyreward.ChangeFans)(((Cfg.Storyreward.RewardBase)(other)).ChangeFans));
					goto IL_034d;
				case 5:
					((Cfg.Storyreward.RewardNone)(((Cfg.Storyreward.RewardBase)(this)).RewardNone)).MergeFrom((Cfg.Storyreward.RewardNone)(((Cfg.Storyreward.RewardBase)(other)).RewardNone));
					goto IL_034d;
				case 17:
					((Cfg.Storyreward.RewardBase)(this)).ChangePT = (Cfg.Storyreward.ChangePT)(new ChangePT());
					goto IL_013e;
				case 13:
					((Cfg.Storyreward.RewardBase)(this)).ChangeRelation = (Cfg.Storyreward.ChangeRelation)(new ChangeRelation());
					goto IL_01ac;
				case 11:
					((Cfg.Storyreward.ChangePressure)(((Cfg.Storyreward.RewardBase)(this)).ChangePressure)).MergeFrom((Cfg.Storyreward.ChangePressure)(((Cfg.Storyreward.RewardBase)(other)).ChangePressure));
					goto IL_034d;
				case 10:
					if (((Cfg.Storyreward.RewardBase)(this)).ChangePressure == null)
					{
						num = 9;
						break;
					}
					goto IL_0317;
				case 16:
					((Cfg.Storyreward.ChangePT)(((Cfg.Storyreward.RewardBase)(this)).ChangePT)).MergeFrom((Cfg.Storyreward.ChangePT)(((Cfg.Storyreward.RewardBase)(other)).ChangePT));
					goto IL_034d;
				case 1:
					if (((Cfg.Storyreward.RewardBase)(this)).ChangeFans == null)
					{
						num = 18;
						break;
					}
					goto IL_0342;
				case 7:
					if (((Cfg.Storyreward.RewardBase)(this)).RewardNone == null)
					{
						num = 6;
						break;
					}
					goto IL_0232;
				case 18:
					((Cfg.Storyreward.RewardBase)(this)).ChangeFans = (Cfg.Storyreward.ChangeFans)(new ChangeFans());
					goto IL_0342;
				case 6:
					((Cfg.Storyreward.RewardBase)(this)).RewardNone = (Cfg.Storyreward.RewardNone)(new RewardNone());
					goto IL_0232;
				case 15:
					((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus = (Cfg.Storyreward.AddOrRemoveStatus)(new AddOrRemoveStatus());
					goto IL_01cd;
				case 2:
					((Cfg.Storyreward.ChangeRelation)(((Cfg.Storyreward.RewardBase)(this)).ChangeRelation)).MergeFrom((Cfg.Storyreward.ChangeRelation)(((Cfg.Storyreward.RewardBase)(other)).ChangeRelation));
					goto IL_034d;
				case 8:
					((Cfg.Storyreward.AddOrRemoveStatus)(((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus)).MergeFrom((Cfg.Storyreward.AddOrRemoveStatus)(((Cfg.Storyreward.RewardBase)(other)).AddOrRemoveStatus));
					goto IL_034d;
				case 4:
					if (((Cfg.Storyreward.RewardBase)(this)).ChangeRelation == null)
					{
						num = 13;
						break;
					}
					goto IL_01ac;
				case 3:
					if (((Cfg.Storyreward.RewardBase)(this)).ChangePT == null)
					{
						num = 17;
						break;
					}
					goto IL_013e;
				case 12:
					if (((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus == null)
					{
						num = 15;
						break;
					}
					goto IL_01cd;
				case 14:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01cd:
					num = 8;
					break;
					IL_034d:
					num = 14;
					break;
					IL_0232:
					num = 5;
					break;
					IL_0342:
					num = 0;
					break;
					IL_0317:
					num = 11;
					break;
					IL_01ac:
					num = 2;
					break;
					IL_013e:
					num = 16;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			ChangeFans changeFans = default;
			ChangePT changePT = default;
			RewardNone rewardNone = default;
			uint num2 = default;
			ChangePressure changePressure = default;
			ChangeRelation changeRelation = default;
			AddOrRemoveStatus addOrRemoveStatus = default;
			while (true)
			{
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 17:
						changeFans = new ChangeFans();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 8;
							continue;
						}
						goto IL_03ca;
					case 23:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Storyreward.ChangePT)(changePT)).MergeFrom((Cfg.Storyreward.ChangePT)(((Cfg.Storyreward.RewardBase)(this)).ChangePT));
						goto IL_012a;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(rewardNone));
						((Cfg.Storyreward.RewardBase)(this)).RewardNone = (Cfg.Storyreward.RewardNone)(rewardNone);
						break;
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 11:
						((Cfg.Storyreward.RewardNone)(rewardNone)).MergeFrom((Cfg.Storyreward.RewardNone)(((Cfg.Storyreward.RewardBase)(this)).RewardNone));
						goto IL_0252;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(changePressure));
						((Cfg.Storyreward.RewardBase)(this)).ChangePressure = (Cfg.Storyreward.ChangePressure)(changePressure);
						break;
					case 13:
						num = ((num2 == (uint)34) ? 6 : 2);
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 7 : 3);
						continue;
					case 8:
						((Cfg.Storyreward.ChangeFans)(changeFans)).MergeFrom((Cfg.Storyreward.ChangeFans)(((Cfg.Storyreward.RewardBase)(this)).ChangeFans));
						goto IL_03ca;
					case 12:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0376;
						}
						num = 17;
						continue;
					case 1:
						((Cfg.Storyreward.ChangeRelation)(changeRelation)).MergeFrom((Cfg.Storyreward.ChangeRelation)(((Cfg.Storyreward.RewardBase)(this)).ChangeRelation));
						goto IL_0222;
					case 15:
						((Cfg.Storyreward.AddOrRemoveStatus)(addOrRemoveStatus)).MergeFrom((Cfg.Storyreward.AddOrRemoveStatus)(((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus));
						goto IL_0445;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addOrRemoveStatus));
						((Cfg.Storyreward.RewardBase)(this)).AddOrRemoveStatus = (Cfg.Storyreward.AddOrRemoveStatus)(addOrRemoveStatus);
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 20 : 12);
						continue;
					case 10:
						changePressure = new ChangePressure();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 25;
							continue;
						}
						goto IL_00fb;
					case 3:
						num = ((num2 == (uint)18) ? 10 : 0);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(changeFans));
						((Cfg.Storyreward.RewardBase)(this)).ChangeFans = (Cfg.Storyreward.ChangeFans)(changeFans);
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(changePT));
						((Cfg.Storyreward.RewardBase)(this)).ChangePT = (Cfg.Storyreward.ChangePT)(changePT);
						break;
					case 20:
						changePT = new ChangePT();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 5;
							continue;
						}
						goto IL_012a;
					default:
						num = ((num2 <= (uint)(26)) ? 4 : 13);
						continue;
					case 25:
						((Cfg.Storyreward.ChangePressure)(changePressure)).MergeFrom((Cfg.Storyreward.ChangePressure)(((Cfg.Storyreward.RewardBase)(this)).ChangePressure));
						goto IL_00fb;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(changeRelation));
						((Cfg.Storyreward.RewardBase)(this)).ChangeRelation = (Cfg.Storyreward.ChangeRelation)(changeRelation);
						break;
					case 26:
						changeRelation = new ChangeRelation();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 1;
							continue;
						}
						goto IL_0222;
					case 0:
						if (num2 == (uint)(26))
						{
							num = 26;
							continue;
						}
						goto IL_0376;
					case 6:
						addOrRemoveStatus = new AddOrRemoveStatus();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 15;
							continue;
						}
						goto IL_0445;
					case 7:
						{
							rewardNone = new RewardNone();
							if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 11;
								continue;
							}
							goto IL_0252;
						}
						IL_012a:
						num = 16;
						continue;
						IL_0252:
						num = 24;
						continue;
						IL_00fb:
						num = 19;
						continue;
						IL_03ca:
						num = 14;
						continue;
						IL_0445:
						num = 21;
						continue;
						IL_0222:
						num = 9;
						continue;
						IL_0376:
						num = 23;
						continue;
					}
					break;
				}
			}
		}
	}
}
