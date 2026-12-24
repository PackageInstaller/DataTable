namespace Cfg.Cultivation
{
	public sealed class InquiryRewardBase : IMessage<InquiryRewardBase>, IMessage, IEquatable<InquiryRewardBase>, IDeepCloneable<InquiryRewardBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			UnlockBoard = 4,
			UnlockTask = 1,
			StoreNewCard = 3,
			UnlockInquiryStory = 2
		}

		private static readonly MessageParser<InquiryRewardBase> _parser = new MessageParser<InquiryRewardBase>(() => new InquiryRewardBase());

		private UnknownFieldSet _unknownFields;

		public const int UnlockBoardFieldNumber = 4;

		public const int UnlockTaskFieldNumber = 1;

		public const int StoreNewCardFieldNumber = 3;

		public const int UnlockInquiryStoryFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<InquiryRewardBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1372218489), (-1372218429))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.InquiryRewardBase.Descriptor;

		[DebuggerNonUserCode]
		public UnlockBoard UnlockBoard
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							return null;
						}
						break;
					case 1:
						return (UnlockBoard)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				InquiryRewardBase inquiryRewardBase3 = default;
				InquiryRewardBase inquiryRewardBase = default;
				int num2 = default;
				while (true)
				{
					InquiryRewardBase inquiryRewardBase2;
					int num3;
					switch (num)
					{
					case 0:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_0073;
					case 2:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							inquiryRewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						inquiryRewardBase = inquiryRewardBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						inquiryRewardBase3 = this;
						num = 0;
					}
					else
					{
						inquiryRewardBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UnlockTask UnlockTask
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
						return (UnlockTask)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				InquiryRewardBase inquiryRewardBase3 = default;
				InquiryRewardBase inquiryRewardBase = default;
				int num2 = default;
				while (true)
				{
					InquiryRewardBase inquiryRewardBase2;
					int num3;
					switch (num)
					{
					case 2:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = 1;
						goto IL_006a;
					case 0:
						{
							inquiryRewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						inquiryRewardBase = inquiryRewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						inquiryRewardBase3 = this;
						num = 1;
					}
					else
					{
						inquiryRewardBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public StoreNewCard StoreNewCard
		{
			get
			{
				int num = 0;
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
					case 1:
						return (StoreNewCard)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				InquiryRewardBase inquiryRewardBase3 = default;
				InquiryRewardBase inquiryRewardBase = default;
				int num2 = default;
				while (true)
				{
					InquiryRewardBase inquiryRewardBase2;
					int num3;
					switch (num)
					{
					case 1:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = 3;
						goto IL_005b;
					case 3:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							inquiryRewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						inquiryRewardBase = inquiryRewardBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						inquiryRewardBase3 = this;
						num = 1;
					}
					else
					{
						inquiryRewardBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UnlockInquiryStory UnlockInquiryStory
		{
			get
			{
				int num = 0;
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
					case 1:
						return (UnlockInquiryStory)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				InquiryRewardBase inquiryRewardBase3 = default;
				InquiryRewardBase inquiryRewardBase = default;
				int num2 = default;
				while (true)
				{
					InquiryRewardBase inquiryRewardBase2;
					int num3;
					switch (num)
					{
					case 2:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = 2;
						goto IL_005b;
					case 0:
						inquiryRewardBase2 = inquiryRewardBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							inquiryRewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						inquiryRewardBase = inquiryRewardBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						inquiryRewardBase3 = this;
						num = 2;
					}
					else
					{
						inquiryRewardBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public InquiryRewardBase()
		{
		}

		[DebuggerNonUserCode]
		public InquiryRewardBase(InquiryRewardBase other)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask = (Cfg.Cultivation.UnlockTask)(((Cfg.Cultivation.UnlockTask)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockTask)).Clone());
					goto IL_0129;
				case 0:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard = (Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockBoard)).Clone());
					goto IL_0129;
				case 3:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory = (Cfg.Cultivation.UnlockInquiryStory)(((Cfg.Cultivation.UnlockInquiryStory)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockInquiryStory)).Clone());
					goto IL_0129;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Cultivation.InquiryRewardBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 2:
						num = 5;
						goto end_IL_0007;
					case 3:
						num = 0;
						goto end_IL_0007;
					case 1:
						num = 3;
						goto end_IL_0007;
					case 0:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_0129;
				}
				case 5:
					((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard = (Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(other)).StoreNewCard)).Clone());
					goto IL_0129;
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0129:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public InquiryRewardBase Clone()
		{
			return new InquiryRewardBase(this);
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
			return ((Cfg.Cultivation.InquiryRewardBase)(this)).Equals((Cfg.Cultivation.InquiryRewardBase)(other as InquiryRewardBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(InquiryRewardBase other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (object.Equals(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask, ((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockTask) ? 11 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 10 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.InquiryRewardBase)(this)).ValueCase == ((Cfg.Cultivation.InquiryRewardBase)(other)).ValueCase) ? 7 : 12);
					break;
				case 13:
					num = (object.Equals(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard, ((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockBoard) ? 1 : 4);
					break;
				case 8:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 11:
					num = ((!object.Equals(((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard, ((Cfg.Cultivation.InquiryRewardBase)(other)).StoreNewCard)) ? 8 : 3);
					break;
				case 3:
					num = ((!object.Equals(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory, ((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockInquiryStory)) ? 0 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard.GetHashCode()));
					goto IL_0123;
				case 6:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						continue;
					}
					goto IL_0062;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask.GetHashCode()));
					goto IL_0062;
				case 0:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 7;
						continue;
					}
					goto IL_0174;
				case 7:
					num2 ^= ((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory.GetHashCode();
					goto IL_0174;
				case 2:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 4;
						continue;
					}
					goto IL_0123;
				case 1:
					{
						num2 ^= ((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard.GetHashCode();
						goto IL_0039;
					}
					IL_0123:
					num = 3;
					continue;
					IL_0174:
					num = 0;
					continue;
					IL_0062:
					num = 2;
					continue;
					IL_0039:
					num = 6;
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
						goto __obf_state_1030_default;
			__obf_state_1030_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard));
				goto IL_0039;
			__obf_state_1030_3:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1030_6;
				}
				goto IL_0143;
			__obf_state_1030_8:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1030_2;
				}
				goto IL_0039;
			__obf_state_1030_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory));
				goto IL_0143;
			__obf_state_1030_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1030_4;
				}
				return;
			__obf_state_1030_0:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1030_7;
				}
				goto IL_00f4;
			__obf_state_1030_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask));
				goto IL_014e;
			__obf_state_1030_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1030_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1030_9;
				}
				goto IL_014e;
			__obf_state_1030_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard));
					goto IL_00f4;
				}
			IL_014e:
				goto __obf_state_1030_3;
			IL_0039:
				goto __obf_state_1030_0;
			IL_00f4:
				goto __obf_state_1030_1;
			IL_0143:
				goto __obf_state_1030_8;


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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask))));
					goto IL_0114;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 7;
						continue;
					}
					goto IL_0114;
				case 5:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard));
					goto IL_0039;
				case 8:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 4;
						continue;
					}
					goto IL_00ab;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard))));
					goto IL_01a8;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory))));
					goto IL_00ab;
				default:
					{
						num2 = 0;
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 9;
							continue;
						}
						goto IL_01a8;
					}
					IL_01a8:
					num = 6;
					continue;
					IL_00ab:
					num = 3;
					continue;
					IL_0114:
					num = 5;
					continue;
					IL_0039:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InquiryRewardBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 9:
					((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard = (Cfg.Cultivation.StoreNewCard)(new StoreNewCard());
					goto IL_0231;
				case 5:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory = (Cfg.Cultivation.UnlockInquiryStory)(new UnlockInquiryStory());
					goto IL_0095;
				case 10:
					((Cfg.Cultivation.UnlockTask)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask)).MergeFrom((Cfg.Cultivation.UnlockTask)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockTask));
					goto IL_0127;
				case 0:
					((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard)).MergeFrom((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockBoard));
					goto IL_0127;
				case 8:
					((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard)).MergeFrom((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(other)).StoreNewCard));
					goto IL_0127;
				case 6:
					if (((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask == null)
					{
						num = 11;
						break;
					}
					goto IL_023c;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Cultivation.InquiryRewardBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.UnlockTask:
						num = 3;
						goto end_IL_0009;
					case ValueOneofCase.StoreNewCard:
						num = 12;
						goto end_IL_0009;
					case ValueOneofCase.UnlockInquiryStory:
						num = 1;
						goto end_IL_0009;
					case ValueOneofCase.None:
						num = 6;
						goto end_IL_0009;
					}
					goto IL_0127;
				}
				case 3:
					if (((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory == null)
					{
						num = 5;
						break;
					}
					goto IL_0095;
				case 2:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard = (Cfg.Cultivation.UnlockBoard)(new UnlockBoard());
					goto IL_0066;
				case 4:
					((Cfg.Cultivation.UnlockInquiryStory)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory)).MergeFrom((Cfg.Cultivation.UnlockInquiryStory)(((Cfg.Cultivation.InquiryRewardBase)(other)).UnlockInquiryStory));
					goto IL_0127;
				case 1:
					if (((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard == null)
					{
						num = 9;
						break;
					}
					goto IL_0231;
				case 12:
					if (((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard == null)
					{
						num = 2;
						break;
					}
					goto IL_0066;
				case 11:
					((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask = (Cfg.Cultivation.UnlockTask)(new UnlockTask());
					goto IL_023c;
				case 7:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0095:
					num = 4;
					break;
					IL_0066:
					num = 0;
					break;
					IL_0231:
					num = 8;
					break;
					IL_023c:
					num = 10;
					break;
					IL_0127:
					num = 7;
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
			UnlockTask unlockTask = default;
			uint num2 = default;
			UnlockInquiryStory unlockInquiryStory = default;
			UnlockBoard unlockBoard = default;
			StoreNewCard storeNewCard = default;
			while (true)
			{
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 18:
						unlockTask = new UnlockTask();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 10;
							continue;
						}
						goto IL_01fc;
					case 7:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 18);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 4:
						((Cfg.Cultivation.UnlockInquiryStory)(unlockInquiryStory)).MergeFrom((Cfg.Cultivation.UnlockInquiryStory)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory));
						goto IL_0223;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(unlockBoard));
						((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard = (Cfg.Cultivation.UnlockBoard)(unlockBoard);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(storeNewCard));
						((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard = (Cfg.Cultivation.StoreNewCard)(storeNewCard);
						break;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(unlockTask));
						((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask = (Cfg.Cultivation.UnlockTask)(unlockTask);
						break;
					case 0:
						if (num2 != (uint)18)
						{
							goto IL_0253;
						}
						num = 17;
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(unlockInquiryStory));
						((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockInquiryStory = (Cfg.Cultivation.UnlockInquiryStory)(unlockInquiryStory);
						break;
					case 10:
						((Cfg.Cultivation.UnlockTask)(unlockTask)).MergeFrom((Cfg.Cultivation.UnlockTask)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockTask));
						goto IL_01fc;
					case 15:
						((Cfg.Cultivation.StoreNewCard)(storeNewCard)).MergeFrom((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(this)).StoreNewCard));
						goto IL_0064;
					case 17:
						unlockInquiryStory = new UnlockInquiryStory();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 4;
							continue;
						}
						goto IL_0223;
					case 13:
						storeNewCard = new StoreNewCard();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 15;
							continue;
						}
						goto IL_0064;
					case 2:
						((Cfg.Cultivation.UnlockBoard)(unlockBoard)).MergeFrom((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(this)).UnlockBoard));
						goto IL_029c;
					case 1:
						if (num2 != (uint)34)
						{
							goto IL_0253;
						}
						num = 6;
						continue;
					case 11:
						num = ((num2 == (uint)(26)) ? 13 : 1);
						continue;
					case 6:
						unlockBoard = new UnlockBoard();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 2;
							continue;
						}
						goto IL_029c;
					default:
						{
							num = ((num2 <= (uint)18) ? 7 : 11);
							continue;
						}
						IL_0223:
						num = 3;
						continue;
						IL_01fc:
						num = 12;
						continue;
						IL_029c:
						num = 8;
						continue;
						IL_0064:
						num = 5;
						continue;
						IL_0253:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
