namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveStoryIDStatus : IMessage<ZoneStoryArchiveStoryIDStatus>, IMessage, IEquatable<ZoneStoryArchiveStoryIDStatus>, IDeepCloneable<ZoneStoryArchiveStoryIDStatus>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveStoryIDStatus> _parser = new MessageParser<ZoneStoryArchiveStoryIDStatus>(() => new ZoneStoryArchiveStoryIDStatus());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int StatusFieldNumber = 2;

		private bool status_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveStoryIDStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[91];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveStoryIDStatus.Descriptor;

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
		public bool Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveStoryIDStatus()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveStoryIDStatus(ZoneStoryArchiveStoryIDStatus other)
			: this()
		{
			storyId_ = other.storyId_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveStoryIDStatus Clone()
		{
			return new ZoneStoryArchiveStoryIDStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveStoryIDStatus)(this)).Equals((ZoneStoryArchiveStoryIDStatus)(other as ZoneStoryArchiveStoryIDStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveStoryIDStatus other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 6);
					break;
				case 3:
					num = ((((ZoneStoryArchiveStoryIDStatus)(this)).StoryId == ((ZoneStoryArchiveStoryIDStatus)(other)).StoryId) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneStoryArchiveStoryIDStatus)(this)).Status != ((ZoneStoryArchiveStoryIDStatus)(other)).Status) ? 5 : 7);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneStoryArchiveStoryIDStatus)(this)).Status.GetHashCode();
					goto IL_00d7;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveStoryIDStatus)(this)).StoryId.GetHashCode()));
					goto IL_0026;
				default:
					num2 = 1;
					if (((ZoneStoryArchiveStoryIDStatus)(this)).StoryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 1:
					if (((ZoneStoryArchiveStoryIDStatus)(this)).Status)
					{
						num = 3;
						continue;
					}
					goto IL_00d7;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00d7:
					num = 5;
					continue;
					IL_0026:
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
						goto __obf_state_187_default;
			__obf_state_187_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneStoryArchiveStoryIDStatus)(this)).Status ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00e2;
			__obf_state_187_default:
				if (((ZoneStoryArchiveStoryIDStatus)(this)).StoryId != 0)
				{
					goto __obf_state_187_1;
				}
				goto IL_0070;
			__obf_state_187_5:
				if (_unknownFields != null)
				{
					goto __obf_state_187_2;
				}
				return;
			__obf_state_187_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_187_0:
				if (((ZoneStoryArchiveStoryIDStatus)(this)).Status)
				{
					goto __obf_state_187_3;
				}
				goto IL_00e2;
			__obf_state_187_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveStoryIDStatus)(this)).StoryId));
					goto IL_0070;
				}
			IL_0070:
				goto __obf_state_187_0;
			IL_00e2:
				goto __obf_state_187_5;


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
					if (((ZoneStoryArchiveStoryIDStatus)(this)).Status)
					{
						num = 3;
						continue;
					}
					goto IL_00da;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += 2;
					goto IL_00da;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneStoryArchiveStoryIDStatus)(this)).StoryId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveStoryIDStatus)(this)).StoryId));
					goto IL_0026;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0026:
					num = 4;
					continue;
					IL_00da:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveStoryIDStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_188_default;
			__obf_state_188_0:
				if (((ZoneStoryArchiveStoryIDStatus)(other)).Status)
				{
					goto __obf_state_188_3;
				}
				goto IL_009b;
			__obf_state_188_3:
				((ZoneStoryArchiveStoryIDStatus)(this)).Status = ((((ZoneStoryArchiveStoryIDStatus)(other)).Status ? ((byte)1) : ((byte)0))) != 0;
				goto IL_009b;
			__obf_state_188_2:
				((ZoneStoryArchiveStoryIDStatus)(this)).StoryId = (((ZoneStoryArchiveStoryIDStatus)(other)).StoryId);
				goto IL_0081;
			__obf_state_188_default:
				if (((ZoneStoryArchiveStoryIDStatus)(other)).StoryId != 0)
				{
					goto __obf_state_188_2;
				}
				goto IL_0081;
			__obf_state_188_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_188_4;
			IL_0081:
				goto __obf_state_188_0;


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
					case 1:
						((ZoneStoryArchiveStoryIDStatus)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 3 : 0);
						continue;
					case 3:
						((ZoneStoryArchiveStoryIDStatus)(this)).Status = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
