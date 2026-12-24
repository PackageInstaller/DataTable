namespace Cfg.Cultivation
{
	public sealed class InquiryUnlock : IMessage<InquiryUnlock>, IMessage, IEquatable<InquiryUnlock>, IDeepCloneable<InquiryUnlock>, IBufferMessage
	{
		private static readonly MessageParser<InquiryUnlock> _parser = new MessageParser<InquiryUnlock>(() => new InquiryUnlock());

		private UnknownFieldSet _unknownFields;

		public const int TextIDFieldNumber = 1;

		private int textID_;

		public const int TaskConditionFieldNumber = 2;

		private global::Cfg.Commoncondition.CultivationConditionBase taskCondition_;

		public const int InquiryRewardListFieldNumber = 3;

		private static readonly FieldCodec<InquiryRewardBase> _repeated_inquiryRewardList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Cultivation.InquiryRewardBase>)(Cfg.Cultivation.InquiryRewardBase.Parser));

		private readonly RepeatedField<InquiryRewardBase> inquiryRewardList_;

		[DebuggerNonUserCode]
		public static MessageParser<InquiryUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[67];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => InquiryUnlock.Descriptor;

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Commoncondition.CultivationConditionBase TaskCondition
		{
			get
			{
				return taskCondition_;
			}
			set
			{
				taskCondition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<InquiryRewardBase> InquiryRewardList => inquiryRewardList_;

		[DebuggerNonUserCode]
		public InquiryUnlock()
		{
			inquiryRewardList_ = new RepeatedField<InquiryRewardBase>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public InquiryUnlock(InquiryUnlock other)
		{
			int num = 2;
			InquiryUnlock inquiryUnlock3 = default;
			InquiryUnlock inquiryUnlock = default;
			object obj = default;
			while (true)
			{
				InquiryUnlock inquiryUnlock2;
				object obj2;
				switch (num)
				{
				case 0:
					inquiryUnlock2 = inquiryUnlock3;
					obj2 = null;
					goto IL_006c;
				case 1:
					inquiryUnlock2 = inquiryUnlock3;
					obj2 = ((Cfg.Commoncondition.CultivationConditionBase)(other.taskCondition_)).Clone();
					goto IL_006c;
				case 3:
					{
						inquiryUnlock.taskCondition_ = (global::Cfg.Commoncondition.CultivationConditionBase)obj;
						inquiryRewardList_ = ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					inquiryUnlock = inquiryUnlock2;
					num = 3;
					continue;
				}
				this..ctor();
				textID_ = other.textID_;
				if (other.taskCondition_ == null)
				{
					inquiryUnlock3 = this;
					num = 0;
				}
				else
				{
					inquiryUnlock3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public InquiryUnlock Clone()
		{
			return new InquiryUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((InquiryUnlock)(this)).Equals((InquiryUnlock)(other as InquiryUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(InquiryUnlock other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((InquiryUnlock)(this)).TaskCondition, ((InquiryUnlock)(other)).TaskCondition)) ? 0 : 7);
					break;
				case 6:
					num = ((((InquiryUnlock)(this)).TextID != ((InquiryUnlock)(other)).TextID) ? 8 : 9);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((!((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Equals((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_))) ? 3 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 6 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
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
				case 4:
					num2 ^= inquiryRewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((InquiryUnlock)(this)).TextID.GetHashCode();
					goto IL_00da;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (taskCondition_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				default:
					num2 = 1;
					if (((InquiryUnlock)(this)).TextID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00da;
				case 3:
					{
						num2 ^= ((InquiryUnlock)(this)).TaskCondition.GetHashCode();
						goto IL_002e;
					}
					IL_00da:
					num = 5;
					continue;
					IL_002e:
					num = 4;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((InquiryUnlock)(this)).TaskCondition));
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((InquiryUnlock)(this)).TextID));
					goto IL_00fa;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((InquiryUnlock)(this)).TextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fa;
				case 0:
					{
						if (taskCondition_ != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00fa:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((InquiryUnlock)(this)).TextID));
					goto IL_0115;
				case 0:
					if (taskCondition_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_010a;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((InquiryUnlock)(this)).TaskCondition));
					goto IL_010a;
				case 3:
					num2 += ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((InquiryUnlock)(this)).TextID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0115;
					}
					IL_0115:
					num = 0;
					continue;
					IL_010a:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InquiryUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1029_default;
			__obf_state_1029_0:
				((InquiryUnlock)(this)).TextID = (((InquiryUnlock)(other)).TextID);
				goto IL_00b2;
			__obf_state_1029_3:
				if (taskCondition_ == null)
				{
					goto __obf_state_1029_1;
				}
				goto IL_0032;
			__obf_state_1029_6:
				((Cfg.Commoncondition.CultivationConditionBase)(((InquiryUnlock)(this)).TaskCondition)).MergeFrom((Cfg.Commoncondition.CultivationConditionBase)(((InquiryUnlock)(other)).TaskCondition));
				goto IL_009c;
			__obf_state_1029_5:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_1029_3;
				}
				goto IL_009c;
			__obf_state_1029_default:
				if (((InquiryUnlock)(other)).TextID != 0)
				{
					goto __obf_state_1029_0;
				}
				goto IL_00b2;
			__obf_state_1029_1:
				((InquiryUnlock)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
				goto IL_0032;
			__obf_state_1029_4:
				{
					((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Add((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0032:
				goto __obf_state_1029_6;
			IL_009c:
				goto __obf_state_1029_4;
			IL_00b2:
				goto __obf_state_1029_5;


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
					case 9:
						num = ((num2 != (uint)18) ? 7 : 4);
						continue;
					case 7:
						num = ((num2 != (uint)(26)) ? 2 : 8);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (taskCondition_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_007b;
					default:
						num = ((num2 != (uint)8) ? 9 : 6);
						continue;
					case 8:
						((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((InquiryUnlock)(this)).TaskCondition));
						break;
					case 5:
						((InquiryUnlock)(this)).TaskCondition = (Cfg.Commoncondition.CultivationConditionBase)(new global::Cfg.Commoncondition.CultivationConditionBase());
						goto IL_007b;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 6:
						{
							((InquiryUnlock)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_007b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
