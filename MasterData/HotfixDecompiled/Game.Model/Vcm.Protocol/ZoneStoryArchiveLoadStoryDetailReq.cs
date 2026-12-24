namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveLoadStoryDetailReq : IMessage<ZoneStoryArchiveLoadStoryDetailReq>, IMessage, IEquatable<ZoneStoryArchiveLoadStoryDetailReq>, IDeepCloneable<ZoneStoryArchiveLoadStoryDetailReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveLoadStoryDetailReq> _parser = new MessageParser<ZoneStoryArchiveLoadStoryDetailReq>(() => new ZoneStoryArchiveLoadStoryDetailReq());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveLoadStoryDetailReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveLoadStoryDetailReq.Descriptor;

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
		public ZoneStoryArchiveLoadStoryDetailReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveLoadStoryDetailReq(ZoneStoryArchiveLoadStoryDetailReq other)
			: this()
		{
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveLoadStoryDetailReq Clone()
		{
			return new ZoneStoryArchiveLoadStoryDetailReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveLoadStoryDetailReq)(this)).Equals((ZoneStoryArchiveLoadStoryDetailReq)(other as ZoneStoryArchiveLoadStoryDetailReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveLoadStoryDetailReq other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId != ((ZoneStoryArchiveLoadStoryDetailReq)(other)).StoryId) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId.GetHashCode();
					goto IL_0028;
				default:
					num2 = 1;
					if (((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0028;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0028:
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
						goto __obf_state_1132_default;
			__obf_state_1132_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1132_1;
				}
				return;
			__obf_state_1132_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId));
				goto IL_0050;
			__obf_state_1132_default:
				if (((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId != 0)
				{
					goto __obf_state_1132_3;
				}
				goto IL_0050;
			__obf_state_1132_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0050:
				goto __obf_state_1132_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0099;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId));
					goto IL_0099;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0099:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveLoadStoryDetailReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1133_default;
			__obf_state_1133_default:
				if (((ZoneStoryArchiveLoadStoryDetailReq)(other)).StoryId != 0)
				{
					goto __obf_state_1133_2;
				}
				goto IL_0039;
			__obf_state_1133_2:
				((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId = (((ZoneStoryArchiveLoadStoryDetailReq)(other)).StoryId);
				goto IL_0039;
			__obf_state_1133_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_1133_1;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((ZoneStoryArchiveLoadStoryDetailReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
