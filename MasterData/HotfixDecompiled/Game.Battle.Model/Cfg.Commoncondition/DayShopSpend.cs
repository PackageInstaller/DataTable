namespace Cfg.Commoncondition
{
	public sealed class DayShopSpend : IMessage<DayShopSpend>, IMessage, IEquatable<DayShopSpend>, IDeepCloneable<DayShopSpend>, IBufferMessage
	{
		private static readonly MessageParser<DayShopSpend> _parser = new MessageParser<DayShopSpend>(() => new DayShopSpend());

		private UnknownFieldSet _unknownFields;

		public const int CompareTypeFieldNumber = 1;

		private int compareType_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<DayShopSpend> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.DayShopSpend.Descriptor;

		[DebuggerNonUserCode]
		public int CompareType
		{
			get
			{
				return compareType_;
			}
			set
			{
				compareType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DayShopSpend()
		{
		}

		[DebuggerNonUserCode]
		public DayShopSpend(DayShopSpend other)
			: this()
		{
			compareType_ = other.compareType_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DayShopSpend Clone()
		{
			return new DayShopSpend(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.DayShopSpend)(this)).Equals((Cfg.Commoncondition.DayShopSpend)(other as DayShopSpend));
		}

		[DebuggerNonUserCode]
		public bool Equals(DayShopSpend other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.DayShopSpend)(this)).Count == ((Cfg.Commoncondition.DayShopSpend)(other)).Count) ? 3 : 4);
					break;
				case 1:
					num = ((((Cfg.Commoncondition.DayShopSpend)(this)).CompareType == ((Cfg.Commoncondition.DayShopSpend)(other)).CompareType) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 7 : 1);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.DayShopSpend)(this)).CompareType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0091;
				case 2:
					num2 ^= ((Cfg.Commoncondition.DayShopSpend)(this)).Count.GetHashCode();
					goto IL_0072;
				case 1:
					if (((Cfg.Commoncondition.DayShopSpend)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.DayShopSpend)(this)).CompareType.GetHashCode()));
					goto IL_0091;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0091:
					num = 1;
					continue;
					IL_0072:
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
						goto __obf_state_1271_default;
			__obf_state_1271_default:
				if (((Cfg.Commoncondition.DayShopSpend)(this)).CompareType != 0)
				{
					goto __obf_state_1271_0;
				}
				goto IL_008d;
			__obf_state_1271_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayShopSpend)(this)).Count));
				goto IL_0035;
			__obf_state_1271_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1271_5;
				}
				return;
			__obf_state_1271_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DayShopSpend)(this)).CompareType));
				goto IL_008d;
			__obf_state_1271_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1271_2:
				{
					if (((Cfg.Commoncondition.DayShopSpend)(this)).Count != 0)
					{
						goto __obf_state_1271_1;
					}
					goto IL_0035;
				}
			IL_008d:
				goto __obf_state_1271_2;
			IL_0035:
				goto __obf_state_1271_3;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayShopSpend)(this)).Count));
					goto IL_00a5;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DayShopSpend)(this)).CompareType));
					goto IL_00e6;
				case 4:
					if (((Cfg.Commoncondition.DayShopSpend)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a5;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.DayShopSpend)(this)).CompareType != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00e6;
					}
					IL_00a5:
					num = 2;
					continue;
					IL_00e6:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DayShopSpend other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1272_default;
			__obf_state_1272_0:
				if (((Cfg.Commoncondition.DayShopSpend)(other)).Count != 0)
				{
					goto __obf_state_1272_2;
				}
				goto IL_0027;
			__obf_state_1272_1:
				((Cfg.Commoncondition.DayShopSpend)(this)).CompareType = (((Cfg.Commoncondition.DayShopSpend)(other)).CompareType);
				goto IL_0076;
			__obf_state_1272_default:
				if (((Cfg.Commoncondition.DayShopSpend)(other)).CompareType != 0)
				{
					goto __obf_state_1272_1;
				}
				goto IL_0076;
			__obf_state_1272_2:
				((Cfg.Commoncondition.DayShopSpend)(this)).Count = (((Cfg.Commoncondition.DayShopSpend)(other)).Count);
				goto IL_0027;
			__obf_state_1272_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_1272_3;
			IL_0076:
				goto __obf_state_1272_0;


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
					case 1:
						((Cfg.Commoncondition.DayShopSpend)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 5:
						((Cfg.Commoncondition.DayShopSpend)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
