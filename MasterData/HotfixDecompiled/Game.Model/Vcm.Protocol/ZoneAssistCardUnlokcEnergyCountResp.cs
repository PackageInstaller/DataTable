namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUnlokcEnergyCountResp : IMessage<ZoneAssistCardUnlokcEnergyCountResp>, IMessage, IEquatable<ZoneAssistCardUnlokcEnergyCountResp>, IDeepCloneable<ZoneAssistCardUnlokcEnergyCountResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUnlokcEnergyCountResp> _parser = new MessageParser<ZoneAssistCardUnlokcEnergyCountResp>(() => new ZoneAssistCardUnlokcEnergyCountResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int NowEnergyCountFieldNumber = 2;

		private int nowEnergyCount_;

		public const int NowUseEnergyCountFieldNumber = 3;

		private int nowUseEnergyCount_;

		public const int AwardNotifyFieldNumber = 4;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUnlokcEnergyCountResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUnlokcEnergyCountResp.Descriptor;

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
		public int NowEnergyCount
		{
			get
			{
				return nowEnergyCount_;
			}
			set
			{
				nowEnergyCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NowUseEnergyCount
		{
			get
			{
				return nowUseEnergyCount_;
			}
			set
			{
				nowUseEnergyCount_ = value;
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
		public ZoneAssistCardUnlokcEnergyCountResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCountResp(ZoneAssistCardUnlokcEnergyCountResp other)
		{
			int num = 4;
			ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp5 = default;
			ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp6 = default;
			object obj4 = default;
			ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp3 = default;
			ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp4;
				object obj3;
				ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAssistCardUnlokcEnergyCountResp5 = this;
						num = 2;
					}
					else
					{
						zoneAssistCardUnlokcEnergyCountResp5 = this;
						num = 5;
					}
					break;
				case 2:
					zoneAssistCardUnlokcEnergyCountResp4 = zoneAssistCardUnlokcEnergyCountResp5;
					obj3 = null;
					goto IL_00b5;
				case 6:
					zoneAssistCardUnlokcEnergyCountResp6.retInfo_ = (RetInfo)obj4;
					nowEnergyCount_ = other.nowEnergyCount_;
					nowUseEnergyCount_ = other.nowUseEnergyCount_;
					if (other.awardNotify_ == null)
					{
						zoneAssistCardUnlokcEnergyCountResp3 = this;
						num = 0;
					}
					else
					{
						zoneAssistCardUnlokcEnergyCountResp3 = this;
						num = 3;
					}
					break;
				case 3:
					zoneAssistCardUnlokcEnergyCountResp2 = zoneAssistCardUnlokcEnergyCountResp3;
					obj2 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00dc;
				case 5:
					zoneAssistCardUnlokcEnergyCountResp4 = zoneAssistCardUnlokcEnergyCountResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00b5;
				case 0:
					zoneAssistCardUnlokcEnergyCountResp2 = zoneAssistCardUnlokcEnergyCountResp3;
					obj2 = null;
					goto IL_00dc;
				case 1:
					{
						zoneAssistCardUnlokcEnergyCountResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00dc:
					obj = obj2;
					zoneAssistCardUnlokcEnergyCountResp = zoneAssistCardUnlokcEnergyCountResp2;
					num = 1;
					break;
					IL_00b5:
					obj4 = obj3;
					zoneAssistCardUnlokcEnergyCountResp6 = zoneAssistCardUnlokcEnergyCountResp4;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCountResp Clone()
		{
			return new ZoneAssistCardUnlokcEnergyCountResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUnlokcEnergyCountResp)(this)).Equals((ZoneAssistCardUnlokcEnergyCountResp)(other as ZoneAssistCardUnlokcEnergyCountResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUnlokcEnergyCountResp other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount == ((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowEnergyCount) ? 6 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!object.Equals(((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo, ((ZoneAssistCardUnlokcEnergyCountResp)(other)).RetInfo)) ? 11 : 4);
					break;
				case 7:
					num = ((other == this) ? 3 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount == ((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowUseEnergyCount) ? 0 : 10);
					break;
				case 0:
					num = ((!object.Equals(((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify, ((ZoneAssistCardUnlokcEnergyCountResp)(other)).AwardNotify)) ? 5 : 9);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify.GetHashCode();
					goto IL_00ad;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_011e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (awardNotify_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ad;
				case 5:
					num2 ^= ((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount.GetHashCode();
					goto IL_00d2;
				case 6:
					if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0113;
				case 2:
					num2 ^= ((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo.GetHashCode();
					goto IL_011e;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount.GetHashCode();
					goto IL_0113;
				case 0:
					{
						if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00d2;
					}
					IL_00ad:
					num = 7;
					continue;
					IL_011e:
					num = 0;
					continue;
					IL_0113:
					num = 8;
					continue;
					IL_00d2:
					num = 6;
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
						goto __obf_state_475_default;
			__obf_state_475_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify));
				goto IL_0041;
			__obf_state_475_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount));
				goto IL_0101;
			__obf_state_475_9:
				if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount != 0)
				{
					goto __obf_state_475_8;
				}
				goto IL_0101;
			__obf_state_475_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo));
				goto IL_0160;
			__obf_state_475_7:
				if (awardNotify_ != null)
				{
					goto __obf_state_475_6;
				}
				goto IL_0041;
			__obf_state_475_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount));
				goto IL_0039;
			__obf_state_475_3:
				if (_unknownFields != null)
				{
					goto __obf_state_475_2;
				}
				return;
			__obf_state_475_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_475_1:
				if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount != 0)
				{
					goto __obf_state_475_5;
				}
				goto IL_0039;
			__obf_state_475_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_475_0;
					}
					goto IL_0160;
				}
			IL_0041:
				goto __obf_state_475_3;
			IL_0101:
				goto __obf_state_475_1;
			IL_0039:
				goto __obf_state_475_7;
			IL_0160:
				goto __obf_state_475_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount != 0)
					{
						num = 8;
						continue;
					}
					goto IL_016e;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo))));
					goto IL_00e6;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount))));
					goto IL_016e;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount));
					goto IL_00b8;
				case 9:
					if (((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b8;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (awardNotify_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00fc;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify));
					goto IL_00fc;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_00e6;
					}
					IL_00e6:
					num = 7;
					continue;
					IL_00fc:
					num = 5;
					continue;
					IL_016e:
					num = 9;
					continue;
					IL_00b8:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUnlokcEnergyCountResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_476_default;
			__obf_state_476_8:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_476_0;
				}
				goto IL_0057;
			__obf_state_476_0:
				if (awardNotify_ == null)
				{
					goto __obf_state_476_11;
				}
				goto IL_0136;
			__obf_state_476_5:
				if (((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowEnergyCount != 0)
				{
					goto __obf_state_476_10;
				}
				goto IL_00a2;
			__obf_state_476_10:
				((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount = (((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowEnergyCount);
				goto IL_00a2;
			__obf_state_476_3:
				if (((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowUseEnergyCount != 0)
				{
					goto __obf_state_476_6;
				}
				goto IL_005f;
			__obf_state_476_1:
				if (retInfo_ == null)
				{
					goto __obf_state_476_9;
				}
				goto IL_016e;
			__obf_state_476_2:
				((RetInfo)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardUnlokcEnergyCountResp)(other)).RetInfo));
				goto IL_007c;
			__obf_state_476_11:
				((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0136;
			__obf_state_476_7:
				((AwardNotify)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneAssistCardUnlokcEnergyCountResp)(other)).AwardNotify));
				goto IL_0057;
			__obf_state_476_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_476_1;
				}
				goto IL_007c;
			__obf_state_476_9:
				((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_016e;
			__obf_state_476_6:
				((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount = (((ZoneAssistCardUnlokcEnergyCountResp)(other)).NowUseEnergyCount);
				goto IL_005f;
			__obf_state_476_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007c:
				goto __obf_state_476_5;
			IL_0057:
				goto __obf_state_476_12;
			IL_016e:
				goto __obf_state_476_2;
			IL_0136:
				goto __obf_state_476_7;
			IL_005f:
				goto __obf_state_476_8;
			IL_00a2:
				goto __obf_state_476_3;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 > (uint)16) ? 4 : 8);
						continue;
					case 13:
						((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01f3;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).RetInfo));
						break;
					case 9:
						((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowEnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_009d;
						}
						num = 9;
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 1);
						continue;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify));
						break;
					case 8:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 5);
						continue;
					case 10:
						((ZoneAssistCardUnlokcEnergyCountResp)(this)).NowUseEnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (awardNotify_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_00e9;
					case 7:
						((ZoneAssistCardUnlokcEnergyCountResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_00e9;
					case 3:
						if (retInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_01f3;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						{
							if (num2 == (uint)34)
							{
								num = 6;
								continue;
							}
							goto IL_009d;
						}
						IL_009d:
						num = 11;
						continue;
						IL_00e9:
						num = 12;
						continue;
						IL_01f3:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
