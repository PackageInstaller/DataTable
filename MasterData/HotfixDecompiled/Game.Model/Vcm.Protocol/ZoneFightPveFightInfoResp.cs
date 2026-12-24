namespace Vcm.Protocol
{
	public sealed class ZoneFightPveFightInfoResp : IMessage<ZoneFightPveFightInfoResp>, IMessage, IEquatable<ZoneFightPveFightInfoResp>, IDeepCloneable<ZoneFightPveFightInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveFightInfoResp> _parser = new MessageParser<ZoneFightPveFightInfoResp>(() => new ZoneFightPveFightInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int PveStartReqParamFieldNumber = 2;

		private PveStartReqExtraParam pveStartReqParam_;

		public const int PveStartRespFieldNumber = 3;

		private ZoneFightPveStartResp pveStartResp_;

		public const int BattleSettleInfoFieldNumber = 4;

		private BattleSettleInfo battleSettleInfo_;

		public const int FightDetailFieldNumber = 5;

		private FightDetail fightDetail_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveFightInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveFightInfoResp.Descriptor;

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
		public PveStartReqExtraParam PveStartReqParam
		{
			get
			{
				return pveStartReqParam_;
			}
			set
			{
				pveStartReqParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartResp PveStartResp
		{
			get
			{
				return pveStartResp_;
			}
			set
			{
				pveStartResp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleSettleInfo BattleSettleInfo
		{
			get
			{
				return battleSettleInfo_;
			}
			set
			{
				battleSettleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightDetail FightDetail
		{
			get
			{
				return fightDetail_;
			}
			set
			{
				fightDetail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoResp(ZoneFightPveFightInfoResp other)
		{
			int num = 0;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp9 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp15 = default;
			object obj10 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp3 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp6 = default;
			object obj4 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp7 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp5 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp13 = default;
			object obj8 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp11 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp12 = default;
			object obj7 = default;
			ZoneFightPveFightInfoResp zoneFightPveFightInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveFightInfoResp zoneFightPveFightInfoResp8;
				object obj5;
				ZoneFightPveFightInfoResp zoneFightPveFightInfoResp2;
				object obj2;
				ZoneFightPveFightInfoResp zoneFightPveFightInfoResp14;
				object obj9;
				ZoneFightPveFightInfoResp zoneFightPveFightInfoResp4;
				object obj3;
				ZoneFightPveFightInfoResp zoneFightPveFightInfoResp10;
				object obj6;
				switch (num)
				{
				case 7:
					zoneFightPveFightInfoResp8 = zoneFightPveFightInfoResp9;
					obj5 = null;
					goto IL_01f7;
				case 12:
					zoneFightPveFightInfoResp15.pveStartResp_ = (ZoneFightPveStartResp)obj10;
					if (other.battleSettleInfo_ == null)
					{
						zoneFightPveFightInfoResp9 = this;
						num = 7;
					}
					else
					{
						zoneFightPveFightInfoResp9 = this;
						num = 15;
					}
					break;
				case 11:
					zoneFightPveFightInfoResp2 = zoneFightPveFightInfoResp3;
					obj2 = null;
					goto IL_01ce;
				case 3:
					zoneFightPveFightInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.pveStartReqParam_ == null)
					{
						zoneFightPveFightInfoResp7 = this;
						num = 14;
					}
					else
					{
						zoneFightPveFightInfoResp7 = this;
						num = 6;
					}
					break;
				case 14:
					zoneFightPveFightInfoResp14 = zoneFightPveFightInfoResp7;
					obj9 = null;
					goto IL_01a5;
				case 5:
					zoneFightPveFightInfoResp4 = zoneFightPveFightInfoResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_017e;
				case 13:
					zoneFightPveFightInfoResp13.battleSettleInfo_ = (BattleSettleInfo)obj8;
					if (other.fightDetail_ == null)
					{
						zoneFightPveFightInfoResp11 = this;
						num = 9;
					}
					else
					{
						zoneFightPveFightInfoResp11 = this;
						num = 1;
					}
					break;
				case 6:
					zoneFightPveFightInfoResp14 = zoneFightPveFightInfoResp7;
					obj9 = ((PveStartReqExtraParam)(other.pveStartReqParam_)).Clone();
					goto IL_01a5;
				case 1:
					zoneFightPveFightInfoResp10 = zoneFightPveFightInfoResp11;
					obj6 = ((FightDetail)(other.fightDetail_)).Clone();
					goto IL_0220;
				case 10:
					zoneFightPveFightInfoResp12.pveStartReqParam_ = (PveStartReqExtraParam)obj7;
					if (other.pveStartResp_ == null)
					{
						zoneFightPveFightInfoResp3 = this;
						num = 11;
					}
					else
					{
						zoneFightPveFightInfoResp3 = this;
						num = 4;
					}
					break;
				case 15:
					zoneFightPveFightInfoResp8 = zoneFightPveFightInfoResp9;
					obj5 = ((BattleSettleInfo)(other.battleSettleInfo_)).Clone();
					goto IL_01f7;
				case 9:
					zoneFightPveFightInfoResp10 = zoneFightPveFightInfoResp11;
					obj6 = null;
					goto IL_0220;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveFightInfoResp5 = this;
						num = 8;
					}
					else
					{
						zoneFightPveFightInfoResp5 = this;
						num = 5;
					}
					break;
				case 8:
					zoneFightPveFightInfoResp4 = zoneFightPveFightInfoResp5;
					obj3 = null;
					goto IL_017e;
				case 4:
					zoneFightPveFightInfoResp2 = zoneFightPveFightInfoResp3;
					obj2 = ((ZoneFightPveStartResp)(other.pveStartResp_)).Clone();
					goto IL_01ce;
				case 2:
					{
						zoneFightPveFightInfoResp.fightDetail_ = (FightDetail)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01f7:
					obj8 = obj5;
					zoneFightPveFightInfoResp13 = zoneFightPveFightInfoResp8;
					num = 13;
					break;
					IL_0220:
					obj = obj6;
					zoneFightPveFightInfoResp = zoneFightPveFightInfoResp10;
					num = 2;
					break;
					IL_01ce:
					obj10 = obj2;
					zoneFightPveFightInfoResp15 = zoneFightPveFightInfoResp2;
					num = 12;
					break;
					IL_017e:
					obj4 = obj3;
					zoneFightPveFightInfoResp6 = zoneFightPveFightInfoResp4;
					num = 3;
					break;
					IL_01a5:
					obj7 = obj9;
					zoneFightPveFightInfoResp12 = zoneFightPveFightInfoResp14;
					num = 10;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightInfoResp Clone()
		{
			return new ZoneFightPveFightInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveFightInfoResp)(this)).Equals((ZoneFightPveFightInfoResp)(other as ZoneFightPveFightInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveFightInfoResp other)
		{
			int num = ((other != null) ? 1 : 13);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo, ((ZoneFightPveFightInfoResp)(other)).BattleSettleInfo)) ? 8 : 7);
					break;
				case 7:
					num = ((!object.Equals(((ZoneFightPveFightInfoResp)(this)).FightDetail, ((ZoneFightPveFightInfoResp)(other)).FightDetail)) ? 6 : 12);
					break;
				case 0:
					num = ((!object.Equals(((ZoneFightPveFightInfoResp)(this)).PveStartResp, ((ZoneFightPveFightInfoResp)(other)).PveStartResp)) ? 4 : 10);
					break;
				case 3:
					num = ((!object.Equals(((ZoneFightPveFightInfoResp)(this)).RetInfo, ((ZoneFightPveFightInfoResp)(other)).RetInfo)) ? 11 : 9);
					break;
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (object.Equals(((ZoneFightPveFightInfoResp)(this)).PveStartReqParam, ((ZoneFightPveFightInfoResp)(other)).PveStartReqParam) ? 0 : 2);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo.GetHashCode();
					goto IL_0076;
				case 10:
					if (battleSettleInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0076;
				case 4:
					num2 ^= ((ZoneFightPveFightInfoResp)(this)).PveStartReqParam.GetHashCode();
					goto IL_017c;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0041;
				case 3:
					if (pveStartReqParam_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_017c;
				case 1:
					if (pveStartResp_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0138;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					if (fightDetail_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00eb;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveFightInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_0041;
				case 8:
					num2 ^= ((ZoneFightPveFightInfoResp)(this)).FightDetail.GetHashCode();
					goto IL_00eb;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneFightPveFightInfoResp)(this)).PveStartResp.GetHashCode()));
						goto IL_0138;
					}
					IL_00eb:
					num = 6;
					continue;
					IL_017c:
					num = 1;
					continue;
					IL_0138:
					num = 10;
					continue;
					IL_0076:
					num = 9;
					continue;
					IL_0041:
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
						goto __obf_state_1047_default;
			__obf_state_1047_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1047_4;
				}
				return;
			__obf_state_1047_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartReqParam));
				goto IL_015e;
			__obf_state_1047_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartResp));
				goto IL_0169;
			__obf_state_1047_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo));
				goto IL_009f;
			__obf_state_1047_1:
				if (pveStartResp_ != null)
				{
					goto __obf_state_1047_8;
				}
				goto IL_0169;
			__obf_state_1047_3:
				if (battleSettleInfo_ != null)
				{
					goto __obf_state_1047_10;
				}
				goto IL_009f;
			__obf_state_1047_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1047_6:
				if (pveStartReqParam_ != null)
				{
					goto __obf_state_1047_5;
				}
				goto IL_015e;
			__obf_state_1047_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1047_7;
				}
				goto IL_01f6;
			__obf_state_1047_11:
				if (fightDetail_ != null)
				{
					goto __obf_state_1047_0;
				}
				goto IL_0061;
			__obf_state_1047_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).FightDetail));
				goto IL_0061;
			__obf_state_1047_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).RetInfo));
					goto IL_01f6;
				}
			IL_0061:
				goto __obf_state_1047_2;
			IL_0169:
				goto __obf_state_1047_3;
			IL_01f6:
				goto __obf_state_1047_6;
			IL_015e:
				goto __obf_state_1047_1;
			IL_009f:
				goto __obf_state_1047_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightInfoResp)(this)).FightDetail))));
					goto IL_00d1;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartResp));
					goto IL_0151;
				case 11:
					if (fightDetail_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00d1;
				case 6:
					if (pveStartReqParam_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightInfoResp)(this)).RetInfo))));
					goto IL_015c;
				case 4:
					if (pveStartResp_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0151;
				case 9:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo));
					goto IL_00a9;
				case 3:
					if (battleSettleInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a9;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartReqParam));
					goto IL_0041;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_015c;
					}
					IL_00d1:
					num = 9;
					continue;
					IL_00a9:
					num = 11;
					continue;
					IL_0151:
					num = 3;
					continue;
					IL_015c:
					num = 6;
					continue;
					IL_0041:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveFightInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1048_default;
			__obf_state_1048_1:
				if (battleSettleInfo_ == null)
				{
					goto __obf_state_1048_17;
				}
				goto IL_0087;
			__obf_state_1048_13:
				((ZoneFightPveFightInfoResp)(this)).FightDetail = (FightDetail)(new FightDetail());
				goto IL_010f;
			__obf_state_1048_3:
				((RetInfo)(((ZoneFightPveFightInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveFightInfoResp)(other)).RetInfo));
				goto IL_0226;
			__obf_state_1048_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1048_6;
				}
				goto IL_024c;
			__obf_state_1048_10:
				if (fightDetail_ == null)
				{
					goto __obf_state_1048_13;
				}
				goto IL_010f;
			__obf_state_1048_9:
				if (other.fightDetail_ != null)
				{
					goto __obf_state_1048_10;
				}
				goto IL_0072;
			__obf_state_1048_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1048_7;
				}
				goto IL_0226;
			__obf_state_1048_15:
				((ZoneFightPveStartResp)(((ZoneFightPveFightInfoResp)(this)).PveStartResp)).MergeFrom((ZoneFightPveStartResp)(((ZoneFightPveFightInfoResp)(other)).PveStartResp));
				goto IL_02ca;
			__obf_state_1048_19:
				((BattleSettleInfo)(((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo)).MergeFrom((BattleSettleInfo)(((ZoneFightPveFightInfoResp)(other)).BattleSettleInfo));
				goto IL_02d5;
			__obf_state_1048_5:
				((PveStartReqExtraParam)(((ZoneFightPveFightInfoResp)(this)).PveStartReqParam)).MergeFrom((PveStartReqExtraParam)(((ZoneFightPveFightInfoResp)(other)).PveStartReqParam));
				goto IL_00c5;
			__obf_state_1048_11:
				if (pveStartReqParam_ == null)
				{
					goto __obf_state_1048_18;
				}
				goto IL_0092;
			__obf_state_1048_6:
				((ZoneFightPveFightInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_024c;
			__obf_state_1048_0:
				if (other.pveStartResp_ != null)
				{
					goto __obf_state_1048_2;
				}
				goto IL_02ca;
			__obf_state_1048_18:
				((ZoneFightPveFightInfoResp)(this)).PveStartReqParam = (PveStartReqExtraParam)(new PveStartReqExtraParam());
				goto IL_0092;
			__obf_state_1048_12:
				if (other.battleSettleInfo_ != null)
				{
					goto __obf_state_1048_1;
				}
				goto IL_02d5;
			__obf_state_1048_8:
				((FightDetail)(((ZoneFightPveFightInfoResp)(this)).FightDetail)).MergeFrom((FightDetail)(((ZoneFightPveFightInfoResp)(other)).FightDetail));
				goto IL_0072;
			__obf_state_1048_2:
				if (pveStartResp_ == null)
				{
					goto __obf_state_1048_4;
				}
				goto IL_0164;
			__obf_state_1048_16:
				if (other.pveStartReqParam_ != null)
				{
					goto __obf_state_1048_11;
				}
				goto IL_00c5;
			__obf_state_1048_17:
				((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo = (BattleSettleInfo)(new BattleSettleInfo());
				goto IL_0087;
			__obf_state_1048_4:
				((ZoneFightPveFightInfoResp)(this)).PveStartResp = (ZoneFightPveStartResp)(new ZoneFightPveStartResp());
				goto IL_0164;
			__obf_state_1048_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0087:
				goto __obf_state_1048_19;
			IL_0164:
				goto __obf_state_1048_15;
			IL_024c:
				goto __obf_state_1048_3;
			IL_0226:
				goto __obf_state_1048_16;
			IL_0092:
				goto __obf_state_1048_5;
			IL_00c5:
				goto __obf_state_1048_0;
			IL_02d5:
				goto __obf_state_1048_9;
			IL_02ca:
				goto __obf_state_1048_12;
			IL_010f:
				goto __obf_state_1048_8;
			IL_0072:
				goto __obf_state_1048_14;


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
					case 1:
						num = ((num2 == (uint)(10)) ? 4 : 9);
						continue;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).RetInfo));
						break;
					case 6:
						if (pveStartReqParam_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_01d1;
					case 17:
						((ZoneFightPveFightInfoResp)(this)).FightDetail = (FightDetail)(new FightDetail());
						goto IL_02e3;
					case 0:
						if (fightDetail_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_02e3;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo));
						break;
					case 11:
						((ZoneFightPveFightInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_02b2;
					case 22:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 0;
							continue;
						}
						goto IL_0144;
					case 15:
						((ZoneFightPveFightInfoResp)(this)).BattleSettleInfo = (BattleSettleInfo)(new BattleSettleInfo());
						goto IL_0327;
					default:
						num = ((num2 > (uint)18) ? 20 : 1);
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).FightDetail));
						break;
					case 8:
						((ZoneFightPveFightInfoResp)(this)).PveStartReqParam = (PveStartReqExtraParam)(new PveStartReqExtraParam());
						goto IL_01d1;
					case 9:
						if (num2 != (uint)18)
						{
							goto IL_0144;
						}
						num = 6;
						continue;
					case 12:
						((ZoneFightPveFightInfoResp)(this)).PveStartResp = (ZoneFightPveStartResp)(new ZoneFightPveStartResp());
						goto IL_007a;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartReqParam));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_02b2;
					case 21:
						num = ((num2 != (uint)34) ? 18 : 14);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 14:
						if (battleSettleInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_0327;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightInfoResp)(this)).PveStartResp));
						break;
					case 20:
						num = ((num2 != (uint)(26)) ? 21 : 13);
						continue;
					case 13:
						{
							if (pveStartResp_ == null)
							{
								num = 12;
								continue;
							}
							goto IL_007a;
						}
						IL_01d1:
						num = 3;
						continue;
						IL_02b2:
						num = 19;
						continue;
						IL_007a:
						num = 16;
						continue;
						IL_02e3:
						num = 5;
						continue;
						IL_0327:
						num = 10;
						continue;
						IL_0144:
						num = 22;
						continue;
					}
					break;
				}
			}
		}
	}
}
