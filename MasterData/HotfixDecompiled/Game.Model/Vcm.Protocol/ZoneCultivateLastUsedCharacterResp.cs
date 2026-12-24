namespace Vcm.Protocol
{
	public sealed class ZoneCultivateLastUsedCharacterResp : IMessage<ZoneCultivateLastUsedCharacterResp>, IMessage, IEquatable<ZoneCultivateLastUsedCharacterResp>, IDeepCloneable<ZoneCultivateLastUsedCharacterResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateLastUsedCharacterResp> _parser = new MessageParser<ZoneCultivateLastUsedCharacterResp>(() => new ZoneCultivateLastUsedCharacterResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int LastUsedCharacterListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateLastUsedCharacterInfoMsg> _repeated_lastUsedCharacterList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateLastUsedCharacterInfoMsg>)(ZoneCultivateLastUsedCharacterInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg> lastUsedCharacterList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateLastUsedCharacterResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((1043016105), (-1043015955))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateLastUsedCharacterResp.Descriptor;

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
		public RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg> LastUsedCharacterList => lastUsedCharacterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterResp()
		{
			lastUsedCharacterList_ = new RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterResp(ZoneCultivateLastUsedCharacterResp other)
		{
			int num = 1;
			ZoneCultivateLastUsedCharacterResp zoneCultivateLastUsedCharacterResp3 = default;
			ZoneCultivateLastUsedCharacterResp zoneCultivateLastUsedCharacterResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateLastUsedCharacterResp zoneCultivateLastUsedCharacterResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateLastUsedCharacterResp2 = zoneCultivateLastUsedCharacterResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneCultivateLastUsedCharacterResp2 = zoneCultivateLastUsedCharacterResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateLastUsedCharacterResp.retInfo_ = (RetInfo)obj;
						lastUsedCharacterList_ = ((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(other.lastUsedCharacterList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateLastUsedCharacterResp = zoneCultivateLastUsedCharacterResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateLastUsedCharacterResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateLastUsedCharacterResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterResp Clone()
		{
			return new ZoneCultivateLastUsedCharacterResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateLastUsedCharacterResp)(this)).Equals((ZoneCultivateLastUsedCharacterResp)(other as ZoneCultivateLastUsedCharacterResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateLastUsedCharacterResp other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo, ((ZoneCultivateLastUsedCharacterResp)(other)).RetInfo)) ? 5 : 6);
					break;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(lastUsedCharacterList_)).Equals((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(other.lastUsedCharacterList_))) ? 4 : 7);
					break;
				case 7:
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
					num2 ^= lastUsedCharacterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo.GetHashCode();
					goto IL_0046;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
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
						goto __obf_state_831_default;
			__obf_state_831_1:
				((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(lastUsedCharacterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateLastUsedCharacterInfoMsg>)(_repeated_lastUsedCharacterList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_831_3;
				}
				return;
			__obf_state_831_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo));
				goto IL_0099;
			__obf_state_831_default:
				if (retInfo_ != null)
				{
					goto __obf_state_831_2;
				}
				goto IL_0099;
			__obf_state_831_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0099:
				goto __obf_state_831_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_008e;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo));
					goto IL_008e;
				case 0:
					{
						num2 += ((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(lastUsedCharacterList_)).CalculateSize((FieldCodec<ZoneCultivateLastUsedCharacterInfoMsg>)(_repeated_lastUsedCharacterList_codec));
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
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
		public void MergeFrom(ZoneCultivateLastUsedCharacterResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_832_default;
			__obf_state_832_4:
				((RetInfo)(((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateLastUsedCharacterResp)(other)).RetInfo));
				goto IL_0027;
			__obf_state_832_1:
				((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002f;
			__obf_state_832_0:
				if (retInfo_ == null)
				{
					goto __obf_state_832_1;
				}
				goto IL_002f;
			__obf_state_832_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_832_0;
				}
				goto IL_0027;
			__obf_state_832_3:
				{
					((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(lastUsedCharacterList_)).Add((IEnumerable<ZoneCultivateLastUsedCharacterInfoMsg>)(other.lastUsedCharacterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_832_3;
			IL_002f:
				goto __obf_state_832_4;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						((RepeatedField<ZoneCultivateLastUsedCharacterInfoMsg>)(lastUsedCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateLastUsedCharacterInfoMsg>)(_repeated_lastUsedCharacterList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ae;
					case 4:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00ae;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateLastUsedCharacterResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 4);
						continue;
					case 3:
						num = ((num2 != (uint)18) ? 1 : 6);
						continue;
					case 7:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_00ae:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
