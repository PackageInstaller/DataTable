namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryRecordFieldInfoResp : IMessage<ZoneCultivateStoryRecordFieldInfoResp>, IMessage, IEquatable<ZoneCultivateStoryRecordFieldInfoResp>, IDeepCloneable<ZoneCultivateStoryRecordFieldInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryRecordFieldInfoResp> _parser = new MessageParser<ZoneCultivateStoryRecordFieldInfoResp>(() => new ZoneCultivateStoryRecordFieldInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FieldInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateStoryRecordFieldInfo> _repeated_fieldInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateStoryRecordFieldInfo>)(ZoneCultivateStoryRecordFieldInfo.Parser));

		private readonly RepeatedField<ZoneCultivateStoryRecordFieldInfo> fieldInfoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryRecordFieldInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[115];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryRecordFieldInfoResp.Descriptor;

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
		public ZoneCultivateStoryRecordFieldInfoResp()
		{
			fieldInfoList_ = new RepeatedField<ZoneCultivateStoryRecordFieldInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfoResp(ZoneCultivateStoryRecordFieldInfoResp other)
		{
			int num = 0;
			ZoneCultivateStoryRecordFieldInfoResp zoneCultivateStoryRecordFieldInfoResp3 = default;
			ZoneCultivateStoryRecordFieldInfoResp zoneCultivateStoryRecordFieldInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateStoryRecordFieldInfoResp zoneCultivateStoryRecordFieldInfoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateStoryRecordFieldInfoResp2 = zoneCultivateStoryRecordFieldInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneCultivateStoryRecordFieldInfoResp2 = zoneCultivateStoryRecordFieldInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneCultivateStoryRecordFieldInfoResp.retInfo_ = (RetInfo)obj;
						fieldInfoList_ = ((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateStoryRecordFieldInfoResp = zoneCultivateStoryRecordFieldInfoResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateStoryRecordFieldInfoResp3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateStoryRecordFieldInfoResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfoResp Clone()
		{
			return new ZoneCultivateStoryRecordFieldInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryRecordFieldInfoResp)(this)).Equals((ZoneCultivateStoryRecordFieldInfoResp)(other as ZoneCultivateStoryRecordFieldInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryRecordFieldInfoResp other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = (object.Equals(((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo, ((ZoneCultivateStoryRecordFieldInfoResp)(other)).RetInfo) ? 0 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Equals((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_))) ? 7 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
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
				case 3:
					num2 ^= ((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_009b;
				case 2:
					num2 = ExprUtility.Xor((num2), (fieldInfoList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_009b;
					}
					IL_009b:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo));
					goto IL_00c5;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).CalculateSize((FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryRecordFieldInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_781_default;
			__obf_state_781_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_781_1;
				}
				goto IL_0036;
			__obf_state_781_1:
				if (retInfo_ == null)
				{
					goto __obf_state_781_0;
				}
				goto IL_003f;
			__obf_state_781_4:
				((RetInfo)(((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateStoryRecordFieldInfoResp)(other)).RetInfo));
				goto IL_0036;
			__obf_state_781_0:
				((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_003f;
			__obf_state_781_2:
				{
					((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).Add((IEnumerable<ZoneCultivateStoryRecordFieldInfo>)(other.fieldInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0036:
				goto __obf_state_781_2;
			IL_003f:
				goto __obf_state_781_4;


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
					case 4:
						((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(fieldInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateStoryRecordFieldInfo>)(_repeated_fieldInfoList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 6);
						continue;
					case 6:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00ec;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo));
						break;
					case 2:
						num = ((num2 != (uint)18) ? 0 : 4);
						continue;
					case 5:
						{
							((ZoneCultivateStoryRecordFieldInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_00ec;
						}
						IL_00ec:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
