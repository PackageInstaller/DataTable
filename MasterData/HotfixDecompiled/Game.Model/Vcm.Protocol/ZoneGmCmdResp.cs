namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdResp : IMessage<ZoneGmCmdResp>, IMessage, IEquatable<ZoneGmCmdResp>, IDeepCloneable<ZoneGmCmdResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdResp> _parser = new MessageParser<ZoneGmCmdResp>(() => new ZoneGmCmdResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		public const int IdipRespFieldNumber = 3;

		private string idipResp_;

		public const int CfgMsgFieldNumber = 4;

		private ZoneGmCmdCfgMsg cfgMsg_;

		public const int GmRoleInfoMsgFieldNumber = 5;

		private ZoneGmCmdRoleInfoMsg gmRoleInfoMsg_;

		public const int CallSvrRespFieldNumber = 6;

		private string callSvrResp_;

		public const int NewbieGuideCompeteFlagFieldNumber = 7;

		private ByteString newbieGuideCompeteFlag_;

		public const int NewbieGuideListFieldNumber = 8;

		private static readonly FieldCodec<NewbieGuideMsg> _repeated_newbieGuideList_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<NewbieGuideMsg>)(NewbieGuideMsg.Parser));

		private readonly RepeatedField<NewbieGuideMsg> newbieGuideList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdResp.Descriptor;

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
		public string IdipResp
		{
			get
			{
				return idipResp_;
			}
			set
			{
				idipResp_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdCfgMsg CfgMsg
		{
			get
			{
				return cfgMsg_;
			}
			set
			{
				cfgMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdRoleInfoMsg GmRoleInfoMsg
		{
			get
			{
				return gmRoleInfoMsg_;
			}
			set
			{
				gmRoleInfoMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CallSvrResp
		{
			get
			{
				return callSvrResp_;
			}
			set
			{
				callSvrResp_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ByteString NewbieGuideCompeteFlag
		{
			get
			{
				return newbieGuideCompeteFlag_;
			}
			set
			{
				newbieGuideCompeteFlag_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NewbieGuideMsg> NewbieGuideList => newbieGuideList_;

		[DebuggerNonUserCode]
		public ZoneGmCmdResp()
		{
			idipResp_ = "";
			callSvrResp_ = "";
			newbieGuideCompeteFlag_ = ByteString.Empty;
			newbieGuideList_ = new RepeatedField<NewbieGuideMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdResp(ZoneGmCmdResp other)
		{
			int num = 12;
			ZoneGmCmdResp zoneGmCmdResp10 = default;
			object obj6 = default;
			ZoneGmCmdResp zoneGmCmdResp9 = default;
			ZoneGmCmdResp zoneGmCmdResp12 = default;
			object obj8 = default;
			ZoneGmCmdResp zoneGmCmdResp5 = default;
			ZoneGmCmdResp zoneGmCmdResp3 = default;
			ZoneGmCmdResp zoneGmCmdResp11 = default;
			object obj7 = default;
			ZoneGmCmdResp zoneGmCmdResp7 = default;
			ZoneGmCmdResp zoneGmCmdResp = default;
			object obj = default;
			while (true)
			{
				ZoneGmCmdResp zoneGmCmdResp2;
				object obj2;
				ZoneGmCmdResp zoneGmCmdResp4;
				object obj3;
				ZoneGmCmdResp zoneGmCmdResp6;
				object obj4;
				ZoneGmCmdResp zoneGmCmdResp8;
				object obj5;
				switch (num)
				{
				case 11:
					zoneGmCmdResp10.cfgMsg_ = (ZoneGmCmdCfgMsg)obj6;
					if (other.gmRoleInfoMsg_ == null)
					{
						zoneGmCmdResp9 = this;
						num = 7;
					}
					else
					{
						zoneGmCmdResp9 = this;
						num = 6;
					}
					break;
				case 3:
					zoneGmCmdResp12.retInfo_ = (RetInfo)obj8;
					if (other.awardNotify_ == null)
					{
						zoneGmCmdResp5 = this;
						num = 4;
					}
					else
					{
						zoneGmCmdResp5 = this;
						num = 9;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneGmCmdResp3 = this;
						num = 2;
					}
					else
					{
						zoneGmCmdResp3 = this;
						num = 0;
					}
					break;
				case 2:
					zoneGmCmdResp2 = zoneGmCmdResp3;
					obj2 = null;
					goto IL_0145;
				case 4:
					zoneGmCmdResp4 = zoneGmCmdResp5;
					obj3 = null;
					goto IL_016c;
				case 5:
					zoneGmCmdResp11.awardNotify_ = (AwardNotify)obj7;
					idipResp_ = other.idipResp_;
					if (other.cfgMsg_ == null)
					{
						zoneGmCmdResp7 = this;
						num = 1;
					}
					else
					{
						zoneGmCmdResp7 = this;
						num = 8;
					}
					break;
				case 1:
					zoneGmCmdResp6 = zoneGmCmdResp7;
					obj4 = null;
					goto IL_0195;
				case 6:
					zoneGmCmdResp8 = zoneGmCmdResp9;
					obj5 = ((ZoneGmCmdRoleInfoMsg)(other.gmRoleInfoMsg_)).Clone();
					goto IL_01be;
				case 7:
					zoneGmCmdResp8 = zoneGmCmdResp9;
					obj5 = null;
					goto IL_01be;
				case 8:
					zoneGmCmdResp6 = zoneGmCmdResp7;
					obj4 = ((ZoneGmCmdCfgMsg)(other.cfgMsg_)).Clone();
					goto IL_0195;
				case 9:
					zoneGmCmdResp4 = zoneGmCmdResp5;
					obj3 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_016c;
				case 0:
					zoneGmCmdResp2 = zoneGmCmdResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0145;
				case 10:
					{
						zoneGmCmdResp.gmRoleInfoMsg_ = (ZoneGmCmdRoleInfoMsg)obj;
						callSvrResp_ = other.callSvrResp_;
						newbieGuideCompeteFlag_ = other.newbieGuideCompeteFlag_;
						newbieGuideList_ = ((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01be:
					obj = obj5;
					zoneGmCmdResp = zoneGmCmdResp8;
					num = 10;
					break;
					IL_0195:
					obj6 = obj4;
					zoneGmCmdResp10 = zoneGmCmdResp6;
					num = 11;
					break;
					IL_016c:
					obj7 = obj3;
					zoneGmCmdResp11 = zoneGmCmdResp4;
					num = 5;
					break;
					IL_0145:
					obj8 = obj2;
					zoneGmCmdResp12 = zoneGmCmdResp2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdResp Clone()
		{
			return new ZoneGmCmdResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdResp)(this)).Equals((ZoneGmCmdResp)(other as ZoneGmCmdResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdResp other)
		{
			int num = ((other != null) ? 0 : 14);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
					num = ((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag) != (ByteString)(((ZoneGmCmdResp)(other)).NewbieGuideCompeteFlag) ? 15 : 8);
					break;
				case 19:
					num = (object.Equals(((ZoneGmCmdResp)(this)).RetInfo, ((ZoneGmCmdResp)(other)).RetInfo) ? 6 : 10);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (object.Equals(((ZoneGmCmdResp)(this)).AwardNotify, ((ZoneGmCmdResp)(other)).AwardNotify) ? 3 : 4);
					break;
				case 18:
					num = ((!object.Equals(((ZoneGmCmdResp)(this)).GmRoleInfoMsg, ((ZoneGmCmdResp)(other)).GmRoleInfoMsg)) ? 7 : 9);
					break;
				case 8:
					num = (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Equals((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)) ? 13 : 2);
					break;
				case 10:
					return (byte)(0) != 0;
				case 3:
					num = ((!(((ZoneGmCmdResp)(this)).IdipResp != ((ZoneGmCmdResp)(other)).IdipResp)) ? 5 : 16);
					break;
				case 12:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 12 : 19);
					break;
				case 5:
					num = ((!object.Equals(((ZoneGmCmdResp)(this)).CfgMsg, ((ZoneGmCmdResp)(other)).CfgMsg)) ? 1 : 18);
					break;
				case 15:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneGmCmdResp)(this)).CallSvrResp != ((ZoneGmCmdResp)(other)).CallSvrResp) ? 17 : 11);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((ZoneGmCmdResp)(this)).CallSvrResp.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0211;
				case 11:
					if (awardNotify_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_008b;
				case 13:
					if (cfgMsg_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0181;
				case 2:
					num2 ^= newbieGuideList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					num2 ^= ((ZoneGmCmdResp)(this)).IdipResp.GetHashCode();
					goto IL_016b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag.GetHashCode()));
					goto IL_00cc;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdResp)(this)).CallSvrResp.GetHashCode()));
					goto IL_0211;
				case 6:
					if (((ZoneGmCmdResp)(this)).IdipResp.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_016b;
				case 10:
					num2 ^= ((ZoneGmCmdResp)(this)).GmRoleInfoMsg.GetHashCode();
					goto IL_01fb;
				case 14:
					if (gmRoleInfoMsg_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_01fb;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdResp)(this)).AwardNotify.GetHashCode()));
					goto IL_008b;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0115;
				case 4:
					num2 ^= ((ZoneGmCmdResp)(this)).RetInfo.GetHashCode();
					goto IL_0115;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdResp)(this)).CfgMsg.GetHashCode()));
					goto IL_0181;
				case 3:
					{
						if (((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00cc;
					}
					IL_0181:
					num = 14;
					continue;
					IL_0115:
					num = 11;
					continue;
					IL_0211:
					num = 3;
					continue;
					IL_01fb:
					num = 8;
					continue;
					IL_008b:
					num = 6;
					continue;
					IL_00cc:
					num = 2;
					continue;
					IL_016b:
					num = 13;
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
						goto __obf_state_525_default;
			__obf_state_525_default:
				if (retInfo_ != null)
				{
					goto __obf_state_525_9;
				}
				goto IL_0263;
			__obf_state_525_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag));
				goto IL_0258;
			__obf_state_525_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdResp)(this)).GmRoleInfoMsg));
				goto IL_0242;
			__obf_state_525_12:
				if (cfgMsg_ != null)
				{
					goto __obf_state_525_7;
				}
				goto IL_02e7;
			__obf_state_525_4:
				if (((ZoneGmCmdResp)(this)).CallSvrResp.Length != 0)
				{
					goto __obf_state_525_5;
				}
				goto IL_01b7;
			__obf_state_525_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneGmCmdResp)(this)).IdipResp));
				goto IL_02c4;
			__obf_state_525_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_525_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdResp)(this)).RetInfo));
				goto IL_0263;
			__obf_state_525_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneGmCmdResp)(this)).CallSvrResp));
				goto IL_01b7;
			__obf_state_525_13:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).WriteTo(ref output, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_525_6;
				}
				return;
			__obf_state_525_10:
				if (((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_525_8;
				}
				goto IL_0258;
			__obf_state_525_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdResp)(this)).AwardNotify));
				goto IL_01ac;
			__obf_state_525_11:
				if (awardNotify_ != null)
				{
					goto __obf_state_525_15;
				}
				goto IL_01ac;
			__obf_state_525_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdResp)(this)).CfgMsg));
				goto IL_02e7;
			__obf_state_525_14:
				if (gmRoleInfoMsg_ != null)
				{
					goto __obf_state_525_2;
				}
				goto IL_0242;
			__obf_state_525_0:
				{
					if (((ZoneGmCmdResp)(this)).IdipResp.Length != 0)
					{
						goto __obf_state_525_1;
					}
					goto IL_02c4;
				}
			IL_02e7:
				goto __obf_state_525_14;
			IL_0242:
				goto __obf_state_525_4;
			IL_01ac:
				goto __obf_state_525_0;
			IL_0258:
				goto __obf_state_525_13;
			IL_02c4:
				goto __obf_state_525_12;
			IL_01b7:
				goto __obf_state_525_10;
			IL_0263:
				goto __obf_state_525_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					if (((ZoneGmCmdResp)(this)).CallSvrResp.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_023b;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_02b2;
				case 12:
					if (((ZoneGmCmdResp)(this)).IdipResp.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01f3;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdResp)(this)).AwardNotify));
					goto IL_0214;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag));
					goto IL_011c;
				case 14:
					if (awardNotify_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0214;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdResp)(this)).RetInfo));
					goto IL_02b2;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdResp)(this)).CfgMsg));
					goto IL_02bd;
				case 13:
					num2 += ((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).CalculateSize((FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 0:
					if (((ByteString)(((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag)).Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011c;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((ZoneGmCmdResp)(this)).IdipResp))));
					goto IL_01f3;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneGmCmdResp)(this)).CallSvrResp));
					goto IL_023b;
				case 1:
					if (gmRoleInfoMsg_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_004e;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdResp)(this)).GmRoleInfoMsg))))));
					goto IL_004e;
				case 2:
					{
						if (cfgMsg_ != null)
						{
							num = 10;
							continue;
						}
						goto IL_02bd;
					}
					IL_01f3:
					num = 2;
					continue;
					IL_004e:
					num = 11;
					continue;
					IL_023b:
					num = 0;
					continue;
					IL_02b2:
					num = 14;
					continue;
					IL_02bd:
					num = 1;
					continue;
					IL_011c:
					num = 13;
					continue;
					IL_0214:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_526_default;
			__obf_state_526_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_526_22;
				}
				goto IL_007c;
			__obf_state_526_3:
				((ZoneGmCmdResp)(this)).CallSvrResp = (string)(((ZoneGmCmdResp)(other)).CallSvrResp);
				goto IL_026f;
			__obf_state_526_18:
				((ZoneGmCmdRoleInfoMsg)(((ZoneGmCmdResp)(this)).GmRoleInfoMsg)).MergeFrom((ZoneGmCmdRoleInfoMsg)(((ZoneGmCmdResp)(other)).GmRoleInfoMsg));
				goto IL_023e;
			__obf_state_526_19:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_526_13;
				}
				goto IL_016d;
			__obf_state_526_21:
				((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag = (ByteString)(((ZoneGmCmdResp)(other)).NewbieGuideCompeteFlag);
				goto IL_014e;
			__obf_state_526_17:
				if (((ZoneGmCmdResp)(other)).CallSvrResp.Length != 0)
				{
					goto __obf_state_526_3;
				}
				goto IL_026f;
			__obf_state_526_4:
				((ZoneGmCmdResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0292;
			__obf_state_526_2:
				if (other.cfgMsg_ != null)
				{
					goto __obf_state_526_12;
				}
				goto IL_00e9;
			__obf_state_526_15:
				if (((ZoneGmCmdResp)(other)).IdipResp.Length != 0)
				{
					goto __obf_state_526_11;
				}
				goto IL_019e;
			__obf_state_526_20:
				if (other.gmRoleInfoMsg_ != null)
				{
					goto __obf_state_526_5;
				}
				goto IL_023e;
			__obf_state_526_7:
				if (((ByteString)(((ZoneGmCmdResp)(other)).NewbieGuideCompeteFlag)).Length != 0)
				{
					goto __obf_state_526_21;
				}
				goto IL_014e;
			__obf_state_526_14:
				((ZoneGmCmdResp)(this)).GmRoleInfoMsg = (ZoneGmCmdRoleInfoMsg)(new ZoneGmCmdRoleInfoMsg());
				goto IL_0335;
			__obf_state_526_0:
				((AwardNotify)(((ZoneGmCmdResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneGmCmdResp)(other)).AwardNotify));
				goto IL_016d;
			__obf_state_526_5:
				if (gmRoleInfoMsg_ == null)
				{
					goto __obf_state_526_14;
				}
				goto IL_0335;
			__obf_state_526_11:
				((ZoneGmCmdResp)(this)).IdipResp = (string)(((ZoneGmCmdResp)(other)).IdipResp);
				goto IL_019e;
			__obf_state_526_22:
				if (retInfo_ == null)
				{
					goto __obf_state_526_4;
				}
				goto IL_0292;
			__obf_state_526_9:
				((ZoneGmCmdCfgMsg)(((ZoneGmCmdResp)(this)).CfgMsg)).MergeFrom((ZoneGmCmdCfgMsg)(((ZoneGmCmdResp)(other)).CfgMsg));
				goto IL_00e9;
			__obf_state_526_10:
				((ZoneGmCmdResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0340;
			__obf_state_526_8:
				((ZoneGmCmdResp)(this)).CfgMsg = (ZoneGmCmdCfgMsg)(new ZoneGmCmdCfgMsg());
				goto IL_0193;
			__obf_state_526_12:
				if (cfgMsg_ == null)
				{
					goto __obf_state_526_8;
				}
				goto IL_0193;
			__obf_state_526_1:
				((RetInfo)(((ZoneGmCmdResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGmCmdResp)(other)).RetInfo));
				goto IL_007c;
			__obf_state_526_13:
				if (awardNotify_ == null)
				{
					goto __obf_state_526_10;
				}
				goto IL_0340;
			__obf_state_526_6:
				{
					((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Add((IEnumerable<NewbieGuideMsg>)(other.newbieGuideList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014e:
				goto __obf_state_526_6;
			IL_0193:
				goto __obf_state_526_9;
			IL_0340:
				goto __obf_state_526_0;
			IL_007c:
				goto __obf_state_526_19;
			IL_016d:
				goto __obf_state_526_15;
			IL_0335:
				goto __obf_state_526_18;
			IL_023e:
				goto __obf_state_526_17;
			IL_019e:
				goto __obf_state_526_2;
			IL_026f:
				goto __obf_state_526_7;
			IL_00e9:
				goto __obf_state_526_20;
			IL_0292:
				goto __obf_state_526_1;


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
					case 27:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdResp)(this)).AwardNotify));
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 11 : 9);
						continue;
					case 11:
						if (num2 != (uint)66)
						{
							goto IL_02fd;
						}
						num = 16;
						continue;
					case 25:
						if (cfgMsg_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0293;
					case 10:
						if (retInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_01c4;
					case 17:
						if (num2 == (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 4;
							continue;
						}
						goto IL_02fd;
					case 20:
						if (num2 != (uint)18)
						{
							goto IL_02fd;
						}
						num = 22;
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdResp)(this)).CfgMsg));
						break;
					case 28:
						if (gmRoleInfoMsg_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0221;
					case 26:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdResp)(this)).RetInfo));
						break;
					case 16:
						((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).AddEntriesFrom(ref input, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
						break;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)(42)) ? 28 : 17);
						continue;
					case 6:
						num = ((num2 != (uint)(10)) ? 20 : 10);
						continue;
					case 7:
						((ZoneGmCmdResp)(this)).GmRoleInfoMsg = (ZoneGmCmdRoleInfoMsg)(new ZoneGmCmdRoleInfoMsg());
						goto IL_0221;
					case 22:
						if (awardNotify_ == null)
						{
							num = 23;
							continue;
						}
						goto IL_00c0;
					case 23:
						((ZoneGmCmdResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_00c0;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 21;
							continue;
						}
						return;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdResp)(this)).GmRoleInfoMsg));
						break;
					case 14:
						((ZoneGmCmdResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01c4;
					case 8:
						if (num2 != (uint)34)
						{
							goto IL_02fd;
						}
						num = 25;
						continue;
					case 19:
						num = ((num2 <= (uint)18) ? 6 : 12);
						continue;
					case 9:
						((ZoneGmCmdResp)(this)).NewbieGuideCompeteFlag = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 3:
						((ZoneGmCmdResp)(this)).CfgMsg = (ZoneGmCmdCfgMsg)(new ZoneGmCmdCfgMsg());
						goto IL_0293;
					case 5:
						((ZoneGmCmdResp)(this)).IdipResp = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((ZoneGmCmdResp)(this)).CallSvrResp = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						num = ((num2 <= (uint)(50)) ? 1 : 0);
						continue;
					default:
						num = ((num2 > (uint)34) ? 15 : 19);
						continue;
					case 12:
						{
							num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 8 : 5);
							continue;
						}
						IL_0293:
						num = 13;
						continue;
						IL_0221:
						num = 24;
						continue;
						IL_02fd:
						num = 18;
						continue;
						IL_00c0:
						num = 27;
						continue;
						IL_01c4:
						num = 26;
						continue;
					}
					break;
				}
			}
		}
	}
}
