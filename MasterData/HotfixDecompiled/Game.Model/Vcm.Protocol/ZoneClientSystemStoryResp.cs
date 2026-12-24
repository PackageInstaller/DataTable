namespace Vcm.Protocol
{
	public sealed class ZoneClientSystemStoryResp : IMessage<ZoneClientSystemStoryResp>, IMessage, IEquatable<ZoneClientSystemStoryResp>, IDeepCloneable<ZoneClientSystemStoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneClientSystemStoryResp> _parser = new MessageParser<ZoneClientSystemStoryResp>(() => new ZoneClientSystemStoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SystemStoryListFieldNumber = 2;

		private static readonly FieldCodec<ZoneSystemStoryItem> _repeated_systemStoryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneSystemStoryItem>)(ZoneSystemStoryItem.Parser));

		private readonly RepeatedField<ZoneSystemStoryItem> systemStoryList_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientSystemStoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientSystemStoryResp.Descriptor;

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
		public RepeatedField<ZoneSystemStoryItem> SystemStoryList => systemStoryList_;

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
		public ZoneClientSystemStoryResp()
		{
			systemStoryList_ = new RepeatedField<ZoneSystemStoryItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryResp(ZoneClientSystemStoryResp other)
		{
			int num = 6;
			ZoneClientSystemStoryResp zoneClientSystemStoryResp4 = default;
			ZoneClientSystemStoryResp zoneClientSystemStoryResp6 = default;
			object obj4 = default;
			ZoneClientSystemStoryResp zoneClientSystemStoryResp2 = default;
			ZoneClientSystemStoryResp zoneClientSystemStoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneClientSystemStoryResp zoneClientSystemStoryResp3;
				object obj2;
				ZoneClientSystemStoryResp zoneClientSystemStoryResp5;
				object obj3;
				switch (num)
				{
				case 1:
					zoneClientSystemStoryResp3 = zoneClientSystemStoryResp4;
					obj2 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_00dd;
				case 0:
					zoneClientSystemStoryResp6.retInfo_ = (RetInfo)obj4;
					systemStoryList_ = ((RepeatedField<ZoneSystemStoryItem>)(other.systemStoryList_)).Clone();
					if (other.videoKeyInfo_ == null)
					{
						zoneClientSystemStoryResp4 = this;
						num = 5;
					}
					else
					{
						zoneClientSystemStoryResp4 = this;
						num = 1;
					}
					break;
				case 4:
					zoneClientSystemStoryResp5 = zoneClientSystemStoryResp2;
					obj3 = null;
					goto IL_00b6;
				case 5:
					zoneClientSystemStoryResp3 = zoneClientSystemStoryResp4;
					obj2 = null;
					goto IL_00dd;
				case 3:
					zoneClientSystemStoryResp5 = zoneClientSystemStoryResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00b6;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneClientSystemStoryResp2 = this;
						num = 4;
					}
					else
					{
						zoneClientSystemStoryResp2 = this;
						num = 3;
					}
					break;
				case 2:
					{
						zoneClientSystemStoryResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00dd:
					obj = obj2;
					zoneClientSystemStoryResp = zoneClientSystemStoryResp3;
					num = 2;
					break;
					IL_00b6:
					obj4 = obj3;
					zoneClientSystemStoryResp6 = zoneClientSystemStoryResp5;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryResp Clone()
		{
			return new ZoneClientSystemStoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientSystemStoryResp)(this)).Equals((ZoneClientSystemStoryResp)(other as ZoneClientSystemStoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientSystemStoryResp other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneClientSystemStoryResp)(this)).VideoKeyInfo, ((ZoneClientSystemStoryResp)(other)).VideoKeyInfo) ? 7 : 6);
					break;
				case 8:
					num = (((RepeatedField<ZoneSystemStoryItem>)(systemStoryList_)).Equals((RepeatedField<ZoneSystemStoryItem>)(other.systemStoryList_)) ? 2 : 4);
					break;
				case 1:
					num = ((other == this) ? 3 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((ZoneClientSystemStoryResp)(this)).RetInfo, ((ZoneClientSystemStoryResp)(other)).RetInfo) ? 8 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneClientSystemStoryResp)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_004e;
				case 5:
					num2 ^= systemStoryList_.GetHashCode();
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_004e;
				case 2:
					num2 ^= ((ZoneClientSystemStoryResp)(this)).RetInfo.GetHashCode();
					goto IL_00d8;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00d8;
					}
					IL_00d8:
					num = 5;
					continue;
					IL_004e:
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
						goto __obf_state_545_default;
			__obf_state_545_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneClientSystemStoryResp)(this)).RetInfo));
				goto IL_00f9;
			__obf_state_545_2:
				if (_unknownFields != null)
				{
					goto __obf_state_545_0;
				}
				return;
			__obf_state_545_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_545_1:
				((RepeatedField<ZoneSystemStoryItem>)(systemStoryList_)).WriteTo(ref output, (FieldCodec<ZoneSystemStoryItem>)(_repeated_systemStoryList_codec));
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_545_3;
				}
				goto IL_010f;
			__obf_state_545_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneClientSystemStoryResp)(this)).VideoKeyInfo));
				goto IL_010f;
			__obf_state_545_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_545_4;
					}
					goto IL_00f9;
				}
			IL_00f9:
				goto __obf_state_545_1;
			IL_010f:
				goto __obf_state_545_2;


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
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneClientSystemStoryResp)(this)).RetInfo))))));
					goto IL_0121;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 += ((RepeatedField<ZoneSystemStoryItem>)(systemStoryList_)).CalculateSize((FieldCodec<ZoneSystemStoryItem>)(_repeated_systemStoryList_codec));
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00f0;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneClientSystemStoryResp)(this)).VideoKeyInfo));
						goto IL_00f0;
					}
					IL_00f0:
					num = 2;
					continue;
					IL_0121:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientSystemStoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_546_default;
			__obf_state_546_7:
				((ZoneClientSystemStoryResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0049;
			__obf_state_546_8:
				((RetInfo)(((ZoneClientSystemStoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneClientSystemStoryResp)(other)).RetInfo));
				goto IL_0051;
			__obf_state_546_0:
				((ZoneClientSystemStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_009d;
			__obf_state_546_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_546_1;
				}
				goto IL_0051;
			__obf_state_546_2:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_546_7;
				}
				goto IL_0049;
			__obf_state_546_5:
				((VideoSecretKeyInfoMsg)(((ZoneClientSystemStoryResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneClientSystemStoryResp)(other)).VideoKeyInfo));
				goto IL_00c8;
			__obf_state_546_6:
				((RepeatedField<ZoneSystemStoryItem>)(systemStoryList_)).Add((IEnumerable<ZoneSystemStoryItem>)(other.systemStoryList_));
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_546_2;
				}
				goto IL_00c8;
			__obf_state_546_1:
				if (retInfo_ == null)
				{
					goto __obf_state_546_0;
				}
				goto IL_009d;
			__obf_state_546_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_546_6;
			IL_00c8:
				goto __obf_state_546_3;
			IL_0049:
				goto __obf_state_546_5;
			IL_009d:
				goto __obf_state_546_8;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_012d;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneClientSystemStoryResp)(this)).RetInfo));
						break;
					case 6:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 11 : 10);
						continue;
					case 1:
						((ZoneClientSystemStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_012d;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 3);
						continue;
					case 0:
						num = ((num2 != (uint)18) ? 6 : 7);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneClientSystemStoryResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0043;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneClientSystemStoryResp)(this)).VideoKeyInfo));
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 7:
						((RepeatedField<ZoneSystemStoryItem>)(systemStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneSystemStoryItem>)(_repeated_systemStoryList_codec));
						break;
					case 11:
						{
							if (videoKeyInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_0043;
						}
						IL_0043:
						num = 5;
						continue;
						IL_012d:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
