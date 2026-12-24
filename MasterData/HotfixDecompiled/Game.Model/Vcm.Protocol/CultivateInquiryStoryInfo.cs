namespace Vcm.Protocol
{
	public sealed class CultivateInquiryStoryInfo : IMessage<CultivateInquiryStoryInfo>, IMessage, IEquatable<CultivateInquiryStoryInfo>, IDeepCloneable<CultivateInquiryStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateInquiryStoryInfo> _parser = new MessageParser<CultivateInquiryStoryInfo>(() => new CultivateInquiryStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int BigStoryListFieldNumber = 11;

		private static readonly FieldCodec<CultivateInquiryBigStoryInfo> _repeated_bigStoryList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CultivateInquiryBigStoryInfo>)(CultivateInquiryBigStoryInfo.Parser));

		private readonly RepeatedField<CultivateInquiryBigStoryInfo> bigStoryList_ = new RepeatedField<CultivateInquiryBigStoryInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CultivateInquiryStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateInquiryStoryInfo.Descriptor;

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
		public RepeatedField<CultivateInquiryBigStoryInfo> BigStoryList => bigStoryList_;

		[DebuggerNonUserCode]
		public CultivateInquiryStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public CultivateInquiryStoryInfo(CultivateInquiryStoryInfo other)
			: this()
		{
			scriptId_ = other.scriptId_;
			bigStoryList_ = ((RepeatedField<CultivateInquiryBigStoryInfo>)(other.bigStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateInquiryStoryInfo Clone()
		{
			return new CultivateInquiryStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateInquiryStoryInfo)(this)).Equals((CultivateInquiryStoryInfo)(other as CultivateInquiryStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateInquiryStoryInfo other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 4 : 0);
					break;
				case 4:
					num = ((((CultivateInquiryStoryInfo)(this)).ScriptId == ((CultivateInquiryStoryInfo)(other)).ScriptId) ? 6 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<CultivateInquiryBigStoryInfo>)(bigStoryList_)).Equals((RepeatedField<CultivateInquiryBigStoryInfo>)(other.bigStoryList_))) ? 2 : 7);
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryStoryInfo)(this)).ScriptId.GetHashCode()));
					goto IL_001e;
				default:
					num2 = 1;
					if (((CultivateInquiryStoryInfo)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						num2 ^= bigStoryList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RepeatedField<CultivateInquiryBigStoryInfo>)(bigStoryList_)).WriteTo(ref output, (FieldCodec<CultivateInquiryBigStoryInfo>)(_repeated_bigStoryList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryStoryInfo)(this)).ScriptId));
					break;
				default:
					if (((CultivateInquiryStoryInfo)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryStoryInfo)(this)).ScriptId))));
					goto IL_00e4;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CultivateInquiryBigStoryInfo>)(bigStoryList_)).CalculateSize((FieldCodec<CultivateInquiryBigStoryInfo>)(_repeated_bigStoryList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CultivateInquiryStoryInfo)(this)).ScriptId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00e4;
					}
					IL_00e4:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateInquiryStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_640_default;
			__obf_state_640_0:
				((CultivateInquiryStoryInfo)(this)).ScriptId = (((CultivateInquiryStoryInfo)(other)).ScriptId);
				goto IL_002c;
			__obf_state_640_default:
				if (((CultivateInquiryStoryInfo)(other)).ScriptId != 0)
				{
					goto __obf_state_640_0;
				}
				goto IL_002c;
			__obf_state_640_1:
				{
					((RepeatedField<CultivateInquiryBigStoryInfo>)(bigStoryList_)).Add((IEnumerable<CultivateInquiryBigStoryInfo>)(other.bigStoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_640_1;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)90) ? 4 : 2);
						continue;
					case 1:
						((CultivateInquiryStoryInfo)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<CultivateInquiryBigStoryInfo>)(bigStoryList_)).AddEntriesFrom(ref input, (FieldCodec<CultivateInquiryBigStoryInfo>)(_repeated_bigStoryList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
