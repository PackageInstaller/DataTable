namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardInfoResp : IMessage<ZoneMemoryCardInfoResp>, IMessage, IEquatable<ZoneMemoryCardInfoResp>, IDeepCloneable<ZoneMemoryCardInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardInfoResp> _parser = new MessageParser<ZoneMemoryCardInfoResp>(() => new ZoneMemoryCardInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MemoryCardListFieldNumber = 2;

		private static readonly FieldCodec<ZoneMemoryCardDetailMsg> _repeated_memoryCardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneMemoryCardDetailMsg>)(ZoneMemoryCardDetailMsg.Parser));

		private readonly RepeatedField<ZoneMemoryCardDetailMsg> memoryCardList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardInfoResp.Descriptor;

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
		public RepeatedField<ZoneMemoryCardDetailMsg> MemoryCardList => memoryCardList_;

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoResp()
		{
			memoryCardList_ = new RepeatedField<ZoneMemoryCardDetailMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoResp(ZoneMemoryCardInfoResp other)
		{
			int num = 2;
			ZoneMemoryCardInfoResp zoneMemoryCardInfoResp3 = default;
			ZoneMemoryCardInfoResp zoneMemoryCardInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardInfoResp zoneMemoryCardInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneMemoryCardInfoResp.retInfo_ = (RetInfo)obj;
						memoryCardList_ = ((RepeatedField<ZoneMemoryCardDetailMsg>)(other.memoryCardList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMemoryCardInfoResp = zoneMemoryCardInfoResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMemoryCardInfoResp3 = this;
					num = 3;
				}
				else
				{
					zoneMemoryCardInfoResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardInfoResp Clone()
		{
			return new ZoneMemoryCardInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardInfoResp)(this)).Equals((ZoneMemoryCardInfoResp)(other as ZoneMemoryCardInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardInfoResp other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardList_)).Equals((RepeatedField<ZoneMemoryCardDetailMsg>)(other.memoryCardList_)) ? 3 : 5);
					break;
				case 2:
					num = ((other != this) ? 7 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((ZoneMemoryCardInfoResp)(this)).RetInfo, ((ZoneMemoryCardInfoResp)(other)).RetInfo)) ? 1 : 0);
					break;
				case 3:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((ZoneMemoryCardInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_006b;
				case 0:
					num2 ^= memoryCardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_006b;
					}
					IL_006b:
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
						goto __obf_state_975_default;
			__obf_state_975_1:
				((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_975_2;
				}
				return;
			__obf_state_975_default:
				if (retInfo_ != null)
				{
					goto __obf_state_975_3;
				}
				goto IL_0026;
			__obf_state_975_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_975_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardInfoResp)(this)).RetInfo));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_975_1;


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
					num2 += ((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardList_)).CalculateSize((FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardInfoResp)(this)).RetInfo));
					goto IL_00af;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00af;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00af:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_976_default;
			__obf_state_976_2:
				((ZoneMemoryCardInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_007f;
			__obf_state_976_3:
				((RetInfo)(((ZoneMemoryCardInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardInfoResp)(other)).RetInfo));
				goto IL_0087;
			__obf_state_976_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_976_0;
				}
				goto IL_0087;
			__obf_state_976_0:
				if (retInfo_ == null)
				{
					goto __obf_state_976_2;
				}
				goto IL_007f;
			__obf_state_976_1:
				{
					((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardList_)).Add((IEnumerable<ZoneMemoryCardDetailMsg>)(other.memoryCardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_976_3;
			IL_0087:
				goto __obf_state_976_1;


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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 6 : 7);
						continue;
					case 2:
						((ZoneMemoryCardInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a6;
					case 3:
						((RepeatedField<ZoneMemoryCardDetailMsg>)(memoryCardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardDetailMsg>)(_repeated_memoryCardList_codec));
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardInfoResp)(this)).RetInfo));
						break;
					case 6:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00a6;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						{
							num = ((num2 == (uint)18) ? 3 : 4);
							continue;
						}
						IL_00a6:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
