namespace Cfg.Commoncondition
{
	public sealed class SystemStoryConditionBase : IMessage<SystemStoryConditionBase>, IMessage, IEquatable<SystemStoryConditionBase>, IDeepCloneable<SystemStoryConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CultivationBattleEnd = 4,
			ScriptOver = 2,
			ScriptUnlock = 1,
			InquiryCompleteTimes = 3
		}

		private static readonly MessageParser<SystemStoryConditionBase> _parser = new MessageParser<SystemStoryConditionBase>(() => new SystemStoryConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int CultivationBattleEndFieldNumber = 4;

		public const int ScriptOverFieldNumber = 2;

		public const int ScriptUnlockFieldNumber = 1;

		public const int InquiryCompleteTimesFieldNumber = 3;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<SystemStoryConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[83];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => SystemStoryConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public CultivationBattleEnd CultivationBattleEnd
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
						return (CultivationBattleEnd)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				SystemStoryConditionBase systemStoryConditionBase3 = default;
				SystemStoryConditionBase systemStoryConditionBase = default;
				int num2 = default;
				while (true)
				{
					SystemStoryConditionBase systemStoryConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 4;
						goto IL_0061;
					case 3:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							systemStoryConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						systemStoryConditionBase = systemStoryConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						systemStoryConditionBase3 = this;
						num = 1;
					}
					else
					{
						systemStoryConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScriptOver ScriptOver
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
						return (ScriptOver)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				SystemStoryConditionBase systemStoryConditionBase3 = default;
				SystemStoryConditionBase systemStoryConditionBase = default;
				int num2 = default;
				while (true)
				{
					SystemStoryConditionBase systemStoryConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 2;
						goto IL_005b;
					case 3:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							systemStoryConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						systemStoryConditionBase = systemStoryConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						systemStoryConditionBase3 = this;
						num = 2;
					}
					else
					{
						systemStoryConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScriptUnlock ScriptUnlock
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
						return (ScriptUnlock)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				SystemStoryConditionBase systemStoryConditionBase3 = default;
				SystemStoryConditionBase systemStoryConditionBase = default;
				int num2 = default;
				while (true)
				{
					SystemStoryConditionBase systemStoryConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 1;
						goto IL_006a;
					case 0:
						{
							systemStoryConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						systemStoryConditionBase = systemStoryConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						systemStoryConditionBase3 = this;
						num = 1;
					}
					else
					{
						systemStoryConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public InquiryCompleteTimes InquiryCompleteTimes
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
						return (InquiryCompleteTimes)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				SystemStoryConditionBase systemStoryConditionBase3 = default;
				SystemStoryConditionBase systemStoryConditionBase = default;
				int num2 = default;
				while (true)
				{
					SystemStoryConditionBase systemStoryConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						systemStoryConditionBase2 = systemStoryConditionBase3;
						num3 = 3;
						goto IL_0064;
					case 0:
						{
							systemStoryConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						systemStoryConditionBase = systemStoryConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						systemStoryConditionBase3 = this;
						num = 1;
					}
					else
					{
						systemStoryConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public SystemStoryConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public SystemStoryConditionBase(SystemStoryConditionBase other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((SystemStoryConditionBase)(this)).ScriptOver = (ScriptOver)(((ScriptOver)(((SystemStoryConditionBase)(other)).ScriptOver)).Clone());
					goto IL_006d;
				case 5:
					((SystemStoryConditionBase)(this)).ScriptUnlock = (ScriptUnlock)(((ScriptUnlock)(((SystemStoryConditionBase)(other)).ScriptUnlock)).Clone());
					goto IL_006d;
				case 2:
					((SystemStoryConditionBase)(this)).CultivationBattleEnd = (CultivationBattleEnd)(((CultivationBattleEnd)(((SystemStoryConditionBase)(other)).CultivationBattleEnd)).Clone());
					goto IL_006d;
				case 0:
					((SystemStoryConditionBase)(this)).InquiryCompleteTimes = (InquiryCompleteTimes)(((InquiryCompleteTimes)(((SystemStoryConditionBase)(other)).InquiryCompleteTimes)).Clone());
					goto IL_006d;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((SystemStoryConditionBase)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.ScriptOver:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.ScriptUnlock:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.InquiryCompleteTimes:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 5;
						goto end_IL_0007;
					}
					goto IL_006d;
				}
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006d:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public SystemStoryConditionBase Clone()
		{
			return new SystemStoryConditionBase(this);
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
			return ((SystemStoryConditionBase)(this)).Equals((SystemStoryConditionBase)(other as SystemStoryConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(SystemStoryConditionBase other)
		{
			int num = ((other != null) ? 11 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!object.Equals(((SystemStoryConditionBase)(this)).ScriptUnlock, ((SystemStoryConditionBase)(other)).ScriptUnlock)) ? 6 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((SystemStoryConditionBase)(this)).ScriptOver, ((SystemStoryConditionBase)(other)).ScriptOver)) ? 12 : 2);
					break;
				case 10:
					return (byte)(1) != 0;
				case 3:
					num = (object.Equals(((SystemStoryConditionBase)(this)).InquiryCompleteTimes, ((SystemStoryConditionBase)(other)).InquiryCompleteTimes) ? 8 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((((SystemStoryConditionBase)(this)).ValueCase != ((SystemStoryConditionBase)(other)).ValueCase) ? 0 : 7);
					break;
				case 11:
					num = ((other != this) ? 5 : 10);
					break;
				case 12:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((SystemStoryConditionBase)(this)).CultivationBattleEnd, ((SystemStoryConditionBase)(other)).CultivationBattleEnd)) ? 1 : 13);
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
				case 6:
					num2 ^= ((SystemStoryConditionBase)(this)).ScriptUnlock.GetHashCode();
					goto IL_0123;
				case 7:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 5;
						continue;
					}
					goto IL_0061;
				case 9:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						continue;
					}
					goto IL_0123;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 5:
					num2 ^= ((SystemStoryConditionBase)(this)).InquiryCompleteTimes.GetHashCode();
					goto IL_0061;
				case 0:
					num2 ^= ((SystemStoryConditionBase)(this)).CultivationBattleEnd.GetHashCode();
					goto IL_0071;
				case 8:
					num2 ^= ((SystemStoryConditionBase)(this)).ScriptOver.GetHashCode();
					goto IL_010d;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 8;
							continue;
						}
						goto IL_010d;
					}
					IL_0123:
					num = 7;
					continue;
					IL_010d:
					num = 9;
					continue;
					IL_0061:
					num = 3;
					continue;
					IL_0071:
					num = 4;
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
						goto __obf_state_1311_default;
			__obf_state_1311_0:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1311_4;
				}
				goto IL_0161;
			__obf_state_1311_9:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1311_1;
				}
				goto IL_0156;
			__obf_state_1311_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((SystemStoryConditionBase)(this)).ScriptOver));
				goto IL_0161;
			__obf_state_1311_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((SystemStoryConditionBase)(this)).CultivationBattleEnd));
				goto IL_0156;
			__obf_state_1311_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1311_2;
				}
				goto IL_004e;
			__obf_state_1311_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((SystemStoryConditionBase)(this)).ScriptUnlock));
				goto IL_004e;
			__obf_state_1311_3:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1311_5;
				}
				goto IL_017e;
			__obf_state_1311_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1311_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((SystemStoryConditionBase)(this)).InquiryCompleteTimes));
				goto IL_017e;
			__obf_state_1311_8:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1311_7;
					}
					return;
				}
			IL_0161:
				goto __obf_state_1311_3;
			IL_0156:
				goto __obf_state_1311_8;
			IL_017e:
				goto __obf_state_1311_9;
			IL_004e:
				goto __obf_state_1311_0;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((SystemStoryConditionBase)(this)).ScriptUnlock));
					goto IL_010a;
				case 1:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 6;
						continue;
					}
					goto IL_010a;
				case 7:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_0062;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((SystemStoryConditionBase)(this)).ScriptOver));
					goto IL_0062;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 5;
						continue;
					}
					goto IL_00c5;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((SystemStoryConditionBase)(this)).InquiryCompleteTimes));
					goto IL_0167;
				case 8:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 0;
						continue;
					}
					goto IL_0167;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((SystemStoryConditionBase)(this)).CultivationBattleEnd))));
					goto IL_00c5;
				case 9:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0062:
					num = 1;
					continue;
					IL_0167:
					num = 9;
					continue;
					IL_010a:
					num = 8;
					continue;
					IL_00c5:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SystemStoryConditionBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					((SystemStoryConditionBase)(this)).ScriptUnlock = (ScriptUnlock)(new ScriptUnlock());
					goto IL_01ab;
				case 3:
					((SystemStoryConditionBase)(this)).ScriptOver = (ScriptOver)(new ScriptOver());
					goto IL_01be;
				default:
				{
					ValueOneofCase valueOneofCase = ((SystemStoryConditionBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 11;
						goto end_IL_000c;
					case 2:
						num = 4;
						goto end_IL_000c;
					case 3:
						num = 10;
						goto end_IL_000c;
					case 1:
						num = 9;
						goto end_IL_000c;
					}
					goto IL_01a0;
				}
				case 5:
					((InquiryCompleteTimes)(((SystemStoryConditionBase)(this)).InquiryCompleteTimes)).MergeFrom((InquiryCompleteTimes)(((SystemStoryConditionBase)(other)).InquiryCompleteTimes));
					goto IL_01a0;
				case 8:
					((ScriptUnlock)(((SystemStoryConditionBase)(this)).ScriptUnlock)).MergeFrom((ScriptUnlock)(((SystemStoryConditionBase)(other)).ScriptUnlock));
					goto IL_01a0;
				case 10:
					if (((SystemStoryConditionBase)(this)).CultivationBattleEnd == null)
					{
						num = 0;
						break;
					}
					goto IL_0237;
				case 0:
					((SystemStoryConditionBase)(this)).CultivationBattleEnd = (CultivationBattleEnd)(new CultivationBattleEnd());
					goto IL_0237;
				case 12:
					((CultivationBattleEnd)(((SystemStoryConditionBase)(this)).CultivationBattleEnd)).MergeFrom((CultivationBattleEnd)(((SystemStoryConditionBase)(other)).CultivationBattleEnd));
					goto IL_01a0;
				case 11:
					if (((SystemStoryConditionBase)(this)).ScriptUnlock == null)
					{
						num = 2;
						break;
					}
					goto IL_01ab;
				case 9:
					if (((SystemStoryConditionBase)(this)).ScriptOver == null)
					{
						num = 3;
						break;
					}
					goto IL_01be;
				case 1:
					((SystemStoryConditionBase)(this)).InquiryCompleteTimes = (InquiryCompleteTimes)(new InquiryCompleteTimes());
					goto IL_00e4;
				case 13:
					((ScriptOver)(((SystemStoryConditionBase)(this)).ScriptOver)).MergeFrom((ScriptOver)(((SystemStoryConditionBase)(other)).ScriptOver));
					goto IL_01a0;
				case 4:
					if (((SystemStoryConditionBase)(this)).InquiryCompleteTimes == null)
					{
						num = 1;
						break;
					}
					goto IL_00e4;
				case 7:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e4:
					num = 5;
					break;
					IL_01be:
					num = 13;
					break;
					IL_01ab:
					num = 8;
					break;
					IL_0237:
					num = 12;
					break;
					IL_01a0:
					num = 7;
					break;
					end_IL_000c:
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
			InquiryCompleteTimes inquiryCompleteTimes = default;
			uint num2 = default;
			ScriptUnlock scriptUnlock = default;
			CultivationBattleEnd cultivationBattleEnd = default;
			ScriptOver scriptOver = default;
			while (true)
			{
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 11:
						inquiryCompleteTimes = new InquiryCompleteTimes();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 8;
							continue;
						}
						goto IL_01e3;
					case 8:
						((InquiryCompleteTimes)(inquiryCompleteTimes)).MergeFrom((InquiryCompleteTimes)(((SystemStoryConditionBase)(this)).InquiryCompleteTimes));
						goto IL_01e3;
					case 12:
						if (num2 != (uint)34)
						{
							goto IL_0263;
						}
						num = 2;
						continue;
					case 18:
						scriptUnlock = new ScriptUnlock();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 5;
							continue;
						}
						goto IL_01ba;
					case 7:
						if (num2 != (uint)18)
						{
							goto IL_0263;
						}
						num = 1;
						continue;
					case 2:
						cultivationBattleEnd = new CultivationBattleEnd();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 3;
							continue;
						}
						goto IL_0064;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 16;
						continue;
					case 1:
						scriptOver = new ScriptOver();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 9;
							continue;
						}
						goto IL_021d;
					case 10:
						num = ((num2 != (uint)(26)) ? 12 : 11);
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scriptOver));
						((SystemStoryConditionBase)(this)).ScriptOver = (ScriptOver)(scriptOver);
						break;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(inquiryCompleteTimes));
						((SystemStoryConditionBase)(this)).InquiryCompleteTimes = (InquiryCompleteTimes)(inquiryCompleteTimes);
						break;
					case 5:
						((ScriptUnlock)(scriptUnlock)).MergeFrom((ScriptUnlock)(((SystemStoryConditionBase)(this)).ScriptUnlock));
						goto IL_01ba;
					case 4:
						num = ((num2 != (uint)(10)) ? 7 : 18);
						continue;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scriptUnlock));
						((SystemStoryConditionBase)(this)).ScriptUnlock = (ScriptUnlock)(scriptUnlock);
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((ScriptOver)(scriptOver)).MergeFrom((ScriptOver)(((SystemStoryConditionBase)(this)).ScriptOver));
						goto IL_021d;
					default:
						num = ((num2 <= (uint)18) ? 4 : 10);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivationBattleEnd));
						((SystemStoryConditionBase)(this)).CultivationBattleEnd = (CultivationBattleEnd)(cultivationBattleEnd);
						break;
					case 3:
						{
							((CultivationBattleEnd)(cultivationBattleEnd)).MergeFrom((CultivationBattleEnd)(((SystemStoryConditionBase)(this)).CultivationBattleEnd));
							goto IL_0064;
						}
						IL_0064:
						num = 0;
						continue;
						IL_01ba:
						num = 17;
						continue;
						IL_021d:
						num = 13;
						continue;
						IL_0263:
						num = 6;
						continue;
						IL_01e3:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
