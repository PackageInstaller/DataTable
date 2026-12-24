namespace Cfg.Svrglobalconf
{
	public sealed class CSvrPlayerStateConf : IMessage<CSvrPlayerStateConf>, IMessage, IEquatable<CSvrPlayerStateConf>, IDeepCloneable<CSvrPlayerStateConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrPlayerStateConf> _parser = new MessageParser<CSvrPlayerStateConf>(() => new CSvrPlayerStateConf());

		private UnknownFieldSet _unknownFields;

		public const int StateFieldNumber = 1;

		private int state_;

		public const int ProtectTimeFieldNumber = 2;

		private int protectTime_;

		public const int ToStateListFieldNumber = 3;

		private static readonly FieldCodec<ToState> _repeated_toStateList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ToState>)(ToState.Parser));

		private readonly RepeatedField<ToState> toStateList_ = new RepeatedField<ToState>();

		[DebuggerNonUserCode]
		public static MessageParser<CSvrPlayerStateConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrPlayerStateConf.Descriptor;

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ProtectTime
		{
			get
			{
				return protectTime_;
			}
			set
			{
				protectTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ToState> ToStateList => toStateList_;

		[DebuggerNonUserCode]
		public CSvrPlayerStateConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrPlayerStateConf(CSvrPlayerStateConf other)
			: this()
		{
			state_ = other.state_;
			protectTime_ = other.protectTime_;
			toStateList_ = ((RepeatedField<ToState>)(other.toStateList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrPlayerStateConf Clone()
		{
			return new CSvrPlayerStateConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrPlayerStateConf)(this)).Equals((CSvrPlayerStateConf)(other as CSvrPlayerStateConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrPlayerStateConf other)
		{
			int num = ((other != null) ? 8 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((CSvrPlayerStateConf)(this)).State != ((CSvrPlayerStateConf)(other)).State) ? 3 : 9);
					break;
				case 1:
					num = (((RepeatedField<ToState>)(toStateList_)).Equals((RepeatedField<ToState>)(other.toStateList_)) ? 4 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 0 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((((CSvrPlayerStateConf)(this)).ProtectTime != ((CSvrPlayerStateConf)(other)).ProtectTime) ? 2 : 1);
					break;
				case 4:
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
				case 4:
					num2 ^= toStateList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((CSvrPlayerStateConf)(this)).State.GetHashCode();
					goto IL_006c;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CSvrPlayerStateConf)(this)).ProtectTime.GetHashCode()));
					goto IL_0064;
				default:
					num2 = 1;
					if (((CSvrPlayerStateConf)(this)).State != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				case 3:
					if (((CSvrPlayerStateConf)(this)).ProtectTime != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0064;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006c:
					num = 3;
					continue;
					IL_0064:
					num = 4;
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
						goto __obf_state_391_default;
			__obf_state_391_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_391_1:
				((RepeatedField<ToState>)(toStateList_)).WriteTo(ref output, (FieldCodec<ToState>)(_repeated_toStateList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_391_4;
				}
				return;
			__obf_state_391_default:
				if (((CSvrPlayerStateConf)(this)).State != 0)
				{
					goto __obf_state_391_0;
				}
				goto IL_0077;
			__obf_state_391_3:
				if (((CSvrPlayerStateConf)(this)).ProtectTime != 0)
				{
					goto __obf_state_391_5;
				}
				goto IL_004c;
			__obf_state_391_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrPlayerStateConf)(this)).State));
				goto IL_0077;
			__obf_state_391_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrPlayerStateConf)(this)).ProtectTime));
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_391_1;
			IL_0077:
				goto __obf_state_391_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CSvrPlayerStateConf)(this)).ProtectTime != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CSvrPlayerStateConf)(this)).State))));
					goto IL_00b1;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrPlayerStateConf)(this)).ProtectTime));
					goto IL_0078;
				case 1:
					num2 += ((RepeatedField<ToState>)(toStateList_)).CalculateSize((FieldCodec<ToState>)(_repeated_toStateList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CSvrPlayerStateConf)(this)).State != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b1;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0078:
					num = 1;
					continue;
					IL_00b1:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrPlayerStateConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_392_default;
			__obf_state_392_3:
				((CSvrPlayerStateConf)(this)).ProtectTime = (((CSvrPlayerStateConf)(other)).ProtectTime);
				goto IL_0041;
			__obf_state_392_default:
				if (((CSvrPlayerStateConf)(other)).State != 0)
				{
					goto __obf_state_392_2;
				}
				goto IL_0031;
			__obf_state_392_4:
				if (((CSvrPlayerStateConf)(other)).ProtectTime != 0)
				{
					goto __obf_state_392_3;
				}
				goto IL_0041;
			__obf_state_392_2:
				((CSvrPlayerStateConf)(this)).State = (((CSvrPlayerStateConf)(other)).State);
				goto IL_0031;
			__obf_state_392_0:
				{
					((RepeatedField<ToState>)(toStateList_)).Add((IEnumerable<ToState>)(other.toStateList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_392_0;
			IL_0031:
				goto __obf_state_392_4;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 7:
						((RepeatedField<ToState>)(toStateList_)).AddEntriesFrom(ref input, (FieldCodec<ToState>)(_repeated_toStateList_codec));
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 0:
						((CSvrPlayerStateConf)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)(26)) ? 6 : 7);
						continue;
					case 1:
						((CSvrPlayerStateConf)(this)).ProtectTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
