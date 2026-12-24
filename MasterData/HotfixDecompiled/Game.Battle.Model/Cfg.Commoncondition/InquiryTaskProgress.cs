namespace Cfg.Commoncondition
{
	public sealed class InquiryTaskProgress : IMessage<InquiryTaskProgress>, IMessage, IEquatable<InquiryTaskProgress>, IDeepCloneable<InquiryTaskProgress>, IBufferMessage
	{
		private static readonly MessageParser<InquiryTaskProgress> _parser = new MessageParser<InquiryTaskProgress>(() => new InquiryTaskProgress());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int InquiryTaskFinishNumFieldNumber = 2;

		private int inquiryTaskFinishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<InquiryTaskProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.InquiryTaskProgress.Descriptor;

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
		public int InquiryTaskFinishNum
		{
			get
			{
				return inquiryTaskFinishNum_;
			}
			set
			{
				inquiryTaskFinishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public InquiryTaskProgress()
		{
		}

		[DebuggerNonUserCode]
		public InquiryTaskProgress(InquiryTaskProgress other)
			: this()
		{
			scriptID_ = other.scriptID_;
			inquiryTaskFinishNum_ = other.inquiryTaskFinishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public InquiryTaskProgress Clone()
		{
			return new InquiryTaskProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.InquiryTaskProgress)(this)).Equals((Cfg.Commoncondition.InquiryTaskProgress)(other as InquiryTaskProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(InquiryTaskProgress other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum != ((Cfg.Commoncondition.InquiryTaskProgress)(other)).InquiryTaskFinishNum) ? 6 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID != ((Cfg.Commoncondition.InquiryTaskProgress)(other)).ScriptID) ? 4 : 0);
					break;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 7:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005d;
				case 4:
					num2 ^= ((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum.GetHashCode();
					goto IL_005d;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID.GetHashCode()));
					goto IL_0036;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_005d:
					num = 1;
					continue;
					IL_0036:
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
			int num = 5;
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
					return;
				case 1:
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum));
					break;
				default:
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID));
						goto IL_0026;
					}
					IL_0026:
					num = 1;
					continue;
				}
				num = 4;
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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f6;
				case 2:
					if (((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b3;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID))));
					goto IL_00f6;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum))));
					goto IL_00b3;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00f6:
					num = 2;
					continue;
					IL_00b3:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InquiryTaskProgress other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1181_default;
			__obf_state_1181_4:
				((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum = (((Cfg.Commoncondition.InquiryTaskProgress)(other)).InquiryTaskFinishNum);
				goto IL_009b;
			__obf_state_1181_2:
				if (((Cfg.Commoncondition.InquiryTaskProgress)(other)).InquiryTaskFinishNum != 0)
				{
					goto __obf_state_1181_4;
				}
				goto IL_009b;
			__obf_state_1181_0:
				((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID = (((Cfg.Commoncondition.InquiryTaskProgress)(other)).ScriptID);
				goto IL_0025;
			__obf_state_1181_default:
				if (((Cfg.Commoncondition.InquiryTaskProgress)(other)).ScriptID != 0)
				{
					goto __obf_state_1181_0;
				}
				goto IL_0025;
			__obf_state_1181_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_1181_2;
			IL_009b:
				goto __obf_state_1181_3;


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
					case 4:
						((Cfg.Commoncondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 3:
						((Cfg.Commoncondition.InquiryTaskProgress)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
