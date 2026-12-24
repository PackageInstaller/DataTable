namespace Vcm.Protocol
{
	public sealed class ZoneVtuberUpgradeAttributeResp : IMessage<ZoneVtuberUpgradeAttributeResp>, IMessage, IEquatable<ZoneVtuberUpgradeAttributeResp>, IDeepCloneable<ZoneVtuberUpgradeAttributeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberUpgradeAttributeResp> _parser = new MessageParser<ZoneVtuberUpgradeAttributeResp>(() => new ZoneVtuberUpgradeAttributeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int UpgradeInfoFieldNumber = 2;

		private ZoneVtuberUpgradeAttributeInfoMsg upgradeInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberUpgradeAttributeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberUpgradeAttributeResp.Descriptor;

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
		public ZoneVtuberUpgradeAttributeInfoMsg UpgradeInfo
		{
			get
			{
				return upgradeInfo_;
			}
			set
			{
				upgradeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeResp(ZoneVtuberUpgradeAttributeResp other)
		{
			int num = 1;
			ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp3 = default;
			ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp6 = default;
			ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp2 = default;
			object obj2 = default;
			ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp4;
				object obj3;
				ZoneVtuberUpgradeAttributeResp zoneVtuberUpgradeAttributeResp5;
				object obj4;
				switch (num)
				{
				case 2:
					zoneVtuberUpgradeAttributeResp4 = zoneVtuberUpgradeAttributeResp3;
					obj3 = ((ZoneVtuberUpgradeAttributeInfoMsg)(other.upgradeInfo_)).Clone();
					goto IL_00ca;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberUpgradeAttributeResp6 = this;
						num = 6;
					}
					else
					{
						zoneVtuberUpgradeAttributeResp6 = this;
						num = 0;
					}
					break;
				case 0:
					zoneVtuberUpgradeAttributeResp5 = zoneVtuberUpgradeAttributeResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a3;
				case 4:
					zoneVtuberUpgradeAttributeResp4 = zoneVtuberUpgradeAttributeResp3;
					obj3 = null;
					goto IL_00ca;
				case 6:
					zoneVtuberUpgradeAttributeResp5 = zoneVtuberUpgradeAttributeResp6;
					obj4 = null;
					goto IL_00a3;
				case 3:
					zoneVtuberUpgradeAttributeResp2.retInfo_ = (RetInfo)obj2;
					if (other.upgradeInfo_ == null)
					{
						zoneVtuberUpgradeAttributeResp3 = this;
						num = 4;
					}
					else
					{
						zoneVtuberUpgradeAttributeResp3 = this;
						num = 2;
					}
					break;
				case 5:
					{
						zoneVtuberUpgradeAttributeResp.upgradeInfo_ = (ZoneVtuberUpgradeAttributeInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ca:
					obj = obj3;
					zoneVtuberUpgradeAttributeResp = zoneVtuberUpgradeAttributeResp4;
					num = 5;
					break;
					IL_00a3:
					obj2 = obj4;
					zoneVtuberUpgradeAttributeResp2 = zoneVtuberUpgradeAttributeResp5;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeResp Clone()
		{
			return new ZoneVtuberUpgradeAttributeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberUpgradeAttributeResp)(this)).Equals((ZoneVtuberUpgradeAttributeResp)(other as ZoneVtuberUpgradeAttributeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberUpgradeAttributeResp other)
		{
			int num = ((other == null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo, ((ZoneVtuberUpgradeAttributeResp)(other)).UpgradeInfo) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo, ((ZoneVtuberUpgradeAttributeResp)(other)).RetInfo)) ? 2 : 1);
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
					num = ((other != this) ? 5 : 7);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo.GetHashCode();
					goto IL_0068;
				case 5:
					num2 ^= ((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo.GetHashCode();
					goto IL_0082;
				case 3:
					if (upgradeInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0082;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0082:
					num = 3;
					continue;
					IL_0068:
					num = 1;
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
						goto __obf_state_1160_default;
			__obf_state_1160_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo));
				goto IL_0098;
			__obf_state_1160_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1160_4;
				}
				return;
			__obf_state_1160_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1160_5;
				}
				goto IL_0098;
			__obf_state_1160_3:
				if (upgradeInfo_ != null)
				{
					goto __obf_state_1160_2;
				}
				goto IL_0054;
			__obf_state_1160_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1160_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo));
					goto IL_0054;
				}
			IL_0098:
				goto __obf_state_1160_3;
			IL_0054:
				goto __obf_state_1160_0;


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
				case 3:
					if (upgradeInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c2;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0043;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo));
					goto IL_00c2;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo))));
						goto IL_0043;
					}
					IL_00c2:
					num = 4;
					continue;
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberUpgradeAttributeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1161_default;
			__obf_state_1161_4:
				if (upgradeInfo_ == null)
				{
					goto __obf_state_1161_1;
				}
				goto IL_012e;
			__obf_state_1161_1:
				((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(new ZoneVtuberUpgradeAttributeInfoMsg());
				goto IL_012e;
			__obf_state_1161_5:
				((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo)).MergeFrom((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(other)).UpgradeInfo));
				goto IL_005a;
			__obf_state_1161_8:
				((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00d6;
			__obf_state_1161_0:
				if (other.upgradeInfo_ != null)
				{
					goto __obf_state_1161_4;
				}
				goto IL_005a;
			__obf_state_1161_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1161_8;
				}
				goto IL_00d6;
			__obf_state_1161_7:
				((RetInfo)(((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberUpgradeAttributeResp)(other)).RetInfo));
				goto IL_0103;
			__obf_state_1161_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1161_2;
				}
				goto IL_0103;
			__obf_state_1161_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0103:
				goto __obf_state_1161_0;
			IL_012e:
				goto __obf_state_1161_5;
			IL_00d6:
				goto __obf_state_1161_7;
			IL_005a:
				goto __obf_state_1161_3;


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
					case 6:
						((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0131;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo));
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 5);
						continue;
					case 0:
						((ZoneVtuberUpgradeAttributeResp)(this)).UpgradeInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(new ZoneVtuberUpgradeAttributeInfoMsg());
						goto IL_0119;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUpgradeAttributeResp)(this)).RetInfo));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 9:
						if (upgradeInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0119;
					case 3:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0131;
					case 5:
						{
							num = ((num2 != (uint)18) ? 4 : 9);
							continue;
						}
						IL_0131:
						num = 7;
						continue;
						IL_0119:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
