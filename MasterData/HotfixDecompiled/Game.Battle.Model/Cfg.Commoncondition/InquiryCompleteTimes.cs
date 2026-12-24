namespace Cfg.Commoncondition
{
	public sealed class InquiryCompleteTimes : IMessage<InquiryCompleteTimes>, IMessage, IEquatable<InquiryCompleteTimes>, IDeepCloneable<InquiryCompleteTimes>, IBufferMessage
	{
		private static readonly MessageParser<InquiryCompleteTimes> _parser = new MessageParser<InquiryCompleteTimes>(() => new InquiryCompleteTimes());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int TimesFieldNumber = 2;

		private int times_;

		[DebuggerNonUserCode]
		public static MessageParser<InquiryCompleteTimes> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[86];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => InquiryCompleteTimes.Descriptor;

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
		public int Times
		{
			get
			{
				return times_;
			}
			set
			{
				times_ = value;
			}
		}

		[DebuggerNonUserCode]
		public InquiryCompleteTimes()
		{
		}

		[DebuggerNonUserCode]
		public InquiryCompleteTimes(InquiryCompleteTimes other)
			: this()
		{
			scriptID_ = other.scriptID_;
			times_ = other.times_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public InquiryCompleteTimes Clone()
		{
			return new InquiryCompleteTimes(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((InquiryCompleteTimes)(this)).Equals((InquiryCompleteTimes)(other as InquiryCompleteTimes));
		}

		[DebuggerNonUserCode]
		public bool Equals(InquiryCompleteTimes other)
		{
			int num = ((other == null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((InquiryCompleteTimes)(this)).ScriptID == ((InquiryCompleteTimes)(other)).ScriptID) ? 7 : 1);
					break;
				case 6:
					num = ((other != this) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((InquiryCompleteTimes)(this)).Times != ((InquiryCompleteTimes)(other)).Times) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((InquiryCompleteTimes)(this)).Times.GetHashCode()));
					goto IL_004f;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((InquiryCompleteTimes)(this)).Times != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((InquiryCompleteTimes)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006c;
				case 4:
					{
						num2 ^= ((InquiryCompleteTimes)(this)).ScriptID.GetHashCode();
						goto IL_006c;
					}
					IL_004f:
					num = 0;
					continue;
					IL_006c:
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
						goto __obf_state_1316_default;
			__obf_state_1316_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((InquiryCompleteTimes)(this)).ScriptID));
				goto IL_0082;
			__obf_state_1316_3:
				if (((InquiryCompleteTimes)(this)).Times != 0)
				{
					goto __obf_state_1316_2;
				}
				goto IL_006a;
			__obf_state_1316_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1316_0;
				}
				return;
			__obf_state_1316_default:
				if (((InquiryCompleteTimes)(this)).ScriptID != 0)
				{
					goto __obf_state_1316_5;
				}
				goto IL_0082;
			__obf_state_1316_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1316_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((InquiryCompleteTimes)(this)).Times));
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_1316_1;
			IL_0082:
				goto __obf_state_1316_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((InquiryCompleteTimes)(this)).ScriptID))));
					goto IL_00ef;
				default:
					num2 = 0;
					if (((InquiryCompleteTimes)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ef;
				case 3:
					if (((InquiryCompleteTimes)(this)).Times != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((InquiryCompleteTimes)(this)).Times))));
					goto IL_0058;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00ef:
					num = 3;
					continue;
					IL_0058:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(InquiryCompleteTimes other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1317_default;
			__obf_state_1317_0:
				((InquiryCompleteTimes)(this)).Times = (((InquiryCompleteTimes)(other)).Times);
				goto IL_0056;
			__obf_state_1317_2:
				if (((InquiryCompleteTimes)(other)).Times != 0)
				{
					goto __obf_state_1317_0;
				}
				goto IL_0056;
			__obf_state_1317_default:
				if (((InquiryCompleteTimes)(other)).ScriptID != 0)
				{
					goto __obf_state_1317_3;
				}
				goto IL_006e;
			__obf_state_1317_3:
				((InquiryCompleteTimes)(this)).ScriptID = (((InquiryCompleteTimes)(other)).ScriptID);
				goto IL_006e;
			__obf_state_1317_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006e:
				goto __obf_state_1317_2;
			IL_0056:
				goto __obf_state_1317_1;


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
					case 3:
						((InquiryCompleteTimes)(this)).Times = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((InquiryCompleteTimes)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
