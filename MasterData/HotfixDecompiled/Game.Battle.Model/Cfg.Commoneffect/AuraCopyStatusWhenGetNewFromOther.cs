namespace Cfg.Commoneffect
{
	public sealed class AuraCopyStatusWhenGetNewFromOther : IMessage<AuraCopyStatusWhenGetNewFromOther>, IMessage, IEquatable<AuraCopyStatusWhenGetNewFromOther>, IDeepCloneable<AuraCopyStatusWhenGetNewFromOther>, IBufferMessage
	{
		private static readonly MessageParser<AuraCopyStatusWhenGetNewFromOther> _parser = new MessageParser<AuraCopyStatusWhenGetNewFromOther>(() => new AuraCopyStatusWhenGetNewFromOther());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Cultivation.CopyStatusType type_;

		public const int ParamTagFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Cultivation.StatusTagType> _repeated_paramTag_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<global::Cfg.Cultivation.StatusTagType, int>)((global::Cfg.Cultivation.StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, global::Cfg.Cultivation.StatusTagType>)((int x) => (global::Cfg.Cultivation.StatusTagType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.StatusTagType> paramTag_ = new RepeatedField<global::Cfg.Cultivation.StatusTagType>();

		[DebuggerNonUserCode]
		public static MessageParser<AuraCopyStatusWhenGetNewFromOther> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther.Descriptor;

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
		public AuraCopyStatusWhenGetNewFromOther()
		{
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewFromOther(AuraCopyStatusWhenGetNewFromOther other)
			: this()
		{
			type_ = other.type_;
			paramTag_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewFromOther Clone()
		{
			return new AuraCopyStatusWhenGetNewFromOther(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Equals((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(other as AuraCopyStatusWhenGetNewFromOther));
		}

		[DebuggerNonUserCode]
		public bool Equals(AuraCopyStatusWhenGetNewFromOther other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 5 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type == ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(other)).Type) ? 6 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_)) ? 3 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type.GetHashCode();
					goto IL_0046;
				case 3:
					num2 = ExprUtility.Xor((num2), (paramTag_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
						{
							num = 0;
							continue;
						}
						goto IL_0046;
					}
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
						goto __obf_state_1100_default;
			__obf_state_1100_3:
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1100_0;
				}
				return;
			__obf_state_1100_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1100_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type));
				goto IL_001e;
			__obf_state_1100_default:
				{
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						goto __obf_state_1100_2;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1100_3;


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
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type))));
					goto IL_008d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_008d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AuraCopyStatusWhenGetNewFromOther other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1101_default;
			__obf_state_1101_1:
				((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type = (Cfg.Cultivation.CopyStatusType)((int)((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(other)).Type);
				goto IL_0048;
			__obf_state_1101_default:
				if (((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(other)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
				{
					goto __obf_state_1101_1;
				}
				goto IL_0048;
			__obf_state_1101_0:
				{
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.paramTag_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_1101_0;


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
					case 5:
						if (num2 != (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_0032;
					case 4:
						((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(this)).Type = (Cfg.Cultivation.CopyStatusType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
						break;
					case 0:
						if (num2 != (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_0032;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 6;
							continue;
						}
						IL_0032:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
