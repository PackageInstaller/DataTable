namespace Cfg.Commoncondition
{
	public sealed class TeammateRelationInRange : IMessage<TeammateRelationInRange>, IMessage, IEquatable<TeammateRelationInRange>, IDeepCloneable<TeammateRelationInRange>, IBufferMessage
	{
		private static readonly MessageParser<TeammateRelationInRange> _parser = new MessageParser<TeammateRelationInRange>(() => new TeammateRelationInRange());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		public const int RelationTypeFieldNumber = 3;

		private int relationType_;

		[DebuggerNonUserCode]
		public static MessageParser<TeammateRelationInRange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TeammateRelationInRange.Descriptor;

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
		public int RelationType
		{
			get
			{
				return relationType_;
			}
			set
			{
				relationType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeammateRelationInRange()
		{
		}

		[DebuggerNonUserCode]
		public TeammateRelationInRange(TeammateRelationInRange other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			relationType_ = other.relationType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeammateRelationInRange Clone()
		{
			return new TeammateRelationInRange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TeammateRelationInRange)(this)).Equals((Cfg.Commoncondition.TeammateRelationInRange)(other as TeammateRelationInRange));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeammateRelationInRange other)
		{
			int num = ((other == null) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType == ((Cfg.Commoncondition.TeammateRelationInRange)(other)).RelationType) ? 4 : 9);
					break;
				case 3:
					num = ((other == this) ? 0 : 5);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max == ((Cfg.Commoncondition.TeammateRelationInRange)(other)).Max) ? 8 : 6);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min == ((Cfg.Commoncondition.TeammateRelationInRange)(other)).Min) ? 2 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max.GetHashCode();
					goto IL_004e;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 1:
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				case 5:
					num2 ^= ((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType.GetHashCode();
					goto IL_0091;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 6:
					{
						num2 ^= ((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min.GetHashCode();
						goto IL_0046;
					}
					IL_004e:
					num = 1;
					continue;
					IL_0091:
					num = 7;
					continue;
					IL_0046:
					num = 3;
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
						goto __obf_state_1255_default;
			__obf_state_1255_default:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min != 0)
				{
					goto __obf_state_1255_4;
				}
				goto IL_00d4;
			__obf_state_1255_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1255_7:
				if (_unknownFields != null)
				{
					goto __obf_state_1255_6;
				}
				return;
			__obf_state_1255_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType));
				goto IL_00f5;
			__obf_state_1255_0:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType != 0)
				{
					goto __obf_state_1255_2;
				}
				goto IL_00f5;
			__obf_state_1255_3:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max != 0)
				{
					goto __obf_state_1255_5;
				}
				goto IL_00a0;
			__obf_state_1255_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max));
				goto IL_00a0;
			__obf_state_1255_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min));
					goto IL_00d4;
				}
			IL_00a0:
				goto __obf_state_1255_0;
			IL_00f5:
				goto __obf_state_1255_7;
			IL_00d4:
				goto __obf_state_1255_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0043;
				case 7:
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max != 0)
					{
						num = 5;
						continue;
					}
					goto IL_004b;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType));
					goto IL_0043;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0053;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min))));
					goto IL_0053;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max));
						goto IL_004b;
					}
					IL_004b:
					num = 6;
					continue;
					IL_0053:
					num = 7;
					continue;
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeammateRelationInRange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1256_default;
			__obf_state_1256_1:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(other)).RelationType != 0)
				{
					goto __obf_state_1256_4;
				}
				goto IL_0074;
			__obf_state_1256_4:
				((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType = (((Cfg.Commoncondition.TeammateRelationInRange)(other)).RelationType);
				goto IL_0074;
			__obf_state_1256_5:
				((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min = (((Cfg.Commoncondition.TeammateRelationInRange)(other)).Min);
				goto IL_0095;
			__obf_state_1256_2:
				((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max = (((Cfg.Commoncondition.TeammateRelationInRange)(other)).Max);
				goto IL_0044;
			__obf_state_1256_6:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(other)).Max != 0)
				{
					goto __obf_state_1256_2;
				}
				goto IL_0044;
			__obf_state_1256_default:
				if (((Cfg.Commoncondition.TeammateRelationInRange)(other)).Min != 0)
				{
					goto __obf_state_1256_5;
				}
				goto IL_0095;
			__obf_state_1256_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0074:
				goto __obf_state_1256_3;
			IL_0044:
				goto __obf_state_1256_1;
			IL_0095:
				goto __obf_state_1256_6;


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
					case 7:
						((Cfg.Commoncondition.TeammateRelationInRange)(this)).RelationType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 7 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Commoncondition.TeammateRelationInRange)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 0 : 2);
						continue;
					case 6:
						((Cfg.Commoncondition.TeammateRelationInRange)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 1);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
