namespace Cfg.Memorycard
{
	public sealed class CStateEffectGroup : IMessage<CStateEffectGroup>, IMessage, IEquatable<CStateEffectGroup>, IDeepCloneable<CStateEffectGroup>, IBufferMessage
	{
		private static readonly MessageParser<CStateEffectGroup> _parser = new MessageParser<CStateEffectGroup>(() => new CStateEffectGroup());

		private UnknownFieldSet _unknownFields;

		public const int GrouptIDFieldNumber = 1;

		private int grouptID_;

		public const int StateEffectGroupListFieldNumber = 2;

		private static readonly FieldCodec<StateEffectGroupItem> _repeated_stateEffectGroupList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<StateEffectGroupItem>)(StateEffectGroupItem.Parser));

		private readonly RepeatedField<StateEffectGroupItem> stateEffectGroupList_ = new RepeatedField<StateEffectGroupItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CStateEffectGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CStateEffectGroup.Descriptor;

		[DebuggerNonUserCode]
		public int GrouptID
		{
			get
			{
				return grouptID_;
			}
			set
			{
				grouptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StateEffectGroupItem> StateEffectGroupList => stateEffectGroupList_;

		[DebuggerNonUserCode]
		public CStateEffectGroup()
		{
		}

		[DebuggerNonUserCode]
		public CStateEffectGroup(CStateEffectGroup other)
			: this()
		{
			grouptID_ = other.grouptID_;
			stateEffectGroupList_ = ((RepeatedField<StateEffectGroupItem>)(other.stateEffectGroupList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStateEffectGroup Clone()
		{
			return new CStateEffectGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CStateEffectGroup)(this)).Equals((CStateEffectGroup)(other as CStateEffectGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStateEffectGroup other)
		{
			int num = ((other == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((((CStateEffectGroup)(this)).GrouptID != ((CStateEffectGroup)(other)).GrouptID) ? 0 : 2);
					break;
				case 2:
					num = (((RepeatedField<StateEffectGroupItem>)(stateEffectGroupList_)).Equals((RepeatedField<StateEffectGroupItem>)(other.stateEffectGroupList_)) ? 3 : 4);
					break;
				case 6:
					num = ((other == this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CStateEffectGroup)(this)).GrouptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				case 2:
					num2 ^= stateEffectGroupList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((CStateEffectGroup)(this)).GrouptID.GetHashCode();
					goto IL_0082;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0082:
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
						goto __obf_state_714_default;
			__obf_state_714_2:
				((RepeatedField<StateEffectGroupItem>)(stateEffectGroupList_)).WriteTo(ref output, (FieldCodec<StateEffectGroupItem>)(_repeated_stateEffectGroupList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_714_3;
				}
				return;
			__obf_state_714_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStateEffectGroup)(this)).GrouptID));
				goto IL_0076;
			__obf_state_714_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_714_default:
				{
					if (((CStateEffectGroup)(this)).GrouptID != 0)
					{
						goto __obf_state_714_1;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_714_2;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<StateEffectGroupItem>)(stateEffectGroupList_)).CalculateSize((FieldCodec<StateEffectGroupItem>)(_repeated_stateEffectGroupList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CStateEffectGroup)(this)).GrouptID));
					goto IL_006c;
				default:
					{
						num2 = 0;
						if (((CStateEffectGroup)(this)).GrouptID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_006c;
					}
					IL_006c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStateEffectGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_715_default;
			__obf_state_715_2:
				((CStateEffectGroup)(this)).GrouptID = (((CStateEffectGroup)(other)).GrouptID);
				goto IL_0059;
			__obf_state_715_default:
				if (((CStateEffectGroup)(other)).GrouptID != 0)
				{
					goto __obf_state_715_2;
				}
				goto IL_0059;
			__obf_state_715_1:
				{
					((RepeatedField<StateEffectGroupItem>)(stateEffectGroupList_)).Add((IEnumerable<StateEffectGroupItem>)(other.stateEffectGroupList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_715_1;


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
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)18) ? 1 : 0);
						continue;
					case 3:
						((CStateEffectGroup)(this)).GrouptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((RepeatedField<StateEffectGroupItem>)(stateEffectGroupList_)).AddEntriesFrom(ref input, (FieldCodec<StateEffectGroupItem>)(_repeated_stateEffectGroupList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
