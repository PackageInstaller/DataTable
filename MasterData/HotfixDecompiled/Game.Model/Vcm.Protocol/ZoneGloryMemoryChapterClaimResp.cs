namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryChapterClaimResp : IMessage<ZoneGloryMemoryChapterClaimResp>, IMessage, IEquatable<ZoneGloryMemoryChapterClaimResp>, IDeepCloneable<ZoneGloryMemoryChapterClaimResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryChapterClaimResp> _parser = new MessageParser<ZoneGloryMemoryChapterClaimResp>(() => new ZoneGloryMemoryChapterClaimResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int ChapterIdFieldNumber = 3;

		private int chapterId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryChapterClaimResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryChapterClaimResp.Descriptor;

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
		public ZoneGloryMemoryChapterClaimResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterClaimResp(ZoneGloryMemoryChapterClaimResp other)
		{
			int num = 2;
			ZoneGloryMemoryChapterClaimResp zoneGloryMemoryChapterClaimResp3 = default;
			ZoneGloryMemoryChapterClaimResp zoneGloryMemoryChapterClaimResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryChapterClaimResp zoneGloryMemoryChapterClaimResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneGloryMemoryChapterClaimResp2 = zoneGloryMemoryChapterClaimResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneGloryMemoryChapterClaimResp2 = zoneGloryMemoryChapterClaimResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneGloryMemoryChapterClaimResp.retInfo_ = (RetInfo)obj;
						teamId_ = other.teamId_;
						chapterId_ = other.chapterId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryChapterClaimResp = zoneGloryMemoryChapterClaimResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryChapterClaimResp3 = this;
					num = 3;
				}
				else
				{
					zoneGloryMemoryChapterClaimResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryChapterClaimResp Clone()
		{
			return new ZoneGloryMemoryChapterClaimResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryChapterClaimResp)(this)).Equals((ZoneGloryMemoryChapterClaimResp)(other as ZoneGloryMemoryChapterClaimResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryChapterClaimResp other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!object.Equals(((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo, ((ZoneGloryMemoryChapterClaimResp)(other)).RetInfo)) ? 5 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId == ((ZoneGloryMemoryChapterClaimResp)(other)).ChapterId) ? 2 : 7);
					break;
				case 8:
					num = ((((ZoneGloryMemoryChapterClaimResp)(this)).TeamId != ((ZoneGloryMemoryChapterClaimResp)(other)).TeamId) ? 0 : 6);
					break;
				case 2:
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
				case 4:
					num2 ^= ((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId.GetHashCode();
					goto IL_004e;
				case 1:
					if (((ZoneGloryMemoryChapterClaimResp)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00af;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo.GetHashCode()));
					goto IL_00a4;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00a4;
				case 5:
					if (((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryChapterClaimResp)(this)).TeamId.GetHashCode()));
					goto IL_00af;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_004e:
					num = 3;
					continue;
					IL_00af:
					num = 5;
					continue;
					IL_00a4:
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
						goto __obf_state_927_default;
			__obf_state_927_1:
				if (_unknownFields != null)
				{
					goto __obf_state_927_4;
				}
				return;
			__obf_state_927_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_927_2:
				if (((ZoneGloryMemoryChapterClaimResp)(this)).TeamId != 0)
				{
					goto __obf_state_927_6;
				}
				goto IL_0067;
			__obf_state_927_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId));
				goto IL_005f;
			__obf_state_927_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo));
				goto IL_00ac;
			__obf_state_927_3:
				if (((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId != 0)
				{
					goto __obf_state_927_0;
				}
				goto IL_005f;
			__obf_state_927_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryChapterClaimResp)(this)).TeamId));
				goto IL_0067;
			__obf_state_927_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_927_7;
					}
					goto IL_00ac;
				}
			IL_0067:
				goto __obf_state_927_3;
			IL_00ac:
				goto __obf_state_927_2;
			IL_005f:
				goto __obf_state_927_1;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_006c;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId))));
					goto IL_0036;
				case 5:
					if (((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo));
					goto IL_006c;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryChapterClaimResp)(this)).TeamId));
					goto IL_002e;
				case 4:
					{
						if (((ZoneGloryMemoryChapterClaimResp)(this)).TeamId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_002e;
					}
					IL_006c:
					num = 4;
					continue;
					IL_002e:
					num = 5;
					continue;
					IL_0036:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryChapterClaimResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_928_default;
			__obf_state_928_2:
				((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId = (((ZoneGloryMemoryChapterClaimResp)(other)).ChapterId);
				goto IL_009a;
			__obf_state_928_3:
				if (retInfo_ == null)
				{
					goto __obf_state_928_5;
				}
				goto IL_012e;
			__obf_state_928_5:
				((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_012e;
			__obf_state_928_8:
				if (((ZoneGloryMemoryChapterClaimResp)(other)).ChapterId != 0)
				{
					goto __obf_state_928_2;
				}
				goto IL_009a;
			__obf_state_928_6:
				if (((ZoneGloryMemoryChapterClaimResp)(other)).TeamId != 0)
				{
					goto __obf_state_928_0;
				}
				goto IL_007c;
			__obf_state_928_4:
				((RetInfo)(((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryChapterClaimResp)(other)).RetInfo));
				goto IL_00ce;
			__obf_state_928_0:
				((ZoneGloryMemoryChapterClaimResp)(this)).TeamId = (((ZoneGloryMemoryChapterClaimResp)(other)).TeamId);
				goto IL_007c;
			__obf_state_928_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_928_3;
				}
				goto IL_00ce;
			__obf_state_928_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009a:
				goto __obf_state_928_1;
			IL_00ce:
				goto __obf_state_928_6;
			IL_012e:
				goto __obf_state_928_4;
			IL_007c:
				goto __obf_state_928_8;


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
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo));
						break;
					case 6:
						((ZoneGloryMemoryChapterClaimResp)(this)).ChapterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 0 : 6);
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_013e;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 9);
						continue;
					case 2:
						((ZoneGloryMemoryChapterClaimResp)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneGloryMemoryChapterClaimResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_013e;
					case 9:
						{
							num = ((num2 != (uint)16) ? 5 : 2);
							continue;
						}
						IL_013e:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
