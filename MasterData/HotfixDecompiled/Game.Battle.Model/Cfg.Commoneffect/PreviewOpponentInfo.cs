namespace Cfg.Commoneffect
{
	public sealed class PreviewOpponentInfo : IMessage<PreviewOpponentInfo>, IMessage, IEquatable<PreviewOpponentInfo>, IDeepCloneable<PreviewOpponentInfo>, IBufferMessage
	{
		private static readonly MessageParser<PreviewOpponentInfo> _parser = new MessageParser<PreviewOpponentInfo>(() => new PreviewOpponentInfo());

		private UnknownFieldSet _unknownFields;

		public const int LogicIDFieldNumber = 1;

		private int logicID_;

		public const int WeightListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_weightList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> weightList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<PreviewOpponentInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1701099547), (-457783901))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.PreviewOpponentInfo.Descriptor;

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> WeightList => weightList_;

		[DebuggerNonUserCode]
		public PreviewOpponentInfo()
		{
		}

		[DebuggerNonUserCode]
		public PreviewOpponentInfo(PreviewOpponentInfo other)
			: this()
		{
			logicID_ = other.logicID_;
			weightList_ = ((RepeatedField<int>)(other.weightList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PreviewOpponentInfo Clone()
		{
			return new PreviewOpponentInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.PreviewOpponentInfo)(this)).Equals((Cfg.Commoneffect.PreviewOpponentInfo)(other as PreviewOpponentInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PreviewOpponentInfo other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID != ((Cfg.Commoneffect.PreviewOpponentInfo)(other)).LogicID) ? 4 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (((RepeatedField<int>)(weightList_)).Equals((RepeatedField<int>)(other.weightList_)) ? 3 : 0);
					break;
				case 7:
					num = ((other == this) ? 2 : 1);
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 1:
					{
						num2 ^= weightList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0046:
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
						goto __obf_state_1119_default;
			__obf_state_1119_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID));
				goto IL_0090;
			__obf_state_1119_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1119_2:
				((RepeatedField<int>)(weightList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_weightList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1119_1;
				}
				return;
			__obf_state_1119_default:
				{
					if (((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID != 0)
					{
						goto __obf_state_1119_3;
					}
					goto IL_0090;
				}
			IL_0090:
				goto __obf_state_1119_2;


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
					num2 += ((RepeatedField<int>)(weightList_)).CalculateSize((FieldCodec<int>)(_repeated_weightList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID));
					goto IL_00c0;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00c0;
					}
					IL_00c0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PreviewOpponentInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1120_default;
			__obf_state_1120_2:
				((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID = (((Cfg.Commoneffect.PreviewOpponentInfo)(other)).LogicID);
				goto IL_0059;
			__obf_state_1120_default:
				if (((Cfg.Commoneffect.PreviewOpponentInfo)(other)).LogicID != 0)
				{
					goto __obf_state_1120_2;
				}
				goto IL_0059;
			__obf_state_1120_0:
				{
					((RepeatedField<int>)(weightList_)).Add((IEnumerable<int>)(other.weightList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1120_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)18)
						{
							num = 6;
							continue;
						}
						goto IL_0032;
					case 2:
						((Cfg.Commoneffect.PreviewOpponentInfo)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<int>)(weightList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_weightList_codec));
						break;
					case 1:
						if (num2 != (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_0032;
					default:
						{
							num = ((num2 != (uint)8) ? 1 : 2);
							continue;
						}
						IL_0032:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
