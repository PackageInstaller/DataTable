namespace Cfg.Commoneffect
{
	public sealed class TraningExralPercentModification : IMessage<TraningExralPercentModification>, IMessage, IEquatable<TraningExralPercentModification>, IDeepCloneable<TraningExralPercentModification>, IBufferMessage
	{
		private static readonly MessageParser<TraningExralPercentModification> _parser = new MessageParser<TraningExralPercentModification>(() => new TraningExralPercentModification());

		private UnknownFieldSet _unknownFields;

		public const int TraningTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ETrainingType traningType_;

		[DebuggerNonUserCode]
		public static MessageParser<TraningExralPercentModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.TraningExralPercentModification.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ETrainingType TraningType
		{
			get
			{
				return traningType_;
			}
			set
			{
				traningType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TraningExralPercentModification()
		{
		}

		[DebuggerNonUserCode]
		public TraningExralPercentModification(TraningExralPercentModification other)
			: this()
		{
			traningType_ = other.traningType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TraningExralPercentModification Clone()
		{
			return new TraningExralPercentModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.TraningExralPercentModification)(this)).Equals((Cfg.Commoneffect.TraningExralPercentModification)(other as TraningExralPercentModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(TraningExralPercentModification other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType != ((Cfg.Commoneffect.TraningExralPercentModification)(other)).TraningType) ? 0 : 2);
					break;
				case 2:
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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
					{
						num = 0;
						continue;
					}
					goto IL_0030;
				case 0:
					num2 ^= ((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType.GetHashCode();
					goto IL_0030;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0030:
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
						goto __obf_state_1094_default;
			__obf_state_1094_default:
				if (((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
				{
					goto __obf_state_1094_0;
				}
				goto IL_003f;
			__obf_state_1094_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1094_2;
				}
				return;
			__obf_state_1094_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType));
				goto IL_003f;
			__obf_state_1094_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003f:
				goto __obf_state_1094_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TraningExralPercentModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1095_default;
			__obf_state_1095_2:
				((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType = (Cfg.Cultivation.ETrainingType)((int)((Cfg.Commoneffect.TraningExralPercentModification)(other)).TraningType);
				goto IL_0059;
			__obf_state_1095_default:
				if (((Cfg.Commoneffect.TraningExralPercentModification)(other)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
				{
					goto __obf_state_1095_2;
				}
				goto IL_0059;
			__obf_state_1095_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1095_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoneffect.TraningExralPercentModification)(this)).TraningType = (Cfg.Cultivation.ETrainingType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
