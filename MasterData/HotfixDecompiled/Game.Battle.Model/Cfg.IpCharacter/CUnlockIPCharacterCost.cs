namespace Cfg.IpCharacter
{
	public sealed class CUnlockIPCharacterCost : IMessage<CUnlockIPCharacterCost>, IMessage, IEquatable<CUnlockIPCharacterCost>, IDeepCloneable<CUnlockIPCharacterCost>, IBufferMessage
	{
		private static readonly MessageParser<CUnlockIPCharacterCost> _parser = new MessageParser<CUnlockIPCharacterCost>(() => new CUnlockIPCharacterCost());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int UnlockCostFieldNumber = 2;

		private static readonly FieldCodec<UnlockIPCharacterItem> _repeated_unlockCost_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<UnlockIPCharacterItem>)(UnlockIPCharacterItem.Parser));

		private readonly RepeatedField<UnlockIPCharacterItem> unlockCost_ = new RepeatedField<UnlockIPCharacterItem>();

		public const int SpecialUnlockCostFieldNumber = 3;

		private static readonly FieldCodec<UnlockIPCharacterItem> _repeated_specialUnlockCost_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<UnlockIPCharacterItem>)(UnlockIPCharacterItem.Parser));

		private readonly RepeatedField<UnlockIPCharacterItem> specialUnlockCost_ = new RepeatedField<UnlockIPCharacterItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CUnlockIPCharacterCost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CUnlockIPCharacterCost.Descriptor;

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
		public RepeatedField<UnlockIPCharacterItem> UnlockCost => unlockCost_;

		[DebuggerNonUserCode]
		public RepeatedField<UnlockIPCharacterItem> SpecialUnlockCost => specialUnlockCost_;

		[DebuggerNonUserCode]
		public CUnlockIPCharacterCost()
		{
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterCost(CUnlockIPCharacterCost other)
			: this()
		{
			id_ = other.id_;
			unlockCost_ = ((RepeatedField<UnlockIPCharacterItem>)(other.unlockCost_)).Clone();
			specialUnlockCost_ = ((RepeatedField<UnlockIPCharacterItem>)(other.specialUnlockCost_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterCost Clone()
		{
			return new CUnlockIPCharacterCost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CUnlockIPCharacterCost)(this)).Equals((CUnlockIPCharacterCost)(other as CUnlockIPCharacterCost));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUnlockIPCharacterCost other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((((CUnlockIPCharacterCost)(this)).Id == ((CUnlockIPCharacterCost)(other)).Id) ? 2 : 9);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<UnlockIPCharacterItem>)(unlockCost_)).Equals((RepeatedField<UnlockIPCharacterItem>)(other.unlockCost_)) ? 8 : 7);
					break;
				case 5:
					num = ((other == this) ? 0 : 3);
					break;
				case 8:
					num = (((RepeatedField<UnlockIPCharacterItem>)(specialUnlockCost_)).Equals((RepeatedField<UnlockIPCharacterItem>)(other.specialUnlockCost_)) ? 6 : 1);
					break;
				case 6:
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
					num2 ^= ((CUnlockIPCharacterCost)(this)).Id.GetHashCode();
					goto IL_0075;
				case 0:
					num2 = ExprUtility.Xor((num2), (unlockCost_.GetHashCode()));
					num2 ^= specialUnlockCost_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CUnlockIPCharacterCost)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0075;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0075:
					num = 0;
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
						goto __obf_state_846_default;
			__obf_state_846_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CUnlockIPCharacterCost)(this)).Id));
				goto IL_0065;
			__obf_state_846_default:
				if (((CUnlockIPCharacterCost)(this)).Id != 0)
				{
					goto __obf_state_846_0;
				}
				goto IL_0065;
			__obf_state_846_2:
				((RepeatedField<UnlockIPCharacterItem>)(unlockCost_)).WriteTo(ref output, (FieldCodec<UnlockIPCharacterItem>)(_repeated_unlockCost_codec));
				((RepeatedField<UnlockIPCharacterItem>)(specialUnlockCost_)).WriteTo(ref output, (FieldCodec<UnlockIPCharacterItem>)(_repeated_specialUnlockCost_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_846_1;
				}
				return;
			__obf_state_846_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_846_2;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<UnlockIPCharacterItem>)(unlockCost_)).CalculateSize((FieldCodec<UnlockIPCharacterItem>)(_repeated_unlockCost_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<UnlockIPCharacterItem>)(specialUnlockCost_)).CalculateSize((FieldCodec<UnlockIPCharacterItem>)(_repeated_specialUnlockCost_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CUnlockIPCharacterCost)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CUnlockIPCharacterCost)(this)).Id));
						goto IL_0049;
					}
					IL_0049:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUnlockIPCharacterCost other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_847_default;
			__obf_state_847_default:
				if (((CUnlockIPCharacterCost)(other)).Id != 0)
				{
					goto __obf_state_847_2;
				}
				goto IL_002b;
			__obf_state_847_2:
				((CUnlockIPCharacterCost)(this)).Id = (((CUnlockIPCharacterCost)(other)).Id);
				goto IL_002b;
			__obf_state_847_1:
				{
					((RepeatedField<UnlockIPCharacterItem>)(unlockCost_)).Add((IEnumerable<UnlockIPCharacterItem>)(other.unlockCost_));
					((RepeatedField<UnlockIPCharacterItem>)(specialUnlockCost_)).Add((IEnumerable<UnlockIPCharacterItem>)(other.specialUnlockCost_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_847_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 != (uint)(26)) ? 6 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)18) ? 2 : 7);
						continue;
					case 0:
						((CUnlockIPCharacterCost)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 2:
						((RepeatedField<UnlockIPCharacterItem>)(unlockCost_)).AddEntriesFrom(ref input, (FieldCodec<UnlockIPCharacterItem>)(_repeated_unlockCost_codec));
						break;
					case 5:
						((RepeatedField<UnlockIPCharacterItem>)(specialUnlockCost_)).AddEntriesFrom(ref input, (FieldCodec<UnlockIPCharacterItem>)(_repeated_specialUnlockCost_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
