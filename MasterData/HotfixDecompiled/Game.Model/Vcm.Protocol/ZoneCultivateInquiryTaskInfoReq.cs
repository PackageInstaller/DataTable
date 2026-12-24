namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryTaskInfoReq : IMessage<ZoneCultivateInquiryTaskInfoReq>, IMessage, IEquatable<ZoneCultivateInquiryTaskInfoReq>, IDeepCloneable<ZoneCultivateInquiryTaskInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryTaskInfoReq> _parser = new MessageParser<ZoneCultivateInquiryTaskInfoReq>(() => new ZoneCultivateInquiryTaskInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryTaskInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[146];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryTaskInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoReq(ZoneCultivateInquiryTaskInfoReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryTaskInfoReq Clone()
		{
			return new ZoneCultivateInquiryTaskInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryTaskInfoReq)(this)).Equals((ZoneCultivateInquiryTaskInfoReq)(other as ZoneCultivateInquiryTaskInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryTaskInfoReq other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId == ((ZoneCultivateInquiryTaskInfoReq)(other)).ScriptId) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 4:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				case 1:
					{
						num2 ^= ((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId.GetHashCode();
						goto IL_0073;
					}
					IL_0073:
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
						goto __obf_state_825_default;
			__obf_state_825_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_825_default:
				if (((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId != 0)
				{
					goto __obf_state_825_2;
				}
				goto IL_007a;
			__obf_state_825_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId));
				goto IL_007a;
			__obf_state_825_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_825_3;
					}
					return;
				}
			IL_007a:
				goto __obf_state_825_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009f;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId))));
					goto IL_009f;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_009f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryTaskInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_826_default;
			__obf_state_826_default:
				if (((ZoneCultivateInquiryTaskInfoReq)(other)).ScriptId != 0)
				{
					goto __obf_state_826_0;
				}
				goto IL_0040;
			__obf_state_826_0:
				((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId = (((ZoneCultivateInquiryTaskInfoReq)(other)).ScriptId);
				goto IL_0040;
			__obf_state_826_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_826_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 3:
						((ZoneCultivateInquiryTaskInfoReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
