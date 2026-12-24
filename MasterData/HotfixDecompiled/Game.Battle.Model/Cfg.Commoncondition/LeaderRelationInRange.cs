namespace Cfg.Commoncondition
{
	public sealed class LeaderRelationInRange : IMessage<LeaderRelationInRange>, IMessage, IEquatable<LeaderRelationInRange>, IDeepCloneable<LeaderRelationInRange>, IBufferMessage
	{
		private static readonly MessageParser<LeaderRelationInRange> _parser = new MessageParser<LeaderRelationInRange>(() => new LeaderRelationInRange());

		private UnknownFieldSet _unknownFields;

		public const int MinFieldNumber = 1;

		private int min_;

		public const int MaxFieldNumber = 2;

		private int max_;

		[DebuggerNonUserCode]
		public static MessageParser<LeaderRelationInRange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1719841873), (-1719841917))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.LeaderRelationInRange.Descriptor;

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
		public LeaderRelationInRange()
		{
		}

		[DebuggerNonUserCode]
		public LeaderRelationInRange(LeaderRelationInRange other)
			: this()
		{
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LeaderRelationInRange Clone()
		{
			return new LeaderRelationInRange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.LeaderRelationInRange)(this)).Equals((Cfg.Commoncondition.LeaderRelationInRange)(other as LeaderRelationInRange));
		}

		[DebuggerNonUserCode]
		public bool Equals(LeaderRelationInRange other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min == ((Cfg.Commoncondition.LeaderRelationInRange)(other)).Min) ? 7 : 1);
					break;
				case 7:
					num = ((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max != ((Cfg.Commoncondition.LeaderRelationInRange)(other)).Max) ? 0 : 2);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other == this) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min.GetHashCode()));
					goto IL_00ba;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ba;
				case 1:
					if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max.GetHashCode()));
						goto IL_00a4;
					}
					IL_00a4:
					num = 0;
					continue;
					IL_00ba:
					num = 1;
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
						goto __obf_state_1257_default;
			__obf_state_1257_1:
				if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max != 0)
				{
					goto __obf_state_1257_2;
				}
				goto IL_009f;
			__obf_state_1257_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1257_4;
				}
				return;
			__obf_state_1257_default:
				if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min != 0)
				{
					goto __obf_state_1257_3;
				}
				goto IL_002e;
			__obf_state_1257_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min));
				goto IL_002e;
			__obf_state_1257_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1257_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max));
					goto IL_009f;
				}
			IL_002e:
				goto __obf_state_1257_1;
			IL_009f:
				goto __obf_state_1257_0;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 1:
					if (((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f5;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max))));
					goto IL_00f5;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min));
					goto IL_0052;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0052:
					num = 1;
					continue;
					IL_00f5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LeaderRelationInRange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1258_default;
			__obf_state_1258_2:
				((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max = (((Cfg.Commoncondition.LeaderRelationInRange)(other)).Max);
				goto IL_0067;
			__obf_state_1258_3:
				((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min = (((Cfg.Commoncondition.LeaderRelationInRange)(other)).Min);
				goto IL_006f;
			__obf_state_1258_default:
				if (((Cfg.Commoncondition.LeaderRelationInRange)(other)).Min != 0)
				{
					goto __obf_state_1258_3;
				}
				goto IL_006f;
			__obf_state_1258_0:
				if (((Cfg.Commoncondition.LeaderRelationInRange)(other)).Max != 0)
				{
					goto __obf_state_1258_2;
				}
				goto IL_0067;
			__obf_state_1258_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_1258_4;
			IL_006f:
				goto __obf_state_1258_0;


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
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Commoncondition.LeaderRelationInRange)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((Cfg.Commoncondition.LeaderRelationInRange)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
