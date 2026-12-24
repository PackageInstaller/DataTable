namespace Cfg.Commoneffect
{
	public sealed class CopyStatus : IMessage<CopyStatus>, IMessage, IEquatable<CopyStatus>, IDeepCloneable<CopyStatus>, IBufferMessage
	{
		private static readonly MessageParser<CopyStatus> _parser = new MessageParser<CopyStatus>(() => new CopyStatus());

		private UnknownFieldSet _unknownFields;

		public const int CopyTypeFieldNumber = 1;

		private global::Cfg.Cultivation.CopyStatusType copyType_;

		public const int CopyParamTagFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Cultivation.StatusTagType> _repeated_copyParamTag_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<global::Cfg.Cultivation.StatusTagType, int>)((global::Cfg.Cultivation.StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, global::Cfg.Cultivation.StatusTagType>)((int x) => (global::Cfg.Cultivation.StatusTagType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.StatusTagType> copyParamTag_ = new RepeatedField<global::Cfg.Cultivation.StatusTagType>();

		public const int CopyParamIndexFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_copyParamIndex_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> copyParamIndex_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CopyStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.CopyStatus.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.CopyStatusType CopyType
		{
			get
			{
				return copyType_;
			}
			set
			{
				copyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Cultivation.StatusTagType> CopyParamTag => copyParamTag_;

		[DebuggerNonUserCode]
		public RepeatedField<int> CopyParamIndex => copyParamIndex_;

		[DebuggerNonUserCode]
		public CopyStatus()
		{
		}

		[DebuggerNonUserCode]
		public CopyStatus(CopyStatus other)
			: this()
		{
			copyType_ = other.copyType_;
			copyParamTag_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.copyParamTag_)).Clone();
			copyParamIndex_ = ((RepeatedField<int>)(other.copyParamIndex_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CopyStatus Clone()
		{
			return new CopyStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.CopyStatus)(this)).Equals((Cfg.Commoneffect.CopyStatus)(other as CopyStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(CopyStatus other)
		{
			int num = ((other != null) ? 9 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 1 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 7:
					num = (((RepeatedField<int>)(copyParamIndex_)).Equals((RepeatedField<int>)(other.copyParamIndex_)) ? 8 : 2);
					break;
				case 3:
					num = ((!((RepeatedField<Cfg.Cultivation.StatusTagType>)(copyParamTag_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.copyParamTag_))) ? 5 : 7);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.CopyStatus)(this)).CopyType != ((Cfg.Commoneffect.CopyStatus)(other)).CopyType) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 8:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (copyParamTag_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (copyParamIndex_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.CopyStatus)(this)).CopyType.GetHashCode();
					goto IL_00ba;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.CopyStatus)(this)).CopyType != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
						{
							num = 3;
							continue;
						}
						goto IL_00ba;
					}
					IL_00ba:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(copyParamTag_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_copyParamTag_codec));
					((RepeatedField<int>)(copyParamIndex_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_copyParamIndex_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CopyStatus)(this)).CopyType));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Commoneffect.CopyStatus)(this)).CopyType != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(copyParamTag_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_copyParamTag_codec));
					num2 += ((RepeatedField<int>)(copyParamIndex_)).CalculateSize((FieldCodec<int>)(_repeated_copyParamIndex_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.CopyStatus)(this)).CopyType != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CopyStatus)(this)).CopyType))));
						goto IL_00a4;
					}
					IL_00a4:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CopyStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1067_default;
			__obf_state_1067_default:
				if (((Cfg.Commoneffect.CopyStatus)(other)).CopyType != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
				{
					goto __obf_state_1067_2;
				}
				goto IL_003c;
			__obf_state_1067_2:
				((Cfg.Commoneffect.CopyStatus)(this)).CopyType = (Cfg.Cultivation.CopyStatusType)((int)((Cfg.Commoneffect.CopyStatus)(other)).CopyType);
				goto IL_003c;
			__obf_state_1067_0:
				{
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(copyParamTag_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.copyParamTag_));
					((RepeatedField<int>)(copyParamIndex_)).Add((IEnumerable<int>)(other.copyParamIndex_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_1067_0;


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
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					case 2:
						((Cfg.Commoneffect.CopyStatus)(this)).CopyType = (Cfg.Cultivation.CopyStatusType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						if (num2 == (uint)16)
						{
							goto IL_00b5;
						}
						goto IL_00c0;
					default:
						num = ((num2 > (uint)16) ? 6 : 5);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)18)
						{
							num = 10;
							continue;
						}
						goto IL_00b5;
					case 10:
						if (num2 != (uint)(24))
						{
							num = 0;
							continue;
						}
						goto IL_0163;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 7:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(copyParamTag_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_copyParamTag_codec));
						break;
					case 0:
						if (num2 != (uint)(26))
						{
							goto IL_00c0;
						}
						goto IL_0163;
					case 3:
						{
							((RepeatedField<int>)(copyParamIndex_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_copyParamIndex_codec));
							break;
						}
						IL_00c0:
						num = 9;
						continue;
						IL_0163:
						num = 3;
						continue;
						IL_00b5:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
