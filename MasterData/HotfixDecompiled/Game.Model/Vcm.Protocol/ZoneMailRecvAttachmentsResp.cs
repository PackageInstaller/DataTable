namespace Vcm.Protocol
{
	public sealed class ZoneMailRecvAttachmentsResp : IMessage<ZoneMailRecvAttachmentsResp>, IMessage, IEquatable<ZoneMailRecvAttachmentsResp>, IDeepCloneable<ZoneMailRecvAttachmentsResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMailRecvAttachmentsResp> _parser = new MessageParser<ZoneMailRecvAttachmentsResp>(() => new ZoneMailRecvAttachmentsResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MailIdListFieldNumber = 2;

		private static readonly FieldCodec<ulong> _repeated_mailIdList_codec = FieldCodec.ForUInt64(((uint)18));

		private readonly RepeatedField<ulong> mailIdList_;

		public const int AlreadyMailIdListFieldNumber = 3;

		private static readonly FieldCodec<ulong> _repeated_alreadyMailIdList_codec = FieldCodec.ForUInt64(((uint)(26)));

		private readonly RepeatedField<ulong> alreadyMailIdList_;

		public const int AwardNotifyFieldNumber = 4;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailRecvAttachmentsResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailRecvAttachmentsResp.Descriptor;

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
		public RepeatedField<ulong> MailIdList => mailIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<ulong> AlreadyMailIdList => alreadyMailIdList_;

		[DebuggerNonUserCode]
		public AwardNotify AwardNotify
		{
			get
			{
				return awardNotify_;
			}
			set
			{
				awardNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsResp()
		{
			mailIdList_ = new RepeatedField<ulong>();
			alreadyMailIdList_ = new RepeatedField<ulong>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsResp(ZoneMailRecvAttachmentsResp other)
		{
			int num = 1;
			ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp3 = default;
			ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp5 = default;
			ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp6 = default;
			object obj4 = default;
			ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp = default;
			object obj = default;
			while (true)
			{
				ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp2;
				object obj2;
				ZoneMailRecvAttachmentsResp zoneMailRecvAttachmentsResp4;
				object obj3;
				switch (num)
				{
				case 0:
					zoneMailRecvAttachmentsResp2 = zoneMailRecvAttachmentsResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00d2;
				case 5:
					zoneMailRecvAttachmentsResp4 = zoneMailRecvAttachmentsResp5;
					obj3 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00f9;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneMailRecvAttachmentsResp3 = this;
						num = 4;
					}
					else
					{
						zoneMailRecvAttachmentsResp3 = this;
						num = 0;
					}
					break;
				case 2:
					zoneMailRecvAttachmentsResp6.retInfo_ = (RetInfo)obj4;
					mailIdList_ = ((RepeatedField<ulong>)(other.mailIdList_)).Clone();
					alreadyMailIdList_ = ((RepeatedField<ulong>)(other.alreadyMailIdList_)).Clone();
					if (other.awardNotify_ == null)
					{
						zoneMailRecvAttachmentsResp5 = this;
						num = 3;
					}
					else
					{
						zoneMailRecvAttachmentsResp5 = this;
						num = 5;
					}
					break;
				case 3:
					zoneMailRecvAttachmentsResp4 = zoneMailRecvAttachmentsResp5;
					obj3 = null;
					goto IL_00f9;
				case 4:
					zoneMailRecvAttachmentsResp2 = zoneMailRecvAttachmentsResp3;
					obj2 = null;
					goto IL_00d2;
				case 6:
					{
						zoneMailRecvAttachmentsResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f9:
					obj = obj3;
					zoneMailRecvAttachmentsResp = zoneMailRecvAttachmentsResp4;
					num = 6;
					break;
					IL_00d2:
					obj4 = obj2;
					zoneMailRecvAttachmentsResp6 = zoneMailRecvAttachmentsResp2;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsResp Clone()
		{
			return new ZoneMailRecvAttachmentsResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailRecvAttachmentsResp)(this)).Equals((ZoneMailRecvAttachmentsResp)(other as ZoneMailRecvAttachmentsResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailRecvAttachmentsResp other)
		{
			int num = ((other == null) ? 10 : 11);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((ZoneMailRecvAttachmentsResp)(this)).RetInfo, ((ZoneMailRecvAttachmentsResp)(other)).RetInfo)) ? 8 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((other != this) ? 4 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!object.Equals(((ZoneMailRecvAttachmentsResp)(this)).AwardNotify, ((ZoneMailRecvAttachmentsResp)(other)).AwardNotify)) ? 1 : 9);
					break;
				case 2:
					num = ((!((RepeatedField<ulong>)(mailIdList_)).Equals((RepeatedField<ulong>)(other.mailIdList_))) ? 0 : 3);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<ulong>)(alreadyMailIdList_)).Equals((RepeatedField<ulong>)(other.alreadyMailIdList_)) ? 6 : 7);
					break;
				case 9:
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
				case 4:
					num2 ^= ((ZoneMailRecvAttachmentsResp)(this)).RetInfo.GetHashCode();
					goto IL_00ac;
				case 5:
					num2 = ExprUtility.Xor((num2), (mailIdList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (alreadyMailIdList_.GetHashCode()));
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00e7;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ac;
				case 1:
					num2 ^= ((ZoneMailRecvAttachmentsResp)(this)).AwardNotify.GetHashCode();
					goto IL_00e7;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00e7:
					num = 3;
					continue;
					IL_00ac:
					num = 5;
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
						goto __obf_state_963_default;
			__obf_state_963_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).RetInfo));
				goto IL_0057;
			__obf_state_963_4:
				if (_unknownFields != null)
				{
					goto __obf_state_963_0;
				}
				return;
			__obf_state_963_1:
				((RepeatedField<ulong>)(mailIdList_)).WriteTo(ref output, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
				((RepeatedField<ulong>)(alreadyMailIdList_)).WriteTo(ref output, (FieldCodec<ulong>)(_repeated_alreadyMailIdList_codec));
				if (awardNotify_ != null)
				{
					goto __obf_state_963_2;
				}
				goto IL_00bf;
			__obf_state_963_default:
				if (retInfo_ != null)
				{
					goto __obf_state_963_3;
				}
				goto IL_0057;
			__obf_state_963_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).AwardNotify));
				goto IL_00bf;
			__obf_state_963_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0057:
				goto __obf_state_963_1;
			IL_00bf:
				goto __obf_state_963_4;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ulong>)(mailIdList_)).CalculateSize((FieldCodec<ulong>)(_repeated_mailIdList_codec))));
					num2 += ((RepeatedField<ulong>)(alreadyMailIdList_)).CalculateSize((FieldCodec<ulong>)(_repeated_alreadyMailIdList_codec));
					if (awardNotify_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00cd;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).AwardNotify))))));
					goto IL_00cd;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).RetInfo))))));
					goto IL_0077;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0077;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00cd:
					num = 1;
					continue;
					IL_0077:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailRecvAttachmentsResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_964_default;
			__obf_state_964_0:
				((AwardNotify)(((ZoneMailRecvAttachmentsResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneMailRecvAttachmentsResp)(other)).AwardNotify));
				goto IL_00ba;
			__obf_state_964_7:
				if (retInfo_ == null)
				{
					goto __obf_state_964_4;
				}
				goto IL_00c5;
			__obf_state_964_8:
				((ZoneMailRecvAttachmentsResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0139;
			__obf_state_964_2:
				((RepeatedField<ulong>)(mailIdList_)).Add((IEnumerable<ulong>)(other.mailIdList_));
				((RepeatedField<ulong>)(alreadyMailIdList_)).Add((IEnumerable<ulong>)(other.alreadyMailIdList_));
				if (other.awardNotify_ != null)
				{
					goto __obf_state_964_6;
				}
				goto IL_00ba;
			__obf_state_964_6:
				if (awardNotify_ == null)
				{
					goto __obf_state_964_8;
				}
				goto IL_0139;
			__obf_state_964_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_964_7;
				}
				goto IL_014f;
			__obf_state_964_5:
				((RetInfo)(((ZoneMailRecvAttachmentsResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMailRecvAttachmentsResp)(other)).RetInfo));
				goto IL_014f;
			__obf_state_964_4:
				((ZoneMailRecvAttachmentsResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00c5;
			__obf_state_964_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ba:
				goto __obf_state_964_1;
			IL_014f:
				goto __obf_state_964_2;
			IL_00c5:
				goto __obf_state_964_5;
			IL_0139:
				goto __obf_state_964_0;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)18)
						{
							goto IL_01db;
						}
						goto IL_0236;
					case 5:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0062;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 <= (uint)18) ? 11 : 12);
						continue;
					case 11:
						num = ((num2 != (uint)(10)) ? 7 : 5);
						continue;
					case 14:
						((RepeatedField<ulong>)(alreadyMailIdList_)).AddEntriesFrom(ref input, (FieldCodec<ulong>)(_repeated_alreadyMailIdList_codec));
						break;
					case 16:
						if (num2 == (uint)34)
						{
							num = 2;
							continue;
						}
						goto IL_01db;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailRecvAttachmentsResp)(this)).AwardNotify));
						break;
					case 8:
						((ZoneMailRecvAttachmentsResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0062;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if (num2 != (uint)(26))
						{
							num = 16;
							continue;
						}
						goto IL_006f;
					case 15:
						((ZoneMailRecvAttachmentsResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_00cc;
					case 2:
						if (awardNotify_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_00cc;
					case 7:
						if (num2 != (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_0236;
					case 12:
						if (num2 != (uint)(24))
						{
							num = 9;
							continue;
						}
						goto IL_006f;
					case 1:
						((RepeatedField<ulong>)(mailIdList_)).AddEntriesFrom(ref input, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
						break;
					case 13:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_0062:
						num = 4;
						continue;
						IL_01db:
						num = 6;
						continue;
						IL_00cc:
						num = 3;
						continue;
						IL_006f:
						num = 14;
						continue;
						IL_0236:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
