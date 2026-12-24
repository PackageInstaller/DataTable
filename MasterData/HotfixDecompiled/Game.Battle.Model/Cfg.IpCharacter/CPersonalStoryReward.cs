namespace Cfg.IpCharacter
{
	public sealed class CPersonalStoryReward : IMessage<CPersonalStoryReward>, IMessage, IEquatable<CPersonalStoryReward>, IDeepCloneable<CPersonalStoryReward>, IBufferMessage
	{
		private static readonly MessageParser<CPersonalStoryReward> _parser = new MessageParser<CPersonalStoryReward>(() => new CPersonalStoryReward());

		private UnknownFieldSet _unknownFields;

		public const int IPIDFieldNumber = 1;

		private IPCharacterEnum iPID_;

		public const int PersonalStoryProgressItemFieldNumber = 2;

		private static readonly FieldCodec<PersonalStoryProgressItem> _repeated_personalStoryProgressItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PersonalStoryProgressItem>)(PersonalStoryProgressItem.Parser));

		private readonly RepeatedField<PersonalStoryProgressItem> personalStoryProgressItem_ = new RepeatedField<PersonalStoryProgressItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CPersonalStoryReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((-603827156), (603827175))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CPersonalStoryReward.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PersonalStoryProgressItem> PersonalStoryProgressItem => personalStoryProgressItem_;

		[DebuggerNonUserCode]
		public CPersonalStoryReward()
		{
		}

		[DebuggerNonUserCode]
		public CPersonalStoryReward(CPersonalStoryReward other)
			: this()
		{
			iPID_ = other.iPID_;
			personalStoryProgressItem_ = ((RepeatedField<PersonalStoryProgressItem>)(other.personalStoryProgressItem_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPersonalStoryReward Clone()
		{
			return new CPersonalStoryReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CPersonalStoryReward)(this)).Equals((CPersonalStoryReward)(other as CPersonalStoryReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPersonalStoryReward other)
		{
			int num = ((other == null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((CPersonalStoryReward)(this)).IPID == ((CPersonalStoryReward)(other)).IPID) ? 1 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<PersonalStoryProgressItem>)(personalStoryProgressItem_)).Equals((RepeatedField<PersonalStoryProgressItem>)(other.personalStoryProgressItem_))) ? 3 : 6);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 6:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((CPersonalStoryReward)(this)).IPID.GetHashCode();
					goto IL_001e;
				case 2:
					num2 ^= personalStoryProgressItem_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((CPersonalStoryReward)(this)).IPID != IPCharacterEnum.None)
						{
							num = 1;
							continue;
						}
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
						goto __obf_state_840_default;
			__obf_state_840_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_840_default:
				if (((CPersonalStoryReward)(this)).IPID != IPCharacterEnum.None)
				{
					goto __obf_state_840_1;
				}
				goto IL_009b;
			__obf_state_840_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CPersonalStoryReward)(this)).IPID));
				goto IL_009b;
			__obf_state_840_0:
				{
					((RepeatedField<PersonalStoryProgressItem>)(personalStoryProgressItem_)).WriteTo(ref output, (FieldCodec<PersonalStoryProgressItem>)(_repeated_personalStoryProgressItem_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_840_3;
					}
					return;
				}
			IL_009b:
				goto __obf_state_840_0;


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
					num2 = ExprUtility.Add((num2), (((RepeatedField<PersonalStoryProgressItem>)(personalStoryProgressItem_)).CalculateSize((FieldCodec<PersonalStoryProgressItem>)(_repeated_personalStoryProgressItem_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CPersonalStoryReward)(this)).IPID != IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00c0;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CPersonalStoryReward)(this)).IPID))));
						goto IL_00c0;
					}
					IL_00c0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPersonalStoryReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_841_default;
			__obf_state_841_default:
				if (((CPersonalStoryReward)(other)).IPID != IPCharacterEnum.None)
				{
					goto __obf_state_841_2;
				}
				goto IL_0024;
			__obf_state_841_2:
				((CPersonalStoryReward)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((CPersonalStoryReward)(other)).IPID);
				goto IL_0024;
			__obf_state_841_1:
				{
					((RepeatedField<PersonalStoryProgressItem>)(personalStoryProgressItem_)).Add((IEnumerable<PersonalStoryProgressItem>)(other.personalStoryProgressItem_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_841_1;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 3:
						((RepeatedField<PersonalStoryProgressItem>)(personalStoryProgressItem_)).AddEntriesFrom(ref input, (FieldCodec<PersonalStoryProgressItem>)(_repeated_personalStoryProgressItem_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((CPersonalStoryReward)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 != (uint)18) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
