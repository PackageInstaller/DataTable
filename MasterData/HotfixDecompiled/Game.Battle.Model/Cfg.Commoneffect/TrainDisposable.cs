namespace Cfg.Commoneffect
{
	public sealed class TrainDisposable : IMessage<TrainDisposable>, IMessage, IEquatable<TrainDisposable>, IDeepCloneable<TrainDisposable>, IBufferMessage
	{
		private static readonly MessageParser<TrainDisposable> _parser = new MessageParser<TrainDisposable>(() => new TrainDisposable());

		private UnknownFieldSet _unknownFields;

		public const int TraningTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ETrainingType traningType_;

		[DebuggerNonUserCode]
		public static MessageParser<TrainDisposable> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.TrainDisposable.Descriptor;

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
		public TrainDisposable()
		{
		}

		[DebuggerNonUserCode]
		public TrainDisposable(TrainDisposable other)
			: this()
		{
			traningType_ = other.traningType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TrainDisposable Clone()
		{
			return new TrainDisposable(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.TrainDisposable)(this)).Equals((Cfg.Commoneffect.TrainDisposable)(other as TrainDisposable));
		}

		[DebuggerNonUserCode]
		public bool Equals(TrainDisposable other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoneffect.TrainDisposable)(this)).TraningType != ((Cfg.Commoneffect.TrainDisposable)(other)).TraningType) ? 5 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Commoneffect.TrainDisposable)(this)).TraningType.GetHashCode();
					goto IL_0037;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.TrainDisposable)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
						{
							num = 0;
							continue;
						}
						goto IL_0037;
					}
					IL_0037:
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
						goto __obf_state_1063_default;
			__obf_state_1063_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1063_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TrainDisposable)(this)).TraningType));
				goto IL_007b;
			__obf_state_1063_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1063_1;
				}
				return;
			__obf_state_1063_default:
				{
					if (((Cfg.Commoneffect.TrainDisposable)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
					{
						goto __obf_state_1063_0;
					}
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_1063_3;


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
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.TrainDisposable)(this)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
					{
						num = 0;
						continue;
					}
					goto IL_0057;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TrainDisposable)(this)).TraningType))));
					goto IL_0057;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0057:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TrainDisposable other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1064_default;
			__obf_state_1064_default:
				if (((Cfg.Commoneffect.TrainDisposable)(other)).TraningType != global::Cfg.Cultivation.ETrainingType.Physical)
				{
					goto __obf_state_1064_0;
				}
				goto IL_003b;
			__obf_state_1064_0:
				((Cfg.Commoneffect.TrainDisposable)(this)).TraningType = (Cfg.Cultivation.ETrainingType)((int)((Cfg.Commoneffect.TrainDisposable)(other)).TraningType);
				goto IL_003b;
			__obf_state_1064_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003b:
				goto __obf_state_1064_1;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Commoneffect.TrainDisposable)(this)).TraningType = (Cfg.Cultivation.ETrainingType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
