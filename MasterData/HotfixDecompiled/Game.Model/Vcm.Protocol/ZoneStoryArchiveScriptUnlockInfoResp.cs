namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveScriptUnlockInfoResp : IMessage<ZoneStoryArchiveScriptUnlockInfoResp>, IMessage, IEquatable<ZoneStoryArchiveScriptUnlockInfoResp>, IDeepCloneable<ZoneStoryArchiveScriptUnlockInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveScriptUnlockInfoResp> _parser = new MessageParser<ZoneStoryArchiveScriptUnlockInfoResp>(() => new ZoneStoryArchiveScriptUnlockInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int ListFieldNumber = 3;

		private static readonly FieldCodec<StoryArchiveScriptUnlockItem> _repeated_list_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<StoryArchiveScriptUnlockItem>)(StoryArchiveScriptUnlockItem.Parser));

		private readonly RepeatedField<StoryArchiveScriptUnlockItem> list_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveScriptUnlockInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveScriptUnlockInfoResp.Descriptor;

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
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StoryArchiveScriptUnlockItem> List => list_;

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoResp()
		{
			list_ = new RepeatedField<StoryArchiveScriptUnlockItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoResp(ZoneStoryArchiveScriptUnlockInfoResp other)
		{
			int num = 2;
			ZoneStoryArchiveScriptUnlockInfoResp zoneStoryArchiveScriptUnlockInfoResp3 = default;
			ZoneStoryArchiveScriptUnlockInfoResp zoneStoryArchiveScriptUnlockInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneStoryArchiveScriptUnlockInfoResp zoneStoryArchiveScriptUnlockInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneStoryArchiveScriptUnlockInfoResp2 = zoneStoryArchiveScriptUnlockInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneStoryArchiveScriptUnlockInfoResp2 = zoneStoryArchiveScriptUnlockInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneStoryArchiveScriptUnlockInfoResp.retInfo_ = (RetInfo)obj;
						ipId_ = other.ipId_;
						list_ = ((RepeatedField<StoryArchiveScriptUnlockItem>)(other.list_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneStoryArchiveScriptUnlockInfoResp = zoneStoryArchiveScriptUnlockInfoResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneStoryArchiveScriptUnlockInfoResp3 = this;
					num = 3;
				}
				else
				{
					zoneStoryArchiveScriptUnlockInfoResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoResp Clone()
		{
			return new ZoneStoryArchiveScriptUnlockInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveScriptUnlockInfoResp)(this)).Equals((ZoneStoryArchiveScriptUnlockInfoResp)(other as ZoneStoryArchiveScriptUnlockInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveScriptUnlockInfoResp other)
		{
			int num = ((other != null) ? 8 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId == ((ZoneStoryArchiveScriptUnlockInfoResp)(other)).IpId) ? 0 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				case 8:
					num = ((other != this) ? 4 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<StoryArchiveScriptUnlockItem>)(list_)).Equals((RepeatedField<StoryArchiveScriptUnlockItem>)(other.list_))) ? 1 : 9);
					break;
				case 4:
					num = ((!object.Equals(((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo, ((ZoneStoryArchiveScriptUnlockInfoResp)(other)).RetInfo)) ? 5 : 7);
					break;
				case 9:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= list_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId.GetHashCode();
					goto IL_0061;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 4:
					if (((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 5:
					{
						num2 ^= ((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo.GetHashCode();
						goto IL_0069;
					}
					IL_0069:
					num = 4;
					continue;
					IL_0061:
					num = 3;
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
						goto __obf_state_1118_default;
			__obf_state_1118_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1118_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1118_0;
				}
				goto IL_0081;
			__obf_state_1118_2:
				((RepeatedField<StoryArchiveScriptUnlockItem>)(list_)).WriteTo(ref output, (FieldCodec<StoryArchiveScriptUnlockItem>)(_repeated_list_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1118_4;
				}
				return;
			__obf_state_1118_3:
				if (((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId != 0)
				{
					goto __obf_state_1118_5;
				}
				goto IL_002e;
			__obf_state_1118_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo));
				goto IL_0081;
			__obf_state_1118_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_1118_2;
			IL_0081:
				goto __obf_state_1118_3;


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
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId))));
					goto IL_005e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo));
					goto IL_010b;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_010b;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<StoryArchiveScriptUnlockItem>)(list_)).CalculateSize((FieldCodec<StoryArchiveScriptUnlockItem>)(_repeated_list_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005e;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_010b:
					num = 4;
					continue;
					IL_005e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveScriptUnlockInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1119_default;
			__obf_state_1119_2:
				((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId = (((ZoneStoryArchiveScriptUnlockInfoResp)(other)).IpId);
				goto IL_0071;
			__obf_state_1119_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1119_5;
				}
				goto IL_00e6;
			__obf_state_1119_5:
				((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e6;
			__obf_state_1119_6:
				if (((ZoneStoryArchiveScriptUnlockInfoResp)(other)).IpId != 0)
				{
					goto __obf_state_1119_2;
				}
				goto IL_0071;
			__obf_state_1119_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1119_3;
				}
				goto IL_0088;
			__obf_state_1119_0:
				((RetInfo)(((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStoryArchiveScriptUnlockInfoResp)(other)).RetInfo));
				goto IL_0088;
			__obf_state_1119_4:
				{
					((RepeatedField<StoryArchiveScriptUnlockItem>)(list_)).Add((IEnumerable<StoryArchiveScriptUnlockItem>)(other.list_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_1119_0;
			IL_0088:
				goto __obf_state_1119_6;
			IL_0071:
				goto __obf_state_1119_4;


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
					case 7:
						num = ((num2 != (uint)16) ? 1 : 8);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 8:
						((ZoneStoryArchiveScriptUnlockInfoResp)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((RepeatedField<StoryArchiveScriptUnlockItem>)(list_)).AddEntriesFrom(ref input, (FieldCodec<StoryArchiveScriptUnlockItem>)(_repeated_list_codec));
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((ZoneStoryArchiveScriptUnlockInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_005e;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 7);
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_005e;
					case 1:
						{
							num = ((num2 != (uint)(26)) ? 3 : 5);
							continue;
						}
						IL_005e:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
