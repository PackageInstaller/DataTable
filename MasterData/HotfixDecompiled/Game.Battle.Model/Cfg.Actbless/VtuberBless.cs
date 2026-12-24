namespace Cfg.Actbless
{
	public sealed class VtuberBless : IMessage<VtuberBless>, IMessage, IEquatable<VtuberBless>, IDeepCloneable<VtuberBless>, IBufferMessage
	{
		private static readonly MessageParser<VtuberBless> _parser = new MessageParser<VtuberBless>(() => new VtuberBless());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int BlessCfgFieldNumber = 2;

		private static readonly FieldCodec<BlessCfg> _repeated_blessCfg_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<BlessCfg>)(BlessCfg.Parser));

		private readonly RepeatedField<BlessCfg> blessCfg_ = new RepeatedField<BlessCfg>();

		[DebuggerNonUserCode]
		public static MessageParser<VtuberBless> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => VtuberBless.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<BlessCfg> BlessCfg => blessCfg_;

		[DebuggerNonUserCode]
		public VtuberBless()
		{
		}

		[DebuggerNonUserCode]
		public VtuberBless(VtuberBless other)
			: this()
		{
			ipID_ = other.ipID_;
			blessCfg_ = ((RepeatedField<BlessCfg>)(other.blessCfg_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberBless Clone()
		{
			return new VtuberBless(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((VtuberBless)(this)).Equals((VtuberBless)(other as VtuberBless));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberBless other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<BlessCfg>)(blessCfg_)).Equals((RepeatedField<BlessCfg>)(other.blessCfg_))) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((((VtuberBless)(this)).IpID == ((VtuberBless)(other)).IpID) ? 0 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (blessCfg_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((VtuberBless)(this)).IpID.GetHashCode();
					goto IL_002e;
				default:
					num2 = 1;
					if (((VtuberBless)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_002e:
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
						goto __obf_state_1459_default;
			__obf_state_1459_default:
				if (((VtuberBless)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1459_0;
				}
				goto IL_005d;
			__obf_state_1459_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((VtuberBless)(this)).IpID));
				goto IL_005d;
			__obf_state_1459_2:
				((RepeatedField<BlessCfg>)(blessCfg_)).WriteTo(ref output, (FieldCodec<BlessCfg>)(_repeated_blessCfg_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1459_1;
				}
				return;
			__obf_state_1459_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005d:
				goto __obf_state_1459_2;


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
				case 0:
					num2 += ((RepeatedField<BlessCfg>)(blessCfg_)).CalculateSize((FieldCodec<BlessCfg>)(_repeated_blessCfg_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((VtuberBless)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0066;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((VtuberBless)(this)).IpID))));
						goto IL_0066;
					}
					IL_0066:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberBless other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1460_default;
			__obf_state_1460_default:
				if (((VtuberBless)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1460_1;
				}
				goto IL_0024;
			__obf_state_1460_1:
				((VtuberBless)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((VtuberBless)(other)).IpID);
				goto IL_0024;
			__obf_state_1460_0:
				{
					((RepeatedField<BlessCfg>)(blessCfg_)).Add((IEnumerable<BlessCfg>)(other.blessCfg_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1460_0;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)18) ? 3 : 2);
						continue;
					case 2:
						((RepeatedField<BlessCfg>)(blessCfg_)).AddEntriesFrom(ref input, (FieldCodec<BlessCfg>)(_repeated_blessCfg_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 4);
						continue;
					case 0:
						((VtuberBless)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
