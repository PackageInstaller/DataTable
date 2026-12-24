namespace Cfg.Cultivation
{
	public sealed class DanceSotryList : IMessage<DanceSotryList>, IMessage, IEquatable<DanceSotryList>, IDeepCloneable<DanceSotryList>, IBufferMessage
	{
		private static readonly MessageParser<DanceSotryList> _parser = new MessageParser<DanceSotryList>(() => new DanceSotryList());

		private UnknownFieldSet _unknownFields;

		public const int IpIdListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIdList_codec = FieldCodec.ForEnum(((uint)8), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIdList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		public const int PreLogicIDFieldNumber = 2;

		private int preLogicID_;

		public const int StoryLogicIDFieldNumber = 3;

		private int storyLogicID_;

		[DebuggerNonUserCode]
		public static MessageParser<DanceSotryList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.DanceSotryList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public int PreLogicID
		{
			get
			{
				return preLogicID_;
			}
			set
			{
				preLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryLogicID
		{
			get
			{
				return storyLogicID_;
			}
			set
			{
				storyLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DanceSotryList()
		{
		}

		[DebuggerNonUserCode]
		public DanceSotryList(DanceSotryList other)
			: this()
		{
			ipIdList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_)).Clone();
			preLogicID_ = other.preLogicID_;
			storyLogicID_ = other.storyLogicID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DanceSotryList Clone()
		{
			return new DanceSotryList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.DanceSotryList)(this)).Equals((Cfg.Cultivation.DanceSotryList)(other as DanceSotryList));
		}

		[DebuggerNonUserCode]
		public bool Equals(DanceSotryList other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_))) ? 0 : 8);
					break;
				case 7:
					num = ((((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID == ((Cfg.Cultivation.DanceSotryList)(other)).StoryLogicID) ? 9 : 4);
					break;
				case 8:
					num = ((((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID == ((Cfg.Cultivation.DanceSotryList)(other)).PreLogicID) ? 7 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 6 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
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
				case 3:
					if (((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006d;
				case 4:
					num2 ^= ((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID.GetHashCode();
					goto IL_006d;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (ipIdList_.GetHashCode()));
					if (((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				case 5:
					{
						num2 ^= ((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID.GetHashCode();
						goto IL_0090;
					}
					IL_0090:
					num = 3;
					continue;
					IL_006d:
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
						goto __obf_state_1015_default;
			__obf_state_1015_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID));
				goto IL_007a;
			__obf_state_1015_4:
				if (((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID != 0)
				{
					goto __obf_state_1015_5;
				}
				goto IL_005d;
			__obf_state_1015_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1015_1;
				}
				return;
			__obf_state_1015_default:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
				if (((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID != 0)
				{
					goto __obf_state_1015_0;
				}
				goto IL_007a;
			__obf_state_1015_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1015_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID));
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_1015_3;
			IL_007a:
				goto __obf_state_1015_4;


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
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID));
					goto IL_00dc;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
					if (((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00dc;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID));
						goto IL_006d;
					}
					IL_00dc:
					num = 4;
					continue;
					IL_006d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DanceSotryList other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1016_default;
			__obf_state_1016_default:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIdList_));
				if (((Cfg.Cultivation.DanceSotryList)(other)).PreLogicID != 0)
				{
					goto __obf_state_1016_3;
				}
				goto IL_009d;
			__obf_state_1016_3:
				((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID = (((Cfg.Cultivation.DanceSotryList)(other)).PreLogicID);
				goto IL_009d;
			__obf_state_1016_2:
				((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID = (((Cfg.Cultivation.DanceSotryList)(other)).StoryLogicID);
				goto IL_007d;
			__obf_state_1016_4:
				if (((Cfg.Cultivation.DanceSotryList)(other)).StoryLogicID != 0)
				{
					goto __obf_state_1016_2;
				}
				goto IL_007d;
			__obf_state_1016_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009d:
				goto __obf_state_1016_4;
			IL_007d:
				goto __obf_state_1016_0;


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
					case 6:
						((Cfg.Cultivation.DanceSotryList)(this)).PreLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIdList_codec));
						break;
					default:
						num = ((num2 > (uint)(10)) ? 2 : 0);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 1;
							continue;
						}
						goto IL_014f;
					case 8:
						if (num2 == (uint)(10))
						{
							goto IL_012c;
						}
						goto IL_014f;
					case 0:
						if (num2 != (uint)8)
						{
							num = 8;
							continue;
						}
						goto IL_012c;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 6);
						continue;
					case 1:
						{
							((Cfg.Cultivation.DanceSotryList)(this)).StoryLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_012c:
						num = 9;
						continue;
						IL_014f:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
