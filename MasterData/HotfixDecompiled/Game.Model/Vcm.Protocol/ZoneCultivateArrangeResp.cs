namespace Vcm.Protocol
{
	public sealed class ZoneCultivateArrangeResp : IMessage<ZoneCultivateArrangeResp>, IMessage, IEquatable<ZoneCultivateArrangeResp>, IDeepCloneable<ZoneCultivateArrangeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateArrangeResp> _parser = new MessageParser<ZoneCultivateArrangeResp>(() => new ZoneCultivateArrangeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int IpIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_ipIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> ipIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateArrangeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1449687789), (-2044524574))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateArrangeResp.Descriptor;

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
		public RepeatedField<int> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeResp()
		{
			ipIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeResp(ZoneCultivateArrangeResp other)
		{
			int num = 2;
			ZoneCultivateArrangeResp zoneCultivateArrangeResp3 = default;
			ZoneCultivateArrangeResp zoneCultivateArrangeResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateArrangeResp zoneCultivateArrangeResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateArrangeResp2 = zoneCultivateArrangeResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneCultivateArrangeResp2 = zoneCultivateArrangeResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateArrangeResp.retInfo_ = (RetInfo)obj;
						ipIdList_ = ((RepeatedField<int>)(other.ipIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateArrangeResp = zoneCultivateArrangeResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateArrangeResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateArrangeResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeResp Clone()
		{
			return new ZoneCultivateArrangeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateArrangeResp)(this)).Equals((ZoneCultivateArrangeResp)(other as ZoneCultivateArrangeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateArrangeResp other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<int>)(ipIdList_)).Equals((RepeatedField<int>)(other.ipIdList_)) ? 3 : 0);
					break;
				case 4:
					num = ((other != this) ? 5 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneCultivateArrangeResp)(this)).RetInfo, ((ZoneCultivateArrangeResp)(other)).RetInfo) ? 2 : 6);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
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
				case 1:
					num2 ^= ipIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateArrangeResp)(this)).RetInfo.GetHashCode()));
					goto IL_0036;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0036:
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
						goto __obf_state_702_default;
			__obf_state_702_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateArrangeResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_702_2:
				((RepeatedField<int>)(ipIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_702_3;
				}
				return;
			__obf_state_702_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_702_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_702_1;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_702_2;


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
					num2 += ((RepeatedField<int>)(ipIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ipIdList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateArrangeResp)(this)).RetInfo));
					goto IL_008e;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_008e;
					}
					IL_008e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateArrangeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_703_default;
			__obf_state_703_2:
				((RetInfo)(((ZoneCultivateArrangeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateArrangeResp)(other)).RetInfo));
				goto IL_0064;
			__obf_state_703_0:
				((ZoneCultivateArrangeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0088;
			__obf_state_703_4:
				if (retInfo_ == null)
				{
					goto __obf_state_703_0;
				}
				goto IL_0088;
			__obf_state_703_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_703_4;
				}
				goto IL_0064;
			__obf_state_703_1:
				{
					((RepeatedField<int>)(ipIdList_)).Add((IEnumerable<int>)(other.ipIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0064:
				goto __obf_state_703_1;
			IL_0088:
				goto __obf_state_703_2;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateArrangeResp)(this)).RetInfo));
						break;
					case 0:
						if (num2 != (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_005d;
					case 7:
						((RepeatedField<int>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIdList_codec));
						break;
					case 2:
						((ZoneCultivateArrangeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00c1;
					case 3:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_005d;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 0);
						continue;
					case 1:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00c1;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00c1:
						num = 4;
						continue;
						IL_005d:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
