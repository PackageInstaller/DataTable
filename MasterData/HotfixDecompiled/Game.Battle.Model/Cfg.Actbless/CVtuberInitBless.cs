namespace Cfg.Actbless
{
	public sealed class CVtuberInitBless : IMessage<CVtuberInitBless>, IMessage, IEquatable<CVtuberInitBless>, IDeepCloneable<CVtuberInitBless>, IBufferMessage
	{
		private static readonly MessageParser<CVtuberInitBless> _parser = new MessageParser<CVtuberInitBless>(() => new CVtuberInitBless());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int VtuberBlessFieldNumber = 2;

		private static readonly FieldCodec<VtuberBless> _repeated_vtuberBless_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<VtuberBless>)(VtuberBless.Parser));

		private readonly RepeatedField<VtuberBless> vtuberBless_ = new RepeatedField<VtuberBless>();

		[DebuggerNonUserCode]
		public static MessageParser<CVtuberInitBless> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CVtuberInitBless.Descriptor;

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<VtuberBless> VtuberBless => vtuberBless_;

		[DebuggerNonUserCode]
		public CVtuberInitBless()
		{
		}

		[DebuggerNonUserCode]
		public CVtuberInitBless(CVtuberInitBless other)
			: this()
		{
			actID_ = other.actID_;
			vtuberBless_ = ((RepeatedField<VtuberBless>)(other.vtuberBless_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CVtuberInitBless Clone()
		{
			return new CVtuberInitBless(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CVtuberInitBless)(this)).Equals((CVtuberInitBless)(other as CVtuberInitBless));
		}

		[DebuggerNonUserCode]
		public bool Equals(CVtuberInitBless other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((RepeatedField<VtuberBless>)(vtuberBless_)).Equals((RepeatedField<VtuberBless>)(other.vtuberBless_)) ? 5 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CVtuberInitBless)(this)).ActID == ((CVtuberInitBless)(other)).ActID) ? 6 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CVtuberInitBless)(this)).ActID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 2:
					num2 = ExprUtility.Xor((num2), (vtuberBless_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((CVtuberInitBless)(this)).ActID.GetHashCode();
						goto IL_00a6;
					}
					IL_00a6:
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
						goto __obf_state_1457_default;
			__obf_state_1457_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CVtuberInitBless)(this)).ActID));
				goto IL_00a3;
			__obf_state_1457_0:
				((RepeatedField<VtuberBless>)(vtuberBless_)).WriteTo(ref output, (FieldCodec<VtuberBless>)(_repeated_vtuberBless_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1457_1;
				}
				return;
			__obf_state_1457_default:
				if (((CVtuberInitBless)(this)).ActID != 0)
				{
					goto __obf_state_1457_3;
				}
				goto IL_00a3;
			__obf_state_1457_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a3:
				goto __obf_state_1457_0;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ((RepeatedField<VtuberBless>)(vtuberBless_)).CalculateSize((FieldCodec<VtuberBless>)(_repeated_vtuberBless_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CVtuberInitBless)(this)).ActID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CVtuberInitBless)(this)).ActID))));
						goto IL_0060;
					}
					IL_0060:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CVtuberInitBless other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1458_default;
			__obf_state_1458_default:
				if (((CVtuberInitBless)(other)).ActID != 0)
				{
					goto __obf_state_1458_1;
				}
				goto IL_0059;
			__obf_state_1458_1:
				((CVtuberInitBless)(this)).ActID = (((CVtuberInitBless)(other)).ActID);
				goto IL_0059;
			__obf_state_1458_0:
				{
					((RepeatedField<VtuberBless>)(vtuberBless_)).Add((IEnumerable<VtuberBless>)(other.vtuberBless_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1458_0;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((RepeatedField<VtuberBless>)(vtuberBless_)).AddEntriesFrom(ref input, (FieldCodec<VtuberBless>)(_repeated_vtuberBless_codec));
						break;
					case 5:
						((CVtuberInitBless)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)18) ? 4 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
