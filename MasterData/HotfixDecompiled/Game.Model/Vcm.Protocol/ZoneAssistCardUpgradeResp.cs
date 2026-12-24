namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUpgradeResp : IMessage<ZoneAssistCardUpgradeResp>, IMessage, IEquatable<ZoneAssistCardUpgradeResp>, IDeepCloneable<ZoneAssistCardUpgradeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUpgradeResp> _parser = new MessageParser<ZoneAssistCardUpgradeResp>(() => new ZoneAssistCardUpgradeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int UpgradeModeFieldNumber = 2;

		private int upgradeMode_;

		public const int InfoFieldNumber = 3;

		private ZoneAssistCardCardInfo info_;

		public const int AwardNotifyFieldNumber = 4;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUpgradeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUpgradeResp.Descriptor;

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
		public int UpgradeMode
		{
			get
			{
				return upgradeMode_;
			}
			set
			{
				upgradeMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardCardInfo Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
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
		public ZoneAssistCardUpgradeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUpgradeResp(ZoneAssistCardUpgradeResp other)
		{
			int num = 8;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp9 = default;
			object obj6 = default;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp6 = default;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp7 = default;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp3 = default;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp4 = default;
			object obj3 = default;
			ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp8;
				object obj5;
				ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp5;
				object obj4;
				ZoneAssistCardUpgradeResp zoneAssistCardUpgradeResp2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneAssistCardUpgradeResp9.info_ = (ZoneAssistCardCardInfo)obj6;
					if (other.awardNotify_ == null)
					{
						zoneAssistCardUpgradeResp6 = this;
						num = 2;
					}
					else
					{
						zoneAssistCardUpgradeResp6 = this;
						num = 6;
					}
					break;
				case 9:
					zoneAssistCardUpgradeResp8 = zoneAssistCardUpgradeResp7;
					obj5 = ((ZoneAssistCardCardInfo)(other.info_)).Clone();
					goto IL_0118;
				case 2:
					zoneAssistCardUpgradeResp5 = zoneAssistCardUpgradeResp6;
					obj4 = null;
					goto IL_0141;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAssistCardUpgradeResp3 = this;
						num = 3;
					}
					else
					{
						zoneAssistCardUpgradeResp3 = this;
						num = 7;
					}
					break;
				case 1:
					zoneAssistCardUpgradeResp8 = zoneAssistCardUpgradeResp7;
					obj5 = null;
					goto IL_0118;
				case 5:
					zoneAssistCardUpgradeResp4.retInfo_ = (RetInfo)obj3;
					upgradeMode_ = other.upgradeMode_;
					if (other.info_ == null)
					{
						zoneAssistCardUpgradeResp7 = this;
						num = 1;
					}
					else
					{
						zoneAssistCardUpgradeResp7 = this;
						num = 9;
					}
					break;
				case 6:
					zoneAssistCardUpgradeResp5 = zoneAssistCardUpgradeResp6;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0141;
				case 7:
					zoneAssistCardUpgradeResp2 = zoneAssistCardUpgradeResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00f1;
				case 3:
					zoneAssistCardUpgradeResp2 = zoneAssistCardUpgradeResp3;
					obj2 = null;
					goto IL_00f1;
				case 0:
					{
						zoneAssistCardUpgradeResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f1:
					obj3 = obj2;
					zoneAssistCardUpgradeResp4 = zoneAssistCardUpgradeResp2;
					num = 5;
					break;
					IL_0141:
					obj = obj4;
					zoneAssistCardUpgradeResp = zoneAssistCardUpgradeResp5;
					num = 0;
					break;
					IL_0118:
					obj6 = obj5;
					zoneAssistCardUpgradeResp9 = zoneAssistCardUpgradeResp8;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUpgradeResp Clone()
		{
			return new ZoneAssistCardUpgradeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUpgradeResp)(this)).Equals((ZoneAssistCardUpgradeResp)(other as ZoneAssistCardUpgradeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUpgradeResp other)
		{
			int num = ((other == null) ? 4 : 10);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneAssistCardUpgradeResp)(this)).RetInfo, ((ZoneAssistCardUpgradeResp)(other)).RetInfo) ? 6 : 7);
					break;
				case 9:
					num = (object.Equals(((ZoneAssistCardUpgradeResp)(this)).Info, ((ZoneAssistCardUpgradeResp)(other)).Info) ? 11 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((other == this) ? 2 : 3);
					break;
				case 11:
					num = ((!object.Equals(((ZoneAssistCardUpgradeResp)(this)).AwardNotify, ((ZoneAssistCardUpgradeResp)(other)).AwardNotify)) ? 0 : 5);
					break;
				case 6:
					num = ((((ZoneAssistCardUpgradeResp)(this)).UpgradeMode == ((ZoneAssistCardUpgradeResp)(other)).UpgradeMode) ? 9 : 8);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ZoneAssistCardUpgradeResp)(this)).AwardNotify.GetHashCode();
					goto IL_0164;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardUpgradeResp)(this)).RetInfo.GetHashCode()));
					goto IL_00d6;
				case 6:
					if (((ZoneAssistCardUpgradeResp)(this)).UpgradeMode != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00d6;
				case 8:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneAssistCardUpgradeResp)(this)).Info.GetHashCode();
					goto IL_00b2;
				case 4:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0164;
				case 5:
					if (info_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00b2;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						num2 ^= ((ZoneAssistCardUpgradeResp)(this)).UpgradeMode.GetHashCode();
						goto IL_0041;
					}
					IL_0041:
					num = 5;
					continue;
					IL_00b2:
					num = 4;
					continue;
					IL_00d6:
					num = 6;
					continue;
					IL_0164:
					num = 8;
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
						goto __obf_state_463_default;
			__obf_state_463_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).Info));
				goto IL_00b8;
			__obf_state_463_0:
				if (((ZoneAssistCardUpgradeResp)(this)).UpgradeMode != 0)
				{
					goto __obf_state_463_2;
				}
				goto IL_01ad;
			__obf_state_463_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_463_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).RetInfo));
				goto IL_0081;
			__obf_state_463_3:
				if (awardNotify_ != null)
				{
					goto __obf_state_463_6;
				}
				goto IL_0192;
			__obf_state_463_4:
				if (_unknownFields != null)
				{
					goto __obf_state_463_9;
				}
				return;
			__obf_state_463_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeResp)(this)).UpgradeMode));
				goto IL_01ad;
			__obf_state_463_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).AwardNotify));
				goto IL_0192;
			__obf_state_463_default:
				if (retInfo_ != null)
				{
					goto __obf_state_463_8;
				}
				goto IL_0081;
			__obf_state_463_1:
				{
					if (info_ != null)
					{
						goto __obf_state_463_7;
					}
					goto IL_00b8;
				}
			IL_00b8:
				goto __obf_state_463_3;
			IL_01ad:
				goto __obf_state_463_1;
			IL_0192:
				goto __obf_state_463_4;
			IL_0081:
				goto __obf_state_463_0;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (((ZoneAssistCardUpgradeResp)(this)).UpgradeMode != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006b;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeResp)(this)).UpgradeMode))));
					goto IL_006b;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUpgradeResp)(this)).Info))));
					goto IL_01c8;
				case 5:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01c8;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUpgradeResp)(this)).AwardNotify));
					goto IL_0178;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUpgradeResp)(this)).RetInfo));
					goto IL_00ea;
				case 2:
					if (awardNotify_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0178;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 7;
							continue;
						}
						goto IL_00ea;
					}
					IL_00ea:
					num = 6;
					continue;
					IL_0178:
					num = 8;
					continue;
					IL_006b:
					num = 5;
					continue;
					IL_01c8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUpgradeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_464_default;
			__obf_state_464_2:
				((AwardNotify)(((ZoneAssistCardUpgradeResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneAssistCardUpgradeResp)(other)).AwardNotify));
				goto IL_012f;
			__obf_state_464_0:
				((ZoneAssistCardUpgradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01d4;
			__obf_state_464_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_464_6;
				}
				goto IL_015a;
			__obf_state_464_8:
				if (awardNotify_ == null)
				{
					goto __obf_state_464_10;
				}
				goto IL_01a1;
			__obf_state_464_6:
				if (retInfo_ == null)
				{
					goto __obf_state_464_0;
				}
				goto IL_01d4;
			__obf_state_464_9:
				((ZoneAssistCardCardInfo)(((ZoneAssistCardUpgradeResp)(this)).Info)).MergeFrom((ZoneAssistCardCardInfo)(((ZoneAssistCardUpgradeResp)(other)).Info));
				goto IL_010f;
			__obf_state_464_11:
				if (info_ == null)
				{
					goto __obf_state_464_14;
				}
				goto IL_00bf;
			__obf_state_464_12:
				if (((ZoneAssistCardUpgradeResp)(other)).UpgradeMode != 0)
				{
					goto __obf_state_464_4;
				}
				goto IL_004f;
			__obf_state_464_10:
				((ZoneAssistCardUpgradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_01a1;
			__obf_state_464_14:
				((ZoneAssistCardUpgradeResp)(this)).Info = (ZoneAssistCardCardInfo)(new ZoneAssistCardCardInfo());
				goto IL_00bf;
			__obf_state_464_7:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_464_8;
				}
				goto IL_012f;
			__obf_state_464_4:
				((ZoneAssistCardUpgradeResp)(this)).UpgradeMode = (((ZoneAssistCardUpgradeResp)(other)).UpgradeMode);
				goto IL_004f;
			__obf_state_464_1:
				if (other.info_ != null)
				{
					goto __obf_state_464_11;
				}
				goto IL_010f;
			__obf_state_464_3:
				((RetInfo)(((ZoneAssistCardUpgradeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardUpgradeResp)(other)).RetInfo));
				goto IL_015a;
			__obf_state_464_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012f:
				goto __obf_state_464_13;
			IL_015a:
				goto __obf_state_464_12;
			IL_004f:
				goto __obf_state_464_1;
			IL_00bf:
				goto __obf_state_464_9;
			IL_010f:
				goto __obf_state_464_7;
			IL_01d4:
				goto __obf_state_464_3;
			IL_01a1:
				goto __obf_state_464_2;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).Info));
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0106;
						}
						num = 9;
						continue;
					case 11:
						num = ((num2 == (uint)(26)) ? 10 : 15);
						continue;
					case 2:
						((ZoneAssistCardUpgradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_005a;
					default:
						num = ((num2 <= (uint)16) ? 5 : 11);
						continue;
					case 4:
						((ZoneAssistCardUpgradeResp)(this)).Info = (ZoneAssistCardCardInfo)(new ZoneAssistCardCardInfo());
						goto IL_00f6;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).AwardNotify));
						break;
					case 10:
						if (info_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00f6;
					case 15:
						if (num2 == (uint)34)
						{
							num = 14;
							continue;
						}
						goto IL_0106;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						((ZoneAssistCardUpgradeResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0222;
					case 5:
						num = ((num2 != (uint)(10)) ? 6 : 3);
						continue;
					case 14:
						if (awardNotify_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_0222;
					case 9:
						((ZoneAssistCardUpgradeResp)(this)).UpgradeMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUpgradeResp)(this)).RetInfo));
						break;
					case 3:
						{
							if (retInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_005a;
						}
						IL_0106:
						num = 12;
						continue;
						IL_005a:
						num = 7;
						continue;
						IL_0222:
						num = 0;
						continue;
						IL_00f6:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
