namespace Cfg.Cultivation
{
	public sealed class UnlockInquiryStory : IMessage<UnlockInquiryStory>, IMessage, IEquatable<UnlockInquiryStory>, IDeepCloneable<UnlockInquiryStory>, IBufferMessage
	{
		private static readonly MessageParser<UnlockInquiryStory> _parser = new MessageParser<UnlockInquiryStory>(() => new UnlockInquiryStory());

		private UnknownFieldSet _unknownFields;

		public const int InquiryStoryIDFieldNumber = 1;

		private int inquiryStoryID_;

		[DebuggerNonUserCode]
		public static MessageParser<UnlockInquiryStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.UnlockInquiryStory.Descriptor;

		[DebuggerNonUserCode]
		public int InquiryStoryID
		{
			get
			{
				return inquiryStoryID_;
			}
			set
			{
				inquiryStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UnlockInquiryStory()
		{
		}

		[DebuggerNonUserCode]
		public UnlockInquiryStory(UnlockInquiryStory other)
			: this()
		{
			inquiryStoryID_ = other.inquiryStoryID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UnlockInquiryStory Clone()
		{
			return new UnlockInquiryStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.UnlockInquiryStory)(this)).Equals((Cfg.Cultivation.UnlockInquiryStory)(other as UnlockInquiryStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(UnlockInquiryStory other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID == ((Cfg.Cultivation.UnlockInquiryStory)(other)).InquiryStoryID) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006b;
				case 0:
					{
						num2 ^= ((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID.GetHashCode();
						goto IL_006b;
					}
					IL_006b:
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
						goto __obf_state_1032_default;
			__obf_state_1032_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1032_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1032_1;
				}
				return;
			__obf_state_1032_default:
				if (((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID != 0)
				{
					goto __obf_state_1032_0;
				}
				goto IL_001e;
			__obf_state_1032_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1032_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID));
					goto IL_001e;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UnlockInquiryStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1033_default;
			__obf_state_1033_2:
				((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID = (((Cfg.Cultivation.UnlockInquiryStory)(other)).InquiryStoryID);
				goto IL_0024;
			__obf_state_1033_default:
				if (((Cfg.Cultivation.UnlockInquiryStory)(other)).InquiryStoryID != 0)
				{
					goto __obf_state_1033_2;
				}
				goto IL_0024;
			__obf_state_1033_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1033_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((Cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
