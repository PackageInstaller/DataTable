namespace Cfg.Cultivation
{
	public sealed class CGrandSlamUnlock : IMessage<CGrandSlamUnlock>, IMessage, IEquatable<CGrandSlamUnlock>, IDeepCloneable<CGrandSlamUnlock>, IBufferMessage
	{
		private static readonly MessageParser<CGrandSlamUnlock> _parser = new MessageParser<CGrandSlamUnlock>(() => new CGrandSlamUnlock());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int InquiryUnlockListFieldNumber = 2;

		private static readonly FieldCodec<InquiryUnlock> _repeated_inquiryUnlockList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<InquiryUnlock>)(InquiryUnlock.Parser));

		private readonly RepeatedField<InquiryUnlock> inquiryUnlockList_ = new RepeatedField<InquiryUnlock>();

		[DebuggerNonUserCode]
		public static MessageParser<CGrandSlamUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CGrandSlamUnlock.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<InquiryUnlock> InquiryUnlockList => inquiryUnlockList_;

		[DebuggerNonUserCode]
		public CGrandSlamUnlock()
		{
		}

		[DebuggerNonUserCode]
		public CGrandSlamUnlock(CGrandSlamUnlock other)
			: this()
		{
			scriptID_ = other.scriptID_;
			inquiryUnlockList_ = ((RepeatedField<InquiryUnlock>)(other.inquiryUnlockList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CGrandSlamUnlock Clone()
		{
			return new CGrandSlamUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CGrandSlamUnlock)(this)).Equals((CGrandSlamUnlock)(other as CGrandSlamUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(CGrandSlamUnlock other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 7);
					break;
				case 0:
					num = ((!((RepeatedField<InquiryUnlock>)(inquiryUnlockList_)).Equals((RepeatedField<InquiryUnlock>)(other.inquiryUnlockList_))) ? 6 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((CGrandSlamUnlock)(this)).ScriptID != ((CGrandSlamUnlock)(other)).ScriptID) ? 3 : 0);
					break;
				case 4:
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
				case 0:
					num2 ^= ((CGrandSlamUnlock)(this)).ScriptID.GetHashCode();
					goto IL_0056;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CGrandSlamUnlock)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (inquiryUnlockList_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0056:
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
						goto __obf_state_1027_default;
			__obf_state_1027_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CGrandSlamUnlock)(this)).ScriptID));
				goto IL_001e;
			__obf_state_1027_default:
				if (((CGrandSlamUnlock)(this)).ScriptID != 0)
				{
					goto __obf_state_1027_2;
				}
				goto IL_001e;
			__obf_state_1027_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1027_3:
				{
					((RepeatedField<InquiryUnlock>)(inquiryUnlockList_)).WriteTo(ref output, (FieldCodec<InquiryUnlock>)(_repeated_inquiryUnlockList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1027_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1027_3;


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
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CGrandSlamUnlock)(this)).ScriptID));
					goto IL_0068;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ((RepeatedField<InquiryUnlock>)(inquiryUnlockList_)).CalculateSize((FieldCodec<InquiryUnlock>)(_repeated_inquiryUnlockList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((CGrandSlamUnlock)(this)).ScriptID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0068;
					}
					IL_0068:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CGrandSlamUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1028_default;
			__obf_state_1028_default:
				if (((CGrandSlamUnlock)(other)).ScriptID != 0)
				{
					goto __obf_state_1028_0;
				}
				goto IL_0030;
			__obf_state_1028_0:
				((CGrandSlamUnlock)(this)).ScriptID = (((CGrandSlamUnlock)(other)).ScriptID);
				goto IL_0030;
			__obf_state_1028_1:
				{
					((RepeatedField<InquiryUnlock>)(inquiryUnlockList_)).Add((IEnumerable<InquiryUnlock>)(other.inquiryUnlockList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0030:
				goto __obf_state_1028_1;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 0:
						num = ((num2 == (uint)18) ? 1 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((CGrandSlamUnlock)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 1:
						((RepeatedField<InquiryUnlock>)(inquiryUnlockList_)).AddEntriesFrom(ref input, (FieldCodec<InquiryUnlock>)(_repeated_inquiryUnlockList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
