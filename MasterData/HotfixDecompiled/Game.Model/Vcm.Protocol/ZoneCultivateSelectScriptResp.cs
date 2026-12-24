namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSelectScriptResp : IMessage<ZoneCultivateSelectScriptResp>, IMessage, IEquatable<ZoneCultivateSelectScriptResp>, IDeepCloneable<ZoneCultivateSelectScriptResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSelectScriptResp> _parser = new MessageParser<ZoneCultivateSelectScriptResp>(() => new ZoneCultivateSelectScriptResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		public const int InvalidMemoryIdListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_invalidMemoryIdList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> invalidMemoryIdList_;

		public const int SimpleCycleInfoFieldNumber = 4;

		private PlayerCultivateSimpleCycleInfoMsg simpleCycleInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSelectScriptResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[131];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSelectScriptResp.Descriptor;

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
		public RepeatedField<int> InvalidMemoryIdList => invalidMemoryIdList_;

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCycleInfoMsg SimpleCycleInfo
		{
			get
			{
				return simpleCycleInfo_;
			}
			set
			{
				simpleCycleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptResp()
		{
			invalidMemoryIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptResp(ZoneCultivateSelectScriptResp other)
		{
			int num = 5;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp3 = default;
			object obj2 = default;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp6 = default;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp8 = default;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp2 = default;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp7 = default;
			object obj5 = default;
			ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp5;
				object obj4;
				ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp4;
				object obj3;
				ZoneCultivateSelectScriptResp zoneCultivateSelectScriptResp9;
				object obj6;
				switch (num)
				{
				case 8:
					zoneCultivateSelectScriptResp3.awardNotify_ = (AwardNotify)obj2;
					invalidMemoryIdList_ = ((RepeatedField<int>)(other.invalidMemoryIdList_)).Clone();
					if (other.simpleCycleInfo_ == null)
					{
						zoneCultivateSelectScriptResp6 = this;
						num = 0;
					}
					else
					{
						zoneCultivateSelectScriptResp6 = this;
						num = 9;
					}
					break;
				case 9:
					zoneCultivateSelectScriptResp5 = zoneCultivateSelectScriptResp6;
					obj4 = ((PlayerCultivateSimpleCycleInfoMsg)(other.simpleCycleInfo_)).Clone();
					goto IL_0151;
				case 2:
					zoneCultivateSelectScriptResp4 = zoneCultivateSelectScriptResp8;
					obj3 = null;
					goto IL_0128;
				case 0:
					zoneCultivateSelectScriptResp5 = zoneCultivateSelectScriptResp6;
					obj4 = null;
					goto IL_0151;
				case 1:
					zoneCultivateSelectScriptResp9 = zoneCultivateSelectScriptResp2;
					obj6 = null;
					goto IL_0101;
				case 7:
					zoneCultivateSelectScriptResp4 = zoneCultivateSelectScriptResp8;
					obj3 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0128;
				case 3:
					zoneCultivateSelectScriptResp9 = zoneCultivateSelectScriptResp2;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0101;
				case 6:
					zoneCultivateSelectScriptResp7.retInfo_ = (RetInfo)obj5;
					if (other.awardNotify_ == null)
					{
						zoneCultivateSelectScriptResp8 = this;
						num = 2;
					}
					else
					{
						zoneCultivateSelectScriptResp8 = this;
						num = 7;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateSelectScriptResp2 = this;
						num = 1;
					}
					else
					{
						zoneCultivateSelectScriptResp2 = this;
						num = 3;
					}
					break;
				case 4:
					{
						zoneCultivateSelectScriptResp.simpleCycleInfo_ = (PlayerCultivateSimpleCycleInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0128:
					obj2 = obj3;
					zoneCultivateSelectScriptResp3 = zoneCultivateSelectScriptResp4;
					num = 8;
					break;
					IL_0151:
					obj = obj4;
					zoneCultivateSelectScriptResp = zoneCultivateSelectScriptResp5;
					num = 4;
					break;
					IL_0101:
					obj5 = obj6;
					zoneCultivateSelectScriptResp7 = zoneCultivateSelectScriptResp9;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptResp Clone()
		{
			return new ZoneCultivateSelectScriptResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSelectScriptResp)(this)).Equals((ZoneCultivateSelectScriptResp)(other as ZoneCultivateSelectScriptResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSelectScriptResp other)
		{
			int num = ((other != null) ? 10 : 11);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!object.Equals(((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo, ((ZoneCultivateSelectScriptResp)(other)).SimpleCycleInfo)) ? 7 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				case 10:
					num = ((other != this) ? 5 : 3);
					break;
				case 8:
					num = ((!((RepeatedField<int>)(invalidMemoryIdList_)).Equals((RepeatedField<int>)(other.invalidMemoryIdList_))) ? 2 : 4);
					break;
				case 1:
					num = ((!object.Equals(((ZoneCultivateSelectScriptResp)(this)).AwardNotify, ((ZoneCultivateSelectScriptResp)(other)).AwardNotify)) ? 9 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneCultivateSelectScriptResp)(this)).RetInfo, ((ZoneCultivateSelectScriptResp)(other)).RetInfo) ? 1 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004d;
				case 6:
					num2 = ExprUtility.Xor((num2), (invalidMemoryIdList_.GetHashCode()));
					if (simpleCycleInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0112;
				case 4:
					num2 ^= ((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo.GetHashCode();
					goto IL_0112;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 2:
					num2 ^= ((ZoneCultivateSelectScriptResp)(this)).RetInfo.GetHashCode();
					goto IL_0098;
				case 5:
					{
						num2 ^= ((ZoneCultivateSelectScriptResp)(this)).AwardNotify.GetHashCode();
						goto IL_004d;
					}
					IL_0098:
					num = 7;
					continue;
					IL_004d:
					num = 6;
					continue;
					IL_0112:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					((RepeatedField<int>)(invalidMemoryIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_invalidMemoryIdList_codec));
					if (simpleCycleInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0102;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).RetInfo));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo));
					goto IL_0102;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).AwardNotify));
						goto IL_00d8;
					}
					IL_00d8:
					num = 6;
					continue;
					IL_0102:
					num = 4;
					continue;
				}
				num = 7;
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0131;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSelectScriptResp)(this)).AwardNotify));
					goto IL_00f1;
				case 1:
					num2 += ((RepeatedField<int>)(invalidMemoryIdList_)).CalculateSize((FieldCodec<int>)(_repeated_invalidMemoryIdList_codec));
					if (simpleCycleInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0081;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSelectScriptResp)(this)).RetInfo))))));
					goto IL_0131;
				case 3:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00f1;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo))));
						goto IL_0081;
					}
					IL_00f1:
					num = 1;
					continue;
					IL_0131:
					num = 3;
					continue;
					IL_0081:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSelectScriptResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_799_default;
			__obf_state_799_3:
				((ZoneCultivateSelectScriptResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0047;
			__obf_state_799_1:
				if (retInfo_ == null)
				{
					goto __obf_state_799_12;
				}
				goto IL_0167;
			__obf_state_799_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_799_1;
				}
				goto IL_00a6;
			__obf_state_799_0:
				((RepeatedField<int>)(invalidMemoryIdList_)).Add((IEnumerable<int>)(other.invalidMemoryIdList_));
				if (other.simpleCycleInfo_ != null)
				{
					goto __obf_state_799_6;
				}
				goto IL_0061;
			__obf_state_799_7:
				if (awardNotify_ == null)
				{
					goto __obf_state_799_3;
				}
				goto IL_0047;
			__obf_state_799_12:
				((ZoneCultivateSelectScriptResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0167;
			__obf_state_799_8:
				((AwardNotify)(((ZoneCultivateSelectScriptResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneCultivateSelectScriptResp)(other)).AwardNotify));
				goto IL_00b1;
			__obf_state_799_4:
				((RetInfo)(((ZoneCultivateSelectScriptResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateSelectScriptResp)(other)).RetInfo));
				goto IL_00a6;
			__obf_state_799_6:
				if (simpleCycleInfo_ == null)
				{
					goto __obf_state_799_11;
				}
				goto IL_00de;
			__obf_state_799_2:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_799_7;
				}
				goto IL_00b1;
			__obf_state_799_11:
				((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo = (PlayerCultivateSimpleCycleInfoMsg)(new PlayerCultivateSimpleCycleInfoMsg());
				goto IL_00de;
			__obf_state_799_10:
				((PlayerCultivateSimpleCycleInfoMsg)(((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo)).MergeFrom((PlayerCultivateSimpleCycleInfoMsg)(((ZoneCultivateSelectScriptResp)(other)).SimpleCycleInfo));
				goto IL_0061;
			__obf_state_799_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a6:
				goto __obf_state_799_2;
			IL_00de:
				goto __obf_state_799_10;
			IL_00b1:
				goto __obf_state_799_0;
			IL_0047:
				goto __obf_state_799_8;
			IL_0167:
				goto __obf_state_799_4;
			IL_0061:
				goto __obf_state_799_5;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 13:
						if (awardNotify_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_006f;
					case 12:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01cf;
					case 9:
						num = ((num2 == (uint)(10)) ? 12 : 8);
						continue;
					case 17:
						((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo = (PlayerCultivateSimpleCycleInfoMsg)(new PlayerCultivateSimpleCycleInfoMsg());
						goto IL_016a;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).RetInfo));
						break;
					case 1:
						if (num2 != (uint)34)
						{
							goto IL_0121;
						}
						num = 6;
						continue;
					case 4:
						((ZoneCultivateSelectScriptResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01cf;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).AwardNotify));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (simpleCycleInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_016a;
					case 10:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 11;
							continue;
						}
						goto IL_00d5;
					default:
						num = ((num2 > (uint)18) ? 10 : 9);
						continue;
					case 7:
						((ZoneCultivateSelectScriptResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_006f;
					case 11:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 1;
							continue;
						}
						goto IL_00d5;
					case 2:
						((RepeatedField<int>)(invalidMemoryIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_invalidMemoryIdList_codec));
						break;
					case 8:
						if (num2 != (uint)18)
						{
							goto IL_0121;
						}
						num = 13;
						continue;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSelectScriptResp)(this)).SimpleCycleInfo));
							break;
						}
						IL_006f:
						num = 16;
						continue;
						IL_016a:
						num = 3;
						continue;
						IL_01cf:
						num = 5;
						continue;
						IL_00d5:
						num = 2;
						continue;
						IL_0121:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
