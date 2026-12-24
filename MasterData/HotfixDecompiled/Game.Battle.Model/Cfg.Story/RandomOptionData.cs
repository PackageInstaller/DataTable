namespace Cfg.Story
{
	public sealed class RandomOptionData : IMessage<RandomOptionData>, IMessage, IEquatable<RandomOptionData>, IDeepCloneable<RandomOptionData>, IBufferMessage
	{
		private static readonly MessageParser<RandomOptionData> _parser = new MessageParser<RandomOptionData>(() => new RandomOptionData());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int OptionListFieldNumber = 2;

		private static readonly FieldCodec<SingleOptionData> _repeated_optionList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Story.SingleOptionData>)(Cfg.Story.SingleOptionData.Parser));

		private readonly RepeatedField<SingleOptionData> optionList_ = new RepeatedField<SingleOptionData>();

		[DebuggerNonUserCode]
		public static MessageParser<RandomOptionData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.RandomOptionData.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<SingleOptionData> OptionList => optionList_;

		[DebuggerNonUserCode]
		public RandomOptionData()
		{
		}

		[DebuggerNonUserCode]
		public RandomOptionData(RandomOptionData other)
			: this()
		{
			id_ = other.id_;
			optionList_ = ((RepeatedField<Cfg.Story.SingleOptionData>)(other.optionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RandomOptionData Clone()
		{
			return new RandomOptionData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.RandomOptionData)(this)).Equals((Cfg.Story.RandomOptionData)(other as RandomOptionData));
		}

		[DebuggerNonUserCode]
		public bool Equals(RandomOptionData other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Story.SingleOptionData>)(optionList_)).Equals((RepeatedField<Cfg.Story.SingleOptionData>)(other.optionList_)) ? 3 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Story.RandomOptionData)(this)).Id == ((Cfg.Story.RandomOptionData)(other)).Id) ? 2 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.RandomOptionData)(this)).Id.GetHashCode()));
					goto IL_00b8;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Story.RandomOptionData)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b8;
				case 1:
					num2 = ExprUtility.Xor((num2), (optionList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00b8:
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
						goto __obf_state_434_default;
			__obf_state_434_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.RandomOptionData)(this)).Id));
				goto IL_00a3;
			__obf_state_434_0:
				((RepeatedField<Cfg.Story.SingleOptionData>)(optionList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.SingleOptionData>)(_repeated_optionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_434_1;
				}
				return;
			__obf_state_434_default:
				if (((Cfg.Story.RandomOptionData)(this)).Id != 0)
				{
					goto __obf_state_434_3;
				}
				goto IL_00a3;
			__obf_state_434_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a3:
				goto __obf_state_434_0;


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
				case 0:
					num2 += ((RepeatedField<Cfg.Story.SingleOptionData>)(optionList_)).CalculateSize((FieldCodec<Cfg.Story.SingleOptionData>)(_repeated_optionList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.RandomOptionData)(this)).Id))));
					goto IL_0046;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Story.RandomOptionData)(this)).Id != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RandomOptionData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_435_default;
			__obf_state_435_default:
				if (((Cfg.Story.RandomOptionData)(other)).Id != 0)
				{
					goto __obf_state_435_1;
				}
				goto IL_0022;
			__obf_state_435_1:
				((Cfg.Story.RandomOptionData)(this)).Id = (((Cfg.Story.RandomOptionData)(other)).Id);
				goto IL_0022;
			__obf_state_435_0:
				{
					((RepeatedField<Cfg.Story.SingleOptionData>)(optionList_)).Add((IEnumerable<Cfg.Story.SingleOptionData>)(other.optionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0022:
				goto __obf_state_435_0;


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
					default:
						num = ((num2 != (uint)8) ? 3 : 4);
						continue;
					case 4:
						((Cfg.Story.RandomOptionData)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)18) ? 0 : 1);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Story.SingleOptionData>)(optionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.SingleOptionData>)(_repeated_optionList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
