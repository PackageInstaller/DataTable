namespace Cfg.Commoneffect
{
	public sealed class LiveExralPercentModification : IMessage<LiveExralPercentModification>, IMessage, IEquatable<LiveExralPercentModification>, IDeepCloneable<LiveExralPercentModification>, IBufferMessage
	{
		private static readonly MessageParser<LiveExralPercentModification> _parser = new MessageParser<LiveExralPercentModification>(() => new LiveExralPercentModification());

		private UnknownFieldSet _unknownFields;

		public const int LiveTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ELiveType liveType_;

		[DebuggerNonUserCode]
		public static MessageParser<LiveExralPercentModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.LiveExralPercentModification.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ELiveType LiveType
		{
			get
			{
				return liveType_;
			}
			set
			{
				liveType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LiveExralPercentModification()
		{
		}

		[DebuggerNonUserCode]
		public LiveExralPercentModification(LiveExralPercentModification other)
			: this()
		{
			liveType_ = other.liveType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LiveExralPercentModification Clone()
		{
			return new LiveExralPercentModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.LiveExralPercentModification)(this)).Equals((Cfg.Commoneffect.LiveExralPercentModification)(other as LiveExralPercentModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(LiveExralPercentModification other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType != ((Cfg.Commoneffect.LiveExralPercentModification)(other)).LiveType) ? 3 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				case 2:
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
				case 3:
					num2 ^= ((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType.GetHashCode();
					goto IL_0079;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType != global::Cfg.Cultivation.ELiveType.Talk)
					{
						num = 3;
						continue;
					}
					goto IL_0079;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0079:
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
						goto __obf_state_1174_default;
			__obf_state_1174_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1174_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1174_1;
				}
				return;
			__obf_state_1174_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType));
				goto IL_003b;
			__obf_state_1174_default:
				{
					if (((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType != global::Cfg.Cultivation.ELiveType.Talk)
					{
						goto __obf_state_1174_3;
					}
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_1174_0;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType != global::Cfg.Cultivation.ELiveType.Talk)
					{
						num = 3;
						continue;
					}
					goto IL_009f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType));
						goto IL_009f;
					}
					IL_009f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LiveExralPercentModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1175_default;
			__obf_state_1175_0:
				((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType = (Cfg.Cultivation.ELiveType)((int)((Cfg.Commoneffect.LiveExralPercentModification)(other)).LiveType);
				goto IL_0041;
			__obf_state_1175_default:
				if (((Cfg.Commoneffect.LiveExralPercentModification)(other)).LiveType != global::Cfg.Cultivation.ELiveType.Talk)
				{
					goto __obf_state_1175_0;
				}
				goto IL_0041;
			__obf_state_1175_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_1175_2;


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
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Commoneffect.LiveExralPercentModification)(this)).LiveType = (Cfg.Cultivation.ELiveType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
