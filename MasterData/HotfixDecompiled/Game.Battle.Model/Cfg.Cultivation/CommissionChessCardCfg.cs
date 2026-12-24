namespace Cfg.Cultivation
{
	public sealed class CommissionChessCardCfg : IMessage<CommissionChessCardCfg>, IMessage, IEquatable<CommissionChessCardCfg>, IDeepCloneable<CommissionChessCardCfg>, IBufferMessage
	{
		private static readonly MessageParser<CommissionChessCardCfg> _parser = new MessageParser<CommissionChessCardCfg>(() => new CommissionChessCardCfg());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int MinFieldNumber = 3;

		private int min_;

		public const int MaxFieldNumber = 4;

		private int max_;

		[DebuggerNonUserCode]
		public static MessageParser<CommissionChessCardCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CommissionChessCardCfg.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CommissionChessCardCfg()
		{
		}

		[DebuggerNonUserCode]
		public CommissionChessCardCfg(CommissionChessCardCfg other)
			: this()
		{
			num_ = other.num_;
			level_ = other.level_;
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CommissionChessCardCfg Clone()
		{
			return new CommissionChessCardCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CommissionChessCardCfg)(this)).Equals((Cfg.Cultivation.CommissionChessCardCfg)(other as CommissionChessCardCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CommissionChessCardCfg other)
		{
			int num = ((other != null) ? 7 : 10);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num == ((Cfg.Cultivation.CommissionChessCardCfg)(other)).Num) ? 6 : 9);
					break;
				case 6:
					num = ((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level == ((Cfg.Cultivation.CommissionChessCardCfg)(other)).Level) ? 5 : 4);
					break;
				case 7:
					num = ((other != this) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max != ((Cfg.Cultivation.CommissionChessCardCfg)(other)).Max) ? 0 : 2);
					break;
				case 5:
					num = ((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min == ((Cfg.Cultivation.CommissionChessCardCfg)(other)).Min) ? 8 : 11);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					num2 ^= ((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min.GetHashCode();
					goto IL_012d;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num.GetHashCode()));
					goto IL_0117;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level != 0)
					{
						num = 0;
						continue;
					}
					goto IL_014a;
				case 4:
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max != 0)
					{
						num = 3;
						continue;
					}
					goto IL_019a;
				case 3:
					num2 ^= ((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max.GetHashCode();
					goto IL_019a;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level.GetHashCode()));
					goto IL_014a;
				case 6:
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012d;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0117;
					}
					IL_0117:
					num = 2;
					continue;
					IL_019a:
					num = 5;
					continue;
					IL_012d:
					num = 4;
					continue;
					IL_014a:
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
						goto __obf_state_915_default;
			__obf_state_915_8:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max != 0)
				{
					goto __obf_state_915_9;
				}
				goto IL_0099;
			__obf_state_915_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min));
				goto IL_01aa;
			__obf_state_915_4:
				if (_unknownFields != null)
				{
					goto __obf_state_915_6;
				}
				return;
			__obf_state_915_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level));
				goto IL_0174;
			__obf_state_915_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max));
				goto IL_0099;
			__obf_state_915_0:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level != 0)
				{
					goto __obf_state_915_2;
				}
				goto IL_0174;
			__obf_state_915_5:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min != 0)
				{
					goto __obf_state_915_7;
				}
				goto IL_01aa;
			__obf_state_915_default:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num != 0)
				{
					goto __obf_state_915_1;
				}
				goto IL_0048;
			__obf_state_915_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_915_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num));
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_915_0;
			IL_01aa:
				goto __obf_state_915_8;
			IL_0174:
				goto __obf_state_915_5;
			IL_0099:
				goto __obf_state_915_4;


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
						num = 9;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level))))));
					goto IL_0036;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ce;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min))))));
					goto IL_01ef;
				case 8:
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01e4;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max))));
					goto IL_01e4;
				case 6:
					if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01ef;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num));
					goto IL_01ce;
				case 5:
					{
						if (((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0036;
					}
					IL_01ce:
					num = 5;
					continue;
					IL_0036:
					num = 6;
					continue;
					IL_01e4:
					num = 2;
					continue;
					IL_01ef:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CommissionChessCardCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_916_default;
			__obf_state_916_7:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Max != 0)
				{
					goto __obf_state_916_4;
				}
				goto IL_010b;
			__obf_state_916_2:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Level != 0)
				{
					goto __obf_state_916_3;
				}
				goto IL_00a4;
			__obf_state_916_6:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Min != 0)
				{
					goto __obf_state_916_0;
				}
				goto IL_0116;
			__obf_state_916_1:
				((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num = (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Num);
				goto IL_008d;
			__obf_state_916_3:
				((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level = (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Level);
				goto IL_00a4;
			__obf_state_916_0:
				((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min = (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Min);
				goto IL_0116;
			__obf_state_916_4:
				((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max = (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Max);
				goto IL_010b;
			__obf_state_916_default:
				if (((Cfg.Cultivation.CommissionChessCardCfg)(other)).Num != 0)
				{
					goto __obf_state_916_1;
				}
				goto IL_008d;
			__obf_state_916_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a4:
				goto __obf_state_916_6;
			IL_008d:
				goto __obf_state_916_2;
			IL_0116:
				goto __obf_state_916_7;
			IL_010b:
				goto __obf_state_916_5;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 6:
						((Cfg.Cultivation.CommissionChessCardCfg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Cultivation.CommissionChessCardCfg)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Cultivation.CommissionChessCardCfg)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_00c4;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 4);
						continue;
					case 10:
						((Cfg.Cultivation.CommissionChessCardCfg)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)8) ? 0 : 10);
						continue;
					default:
						num = ((num2 > (uint)16) ? 5 : 2);
						continue;
					case 0:
						{
							if (num2 == (uint)16)
							{
								num = 6;
								continue;
							}
							goto IL_00c4;
						}
						IL_00c4:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
