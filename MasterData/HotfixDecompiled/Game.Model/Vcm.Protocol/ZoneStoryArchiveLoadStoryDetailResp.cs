namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveLoadStoryDetailResp : IMessage<ZoneStoryArchiveLoadStoryDetailResp>, IMessage, IEquatable<ZoneStoryArchiveLoadStoryDetailResp>, IDeepCloneable<ZoneStoryArchiveLoadStoryDetailResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveLoadStoryDetailResp> _parser = new MessageParser<ZoneStoryArchiveLoadStoryDetailResp>(() => new ZoneStoryArchiveLoadStoryDetailResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int StoryIdFieldNumber = 2;

		private int storyId_;

		public const int StoryDetailFieldNumber = 3;

		private ByteString storyDetail_;

		public const int VideoKeyInfoFieldNumber = 4;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveLoadStoryDetailResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveLoadStoryDetailResp.Descriptor;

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
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveLoadStoryDetailResp()
		{
			storyDetail_ = ByteString.Empty;
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveLoadStoryDetailResp(ZoneStoryArchiveLoadStoryDetailResp other)
		{
			int num = 2;
			ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp6 = default;
			ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp3 = default;
			ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp4 = default;
			object obj3 = default;
			ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp = default;
			object obj = default;
			while (true)
			{
				ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp5;
				object obj4;
				ZoneStoryArchiveLoadStoryDetailResp zoneStoryArchiveLoadStoryDetailResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneStoryArchiveLoadStoryDetailResp5 = zoneStoryArchiveLoadStoryDetailResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00b5;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneStoryArchiveLoadStoryDetailResp6 = this;
						num = 5;
					}
					else
					{
						zoneStoryArchiveLoadStoryDetailResp6 = this;
						num = 1;
					}
					break;
				case 5:
					zoneStoryArchiveLoadStoryDetailResp5 = zoneStoryArchiveLoadStoryDetailResp6;
					obj4 = null;
					goto IL_00b5;
				case 4:
					zoneStoryArchiveLoadStoryDetailResp2 = zoneStoryArchiveLoadStoryDetailResp3;
					obj2 = null;
					goto IL_00dc;
				case 0:
					zoneStoryArchiveLoadStoryDetailResp4.retInfo_ = (RetInfo)obj3;
					storyId_ = other.storyId_;
					storyDetail_ = other.storyDetail_;
					if (other.videoKeyInfo_ == null)
					{
						zoneStoryArchiveLoadStoryDetailResp3 = this;
						num = 4;
					}
					else
					{
						zoneStoryArchiveLoadStoryDetailResp3 = this;
						num = 6;
					}
					break;
				case 6:
					zoneStoryArchiveLoadStoryDetailResp2 = zoneStoryArchiveLoadStoryDetailResp3;
					obj2 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_00dc;
				case 3:
					{
						zoneStoryArchiveLoadStoryDetailResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b5:
					obj3 = obj4;
					zoneStoryArchiveLoadStoryDetailResp4 = zoneStoryArchiveLoadStoryDetailResp5;
					num = 0;
					break;
					IL_00dc:
					obj = obj2;
					zoneStoryArchiveLoadStoryDetailResp = zoneStoryArchiveLoadStoryDetailResp2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveLoadStoryDetailResp Clone()
		{
			return new ZoneStoryArchiveLoadStoryDetailResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveLoadStoryDetailResp)(this)).Equals((ZoneStoryArchiveLoadStoryDetailResp)(other as ZoneStoryArchiveLoadStoryDetailResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveLoadStoryDetailResp other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId == ((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryId) ? 4 : 8);
					break;
				case 6:
					num = ((other != this) ? 9 : 5);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!object.Equals(((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo, ((ZoneStoryArchiveLoadStoryDetailResp)(other)).RetInfo)) ? 7 : 11);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo, ((ZoneStoryArchiveLoadStoryDetailResp)(other)).VideoKeyInfo) ? 0 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail) != (ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryDetail) ? 10 : 3);
					break;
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
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId.GetHashCode()));
					goto IL_00d4;
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_0039;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d4;
				case 6:
					if (videoKeyInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0165;
				case 5:
					if (((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail)).Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c9;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail.GetHashCode()));
					goto IL_00c9;
				case 4:
					{
						num2 ^= ((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo.GetHashCode();
						goto IL_0165;
					}
					IL_0039:
					num = 7;
					continue;
					IL_00c9:
					num = 6;
					continue;
					IL_0165:
					num = 3;
					continue;
					IL_00d4:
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
						goto __obf_state_1134_default;
			__obf_state_1134_1:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1134_2;
				}
				goto IL_0043;
			__obf_state_1134_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1134_6;
				}
				goto IL_00ae;
			__obf_state_1134_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1134_7;
				}
				return;
			__obf_state_1134_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId));
				goto IL_01a9;
			__obf_state_1134_5:
				if (((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId != 0)
				{
					goto __obf_state_1134_9;
				}
				goto IL_01a9;
			__obf_state_1134_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1134_3:
				if (((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail)).Length != 0)
				{
					goto __obf_state_1134_8;
				}
				goto IL_00a3;
			__obf_state_1134_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo));
				goto IL_00ae;
			__obf_state_1134_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo));
				goto IL_0043;
			__obf_state_1134_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail));
					goto IL_00a3;
				}
			IL_0043:
				goto __obf_state_1134_4;
			IL_00a3:
				goto __obf_state_1134_1;
			IL_00ae:
				goto __obf_state_1134_5;
			IL_01a9:
				goto __obf_state_1134_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId));
					goto IL_00da;
				case 5:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo))));
					goto IL_010a;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 2:
					if (videoKeyInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail))));
					goto IL_0049;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo))))));
					goto IL_0039;
				case 8:
					if (((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00da;
				case 4:
					{
						if (((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail)).Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0049;
					}
					IL_010a:
					num = 8;
					continue;
					IL_0049:
					num = 2;
					continue;
					IL_00da:
					num = 4;
					continue;
					IL_0039:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveLoadStoryDetailResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1135_default;
			__obf_state_1135_4:
				((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId = (((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryId);
				goto IL_0096;
			__obf_state_1135_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1135_2;
				}
				goto IL_00ac;
			__obf_state_1135_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1135_10;
				}
				goto IL_0199;
			__obf_state_1135_5:
				((VideoSecretKeyInfoMsg)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneStoryArchiveLoadStoryDetailResp)(other)).VideoKeyInfo));
				goto IL_00bf;
			__obf_state_1135_12:
				((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_004f;
			__obf_state_1135_10:
				((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0199;
			__obf_state_1135_3:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1135_11;
				}
				goto IL_00bf;
			__obf_state_1135_6:
				if (((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryId != 0)
				{
					goto __obf_state_1135_4;
				}
				goto IL_0096;
			__obf_state_1135_11:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1135_12;
				}
				goto IL_004f;
			__obf_state_1135_9:
				((RetInfo)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStoryArchiveLoadStoryDetailResp)(other)).RetInfo));
				goto IL_00ac;
			__obf_state_1135_8:
				if (((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryDetail)).Length != 0)
				{
					goto __obf_state_1135_0;
				}
				goto IL_01c7;
			__obf_state_1135_0:
				((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail = (ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(other)).StoryDetail);
				goto IL_01c7;
			__obf_state_1135_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0199:
				goto __obf_state_1135_9;
			IL_01c7:
				goto __obf_state_1135_3;
			IL_0096:
				goto __obf_state_1135_8;
			IL_00ac:
				goto __obf_state_1135_6;
			IL_004f:
				goto __obf_state_1135_5;
			IL_00bf:
				goto __obf_state_1135_7;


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
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)(10)) ? 4 : 11);
						continue;
					case 9:
						((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_00a1;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).VideoKeyInfo));
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 3);
						continue;
					case 0:
						((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(26)) ? 12 : 13);
						continue;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0052;
						}
						num = 0;
						continue;
					case 14:
						if (videoKeyInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00a1;
					case 12:
						((ZoneStoryArchiveLoadStoryDetailResp)(this)).StoryDetail = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 13:
						if (num2 != (uint)34)
						{
							goto IL_0052;
						}
						num = 14;
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 6:
						((ZoneStoryArchiveLoadStoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ac;
					case 4:
						{
							if (retInfo_ == null)
							{
								num = 6;
								continue;
							}
							goto IL_00ac;
						}
						IL_00ac:
						num = 10;
						continue;
						IL_0052:
						num = 8;
						continue;
						IL_00a1:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
