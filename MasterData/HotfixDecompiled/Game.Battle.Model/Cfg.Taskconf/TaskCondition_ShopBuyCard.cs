namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ShopBuyCard : IMessage<TaskCondition_ShopBuyCard>, IMessage, IEquatable<TaskCondition_ShopBuyCard>, IDeepCloneable<TaskCondition_ShopBuyCard>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ShopBuyCard> _parser = new MessageParser<TaskCondition_ShopBuyCard>(() => new TaskCondition_ShopBuyCard());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishTaskTypeFieldNumber = 2;

		private int finishTaskType_;

		public const int CardQualityFieldNumber = 3;

		private int cardQuality_;

		public const int FinishNumFieldNumber = 4;

		private int finishNum_;

		public const int CardIDFieldNumber = 5;

		private int cardID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ShopBuyCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ShopBuyCard.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishTaskType
		{
			get
			{
				return finishTaskType_;
			}
			set
			{
				finishTaskType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardQuality
		{
			get
			{
				return cardQuality_;
			}
			set
			{
				cardQuality_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardID
		{
			get
			{
				return cardID_;
			}
			set
			{
				cardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ShopBuyCard()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ShopBuyCard(TaskCondition_ShopBuyCard other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishTaskType_ = other.finishTaskType_;
			cardQuality_ = other.cardQuality_;
			finishNum_ = other.finishNum_;
			cardID_ = other.cardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ShopBuyCard Clone()
		{
			return new TaskCondition_ShopBuyCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ShopBuyCard)(this)).Equals((TaskCondition_ShopBuyCard)(other as TaskCondition_ShopBuyCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ShopBuyCard other)
		{
			int num = ((other != null) ? 9 : 13);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((TaskCondition_ShopBuyCard)(this)).CardQuality == ((TaskCondition_ShopBuyCard)(other)).CardQuality) ? 4 : 10);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 1:
					num = ((((TaskCondition_ShopBuyCard)(this)).ScriptID == ((TaskCondition_ShopBuyCard)(other)).ScriptID) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((TaskCondition_ShopBuyCard)(this)).FinishNum != ((TaskCondition_ShopBuyCard)(other)).FinishNum) ? 8 : 2);
					break;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((((TaskCondition_ShopBuyCard)(this)).FinishTaskType != ((TaskCondition_ShopBuyCard)(other)).FinishTaskType) ? 11 : 12);
					break;
				case 9:
					num = ((other != this) ? 1 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((TaskCondition_ShopBuyCard)(this)).CardID != ((TaskCondition_ShopBuyCard)(other)).CardID) ? 5 : 6);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				case 1:
					num2 ^= ((TaskCondition_ShopBuyCard)(this)).FinishNum.GetHashCode();
					goto IL_0151;
				case 9:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_ShopBuyCard)(this)).CardID.GetHashCode()));
					goto IL_00f1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_ShopBuyCard)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0061;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((TaskCondition_ShopBuyCard)(this)).FinishTaskType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0059;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					num2 ^= ((TaskCondition_ShopBuyCard)(this)).CardQuality.GetHashCode();
					goto IL_0167;
				case 2:
					if (((TaskCondition_ShopBuyCard)(this)).CardID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00f1;
				case 5:
					if (((TaskCondition_ShopBuyCard)(this)).FinishNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0151;
				case 11:
					num2 ^= ((TaskCondition_ShopBuyCard)(this)).ScriptID.GetHashCode();
					goto IL_0061;
				case 3:
					num2 ^= ((TaskCondition_ShopBuyCard)(this)).FinishTaskType.GetHashCode();
					goto IL_0059;
				case 10:
					{
						if (((TaskCondition_ShopBuyCard)(this)).CardQuality != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0167;
					}
					IL_0151:
					num = 2;
					continue;
					IL_0061:
					num = 6;
					continue;
					IL_0167:
					num = 5;
					continue;
					IL_00f1:
					num = 7;
					continue;
					IL_0059:
					num = 10;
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
						goto __obf_state_161_default;
			__obf_state_161_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ShopBuyCard)(this)).FinishNum));
				goto IL_01c2;
			__obf_state_161_2:
				if (((TaskCondition_ShopBuyCard)(this)).FinishTaskType != 0)
				{
					goto __obf_state_161_4;
				}
				goto IL_0108;
			__obf_state_161_1:
				if (((TaskCondition_ShopBuyCard)(this)).FinishNum != 0)
				{
					goto __obf_state_161_5;
				}
				goto IL_01c2;
			__obf_state_161_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ShopBuyCard)(this)).CardID));
				goto IL_0136;
			__obf_state_161_3:
				if (((TaskCondition_ShopBuyCard)(this)).CardID != 0)
				{
					goto __obf_state_161_11;
				}
				goto IL_0136;
			__obf_state_161_8:
				if (_unknownFields != null)
				{
					goto __obf_state_161_10;
				}
				return;
			__obf_state_161_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ShopBuyCard)(this)).ScriptID));
				goto IL_0081;
			__obf_state_161_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ShopBuyCard)(this)).FinishTaskType));
				goto IL_0108;
			__obf_state_161_7:
				if (((TaskCondition_ShopBuyCard)(this)).CardQuality != 0)
				{
					goto __obf_state_161_9;
				}
				goto IL_00e3;
			__obf_state_161_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_161_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ShopBuyCard)(this)).CardQuality));
				goto IL_00e3;
			__obf_state_161_default:
				{
					if (((TaskCondition_ShopBuyCard)(this)).ScriptID != 0)
					{
						goto __obf_state_161_0;
					}
					goto IL_0081;
				}
			IL_00e3:
				goto __obf_state_161_1;
			IL_0081:
				goto __obf_state_161_2;
			IL_01c2:
				goto __obf_state_161_3;
			IL_0108:
				goto __obf_state_161_7;
			IL_0136:
				goto __obf_state_161_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ShopBuyCard)(this)).CardQuality))));
					goto IL_0123;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_ShopBuyCard)(this)).CardID));
					goto IL_00b4;
				case 4:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					if (((TaskCondition_ShopBuyCard)(this)).CardID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b4;
				case 6:
					if (((TaskCondition_ShopBuyCard)(this)).CardQuality != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0123;
				case 2:
					if (((TaskCondition_ShopBuyCard)(this)).FinishNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007b;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ShopBuyCard)(this)).ScriptID))));
					goto IL_00ed;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ShopBuyCard)(this)).FinishNum))));
					goto IL_007b;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ShopBuyCard)(this)).FinishTaskType))));
					goto IL_00a9;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_ShopBuyCard)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ed;
				case 1:
					{
						if (((TaskCondition_ShopBuyCard)(this)).FinishTaskType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00a9;
					}
					IL_0123:
					num = 2;
					continue;
					IL_00a9:
					num = 6;
					continue;
					IL_00ed:
					num = 1;
					continue;
					IL_007b:
					num = 0;
					continue;
					IL_00b4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ShopBuyCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_162_default;
			__obf_state_162_4:
				((TaskCondition_ShopBuyCard)(this)).CardQuality = (((TaskCondition_ShopBuyCard)(other)).CardQuality);
				goto IL_017d;
			__obf_state_162_8:
				if (((TaskCondition_ShopBuyCard)(other)).FinishTaskType != 0)
				{
					goto __obf_state_162_10;
				}
				goto IL_0172;
			__obf_state_162_3:
				((TaskCondition_ShopBuyCard)(this)).CardID = (((TaskCondition_ShopBuyCard)(other)).CardID);
				goto IL_0188;
			__obf_state_162_6:
				if (((TaskCondition_ShopBuyCard)(other)).CardID != 0)
				{
					goto __obf_state_162_3;
				}
				goto IL_0188;
			__obf_state_162_9:
				if (((TaskCondition_ShopBuyCard)(other)).CardQuality != 0)
				{
					goto __obf_state_162_4;
				}
				goto IL_017d;
			__obf_state_162_7:
				if (((TaskCondition_ShopBuyCard)(other)).FinishNum != 0)
				{
					goto __obf_state_162_0;
				}
				goto IL_015c;
			__obf_state_162_2:
				((TaskCondition_ShopBuyCard)(this)).ScriptID = (((TaskCondition_ShopBuyCard)(other)).ScriptID);
				goto IL_0150;
			__obf_state_162_10:
				((TaskCondition_ShopBuyCard)(this)).FinishTaskType = (((TaskCondition_ShopBuyCard)(other)).FinishTaskType);
				goto IL_0172;
			__obf_state_162_0:
				((TaskCondition_ShopBuyCard)(this)).FinishNum = (((TaskCondition_ShopBuyCard)(other)).FinishNum);
				goto IL_015c;
			__obf_state_162_default:
				if (((TaskCondition_ShopBuyCard)(other)).ScriptID != 0)
				{
					goto __obf_state_162_2;
				}
				goto IL_0150;
			__obf_state_162_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0150:
				goto __obf_state_162_8;
			IL_017d:
				goto __obf_state_162_7;
			IL_015c:
				goto __obf_state_162_6;
			IL_0172:
				goto __obf_state_162_9;
			IL_0188:
				goto __obf_state_162_5;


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
					case 3:
						num = ((num2 != (uint)8) ? 9 : 12);
						continue;
					case 10:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 8);
						continue;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0196;
						}
						num = 2;
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 8:
						num = ((num2 != (uint)32) ? 7 : 11);
						continue;
					case 5:
						((TaskCondition_ShopBuyCard)(this)).CardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((TaskCondition_ShopBuyCard)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((TaskCondition_ShopBuyCard)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)(40))
						{
							num = 5;
							continue;
						}
						goto IL_0196;
					case 6:
						((TaskCondition_ShopBuyCard)(this)).CardQuality = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 10 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						{
							((TaskCondition_ShopBuyCard)(this)).FinishTaskType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0196:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
