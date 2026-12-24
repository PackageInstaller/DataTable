namespace Cfg.Commoneffect
{
	public sealed class AuraCopyStatusWhenGetNewToOther : IMessage<AuraCopyStatusWhenGetNewToOther>, IMessage, IEquatable<AuraCopyStatusWhenGetNewToOther>, IDeepCloneable<AuraCopyStatusWhenGetNewToOther>, IBufferMessage
	{
		private static readonly MessageParser<AuraCopyStatusWhenGetNewToOther> _parser = new MessageParser<AuraCopyStatusWhenGetNewToOther>(() => new AuraCopyStatusWhenGetNewToOther());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Cultivation.CopyStatusType type_;

		public const int ParamTagFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Cultivation.StatusTagType> _repeated_paramTag_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<global::Cfg.Cultivation.StatusTagType, int>)((global::Cfg.Cultivation.StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, global::Cfg.Cultivation.StatusTagType>)((int x) => (global::Cfg.Cultivation.StatusTagType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.StatusTagType> paramTag_ = new RepeatedField<global::Cfg.Cultivation.StatusTagType>();

		public const int NumFieldNumber = 3;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<AuraCopyStatusWhenGetNewToOther> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.CopyStatusType Type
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
		public RepeatedField<global::Cfg.Cultivation.StatusTagType> ParamTag => paramTag_;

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
		public AuraCopyStatusWhenGetNewToOther()
		{
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewToOther(AuraCopyStatusWhenGetNewToOther other)
			: this()
		{
			type_ = other.type_;
			paramTag_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_)).Clone();
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewToOther Clone()
		{
			return new AuraCopyStatusWhenGetNewToOther(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Equals((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other as AuraCopyStatusWhenGetNewToOther));
		}

		[DebuggerNonUserCode]
		public bool Equals(AuraCopyStatusWhenGetNewToOther other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type == ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Type) ? 5 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num != ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Num) ? 9 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 6 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((!((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_))) ? 7 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					num2 ^= ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num.GetHashCode();
					goto IL_003e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_009a;
				case 5:
					num2 ^= paramTag_.GetHashCode();
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 ^= ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type.GetHashCode();
						goto IL_009a;
					}
					IL_009a:
					num = 5;
					continue;
					IL_003e:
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
						goto __obf_state_1098_default;
			__obf_state_1098_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1098_3;
				}
				return;
			__obf_state_1098_1:
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
				if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num != 0)
				{
					goto __obf_state_1098_2;
				}
				goto IL_00ed;
			__obf_state_1098_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1098_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num));
				goto IL_00ed;
			__obf_state_1098_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type));
				goto IL_00e2;
			__obf_state_1098_default:
				{
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						goto __obf_state_1098_4;
					}
					goto IL_00e2;
				}
			IL_00ed:
				goto __obf_state_1098_5;
			IL_00e2:
				goto __obf_state_1098_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type));
					goto IL_0075;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num));
						goto IL_006d;
					}
					IL_006d:
					num = 4;
					continue;
					IL_0075:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AuraCopyStatusWhenGetNewToOther other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1099_default;
			__obf_state_1099_default:
				if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
				{
					goto __obf_state_1099_2;
				}
				goto IL_0048;
			__obf_state_1099_2:
				((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type = (Cfg.Cultivation.CopyStatusType)((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Type);
				goto IL_0048;
			__obf_state_1099_3:
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.paramTag_));
				if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Num != 0)
				{
					goto __obf_state_1099_1;
				}
				goto IL_0069;
			__obf_state_1099_1:
				((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num = (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(other)).Num);
				goto IL_0069;
			__obf_state_1099_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_1099_3;
			IL_0069:
				goto __obf_state_1099_4;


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
					case 1:
						num = ((num2 == (uint)8) ? 7 : 8);
						continue;
					case 9:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
						break;
					case 8:
						if (num2 == (uint)16)
						{
							goto IL_0133;
						}
						goto IL_0154;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 1 : 6);
						continue;
					case 5:
						((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(this)).Type = (Cfg.Cultivation.CopyStatusType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0133;
					case 0:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 5;
							continue;
						}
						goto IL_0154;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0154:
						num = 2;
						continue;
						IL_0133:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
