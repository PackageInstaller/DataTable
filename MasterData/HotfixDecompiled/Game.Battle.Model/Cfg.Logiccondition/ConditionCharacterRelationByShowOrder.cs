namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterRelationByShowOrder : IMessage<ConditionCharacterRelationByShowOrder>, IMessage, IEquatable<ConditionCharacterRelationByShowOrder>, IDeepCloneable<ConditionCharacterRelationByShowOrder>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterRelationByShowOrder> _parser = new MessageParser<ConditionCharacterRelationByShowOrder>(() => new ConditionCharacterRelationByShowOrder());

		private UnknownFieldSet _unknownFields;

		public const int ShowOrderFieldNumber = 1;

		private int showOrder_;

		public const int TargetShowOrderFieldNumber = 2;

		private int targetShowOrder_;

		public const int MinRelationFieldNumber = 3;

		private int minRelation_;

		public const int MaxRelationFieldNumber = 4;

		private int maxRelation_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterRelationByShowOrder> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterRelationByShowOrder.Descriptor;

		[DebuggerNonUserCode]
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TargetShowOrder
		{
			get
			{
				return targetShowOrder_;
			}
			set
			{
				targetShowOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinRelation
		{
			get
			{
				return minRelation_;
			}
			set
			{
				minRelation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxRelation
		{
			get
			{
				return maxRelation_;
			}
			set
			{
				maxRelation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByShowOrder()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByShowOrder(ConditionCharacterRelationByShowOrder other)
			: this()
		{
			showOrder_ = other.showOrder_;
			targetShowOrder_ = other.targetShowOrder_;
			minRelation_ = other.minRelation_;
			maxRelation_ = other.maxRelation_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByShowOrder Clone()
		{
			return new ConditionCharacterRelationByShowOrder(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).Equals((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other as ConditionCharacterRelationByShowOrder));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterRelationByShowOrder other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation != ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MinRelation) ? 1 : 0);
					break;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder == ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).TargetShowOrder) ? 8 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation != ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MaxRelation) ? 6 : 10);
					break;
				case 7:
					num = ((other != this) ? 5 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder != ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).ShowOrder) ? 11 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 10:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation.GetHashCode();
					goto IL_0041;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder.GetHashCode()));
					goto IL_017c;
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0101;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder.GetHashCode()));
					goto IL_0153;
				case 9:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation.GetHashCode();
					goto IL_0101;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder != 0)
					{
						num = 0;
						continue;
					}
					goto IL_017c;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0153;
					}
					IL_0153:
					num = 6;
					continue;
					IL_0041:
					num = 3;
					continue;
					IL_0101:
					num = 1;
					continue;
					IL_017c:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation));
					goto IL_0137;
				default:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder != 0)
					{
						num = 7;
						continue;
					}
					goto IL_004e;
				case 8:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0137;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder));
					break;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation));
					goto IL_0121;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder));
					goto IL_004e;
				case 0:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_004e:
					num = 0;
					continue;
					IL_0121:
					num = 3;
					continue;
					IL_0137:
					num = 6;
					continue;
				}
				num = 8;
			}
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
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01ca;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation));
					goto IL_01ca;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder));
					goto IL_01e0;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01e0;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01bf;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation))));
					goto IL_004e;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder))));
					goto IL_01bf;
				case 4:
					{
						if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation != 0)
						{
							num = 9;
							continue;
						}
						goto IL_004e;
					}
					IL_01e0:
					num = 6;
					continue;
					IL_004e:
					num = 5;
					continue;
					IL_01bf:
					num = 4;
					continue;
					IL_01ca:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterRelationByShowOrder other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_756_default;
			__obf_state_756_7:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MaxRelation != 0)
				{
					goto __obf_state_756_1;
				}
				goto IL_00a1;
			__obf_state_756_6:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).TargetShowOrder != 0)
				{
					goto __obf_state_756_3;
				}
				goto IL_00eb;
			__obf_state_756_1:
				((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation = (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MaxRelation);
				goto IL_00a1;
			__obf_state_756_8:
				((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation = (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MinRelation);
				goto IL_00ca;
			__obf_state_756_3:
				((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder = (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).TargetShowOrder);
				goto IL_00eb;
			__obf_state_756_default:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).ShowOrder != 0)
				{
					goto __obf_state_756_2;
				}
				goto IL_003a;
			__obf_state_756_2:
				((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).ShowOrder);
				goto IL_003a;
			__obf_state_756_5:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(other)).MinRelation != 0)
				{
					goto __obf_state_756_8;
				}
				goto IL_00ca;
			__obf_state_756_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00eb:
				goto __obf_state_756_5;
			IL_003a:
				goto __obf_state_756_6;
			IL_00ca:
				goto __obf_state_756_7;
			IL_00a1:
				goto __obf_state_756_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 9:
						((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)(24)) ? 7 : 8);
						continue;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_0128;
						}
						num = 0;
						continue;
					case 7:
						((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 4 : 6);
						continue;
					case 0:
						((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)32)
						{
							num = 10;
							continue;
						}
						goto IL_0128;
					case 10:
						((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)8) ? 2 : 9);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0128:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
