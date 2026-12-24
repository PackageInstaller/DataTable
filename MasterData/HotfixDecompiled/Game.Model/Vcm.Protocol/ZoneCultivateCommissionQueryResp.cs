namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionQueryResp : IMessage<ZoneCultivateCommissionQueryResp>, IMessage, IEquatable<ZoneCultivateCommissionQueryResp>, IDeepCloneable<ZoneCultivateCommissionQueryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionQueryResp> _parser = new MessageParser<ZoneCultivateCommissionQueryResp>(() => new ZoneCultivateCommissionQueryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CommissionListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCommissionItem> _repeated_commissionList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCommissionItem>)(ZoneCultivateCommissionItem.Parser));

		private readonly RepeatedField<ZoneCultivateCommissionItem> commissionList_;

		public const int UnlockedScriptIdListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_unlockedScriptIdList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> unlockedScriptIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionQueryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[161];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionQueryResp.Descriptor;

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
		public RepeatedField<ZoneCultivateCommissionItem> CommissionList => commissionList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockedScriptIdList => unlockedScriptIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryResp()
		{
			commissionList_ = new RepeatedField<ZoneCultivateCommissionItem>();
			unlockedScriptIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryResp(ZoneCultivateCommissionQueryResp other)
		{
			int num = 1;
			ZoneCultivateCommissionQueryResp zoneCultivateCommissionQueryResp3 = default;
			ZoneCultivateCommissionQueryResp zoneCultivateCommissionQueryResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionQueryResp zoneCultivateCommissionQueryResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateCommissionQueryResp2 = zoneCultivateCommissionQueryResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneCultivateCommissionQueryResp2 = zoneCultivateCommissionQueryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneCultivateCommissionQueryResp.retInfo_ = (RetInfo)obj;
						commissionList_ = ((RepeatedField<ZoneCultivateCommissionItem>)(other.commissionList_)).Clone();
						unlockedScriptIdList_ = ((RepeatedField<int>)(other.unlockedScriptIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCommissionQueryResp = zoneCultivateCommissionQueryResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCommissionQueryResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateCommissionQueryResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionQueryResp Clone()
		{
			return new ZoneCultivateCommissionQueryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionQueryResp)(this)).Equals((ZoneCultivateCommissionQueryResp)(other as ZoneCultivateCommissionQueryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionQueryResp other)
		{
			int num = ((other != null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other != this) ? 9 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((ZoneCultivateCommissionQueryResp)(this)).RetInfo, ((ZoneCultivateCommissionQueryResp)(other)).RetInfo)) ? 5 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(unlockedScriptIdList_)).Equals((RepeatedField<int>)(other.unlockedScriptIdList_))) ? 4 : 6);
					break;
				case 3:
					num = ((!((RepeatedField<ZoneCultivateCommissionItem>)(commissionList_)).Equals((RepeatedField<ZoneCultivateCommissionItem>)(other.commissionList_))) ? 2 : 1);
					break;
				case 6:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0054;
				case 0:
					num2 ^= ((ZoneCultivateCommissionQueryResp)(this)).RetInfo.GetHashCode();
					goto IL_0054;
				case 3:
					{
						num2 ^= commissionList_.GetHashCode();
						num2 ^= unlockedScriptIdList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0054:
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
						goto __obf_state_850_default;
			__obf_state_850_default:
				if (retInfo_ != null)
				{
					goto __obf_state_850_0;
				}
				goto IL_005e;
			__obf_state_850_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionQueryResp)(this)).RetInfo));
				goto IL_005e;
			__obf_state_850_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_850_3:
				{
					((RepeatedField<ZoneCultivateCommissionItem>)(commissionList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCommissionItem>)(_repeated_commissionList_codec));
					((RepeatedField<int>)(unlockedScriptIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockedScriptIdList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_850_1;
					}
					return;
				}
			IL_005e:
				goto __obf_state_850_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateCommissionItem>)(commissionList_)).CalculateSize((FieldCodec<ZoneCultivateCommissionItem>)(_repeated_commissionList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(unlockedScriptIdList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockedScriptIdList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionQueryResp)(this)).RetInfo));
					goto IL_0090;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0090;
					}
					IL_0090:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionQueryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_851_default;
			__obf_state_851_0:
				((ZoneCultivateCommissionQueryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0089;
			__obf_state_851_2:
				if (retInfo_ == null)
				{
					goto __obf_state_851_0;
				}
				goto IL_0089;
			__obf_state_851_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_851_2;
				}
				goto IL_0045;
			__obf_state_851_4:
				((RetInfo)(((ZoneCultivateCommissionQueryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCommissionQueryResp)(other)).RetInfo));
				goto IL_0045;
			__obf_state_851_3:
				{
					((RepeatedField<ZoneCultivateCommissionItem>)(commissionList_)).Add((IEnumerable<ZoneCultivateCommissionItem>)(other.commissionList_));
					((RepeatedField<int>)(unlockedScriptIdList_)).Add((IEnumerable<int>)(other.unlockedScriptIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_851_3;
			IL_0089:
				goto __obf_state_851_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ZoneCultivateCommissionQueryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_018c;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 6:
						num = ((num2 == (uint)(10)) ? 2 : 4);
						continue;
					case 8:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							num = 0;
							continue;
						}
						goto IL_011e;
					case 0:
						if (num2 != (uint)98)
						{
							goto IL_0113;
						}
						goto IL_011e;
					case 4:
						if (num2 != (uint)90)
						{
							goto IL_0113;
						}
						num = 7;
						continue;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<int>)(unlockedScriptIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockedScriptIdList_codec));
						break;
					case 2:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_018c;
					default:
						num = ((num2 <= (uint)90) ? 6 : 8);
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionQueryResp)(this)).RetInfo));
						break;
					case 7:
						{
							((RepeatedField<ZoneCultivateCommissionItem>)(commissionList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCommissionItem>)(_repeated_commissionList_codec));
							break;
						}
						IL_011e:
						num = 1;
						continue;
						IL_018c:
						num = 10;
						continue;
						IL_0113:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
