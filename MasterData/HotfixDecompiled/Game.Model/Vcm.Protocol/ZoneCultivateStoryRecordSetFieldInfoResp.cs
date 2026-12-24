namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryRecordSetFieldInfoResp : IMessage<ZoneCultivateStoryRecordSetFieldInfoResp>, IMessage, IEquatable<ZoneCultivateStoryRecordSetFieldInfoResp>, IDeepCloneable<ZoneCultivateStoryRecordSetFieldInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryRecordSetFieldInfoResp> _parser = new MessageParser<ZoneCultivateStoryRecordSetFieldInfoResp>(() => new ZoneCultivateStoryRecordSetFieldInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FieldInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateStoryRecordFieldInfo> _repeated_fieldInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateStoryRecordFieldInfo>)(ZoneCultivateStoryRecordFieldInfo.Parser));

		private readonly RepeatedField<ZoneCultivateStoryRecordFieldInfo> fieldInfoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryRecordSetFieldInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[117];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryRecordSetFieldInfoResp.Descriptor;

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
		public RepeatedField<ZoneCultivateStoryRecordFieldInfo> FieldInfoList => fieldInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoResp()
		{
			fieldInfoList_ = new RepeatedField<ZoneCultivateStoryRecordFieldInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoResp(ZoneCultivateStoryRecordSetFieldInfoResp other)
		{
			int num = 3;
			ZoneCultivateStoryRecordSetFieldInfoResp zoneCultivateStoryRecordSetFieldInfoResp3 = default;
			ZoneCultivateStoryRecordSetFieldInfoResp zoneCultivateStoryRecordSetFieldInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateStoryRecordSetFieldInfoResp zoneCultivateStoryRecordSetFieldInfoResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateStoryRecordSetFieldInfoResp2 = zoneCultivateStoryRecordSetFieldInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneCultivateStoryRecordSetFieldInfoResp2 = zoneCultivateStoryRecordSetFieldInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateStoryRecordSetFieldInfoResp.retInfo_ = (RetInfo)obj;
						fieldInfoList_ = ((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateStoryRecordSetFieldInfoResp = zoneCultivateStoryRecordSetFieldInfoResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateStoryRecordSetFieldInfoResp3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateStoryRecordSetFieldInfoResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordSetFieldInfoResp Clone()
		{
			return new ZoneCultivateStoryRecordSetFieldInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).Equals((ZoneCultivateStoryRecordSetFieldInfoResp)(other as ZoneCultivateStoryRecordSetFieldInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryRecordSetFieldInfoResp other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Equals((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_))) ? 4 : 6);
					break;
				case 5:
					num = (object.Equals(((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo, ((ZoneCultivateStoryRecordSetFieldInfoResp)(other)).RetInfo) ? 2 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 ^= fieldInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0036;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0036:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
					num2 += ((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).CalculateSize((FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_008d;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo));
					goto IL_008d;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_008d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryRecordSetFieldInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_782_default;
			__obf_state_782_3:
				((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0071;
			__obf_state_782_1:
				((RetInfo)(((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateStoryRecordSetFieldInfoResp)(other)).RetInfo));
				goto IL_0068;
			__obf_state_782_2:
				if (retInfo_ == null)
				{
					goto __obf_state_782_3;
				}
				goto IL_0071;
			__obf_state_782_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_782_2;
				}
				goto IL_0068;
			__obf_state_782_0:
				{
					((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Add((IEnumerable<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_782_1;
			IL_0068:
				goto __obf_state_782_0;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 7);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo));
						break;
					case 4:
						((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
						break;
					case 7:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00f9;
					case 1:
						{
							((ZoneCultivateStoryRecordSetFieldInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_00f9;
						}
						IL_00f9:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
