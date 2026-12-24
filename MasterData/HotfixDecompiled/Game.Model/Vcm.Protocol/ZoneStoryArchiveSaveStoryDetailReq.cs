namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveSaveStoryDetailReq : IMessage<ZoneStoryArchiveSaveStoryDetailReq>, IMessage, IEquatable<ZoneStoryArchiveSaveStoryDetailReq>, IDeepCloneable<ZoneStoryArchiveSaveStoryDetailReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveSaveStoryDetailReq> _parser = new MessageParser<ZoneStoryArchiveSaveStoryDetailReq>(() => new ZoneStoryArchiveSaveStoryDetailReq());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int StoryDetailFieldNumber = 2;

		private ByteString storyDetail_ = ByteString.Empty;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveSaveStoryDetailReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveSaveStoryDetailReq.Descriptor;

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString StoryDetail
		{
			get
			{
				return storyDetail_;
			}
			set
			{
				storyDetail_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveSaveStoryDetailReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveSaveStoryDetailReq(ZoneStoryArchiveSaveStoryDetailReq other)
			: this()
		{
			storyId_ = other.storyId_;
			storyDetail_ = other.storyDetail_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveSaveStoryDetailReq Clone()
		{
			return new ZoneStoryArchiveSaveStoryDetailReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveSaveStoryDetailReq)(this)).Equals((ZoneStoryArchiveSaveStoryDetailReq)(other as ZoneStoryArchiveSaveStoryDetailReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveSaveStoryDetailReq other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId == ((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryId) ? 5 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail) != (ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryDetail) ? 4 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail.GetHashCode()));
					goto IL_005a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 4:
					if (((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail)).Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId.GetHashCode()));
						goto IL_0052;
					}
					IL_005a:
					num = 3;
					continue;
					IL_0052:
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
						goto __obf_state_1128_default;
			__obf_state_1128_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId));
				goto IL_00ae;
			__obf_state_1128_3:
				if (((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail)).Length != 0)
				{
					goto __obf_state_1128_0;
				}
				goto IL_006a;
			__obf_state_1128_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1128_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1128_5;
				}
				return;
			__obf_state_1128_default:
				if (((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId != 0)
				{
					goto __obf_state_1128_2;
				}
				goto IL_00ae;
			__obf_state_1128_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail));
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_1128_1;
			IL_00ae:
				goto __obf_state_1128_3;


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
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId))));
					goto IL_0036;
				case 3:
					if (((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail)).Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00a2;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail));
					goto IL_00a2;
				default:
					num2 = 0;
					if (((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0036:
					num = 3;
					continue;
					IL_00a2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveSaveStoryDetailReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1129_default;
			__obf_state_1129_3:
				if (((ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryDetail)).Length != 0)
				{
					goto __obf_state_1129_1;
				}
				goto IL_0088;
			__obf_state_1129_2:
				((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId = (((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryId);
				goto IL_00a3;
			__obf_state_1129_default:
				if (((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryId != 0)
				{
					goto __obf_state_1129_2;
				}
				goto IL_00a3;
			__obf_state_1129_1:
				((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail = (ByteString)(((ZoneStoryArchiveSaveStoryDetailReq)(other)).StoryDetail);
				goto IL_0088;
			__obf_state_1129_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_1129_4;
			IL_00a3:
				goto __obf_state_1129_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryDetail = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)18) ? 3 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneStoryArchiveSaveStoryDetailReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
