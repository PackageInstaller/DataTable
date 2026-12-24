namespace Cfg.Achievement
{
	public sealed class CFightSubKeyClassify : IMessage<CFightSubKeyClassify>, IMessage, IEquatable<CFightSubKeyClassify>, IDeepCloneable<CFightSubKeyClassify>, IBufferMessage
	{
		private static readonly MessageParser<CFightSubKeyClassify> _parser = new MessageParser<CFightSubKeyClassify>(() => new CFightSubKeyClassify());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private EBattleSubKey iD_;

		public const int StatisticalTypeFieldNumber = 2;

		private EBattleStatisticalType statisticalType_;

		[DebuggerNonUserCode]
		public static MessageParser<CFightSubKeyClassify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CFightSubKeyClassify.Descriptor;

		[DebuggerNonUserCode]
		public EBattleSubKey ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBattleStatisticalType StatisticalType
		{
			get
			{
				return statisticalType_;
			}
			set
			{
				statisticalType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CFightSubKeyClassify()
		{
		}

		[DebuggerNonUserCode]
		public CFightSubKeyClassify(CFightSubKeyClassify other)
			: this()
		{
			iD_ = other.iD_;
			statisticalType_ = other.statisticalType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFightSubKeyClassify Clone()
		{
			return new CFightSubKeyClassify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CFightSubKeyClassify)(this)).Equals((CFightSubKeyClassify)(other as CFightSubKeyClassify));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFightSubKeyClassify other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 4 : 7);
					break;
				case 1:
					num = ((((CFightSubKeyClassify)(this)).StatisticalType == ((CFightSubKeyClassify)(other)).StatisticalType) ? 6 : 3);
					break;
				case 7:
					num = ((((CFightSubKeyClassify)(this)).ID == ((CFightSubKeyClassify)(other)).ID) ? 1 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((CFightSubKeyClassify)(this)).StatisticalType.GetHashCode();
					goto IL_00da;
				case 4:
					num2 ^= ((CFightSubKeyClassify)(this)).ID.GetHashCode();
					goto IL_00b4;
				case 5:
					if (((CFightSubKeyClassify)(this)).StatisticalType != EBattleStatisticalType.Once)
					{
						num = 3;
						continue;
					}
					goto IL_00da;
				default:
					num2 = 1;
					if (((CFightSubKeyClassify)(this)).ID != EBattleSubKey.None)
					{
						num = 4;
						continue;
					}
					goto IL_00b4;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00da:
					num = 1;
					continue;
					IL_00b4:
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
						goto __obf_state_1475_default;
			__obf_state_1475_5:
				if (((CFightSubKeyClassify)(this)).StatisticalType != EBattleStatisticalType.Once)
				{
					goto __obf_state_1475_3;
				}
				goto IL_0075;
			__obf_state_1475_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CFightSubKeyClassify)(this)).StatisticalType));
				goto IL_0075;
			__obf_state_1475_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1475_2;
				}
				return;
			__obf_state_1475_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CFightSubKeyClassify)(this)).ID));
				goto IL_00e8;
			__obf_state_1475_default:
				if (((CFightSubKeyClassify)(this)).ID != EBattleSubKey.None)
				{
					goto __obf_state_1475_1;
				}
				goto IL_00e8;
			__obf_state_1475_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00e8:
				goto __obf_state_1475_5;
			IL_0075:
				goto __obf_state_1475_0;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CFightSubKeyClassify)(this)).ID))));
					goto IL_00a8;
				default:
					num2 = 0;
					if (((CFightSubKeyClassify)(this)).ID != EBattleSubKey.None)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 5:
					if (((CFightSubKeyClassify)(this)).StatisticalType != EBattleStatisticalType.Once)
					{
						num = 3;
						continue;
					}
					goto IL_010a;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CFightSubKeyClassify)(this)).StatisticalType))));
						goto IL_010a;
					}
					IL_010a:
					num = 4;
					continue;
					IL_00a8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFightSubKeyClassify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1476_default;
			__obf_state_1476_0:
				((CFightSubKeyClassify)(this)).ID = (Cfg.Achievement.EBattleSubKey)((int)((CFightSubKeyClassify)(other)).ID);
				goto IL_0071;
			__obf_state_1476_3:
				((CFightSubKeyClassify)(this)).StatisticalType = (Cfg.Achievement.EBattleStatisticalType)((int)((CFightSubKeyClassify)(other)).StatisticalType);
				goto IL_0079;
			__obf_state_1476_default:
				if (((CFightSubKeyClassify)(other)).ID != EBattleSubKey.None)
				{
					goto __obf_state_1476_0;
				}
				goto IL_0071;
			__obf_state_1476_1:
				if (((CFightSubKeyClassify)(other)).StatisticalType != EBattleStatisticalType.Once)
				{
					goto __obf_state_1476_3;
				}
				goto IL_0079;
			__obf_state_1476_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_1476_1;
			IL_0079:
				goto __obf_state_1476_2;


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
					case 5:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 1:
						((CFightSubKeyClassify)(this)).ID = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((CFightSubKeyClassify)(this)).StatisticalType = (Cfg.Achievement.EBattleStatisticalType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
