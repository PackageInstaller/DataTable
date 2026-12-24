namespace Cfg.Commoncondition
{
	public sealed class InquiryStoryProgress : IMessage<InquiryStoryProgress>, IMessage, IEquatable<InquiryStoryProgress>, IDeepCloneable<InquiryStoryProgress>, IBufferMessage
	{
		private static readonly MessageParser<InquiryStoryProgress> _parser = new MessageParser<InquiryStoryProgress>(() => new InquiryStoryProgress());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int InquiryStoryFinishNumFieldNumber = 2;

		private int inquiryStoryFinishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<InquiryStoryProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.InquiryStoryProgress.Descriptor;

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
		public int InquiryStoryFinishNum
		{
			get
			{
				return inquiryStoryFinishNum_;
			}
			set
			{
				inquiryStoryFinishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public InquiryStoryProgress()
		{
		}

		[DebuggerNonUserCode]
		public InquiryStoryProgress(InquiryStoryProgress other)
			: this()
		{
			scriptID_ = other.scriptID_;
			inquiryStoryFinishNum_ = other.inquiryStoryFinishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public InquiryStoryProgress Clone()
		{
			return new InquiryStoryProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.InquiryStoryProgress)(this)).Equals((Cfg.Commoncondition.InquiryStoryProgress)(other as InquiryStoryProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(InquiryStoryProgress other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID == ((Cfg.Commoncondition.InquiryStoryProgress)(other)).ScriptID) ? 6 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum == ((Cfg.Commoncondition.InquiryStoryProgress)(other)).InquiryStoryFinishNum) ? 7 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				case 1:
					num2 ^= ((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID.GetHashCode();
					goto IL_00ab;
				case 3:
					num2 ^= ((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum.GetHashCode();
					goto IL_0085;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0085:
					num = 4;
					continue;
					IL_00ab:
					num = 5;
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
						goto __obf_state_1179_default;
			__obf_state_1179_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1179_2;
				}
				return;
			__obf_state_1179_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum));
				goto IL_00b1;
			__obf_state_1179_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID));
				goto IL_0031;
			__obf_state_1179_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1179_default:
				if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID != 0)
				{
					goto __obf_state_1179_1;
				}
				goto IL_0031;
			__obf_state_1179_0:
				{
					if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum != 0)
					{
						goto __obf_state_1179_3;
					}
					goto IL_00b1;
				}
			IL_00b1:
				goto __obf_state_1179_5;
			IL_0031:
				goto __obf_state_1179_0;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID))));
					goto IL_00e9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum));
					goto IL_00f4;
				case 5:
					{
						if (((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00f4;
					}
					IL_00f4:
					num = 0;
					continue;
					IL_00e9:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InquiryStoryProgress other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1180_default;
			__obf_state_1180_default:
				if (((Cfg.Commoncondition.InquiryStoryProgress)(other)).ScriptID != 0)
				{
					goto __obf_state_1180_0;
				}
				goto IL_005f;
			__obf_state_1180_2:
				if (((Cfg.Commoncondition.InquiryStoryProgress)(other)).InquiryStoryFinishNum != 0)
				{
					goto __obf_state_1180_3;
				}
				goto IL_0024;
			__obf_state_1180_0:
				((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID = (((Cfg.Commoncondition.InquiryStoryProgress)(other)).ScriptID);
				goto IL_005f;
			__obf_state_1180_3:
				((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum = (((Cfg.Commoncondition.InquiryStoryProgress)(other)).InquiryStoryFinishNum);
				goto IL_0024;
			__obf_state_1180_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005f:
				goto __obf_state_1180_2;
			IL_0024:
				goto __obf_state_1180_1;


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
					case 1:
						((Cfg.Commoncondition.InquiryStoryProgress)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)16) ? 0 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						((Cfg.Commoncondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
