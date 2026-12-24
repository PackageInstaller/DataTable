namespace Vcm.Protocol
{
	public sealed class FightDetailOperate : IMessage<FightDetailOperate>, IMessage, IEquatable<FightDetailOperate>, IDeepCloneable<FightDetailOperate>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightDetailOperate> _parser = new MessageParser<FightDetailOperate>(() => new FightDetailOperate());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int RoundFieldNumber = 2;

		private int round_;

		public const int ParamListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_paramList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> paramList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<FightDetailOperate> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightDetailOperate.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ParamList => paramList_;

		[DebuggerNonUserCode]
		public FightDetailOperate()
		{
		}

		[DebuggerNonUserCode]
		public FightDetailOperate(FightDetailOperate other)
			: this()
		{
			type_ = other.type_;
			round_ = other.round_;
			paramList_ = ((RepeatedField<int>)(other.paramList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightDetailOperate Clone()
		{
			return new FightDetailOperate(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightDetailOperate)(this)).Equals((FightDetailOperate)(other as FightDetailOperate));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightDetailOperate other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((FightDetailOperate)(this)).Round == ((FightDetailOperate)(other)).Round) ? 8 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = ((((FightDetailOperate)(this)).Type != ((FightDetailOperate)(other)).Type) ? 4 : 7);
					break;
				case 2:
					num = ((other != this) ? 0 : 5);
					break;
				case 8:
					num = ((!((RepeatedField<int>)(paramList_)).Equals((RepeatedField<int>)(other.paramList_))) ? 1 : 9);
					break;
				case 9:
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
					num2 ^= ((FightDetailOperate)(this)).Type.GetHashCode();
					goto IL_00dc;
				case 3:
					num2 ^= ((FightDetailOperate)(this)).Round.GetHashCode();
					goto IL_0069;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((FightDetailOperate)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00dc;
				case 1:
					num2 ^= paramList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					{
						if (((FightDetailOperate)(this)).Round != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 1;
					continue;
					IL_00dc:
					num = 2;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailOperate)(this)).Round));
					goto IL_0059;
				case 5:
					((RepeatedField<int>)(paramList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_paramList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailOperate)(this)).Type));
					break;
				default:
					if (((FightDetailOperate)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					{
						if (((FightDetailOperate)(this)).Round != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0059;
					}
					IL_0059:
					num = 5;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailOperate)(this)).Type));
					goto IL_004f;
				case 4:
					if (((FightDetailOperate)(this)).Round != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0113;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((FightDetailOperate)(this)).Round))));
					goto IL_0113;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((FightDetailOperate)(this)).Type != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004f;
				case 5:
					{
						num2 += ((RepeatedField<int>)(paramList_)).CalculateSize((FieldCodec<int>)(_repeated_paramList_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0113:
					num = 5;
					continue;
					IL_004f:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightDetailOperate other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_104_default;
			__obf_state_104_3:
				((FightDetailOperate)(this)).Round = (((FightDetailOperate)(other)).Round);
				goto IL_0069;
			__obf_state_104_1:
				if (((FightDetailOperate)(other)).Round != 0)
				{
					goto __obf_state_104_3;
				}
				goto IL_0069;
			__obf_state_104_0:
				((FightDetailOperate)(this)).Type = (((FightDetailOperate)(other)).Type);
				goto IL_0061;
			__obf_state_104_default:
				if (((FightDetailOperate)(other)).Type != 0)
				{
					goto __obf_state_104_0;
				}
				goto IL_0061;
			__obf_state_104_4:
				{
					((RepeatedField<int>)(paramList_)).Add((IEnumerable<int>)(other.paramList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0061:
				goto __obf_state_104_1;
			IL_0069:
				goto __obf_state_104_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 9:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((RepeatedField<int>)(paramList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_paramList_codec));
						break;
					case 1:
						if (num2 != (uint)(24))
						{
							num = 7;
							continue;
						}
						goto IL_0101;
					case 0:
						((FightDetailOperate)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 == (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_011e;
					case 7:
						if (num2 == (uint)(26))
						{
							goto IL_0101;
						}
						goto IL_011e;
					case 4:
						((FightDetailOperate)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 > (uint)16) ? 1 : 9);
							continue;
						}
						IL_011e:
						num = 8;
						continue;
						IL_0101:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
