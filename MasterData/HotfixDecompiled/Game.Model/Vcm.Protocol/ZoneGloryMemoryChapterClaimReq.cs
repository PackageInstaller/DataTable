namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryChapterClaimReq : IMessage<ZoneGloryMemoryChapterClaimReq>, IMessage, IEquatable<ZoneGloryMemoryChapterClaimReq>, IDeepCloneable<ZoneGloryMemoryChapterClaimReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryChapterClaimReq> _parser = new MessageParser<ZoneGloryMemoryChapterClaimReq>(() => new ZoneGloryMemoryChapterClaimReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int ChapterIdFieldNumber = 2;

		private int chapterId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryChapterClaimReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryChapterClaimReq.Descriptor;

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChapterId
		{
			get
			{
				return chapterId_;
			}
			set
			{
				chapterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterClaimReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterClaimReq(ZoneGloryMemoryChapterClaimReq other)
			: this()
		{
			teamId_ = other.teamId_;
			chapterId_ = other.chapterId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterClaimReq Clone()
		{
			return new ZoneGloryMemoryChapterClaimReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryChapterClaimReq)(this)).Equals((ZoneGloryMemoryChapterClaimReq)(other as ZoneGloryMemoryChapterClaimReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryChapterClaimReq other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId != ((ZoneGloryMemoryChapterClaimReq)(other)).ChapterId) ? 1 : 4);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 2 : 6);
					break;
				case 2:
					num = ((((ZoneGloryMemoryChapterClaimReq)(this)).TeamId == ((ZoneGloryMemoryChapterClaimReq)(other)).TeamId) ? 0 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ZoneGloryMemoryChapterClaimReq)(this)).TeamId.GetHashCode();
					goto IL_00ba;
				case 3:
					num2 ^= ((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId.GetHashCode();
					goto IL_00c5;
				case 2:
					if (((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryChapterClaimReq)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ba;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00c5:
					num = 4;
					continue;
					IL_00ba:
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
						goto __obf_state_925_default;
			__obf_state_925_5:
				if (((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId != 0)
				{
					goto __obf_state_925_3;
				}
				goto IL_0043;
			__obf_state_925_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_925_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId));
				goto IL_0043;
			__obf_state_925_0:
				if (_unknownFields != null)
				{
					goto __obf_state_925_2;
				}
				return;
			__obf_state_925_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryChapterClaimReq)(this)).TeamId));
				goto IL_00eb;
			__obf_state_925_default:
				{
					if (((ZoneGloryMemoryChapterClaimReq)(this)).TeamId != 0)
					{
						goto __obf_state_925_1;
					}
					goto IL_00eb;
				}
			IL_00eb:
				goto __obf_state_925_5;
			IL_0043:
				goto __obf_state_925_0;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneGloryMemoryChapterClaimReq)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId));
					goto IL_00e4;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryChapterClaimReq)(this)).TeamId));
						goto IL_003e;
					}
					IL_003e:
					num = 5;
					continue;
					IL_00e4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryChapterClaimReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_926_default;
			__obf_state_926_4:
				if (((ZoneGloryMemoryChapterClaimReq)(other)).ChapterId != 0)
				{
					goto __obf_state_926_1;
				}
				goto IL_007e;
			__obf_state_926_default:
				if (((ZoneGloryMemoryChapterClaimReq)(other)).TeamId != 0)
				{
					goto __obf_state_926_2;
				}
				goto IL_009c;
			__obf_state_926_1:
				((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId = (((ZoneGloryMemoryChapterClaimReq)(other)).ChapterId);
				goto IL_007e;
			__obf_state_926_2:
				((ZoneGloryMemoryChapterClaimReq)(this)).TeamId = (((ZoneGloryMemoryChapterClaimReq)(other)).TeamId);
				goto IL_009c;
			__obf_state_926_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007e:
				goto __obf_state_926_3;
			IL_009c:
				goto __obf_state_926_4;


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
					case 5:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 1:
						((ZoneGloryMemoryChapterClaimReq)(this)).ChapterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneGloryMemoryChapterClaimReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
