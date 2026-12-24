namespace Vcm.Protocol
{
	public sealed class ZoneMyidolFollowResp : IMessage<ZoneMyidolFollowResp>, IMessage, IEquatable<ZoneMyidolFollowResp>, IDeepCloneable<ZoneMyidolFollowResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMyidolFollowResp> _parser = new MessageParser<ZoneMyidolFollowResp>(() => new ZoneMyidolFollowResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FollowListFieldNumber = 2;

		private static readonly FieldCodec<PlayerMyidolFollowInfo> _repeated_followList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PlayerMyidolFollowInfo>)(PlayerMyidolFollowInfo.Parser));

		private readonly RepeatedField<PlayerMyidolFollowInfo> followList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolFollowResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolFollowResp.Descriptor;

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
		public RepeatedField<PlayerMyidolFollowInfo> FollowList => followList_;

		[DebuggerNonUserCode]
		public ZoneMyidolFollowResp()
		{
			followList_ = new RepeatedField<PlayerMyidolFollowInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMyidolFollowResp(ZoneMyidolFollowResp other)
		{
			int num = 2;
			ZoneMyidolFollowResp zoneMyidolFollowResp3 = default;
			ZoneMyidolFollowResp zoneMyidolFollowResp = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolFollowResp zoneMyidolFollowResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMyidolFollowResp2 = zoneMyidolFollowResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneMyidolFollowResp2 = zoneMyidolFollowResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneMyidolFollowResp.retInfo_ = (RetInfo)obj;
						followList_ = ((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMyidolFollowResp = zoneMyidolFollowResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMyidolFollowResp3 = this;
					num = 1;
				}
				else
				{
					zoneMyidolFollowResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolFollowResp Clone()
		{
			return new ZoneMyidolFollowResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolFollowResp)(this)).Equals((ZoneMyidolFollowResp)(other as ZoneMyidolFollowResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolFollowResp other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Equals((RepeatedField<PlayerMyidolFollowInfo>)(other.followList_))) ? 7 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneMyidolFollowResp)(this)).RetInfo, ((ZoneMyidolFollowResp)(other)).RetInfo) ? 5 : 0);
					break;
				case 4:
					num = ((other == this) ? 3 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= followList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0098;
				case 3:
					{
						num2 ^= ((ZoneMyidolFollowResp)(this)).RetInfo.GetHashCode();
						goto IL_0098;
					}
					IL_0098:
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
						goto __obf_state_1005_default;
			__obf_state_1005_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolFollowResp)(this)).RetInfo));
				goto IL_00a4;
			__obf_state_1005_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1005_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1005_3;
				}
				goto IL_00a4;
			__obf_state_1005_1:
				{
					((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).WriteTo(ref output, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1005_2;
					}
					return;
				}
			IL_00a4:
				goto __obf_state_1005_1;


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
					num2 += ((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).CalculateSize((FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0073;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolFollowResp)(this)).RetInfo));
						goto IL_0073;
					}
					IL_0073:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolFollowResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1006_default;
			__obf_state_1006_2:
				((ZoneMyidolFollowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0095;
			__obf_state_1006_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1006_1;
				}
				goto IL_0058;
			__obf_state_1006_1:
				if (retInfo_ == null)
				{
					goto __obf_state_1006_2;
				}
				goto IL_0095;
			__obf_state_1006_4:
				((RetInfo)(((ZoneMyidolFollowResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMyidolFollowResp)(other)).RetInfo));
				goto IL_0058;
			__obf_state_1006_0:
				{
					((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).Add((IEnumerable<PlayerMyidolFollowInfo>)(other.followList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_1006_4;
			IL_0058:
				goto __obf_state_1006_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0090;
					case 6:
						num = ((num2 == (uint)18) ? 0 : 2);
						continue;
					case 5:
						((ZoneMyidolFollowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0090;
					case 0:
						((RepeatedField<PlayerMyidolFollowInfo>)(followList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerMyidolFollowInfo>)(_repeated_followList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 6);
						continue;
					case 7:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolFollowResp)(this)).RetInfo));
							break;
						}
						IL_0090:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
