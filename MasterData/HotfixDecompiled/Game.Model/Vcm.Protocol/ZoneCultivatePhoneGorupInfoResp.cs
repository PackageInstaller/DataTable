namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePhoneGorupInfoResp : IMessage<ZoneCultivatePhoneGorupInfoResp>, IMessage, IEquatable<ZoneCultivatePhoneGorupInfoResp>, IDeepCloneable<ZoneCultivatePhoneGorupInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePhoneGorupInfoResp> _parser = new MessageParser<ZoneCultivatePhoneGorupInfoResp>(() => new ZoneCultivatePhoneGorupInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int GroupInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivatePhoneGorupInfo> _repeated_groupInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivatePhoneGorupInfo>)(ZoneCultivatePhoneGorupInfo.Parser));

		private readonly RepeatedField<ZoneCultivatePhoneGorupInfo> groupInfoList_;

		public const int ChangeGroupIdListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_changeGroupIdList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> changeGroupIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePhoneGorupInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[171];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePhoneGorupInfoResp.Descriptor;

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
		public RepeatedField<ZoneCultivatePhoneGorupInfo> GroupInfoList => groupInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ChangeGroupIdList => changeGroupIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoResp()
		{
			groupInfoList_ = new RepeatedField<ZoneCultivatePhoneGorupInfo>();
			changeGroupIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoResp(ZoneCultivatePhoneGorupInfoResp other)
		{
			int num = 2;
			ZoneCultivatePhoneGorupInfoResp zoneCultivatePhoneGorupInfoResp3 = default;
			ZoneCultivatePhoneGorupInfoResp zoneCultivatePhoneGorupInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatePhoneGorupInfoResp zoneCultivatePhoneGorupInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivatePhoneGorupInfoResp2 = zoneCultivatePhoneGorupInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCultivatePhoneGorupInfoResp2 = zoneCultivatePhoneGorupInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivatePhoneGorupInfoResp.retInfo_ = (RetInfo)obj;
						groupInfoList_ = ((RepeatedField<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_)).Clone();
						changeGroupIdList_ = ((RepeatedField<int>)(other.changeGroupIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivatePhoneGorupInfoResp = zoneCultivatePhoneGorupInfoResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivatePhoneGorupInfoResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivatePhoneGorupInfoResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfoResp Clone()
		{
			return new ZoneCultivatePhoneGorupInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePhoneGorupInfoResp)(this)).Equals((ZoneCultivatePhoneGorupInfoResp)(other as ZoneCultivatePhoneGorupInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePhoneGorupInfoResp other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 7:
					num = ((!((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).Equals((RepeatedField<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_))) ? 8 : 9);
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo, ((ZoneCultivatePhoneGorupInfoResp)(other)).RetInfo) ? 7 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 2 : 6);
					break;
				case 9:
					num = (((RepeatedField<int>)(changeGroupIdList_)).Equals((RepeatedField<int>)(other.changeGroupIdList_)) ? 3 : 0);
					break;
				case 3:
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
					num2 ^= ((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						num2 ^= groupInfoList_.GetHashCode();
						num2 = ExprUtility.Xor((num2), (changeGroupIdList_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_870_default;
			__obf_state_870_default:
				if (retInfo_ != null)
				{
					goto __obf_state_870_2;
				}
				goto IL_001e;
			__obf_state_870_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_870_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_870_3:
				{
					((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec));
					((RepeatedField<int>)(changeGroupIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_changeGroupIdList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_870_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_870_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo))));
					goto IL_00cc;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).CalculateSize((FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(changeGroupIdList_)).CalculateSize((FieldCodec<int>)(_repeated_changeGroupIdList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00cc;
					}
					IL_00cc:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePhoneGorupInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_871_default;
			__obf_state_871_3:
				((RetInfo)(((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivatePhoneGorupInfoResp)(other)).RetInfo));
				goto IL_0080;
			__obf_state_871_2:
				((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0069;
			__obf_state_871_4:
				if (retInfo_ == null)
				{
					goto __obf_state_871_2;
				}
				goto IL_0069;
			__obf_state_871_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_871_4;
				}
				goto IL_0080;
			__obf_state_871_0:
				{
					((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).Add((IEnumerable<ZoneCultivatePhoneGorupInfo>)(other.groupInfoList_));
					((RepeatedField<int>)(changeGroupIdList_)).Add((IEnumerable<int>)(other.changeGroupIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_871_0;
			IL_0069:
				goto __obf_state_871_3;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 0;
							continue;
						}
						goto IL_007f;
					case 3:
						((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0163;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 5:
						((RepeatedField<ZoneCultivatePhoneGorupInfo>)(groupInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePhoneGorupInfo>)(_repeated_groupInfoList_codec));
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if (num2 != (uint)18)
						{
							goto IL_017b;
						}
						num = 5;
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePhoneGorupInfoResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 <= (uint)18) ? 11 : 6);
						continue;
					case 11:
						num = ((num2 != (uint)(10)) ? 1 : 9);
						continue;
					case 9:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0163;
					case 4:
						((RepeatedField<int>)(changeGroupIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_changeGroupIdList_codec));
						break;
					case 0:
						{
							if (num2 == (uint)(26))
							{
								goto IL_007f;
							}
							goto IL_017b;
						}
						IL_007f:
						num = 4;
						continue;
						IL_0163:
						num = 2;
						continue;
						IL_017b:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
