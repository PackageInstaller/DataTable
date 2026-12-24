namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBackgroundStoryResp : IMessage<ZoneGloryMemoryBackgroundStoryResp>, IMessage, IEquatable<ZoneGloryMemoryBackgroundStoryResp>, IDeepCloneable<ZoneGloryMemoryBackgroundStoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBackgroundStoryResp> _parser = new MessageParser<ZoneGloryMemoryBackgroundStoryResp>(() => new ZoneGloryMemoryBackgroundStoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int ChapterListFieldNumber = 11;

		private static readonly FieldCodec<ZoneGloryMemoryChapterProgressMsg> _repeated_chapterList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneGloryMemoryChapterProgressMsg>)(ZoneGloryMemoryChapterProgressMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemoryChapterProgressMsg> chapterList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBackgroundStoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBackgroundStoryResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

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
		public RepeatedField<ZoneGloryMemoryChapterProgressMsg> ChapterList => chapterList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBackgroundStoryResp()
		{
			chapterList_ = new RepeatedField<ZoneGloryMemoryChapterProgressMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBackgroundStoryResp(ZoneGloryMemoryBackgroundStoryResp other)
		{
			int num = 1;
			ZoneGloryMemoryBackgroundStoryResp zoneGloryMemoryBackgroundStoryResp3 = default;
			ZoneGloryMemoryBackgroundStoryResp zoneGloryMemoryBackgroundStoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryBackgroundStoryResp zoneGloryMemoryBackgroundStoryResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneGloryMemoryBackgroundStoryResp2 = zoneGloryMemoryBackgroundStoryResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneGloryMemoryBackgroundStoryResp2 = zoneGloryMemoryBackgroundStoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneGloryMemoryBackgroundStoryResp.retInfo_ = (RetInfo)obj;
						teamId_ = other.teamId_;
						chapterList_ = ((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(other.chapterList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryBackgroundStoryResp = zoneGloryMemoryBackgroundStoryResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryBackgroundStoryResp3 = this;
					num = 3;
				}
				else
				{
					zoneGloryMemoryBackgroundStoryResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBackgroundStoryResp Clone()
		{
			return new ZoneGloryMemoryBackgroundStoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBackgroundStoryResp)(this)).Equals((ZoneGloryMemoryBackgroundStoryResp)(other as ZoneGloryMemoryBackgroundStoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBackgroundStoryResp other)
		{
			int num = ((other != null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = (object.Equals(((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo, ((ZoneGloryMemoryBackgroundStoryResp)(other)).RetInfo) ? 0 : 4);
					break;
				case 9:
					num = (((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(chapterList_)).Equals((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(other.chapterList_)) ? 6 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId != ((ZoneGloryMemoryBackgroundStoryResp)(other)).TeamId) ? 1 : 9);
					break;
				case 7:
					num = ((other != this) ? 8 : 5);
					break;
				case 6:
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
					if (((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0065;
				case 3:
					num2 ^= ((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId.GetHashCode();
					goto IL_0065;
				case 5:
					num2 ^= chapterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				case 1:
					num2 ^= ((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo.GetHashCode();
					goto IL_004d;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_004d:
					num = 0;
					continue;
					IL_0065:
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
						goto __obf_state_923_default;
			__obf_state_923_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId));
				goto IL_00c9;
			__obf_state_923_2:
				((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(chapterList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemoryChapterProgressMsg>)(_repeated_chapterList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_923_4;
				}
				return;
			__obf_state_923_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_923_default:
				if (retInfo_ != null)
				{
					goto __obf_state_923_1;
				}
				goto IL_0102;
			__obf_state_923_5:
				if (((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId != 0)
				{
					goto __obf_state_923_3;
				}
				goto IL_00c9;
			__obf_state_923_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo));
					goto IL_0102;
				}
			IL_00c9:
				goto __obf_state_923_2;
			IL_0102:
				goto __obf_state_923_5;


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
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b3;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId))))));
					goto IL_0107;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(chapterList_)).CalculateSize((FieldCodec<ZoneGloryMemoryChapterProgressMsg>)(_repeated_chapterList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo))));
					goto IL_00b3;
				case 5:
					if (((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0107;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00b3:
					num = 5;
					continue;
					IL_0107:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBackgroundStoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_924_default;
			__obf_state_924_2:
				((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId = (((ZoneGloryMemoryBackgroundStoryResp)(other)).TeamId);
				goto IL_002c;
			__obf_state_924_4:
				if (((ZoneGloryMemoryBackgroundStoryResp)(other)).TeamId != 0)
				{
					goto __obf_state_924_2;
				}
				goto IL_002c;
			__obf_state_924_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_924_3;
				}
				goto IL_0075;
			__obf_state_924_6:
				((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0090;
			__obf_state_924_0:
				((RetInfo)(((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryBackgroundStoryResp)(other)).RetInfo));
				goto IL_0075;
			__obf_state_924_3:
				if (retInfo_ == null)
				{
					goto __obf_state_924_6;
				}
				goto IL_0090;
			__obf_state_924_5:
				{
					((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(chapterList_)).Add((IEnumerable<ZoneGloryMemoryChapterProgressMsg>)(other.chapterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_924_5;
			IL_0090:
				goto __obf_state_924_0;
			IL_0075:
				goto __obf_state_924_4;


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
					case 8:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0046;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)90) ? 9 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 6:
						((ZoneGloryMemoryBackgroundStoryResp)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0046;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryBackgroundStoryResp)(this)).RetInfo));
						break;
					case 3:
						((RepeatedField<ZoneGloryMemoryChapterProgressMsg>)(chapterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemoryChapterProgressMsg>)(_repeated_chapterList_codec));
						break;
					case 2:
						num = ((num2 == (uint)16) ? 6 : 5);
						continue;
					default:
						{
							num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 8);
							continue;
						}
						IL_0046:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
