namespace Vcm.Protocol
{
	public sealed class ZoneChessBagUnlockResp : IMessage<ZoneChessBagUnlockResp>, IMessage, IEquatable<ZoneChessBagUnlockResp>, IDeepCloneable<ZoneChessBagUnlockResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneChessBagUnlockResp> _parser = new MessageParser<ZoneChessBagUnlockResp>(() => new ZoneChessBagUnlockResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneChessBagInfo info_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagUnlockResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagUnlockResp.Descriptor;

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
		public ZoneChessBagInfo Info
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
		public ZoneChessBagUnlockResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagUnlockResp(ZoneChessBagUnlockResp other)
		{
			int num = 3;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp9 = default;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp4 = default;
			object obj3 = default;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp6 = default;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp3 = default;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp2 = default;
			object obj2 = default;
			ZoneChessBagUnlockResp zoneChessBagUnlockResp = default;
			object obj = default;
			while (true)
			{
				ZoneChessBagUnlockResp zoneChessBagUnlockResp5;
				object obj4;
				ZoneChessBagUnlockResp zoneChessBagUnlockResp7;
				object obj5;
				ZoneChessBagUnlockResp zoneChessBagUnlockResp8;
				object obj6;
				switch (num)
				{
				case 5:
					zoneChessBagUnlockResp5 = zoneChessBagUnlockResp9;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e5;
				case 8:
					zoneChessBagUnlockResp4.retInfo_ = (RetInfo)obj3;
					if (other.info_ == null)
					{
						zoneChessBagUnlockResp6 = this;
						num = 0;
					}
					else
					{
						zoneChessBagUnlockResp6 = this;
						num = 1;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneChessBagUnlockResp9 = this;
						num = 2;
					}
					else
					{
						zoneChessBagUnlockResp9 = this;
						num = 5;
					}
					break;
				case 1:
					zoneChessBagUnlockResp7 = zoneChessBagUnlockResp6;
					obj5 = ((ZoneChessBagInfo)(other.info_)).Clone();
					goto IL_010c;
				case 2:
					zoneChessBagUnlockResp5 = zoneChessBagUnlockResp9;
					obj4 = null;
					goto IL_00e5;
				case 9:
					zoneChessBagUnlockResp8 = zoneChessBagUnlockResp3;
					obj6 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0135;
				case 6:
					zoneChessBagUnlockResp8 = zoneChessBagUnlockResp3;
					obj6 = null;
					goto IL_0135;
				case 0:
					zoneChessBagUnlockResp7 = zoneChessBagUnlockResp6;
					obj5 = null;
					goto IL_010c;
				case 4:
					zoneChessBagUnlockResp2.info_ = (ZoneChessBagInfo)obj2;
					if (other.awardNotify_ == null)
					{
						zoneChessBagUnlockResp3 = this;
						num = 6;
					}
					else
					{
						zoneChessBagUnlockResp3 = this;
						num = 9;
					}
					break;
				case 7:
					{
						zoneChessBagUnlockResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e5:
					obj3 = obj4;
					zoneChessBagUnlockResp4 = zoneChessBagUnlockResp5;
					num = 8;
					break;
					IL_0135:
					obj = obj6;
					zoneChessBagUnlockResp = zoneChessBagUnlockResp8;
					num = 7;
					break;
					IL_010c:
					obj2 = obj5;
					zoneChessBagUnlockResp2 = zoneChessBagUnlockResp7;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagUnlockResp Clone()
		{
			return new ZoneChessBagUnlockResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagUnlockResp)(this)).Equals((ZoneChessBagUnlockResp)(other as ZoneChessBagUnlockResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagUnlockResp other)
		{
			int num = ((other == null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!object.Equals(((ZoneChessBagUnlockResp)(this)).Info, ((ZoneChessBagUnlockResp)(other)).Info)) ? 4 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((ZoneChessBagUnlockResp)(this)).AwardNotify, ((ZoneChessBagUnlockResp)(other)).AwardNotify)) ? 6 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((ZoneChessBagUnlockResp)(this)).RetInfo, ((ZoneChessBagUnlockResp)(other)).RetInfo)) ? 8 : 7);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 2 : 5);
					break;
				case 1:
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
				case 0:
					num2 ^= ((ZoneChessBagUnlockResp)(this)).AwardNotify.GetHashCode();
					goto IL_0031;
				case 4:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 2:
					num2 ^= ((ZoneChessBagUnlockResp)(this)).RetInfo.GetHashCode();
					goto IL_00fd;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneChessBagUnlockResp)(this)).Info.GetHashCode()));
					goto IL_00b0;
				case 7:
					if (info_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00b0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00fd;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0031:
					num = 6;
					continue;
					IL_00b0:
					num = 4;
					continue;
					IL_00fd:
					num = 7;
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
						goto __obf_state_595_default;
			__obf_state_595_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).RetInfo));
				goto IL_0031;
			__obf_state_595_7:
				if (info_ != null)
				{
					goto __obf_state_595_0;
				}
				goto IL_00c9;
			__obf_state_595_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).AwardNotify));
				goto IL_00e9;
			__obf_state_595_2:
				if (awardNotify_ != null)
				{
					goto __obf_state_595_4;
				}
				goto IL_00e9;
			__obf_state_595_default:
				if (retInfo_ != null)
				{
					goto __obf_state_595_6;
				}
				goto IL_0031;
			__obf_state_595_5:
				if (_unknownFields != null)
				{
					goto __obf_state_595_3;
				}
				return;
			__obf_state_595_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).Info));
				goto IL_00c9;
			__obf_state_595_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0031:
				goto __obf_state_595_7;
			IL_00c9:
				goto __obf_state_595_2;
			IL_00e9:
				goto __obf_state_595_5;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00dd;
				case 2:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_013a;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagUnlockResp)(this)).AwardNotify))));
					goto IL_013a;
				case 3:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e8;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagUnlockResp)(this)).Info));
					goto IL_00e8;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagUnlockResp)(this)).RetInfo));
						goto IL_00dd;
					}
					IL_00e8:
					num = 2;
					continue;
					IL_00dd:
					num = 3;
					continue;
					IL_013a:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagUnlockResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_596_default;
			__obf_state_596_4:
				((ZoneChessBagInfo)(((ZoneChessBagUnlockResp)(this)).Info)).MergeFrom((ZoneChessBagInfo)(((ZoneChessBagUnlockResp)(other)).Info));
				goto IL_00e2;
			__obf_state_596_9:
				if (other.info_ != null)
				{
					goto __obf_state_596_1;
				}
				goto IL_00e2;
			__obf_state_596_1:
				if (info_ == null)
				{
					goto __obf_state_596_3;
				}
				goto IL_0089;
			__obf_state_596_8:
				if (retInfo_ == null)
				{
					goto __obf_state_596_6;
				}
				goto IL_0126;
			__obf_state_596_3:
				((ZoneChessBagUnlockResp)(this)).Info = (ZoneChessBagInfo)(new ZoneChessBagInfo());
				goto IL_0089;
			__obf_state_596_2:
				((AwardNotify)(((ZoneChessBagUnlockResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneChessBagUnlockResp)(other)).AwardNotify));
				goto IL_00ac;
			__obf_state_596_6:
				((ZoneChessBagUnlockResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0126;
			__obf_state_596_12:
				((RetInfo)(((ZoneChessBagUnlockResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneChessBagUnlockResp)(other)).RetInfo));
				goto IL_0094;
			__obf_state_596_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_596_8;
				}
				goto IL_0094;
			__obf_state_596_10:
				if (awardNotify_ == null)
				{
					goto __obf_state_596_5;
				}
				goto IL_006c;
			__obf_state_596_11:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_596_10;
				}
				goto IL_00ac;
			__obf_state_596_5:
				((ZoneChessBagUnlockResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_006c;
			__obf_state_596_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0089:
				goto __obf_state_596_4;
			IL_006c:
				goto __obf_state_596_2;
			IL_0094:
				goto __obf_state_596_9;
			IL_00ac:
				goto __obf_state_596_7;
			IL_00e2:
				goto __obf_state_596_11;
			IL_0126:
				goto __obf_state_596_12;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).AwardNotify));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 5);
						continue;
					case 10:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 0 : 2);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).Info));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_00d2;
					case 7:
						if (info_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_01d7;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 0:
						if (awardNotify_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_014b;
					case 8:
						((ZoneChessBagUnlockResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_014b;
					case 1:
						((ZoneChessBagUnlockResp)(this)).Info = (ZoneChessBagInfo)(new ZoneChessBagInfo());
						goto IL_01d7;
					case 5:
						num = ((num2 == (uint)18) ? 7 : 10);
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagUnlockResp)(this)).RetInfo));
						break;
					case 12:
						{
							((ZoneChessBagUnlockResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_00d2;
						}
						IL_00d2:
						num = 13;
						continue;
						IL_014b:
						num = 9;
						continue;
						IL_01d7:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
