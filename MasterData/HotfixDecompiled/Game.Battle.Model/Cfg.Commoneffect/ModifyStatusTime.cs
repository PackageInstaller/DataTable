namespace Cfg.Commoneffect
{
	public sealed class ModifyStatusTime : IMessage<ModifyStatusTime>, IMessage, IEquatable<ModifyStatusTime>, IDeepCloneable<ModifyStatusTime>, IBufferMessage
	{
		private static readonly MessageParser<ModifyStatusTime> _parser = new MessageParser<ModifyStatusTime>(() => new ModifyStatusTime());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Cultivation.CopyStatusType type_;

		public const int ParamTagFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Cultivation.StatusTagType> _repeated_paramTag_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<global::Cfg.Cultivation.StatusTagType, int>)((global::Cfg.Cultivation.StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, global::Cfg.Cultivation.StatusTagType>)((int x) => (global::Cfg.Cultivation.StatusTagType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.StatusTagType> paramTag_ = new RepeatedField<global::Cfg.Cultivation.StatusTagType>();

		[DebuggerNonUserCode]
		public static MessageParser<ModifyStatusTime> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ModifyStatusTime.Descriptor;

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
		public ModifyStatusTime()
		{
		}

		[DebuggerNonUserCode]
		public ModifyStatusTime(ModifyStatusTime other)
			: this()
		{
			type_ = other.type_;
			paramTag_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModifyStatusTime Clone()
		{
			return new ModifyStatusTime(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ModifyStatusTime)(this)).Equals((Cfg.Commoneffect.ModifyStatusTime)(other as ModifyStatusTime));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModifyStatusTime other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.paramTag_))) ? 6 : 3);
					break;
				case 2:
					num = ((((Cfg.Commoneffect.ModifyStatusTime)(this)).Type != ((Cfg.Commoneffect.ModifyStatusTime)(other)).Type) ? 5 : 7);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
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
					num2 ^= paramTag_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ModifyStatusTime)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((Cfg.Commoneffect.ModifyStatusTime)(this)).Type.GetHashCode();
						goto IL_003e;
					}
					IL_003e:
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((Cfg.Commoneffect.ModifyStatusTime)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ModifyStatusTime)(this)).Type));
					break;
				}
				num = 2;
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
					num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ModifyStatusTime)(this)).Type))));
					goto IL_00b7;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.ModifyStatusTime)(this)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
						{
							num = 3;
							continue;
						}
						goto IL_00b7;
					}
					IL_00b7:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModifyStatusTime other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1091_default;
			__obf_state_1091_0:
				((Cfg.Commoneffect.ModifyStatusTime)(this)).Type = (Cfg.Cultivation.CopyStatusType)((int)((Cfg.Commoneffect.ModifyStatusTime)(other)).Type);
				goto IL_0029;
			__obf_state_1091_default:
				if (((Cfg.Commoneffect.ModifyStatusTime)(other)).Type != global::Cfg.Cultivation.CopyStatusType.EmptyPlaceholder)
				{
					goto __obf_state_1091_0;
				}
				goto IL_0029;
			__obf_state_1091_1:
				{
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.paramTag_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_1091_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((Cfg.Commoneffect.ModifyStatusTime)(this)).Type = (Cfg.Cultivation.CopyStatusType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_0064;
					case 0:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(paramTag_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_paramTag_codec));
						break;
					case 4:
						if (num2 != (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_0064;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0064:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
