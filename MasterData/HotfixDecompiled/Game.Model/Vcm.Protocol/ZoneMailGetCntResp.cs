namespace Vcm.Protocol
{
	public sealed class ZoneMailGetCntResp : IMessage<ZoneMailGetCntResp>, IMessage, IEquatable<ZoneMailGetCntResp>, IDeepCloneable<ZoneMailGetCntResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailGetCntResp> _parser = new MessageParser<ZoneMailGetCntResp>(() => new ZoneMailGetCntResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MailCntListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_mailCntList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> mailCntList_;

		public const int AllMailCntListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_allMailCntList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> allMailCntList_;

		public const int IsFullListFieldNumber = 4;

		private static readonly FieldCodec<bool> _repeated_isFullList_codec = FieldCodec.ForBool(((uint)34));

		private readonly RepeatedField<bool> isFullList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailGetCntResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailGetCntResp.Descriptor;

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
		public RepeatedField<int> MailCntList => mailCntList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AllMailCntList => allMailCntList_;

		[DebuggerNonUserCode]
		public RepeatedField<bool> IsFullList => isFullList_;

		[DebuggerNonUserCode]
		public ZoneMailGetCntResp()
		{
			mailCntList_ = new RepeatedField<int>();
			allMailCntList_ = new RepeatedField<int>();
			isFullList_ = new RepeatedField<bool>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMailGetCntResp(ZoneMailGetCntResp other)
		{
			int num = 2;
			ZoneMailGetCntResp zoneMailGetCntResp3 = default;
			ZoneMailGetCntResp zoneMailGetCntResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailGetCntResp zoneMailGetCntResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMailGetCntResp2 = zoneMailGetCntResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneMailGetCntResp2 = zoneMailGetCntResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneMailGetCntResp.retInfo_ = (RetInfo)obj;
						mailCntList_ = ((RepeatedField<int>)(other.mailCntList_)).Clone();
						allMailCntList_ = ((RepeatedField<int>)(other.allMailCntList_)).Clone();
						isFullList_ = ((RepeatedField<bool>)(other.isFullList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMailGetCntResp = zoneMailGetCntResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMailGetCntResp3 = this;
					num = 1;
				}
				else
				{
					zoneMailGetCntResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailGetCntResp Clone()
		{
			return new ZoneMailGetCntResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailGetCntResp)(this)).Equals((ZoneMailGetCntResp)(other as ZoneMailGetCntResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailGetCntResp other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = ((!((RepeatedField<int>)(allMailCntList_)).Equals((RepeatedField<int>)(other.allMailCntList_))) ? 1 : 9);
					break;
				case 9:
					num = (((RepeatedField<bool>)(isFullList_)).Equals((RepeatedField<bool>)(other.isFullList_)) ? 0 : 8);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 11:
					num = (object.Equals(((ZoneMailGetCntResp)(this)).RetInfo, ((ZoneMailGetCntResp)(other)).RetInfo) ? 6 : 3);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(mailCntList_)).Equals((RepeatedField<int>)(other.mailCntList_))) ? 7 : 10);
					break;
				case 4:
					num = ((other != this) ? 11 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneMailGetCntResp)(this)).RetInfo.GetHashCode()));
					goto IL_0063;
				case 3:
					num2 ^= mailCntList_.GetHashCode();
					num2 ^= allMailCntList_.GetHashCode();
					num2 ^= isFullList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0063;
					}
					IL_0063:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((RepeatedField<int>)(mailCntList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_mailCntList_codec));
					((RepeatedField<int>)(allMailCntList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_allMailCntList_codec));
					((RepeatedField<bool>)(isFullList_)).WriteTo(ref output, (FieldCodec<bool>)(_repeated_isFullList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailGetCntResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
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
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailGetCntResp)(this)).RetInfo))));
					goto IL_002e;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(mailCntList_)).CalculateSize((FieldCodec<int>)(_repeated_mailCntList_codec))));
						num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(allMailCntList_)).CalculateSize((FieldCodec<int>)(_repeated_allMailCntList_codec))));
						num2 = ExprUtility.Add((num2), (((RepeatedField<bool>)(isFullList_)).CalculateSize((FieldCodec<bool>)(_repeated_isFullList_codec))));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_002e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailGetCntResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_971_default;
			__obf_state_971_1:
				if (retInfo_ == null)
				{
					goto __obf_state_971_0;
				}
				goto IL_0095;
			__obf_state_971_0:
				((ZoneMailGetCntResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0095;
			__obf_state_971_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_971_1;
				}
				goto IL_0024;
			__obf_state_971_4:
				((RetInfo)(((ZoneMailGetCntResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailGetCntResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_971_2:
				{
					((RepeatedField<int>)(mailCntList_)).Add((IEnumerable<int>)(other.mailCntList_));
					((RepeatedField<int>)(allMailCntList_)).Add((IEnumerable<int>)(other.allMailCntList_));
					((RepeatedField<bool>)(isFullList_)).Add((IEnumerable<bool>)(other.isFullList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_971_4;
			IL_0024:
				goto __obf_state_971_2;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailGetCntResp)(this)).RetInfo));
						break;
					case 13:
						((ZoneMailGetCntResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_015f;
					default:
						num = ((num2 > (uint)18) ? 3 : 14);
						continue;
					case 8:
						if (retInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_015f;
					case 15:
						((RepeatedField<bool>)(isFullList_)).AddEntriesFrom(ref input, (FieldCodec<bool>)(_repeated_isFullList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (num2 != (uint)(26))
						{
							goto IL_006a;
						}
						goto IL_017a;
					case 11:
						if (num2 == (uint)34)
						{
							goto IL_005a;
						}
						goto IL_006a;
					case 5:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_0072;
					case 0:
						if (num2 != (uint)(24))
						{
							num = 10;
							continue;
						}
						goto IL_017a;
					case 14:
						num = ((num2 != (uint)(10)) ? 5 : 8);
						continue;
					case 16:
						((RepeatedField<int>)(mailCntList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_mailCntList_codec));
						break;
					case 4:
						if (num2 != (uint)18)
						{
							goto IL_006a;
						}
						goto IL_0072;
					case 6:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_005a;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 7:
						((RepeatedField<int>)(allMailCntList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_allMailCntList_codec));
						break;
					case 3:
						{
							num = ((num2 <= (uint)(26)) ? 0 : 6);
							continue;
						}
						IL_017a:
						num = 7;
						continue;
						IL_015f:
						num = 2;
						continue;
						IL_0072:
						num = 16;
						continue;
						IL_005a:
						num = 15;
						continue;
						IL_006a:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
