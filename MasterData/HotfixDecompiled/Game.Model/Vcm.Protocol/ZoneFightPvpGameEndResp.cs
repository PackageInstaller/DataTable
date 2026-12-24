namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpGameEndResp : IMessage<ZoneFightPvpGameEndResp>, IMessage, IEquatable<ZoneFightPvpGameEndResp>, IDeepCloneable<ZoneFightPvpGameEndResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpGameEndResp> _parser = new MessageParser<ZoneFightPvpGameEndResp>(() => new ZoneFightPvpGameEndResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int BonusFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_bonus_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> bonus_;

		public const int GroupBonusFieldNumber = 3;

		private static readonly FieldCodec<ItemMsg> _repeated_groupBonus_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> groupBonus_;

		public const int ExtraParamFieldNumber = 4;

		private PvpEndRespExtraParam extraParam_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpGameEndResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpGameEndResp.Descriptor;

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
		public RepeatedField<ItemMsg> Bonus => bonus_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> GroupBonus => groupBonus_;

		[DebuggerNonUserCode]
		public PvpEndRespExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndResp()
		{
			bonus_ = new RepeatedField<ItemMsg>();
			groupBonus_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndResp(ZoneFightPvpGameEndResp other)
		{
			int num = 6;
			ZoneFightPvpGameEndResp zoneFightPvpGameEndResp3 = default;
			ZoneFightPvpGameEndResp zoneFightPvpGameEndResp6 = default;
			ZoneFightPvpGameEndResp zoneFightPvpGameEndResp2 = default;
			object obj2 = default;
			ZoneFightPvpGameEndResp zoneFightPvpGameEndResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpGameEndResp zoneFightPvpGameEndResp4;
				object obj3;
				ZoneFightPvpGameEndResp zoneFightPvpGameEndResp5;
				object obj4;
				switch (num)
				{
				case 0:
					zoneFightPvpGameEndResp4 = zoneFightPvpGameEndResp3;
					obj3 = null;
					goto IL_00f3;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPvpGameEndResp6 = this;
						num = 4;
					}
					else
					{
						zoneFightPvpGameEndResp6 = this;
						num = 2;
					}
					break;
				case 4:
					zoneFightPvpGameEndResp5 = zoneFightPvpGameEndResp6;
					obj4 = null;
					goto IL_00cc;
				case 2:
					zoneFightPvpGameEndResp5 = zoneFightPvpGameEndResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00cc;
				case 3:
					zoneFightPvpGameEndResp4 = zoneFightPvpGameEndResp3;
					obj3 = ((PvpEndRespExtraParam)(other.extraParam_)).Clone();
					goto IL_00f3;
				case 5:
					zoneFightPvpGameEndResp2.retInfo_ = (RetInfo)obj2;
					bonus_ = ((RepeatedField<ItemMsg>)(other.bonus_)).Clone();
					groupBonus_ = ((RepeatedField<ItemMsg>)(other.groupBonus_)).Clone();
					if (other.extraParam_ == null)
					{
						zoneFightPvpGameEndResp3 = this;
						num = 0;
					}
					else
					{
						zoneFightPvpGameEndResp3 = this;
						num = 3;
					}
					break;
				case 1:
					{
						zoneFightPvpGameEndResp.extraParam_ = (PvpEndRespExtraParam)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f3:
					obj = obj3;
					zoneFightPvpGameEndResp = zoneFightPvpGameEndResp4;
					num = 1;
					break;
					IL_00cc:
					obj2 = obj4;
					zoneFightPvpGameEndResp2 = zoneFightPvpGameEndResp5;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndResp Clone()
		{
			return new ZoneFightPvpGameEndResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpGameEndResp)(this)).Equals((ZoneFightPvpGameEndResp)(other as ZoneFightPvpGameEndResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpGameEndResp other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!object.Equals(((ZoneFightPvpGameEndResp)(this)).RetInfo, ((ZoneFightPvpGameEndResp)(other)).RetInfo)) ? 6 : 3);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					num = (((RepeatedField<ItemMsg>)(groupBonus_)).Equals((RepeatedField<ItemMsg>)(other.groupBonus_)) ? 5 : 10);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!object.Equals(((ZoneFightPvpGameEndResp)(this)).ExtraParam, ((ZoneFightPvpGameEndResp)(other)).ExtraParam)) ? 0 : 8);
					break;
				case 4:
					num = ((other != this) ? 11 : 2);
					break;
				case 3:
					num = (((RepeatedField<ItemMsg>)(bonus_)).Equals((RepeatedField<ItemMsg>)(other.bonus_)) ? 9 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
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
					num2 ^= ((ZoneFightPvpGameEndResp)(this)).ExtraParam.GetHashCode();
					goto IL_00ec;
				case 1:
					num2 ^= ((ZoneFightPvpGameEndResp)(this)).RetInfo.GetHashCode();
					goto IL_0063;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 ^= bonus_.GetHashCode();
						num2 ^= groupBonus_.GetHashCode();
						if (extraParam_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ec;
					}
					IL_0063:
					num = 4;
					continue;
					IL_00ec:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameEndResp)(this)).RetInfo));
					goto IL_0040;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameEndResp)(this)).ExtraParam));
					break;
				case 4:
					{
						((RepeatedField<ItemMsg>)(bonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
						((RepeatedField<ItemMsg>)(groupBonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
						if (extraParam_ != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0040:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameEndResp)(this)).ExtraParam));
					goto IL_00d5;
				case 2:
					num2 += ((RepeatedField<ItemMsg>)(bonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_bonus_codec));
					num2 += ((RepeatedField<ItemMsg>)(groupBonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
					if (extraParam_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d5;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_012a;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameEndResp)(this)).RetInfo));
						goto IL_012a;
					}
					IL_012a:
					num = 2;
					continue;
					IL_00d5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpGameEndResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1078_default;
			__obf_state_1078_8:
				if (extraParam_ == null)
				{
					goto __obf_state_1078_0;
				}
				goto IL_00df;
			__obf_state_1078_3:
				((ZoneFightPvpGameEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_006b;
			__obf_state_1078_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1078_6;
				}
				goto IL_0086;
			__obf_state_1078_4:
				((RepeatedField<ItemMsg>)(bonus_)).Add((IEnumerable<ItemMsg>)(other.bonus_));
				((RepeatedField<ItemMsg>)(groupBonus_)).Add((IEnumerable<ItemMsg>)(other.groupBonus_));
				if (other.extraParam_ != null)
				{
					goto __obf_state_1078_8;
				}
				goto IL_0131;
			__obf_state_1078_6:
				if (retInfo_ == null)
				{
					goto __obf_state_1078_3;
				}
				goto IL_006b;
			__obf_state_1078_7:
				((RetInfo)(((ZoneFightPvpGameEndResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpGameEndResp)(other)).RetInfo));
				goto IL_0086;
			__obf_state_1078_2:
				((PvpEndRespExtraParam)(((ZoneFightPvpGameEndResp)(this)).ExtraParam)).MergeFrom((PvpEndRespExtraParam)(((ZoneFightPvpGameEndResp)(other)).ExtraParam));
				goto IL_0131;
			__obf_state_1078_0:
				((ZoneFightPvpGameEndResp)(this)).ExtraParam = (PvpEndRespExtraParam)(new PvpEndRespExtraParam());
				goto IL_00df;
			__obf_state_1078_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_1078_7;
			IL_0131:
				goto __obf_state_1078_5;
			IL_00df:
				goto __obf_state_1078_2;
			IL_0086:
				goto __obf_state_1078_4;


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
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameEndResp)(this)).RetInfo));
						break;
					case 5:
						((ZoneFightPvpGameEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00aa;
					case 1:
						((RepeatedField<ItemMsg>)(groupBonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
						break;
					case 2:
						((ZoneFightPvpGameEndResp)(this)).ExtraParam = (PvpEndRespExtraParam)(new PvpEndRespExtraParam());
						goto IL_0122;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 6:
						num = ((num2 == (uint)(26)) ? 1 : 13);
						continue;
					case 10:
						if (extraParam_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0122;
					case 13:
						if (num2 == (uint)34)
						{
							num = 10;
							continue;
						}
						goto IL_010c;
					case 0:
						num = ((num2 != (uint)(10)) ? 8 : 14);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameEndResp)(this)).ExtraParam));
						break;
					case 14:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00aa;
					case 12:
						((RepeatedField<ItemMsg>)(bonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
						break;
					case 8:
						if (num2 == (uint)18)
						{
							num = 12;
							continue;
						}
						goto IL_010c;
					default:
						{
							num = ((num2 > (uint)18) ? 6 : 0);
							continue;
						}
						IL_00aa:
						num = 9;
						continue;
						IL_010c:
						num = 4;
						continue;
						IL_0122:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
