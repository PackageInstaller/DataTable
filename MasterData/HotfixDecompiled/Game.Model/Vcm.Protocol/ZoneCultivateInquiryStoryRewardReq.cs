namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryStoryRewardReq : IMessage<ZoneCultivateInquiryStoryRewardReq>, IMessage, IEquatable<ZoneCultivateInquiryStoryRewardReq>, IDeepCloneable<ZoneCultivateInquiryStoryRewardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryStoryRewardReq> _parser = new MessageParser<ZoneCultivateInquiryStoryRewardReq>(() => new ZoneCultivateInquiryStoryRewardReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ScriptStoryIdFieldNumber = 2;

		private int scriptStoryId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryStoryRewardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[153];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryStoryRewardReq.Descriptor;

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
		public int ScriptStoryId
		{
			get
			{
				return scriptStoryId_;
			}
			set
			{
				scriptStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardReq(ZoneCultivateInquiryStoryRewardReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			scriptStoryId_ = other.scriptStoryId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryStoryRewardReq Clone()
		{
			return new ZoneCultivateInquiryStoryRewardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryStoryRewardReq)(this)).Equals((ZoneCultivateInquiryStoryRewardReq)(other as ZoneCultivateInquiryStoryRewardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryStoryRewardReq other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId == ((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptId) ? 0 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 1 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId != ((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptStoryId) ? 2 : 6);
					break;
				case 6:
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
					if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0094;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0089;
				case 4:
					num2 ^= ((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId.GetHashCode();
					goto IL_0089;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId.GetHashCode();
						goto IL_0094;
					}
					IL_0089:
					num = 3;
					continue;
					IL_0094:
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
						goto __obf_state_837_default;
			__obf_state_837_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_837_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId));
				goto IL_00a0;
			__obf_state_837_default:
				if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId != 0)
				{
					goto __obf_state_837_4;
				}
				goto IL_003c;
			__obf_state_837_3:
				if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId != 0)
				{
					goto __obf_state_837_5;
				}
				goto IL_00a0;
			__obf_state_837_0:
				if (_unknownFields != null)
				{
					goto __obf_state_837_1;
				}
				return;
			__obf_state_837_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId));
					goto IL_003c;
				}
			IL_00a0:
				goto __obf_state_837_0;
			IL_003c:
				goto __obf_state_837_3;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cf;
				case 3:
					if (((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId));
					goto IL_00cf;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId))));
						goto IL_006d;
					}
					IL_00cf:
					num = 3;
					continue;
					IL_006d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryStoryRewardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_838_default;
			__obf_state_838_default:
				if (((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptId != 0)
				{
					goto __obf_state_838_2;
				}
				goto IL_0087;
			__obf_state_838_2:
				((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId = (((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptId);
				goto IL_0087;
			__obf_state_838_1:
				((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId = (((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptStoryId);
				goto IL_0027;
			__obf_state_838_4:
				if (((ZoneCultivateInquiryStoryRewardReq)(other)).ScriptStoryId != 0)
				{
					goto __obf_state_838_1;
				}
				goto IL_0027;
			__obf_state_838_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0087:
				goto __obf_state_838_4;
			IL_0027:
				goto __obf_state_838_3;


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
					case 2:
						((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivateInquiryStoryRewardReq)(this)).ScriptStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
