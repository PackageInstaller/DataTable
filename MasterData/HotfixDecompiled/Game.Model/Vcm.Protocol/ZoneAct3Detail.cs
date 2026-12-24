namespace Vcm.Protocol
{
	public sealed class ZoneAct3Detail : IMessage<ZoneAct3Detail>, IMessage, IEquatable<ZoneAct3Detail>, IDeepCloneable<ZoneAct3Detail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3Detail> _parser = new MessageParser<ZoneAct3Detail>(() => new ZoneAct3Detail());

		private UnknownFieldSet _unknownFields;

		public const int BlessCenterFieldNumber = 1;

		private ZoneActVtuberBlessCenter blessCenter_;

		public const int SendInfoFieldNumber = 2;

		private ZoneActVtuberBlessSendInfo sendInfo_;

		public const int BlessCfgFieldNumber = 3;

		private CActBlessInfo blessCfg_;

		public const int MaxTextLenFieldNumber = 4;

		private int maxTextLen_;

		public const int MaxPersonSendNumFieldNumber = 5;

		private int maxPersonSendNum_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3Detail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3Detail.Descriptor;

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessCenter BlessCenter
		{
			get
			{
				return blessCenter_;
			}
			set
			{
				blessCenter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendInfo SendInfo
		{
			get
			{
				return sendInfo_;
			}
			set
			{
				sendInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CActBlessInfo BlessCfg
		{
			get
			{
				return blessCfg_;
			}
			set
			{
				blessCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxTextLen
		{
			get
			{
				return maxTextLen_;
			}
			set
			{
				maxTextLen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPersonSendNum
		{
			get
			{
				return maxPersonSendNum_;
			}
			set
			{
				maxPersonSendNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Detail()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3Detail(ZoneAct3Detail other)
		{
			int num = 3;
			ZoneAct3Detail zoneAct3Detail9 = default;
			ZoneAct3Detail zoneAct3Detail5 = default;
			object obj4 = default;
			ZoneAct3Detail zoneAct3Detail7 = default;
			ZoneAct3Detail zoneAct3Detail3 = default;
			ZoneAct3Detail zoneAct3Detail4 = default;
			object obj3 = default;
			ZoneAct3Detail zoneAct3Detail = default;
			object obj = default;
			while (true)
			{
				ZoneAct3Detail zoneAct3Detail6;
				object obj5;
				ZoneAct3Detail zoneAct3Detail2;
				object obj2;
				ZoneAct3Detail zoneAct3Detail8;
				object obj6;
				switch (num)
				{
				case 8:
					zoneAct3Detail6 = zoneAct3Detail9;
					obj5 = ((ZoneActVtuberBlessCenter)(other.blessCenter_)).Clone();
					goto IL_00e5;
				case 7:
					zoneAct3Detail5.blessCenter_ = (ZoneActVtuberBlessCenter)obj4;
					if (other.sendInfo_ == null)
					{
						zoneAct3Detail7 = this;
						num = 5;
					}
					else
					{
						zoneAct3Detail7 = this;
						num = 1;
					}
					break;
				default:
					this..ctor();
					if (other.blessCenter_ == null)
					{
						zoneAct3Detail9 = this;
						num = 6;
					}
					else
					{
						zoneAct3Detail9 = this;
						num = 8;
					}
					break;
				case 2:
					zoneAct3Detail2 = zoneAct3Detail3;
					obj2 = null;
					goto IL_0135;
				case 6:
					zoneAct3Detail6 = zoneAct3Detail9;
					obj5 = null;
					goto IL_00e5;
				case 1:
					zoneAct3Detail8 = zoneAct3Detail7;
					obj6 = ((ZoneActVtuberBlessSendInfo)(other.sendInfo_)).Clone();
					goto IL_010c;
				case 5:
					zoneAct3Detail8 = zoneAct3Detail7;
					obj6 = null;
					goto IL_010c;
				case 4:
					zoneAct3Detail4.sendInfo_ = (ZoneActVtuberBlessSendInfo)obj3;
					if (other.blessCfg_ == null)
					{
						zoneAct3Detail3 = this;
						num = 2;
					}
					else
					{
						zoneAct3Detail3 = this;
						num = 9;
					}
					break;
				case 9:
					zoneAct3Detail2 = zoneAct3Detail3;
					obj2 = ((CActBlessInfo)(other.blessCfg_)).Clone();
					goto IL_0135;
				case 0:
					{
						zoneAct3Detail.blessCfg_ = (CActBlessInfo)obj;
						maxTextLen_ = other.maxTextLen_;
						maxPersonSendNum_ = other.maxPersonSendNum_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e5:
					obj4 = obj5;
					zoneAct3Detail5 = zoneAct3Detail6;
					num = 7;
					break;
					IL_010c:
					obj3 = obj6;
					zoneAct3Detail4 = zoneAct3Detail8;
					num = 4;
					break;
					IL_0135:
					obj = obj2;
					zoneAct3Detail = zoneAct3Detail2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Detail Clone()
		{
			return new ZoneAct3Detail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3Detail)(this)).Equals((ZoneAct3Detail)(other as ZoneAct3Detail));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3Detail other)
		{
			int num = ((other == null) ? 9 : 11);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!object.Equals(((ZoneAct3Detail)(this)).SendInfo, ((ZoneAct3Detail)(other)).SendInfo)) ? 3 : 10);
					break;
				case 6:
					return (byte)(1) != 0;
				case 5:
					num = (object.Equals(((ZoneAct3Detail)(this)).BlessCenter, ((ZoneAct3Detail)(other)).BlessCenter) ? 7 : 12);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 10:
					num = (object.Equals(((ZoneAct3Detail)(this)).BlessCfg, ((ZoneAct3Detail)(other)).BlessCfg) ? 13 : 4);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((other != this) ? 5 : 6);
					break;
				case 13:
					num = ((((ZoneAct3Detail)(this)).MaxTextLen == ((ZoneAct3Detail)(other)).MaxTextLen) ? 2 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneAct3Detail)(this)).MaxPersonSendNum != ((ZoneAct3Detail)(other)).MaxPersonSendNum) ? 0 : 1);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((ZoneAct3Detail)(this)).MaxTextLen != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0041;
				case 5:
					num2 ^= ((ZoneAct3Detail)(this)).MaxTextLen.GetHashCode();
					goto IL_0041;
				case 3:
					num2 ^= ((ZoneAct3Detail)(this)).BlessCenter.GetHashCode();
					goto IL_011b;
				case 0:
					num2 ^= ((ZoneAct3Detail)(this)).BlessCfg.GetHashCode();
					goto IL_0063;
				case 1:
					if (((ZoneAct3Detail)(this)).MaxPersonSendNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0049;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (sendInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00dd;
				case 2:
					num2 ^= ((ZoneAct3Detail)(this)).SendInfo.GetHashCode();
					goto IL_00dd;
				default:
					num2 = 1;
					if (blessCenter_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_011b;
				case 7:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 4:
					if (blessCfg_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				case 9:
					{
						num2 ^= ((ZoneAct3Detail)(this)).MaxPersonSendNum.GetHashCode();
						goto IL_0049;
					}
					IL_011b:
					num = 10;
					continue;
					IL_00dd:
					num = 4;
					continue;
					IL_0041:
					num = 1;
					continue;
					IL_0049:
					num = 7;
					continue;
					IL_0063:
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
						goto __obf_state_381_default;
			__obf_state_381_default:
				if (blessCenter_ != null)
				{
					goto __obf_state_381_3;
				}
				goto IL_0126;
			__obf_state_381_4:
				if (blessCfg_ != null)
				{
					goto __obf_state_381_6;
				}
				goto IL_019a;
			__obf_state_381_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3Detail)(this)).MaxTextLen));
				goto IL_003e;
			__obf_state_381_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3Detail)(this)).BlessCenter));
				goto IL_0126;
			__obf_state_381_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3Detail)(this)).SendInfo));
				goto IL_01a5;
			__obf_state_381_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_381_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3Detail)(this)).MaxPersonSendNum));
				goto IL_0066;
			__obf_state_381_10:
				if (((ZoneAct3Detail)(this)).MaxTextLen != 0)
				{
					goto __obf_state_381_0;
				}
				goto IL_003e;
			__obf_state_381_1:
				if (_unknownFields != null)
				{
					goto __obf_state_381_11;
				}
				return;
			__obf_state_381_5:
				if (((ZoneAct3Detail)(this)).MaxPersonSendNum != 0)
				{
					goto __obf_state_381_9;
				}
				goto IL_0066;
			__obf_state_381_7:
				if (sendInfo_ != null)
				{
					goto __obf_state_381_2;
				}
				goto IL_01a5;
			__obf_state_381_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3Detail)(this)).BlessCfg));
					goto IL_019a;
				}
			IL_0126:
				goto __obf_state_381_7;
			IL_019a:
				goto __obf_state_381_10;
			IL_0066:
				goto __obf_state_381_1;
			IL_01a5:
				goto __obf_state_381_4;
			IL_003e:
				goto __obf_state_381_5;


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
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3Detail)(this)).MaxPersonSendNum))));
					goto IL_01b4;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (sendInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_01e3;
				case 3:
					if (blessCfg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3Detail)(this)).BlessCenter));
					goto IL_0152;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3Detail)(this)).BlessCfg))));
					goto IL_0041;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3Detail)(this)).SendInfo));
					goto IL_01e3;
				case 10:
					if (((ZoneAct3Detail)(this)).MaxPersonSendNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01b4;
				case 0:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 7:
					if (((ZoneAct3Detail)(this)).MaxTextLen != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01a9;
				default:
					num2 = 0;
					if (blessCenter_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0152;
				case 9:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3Detail)(this)).MaxTextLen))));
						goto IL_01a9;
					}
					IL_01b4:
					num = 0;
					continue;
					IL_01a9:
					num = 10;
					continue;
					IL_01e3:
					num = 3;
					continue;
					IL_0152:
					num = 8;
					continue;
					IL_0041:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3Detail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_382_default;
			__obf_state_382_15:
				((ZoneAct3Detail)(this)).SendInfo = (ZoneActVtuberBlessSendInfo)(new ZoneActVtuberBlessSendInfo());
				goto IL_01a7;
			__obf_state_382_default:
				if (other.blessCenter_ != null)
				{
					goto __obf_state_382_14;
				}
				goto IL_0057;
			__obf_state_382_3:
				((CActBlessInfo)(((ZoneAct3Detail)(this)).BlessCfg)).MergeFrom((CActBlessInfo)(((ZoneAct3Detail)(other)).BlessCfg));
				goto IL_0206;
			__obf_state_382_6:
				((ZoneAct3Detail)(this)).MaxPersonSendNum = (((ZoneAct3Detail)(other)).MaxPersonSendNum);
				goto IL_01cf;
			__obf_state_382_13:
				((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(this)).SendInfo)).MergeFrom((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(other)).SendInfo));
				goto IL_01da;
			__obf_state_382_2:
				if (other.blessCfg_ != null)
				{
					goto __obf_state_382_0;
				}
				goto IL_0206;
			__obf_state_382_14:
				if (blessCenter_ == null)
				{
					goto __obf_state_382_10;
				}
				goto IL_0189;
			__obf_state_382_8:
				if (((ZoneAct3Detail)(other)).MaxTextLen != 0)
				{
					goto __obf_state_382_11;
				}
				goto IL_01b2;
			__obf_state_382_1:
				if (other.sendInfo_ != null)
				{
					goto __obf_state_382_5;
				}
				goto IL_01da;
			__obf_state_382_16:
				((ZoneActVtuberBlessCenter)(((ZoneAct3Detail)(this)).BlessCenter)).MergeFrom((ZoneActVtuberBlessCenter)(((ZoneAct3Detail)(other)).BlessCenter));
				goto IL_0057;
			__obf_state_382_5:
				if (sendInfo_ == null)
				{
					goto __obf_state_382_15;
				}
				goto IL_01a7;
			__obf_state_382_10:
				((ZoneAct3Detail)(this)).BlessCenter = (ZoneActVtuberBlessCenter)(new ZoneActVtuberBlessCenter());
				goto IL_0189;
			__obf_state_382_11:
				((ZoneAct3Detail)(this)).MaxTextLen = (((ZoneAct3Detail)(other)).MaxTextLen);
				goto IL_01b2;
			__obf_state_382_0:
				if (blessCfg_ == null)
				{
					goto __obf_state_382_9;
				}
				goto IL_014f;
			__obf_state_382_4:
				if (((ZoneAct3Detail)(other)).MaxPersonSendNum != 0)
				{
					goto __obf_state_382_6;
				}
				goto IL_01cf;
			__obf_state_382_9:
				((ZoneAct3Detail)(this)).BlessCfg = (CActBlessInfo)(new CActBlessInfo());
				goto IL_014f;
			__obf_state_382_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01cf:
				goto __obf_state_382_12;
			IL_014f:
				goto __obf_state_382_3;
			IL_0206:
				goto __obf_state_382_8;
			IL_01a7:
				goto __obf_state_382_13;
			IL_01b2:
				goto __obf_state_382_4;
			IL_0057:
				goto __obf_state_382_1;
			IL_0189:
				goto __obf_state_382_16;
			IL_01da:
				goto __obf_state_382_2;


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
					case 16:
						num = ((num2 != (uint)(10)) ? 5 : 14);
						continue;
					case 8:
						num = ((num2 != (uint)(26)) ? 15 : 9);
						continue;
					case 15:
						num = ((num2 != (uint)32) ? 13 : 17);
						continue;
					case 1:
						((ZoneAct3Detail)(this)).BlessCfg = (CActBlessInfo)(new CActBlessInfo());
						goto IL_024c;
					default:
						num = ((num2 > (uint)18) ? 8 : 16);
						continue;
					case 14:
						if (blessCenter_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_01e3;
					case 4:
						((ZoneAct3Detail)(this)).MaxPersonSendNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3Detail)(this)).SendInfo));
						break;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						((ZoneAct3Detail)(this)).MaxTextLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 == (uint)(40))
						{
							num = 4;
							continue;
						}
						goto IL_007a;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 18;
							continue;
						}
						return;
					case 6:
						((ZoneAct3Detail)(this)).SendInfo = (ZoneActVtuberBlessSendInfo)(new ZoneActVtuberBlessSendInfo());
						goto IL_006a;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3Detail)(this)).BlessCfg));
						break;
					case 0:
						((ZoneAct3Detail)(this)).BlessCenter = (ZoneActVtuberBlessCenter)(new ZoneActVtuberBlessCenter());
						goto IL_01e3;
					case 5:
						if (num2 == (uint)18)
						{
							num = 12;
							continue;
						}
						goto IL_007a;
					case 12:
						if (sendInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_006a;
					case 9:
						if (blessCfg_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_024c;
					case 10:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3Detail)(this)).BlessCenter));
							break;
						}
						IL_006a:
						num = 3;
						continue;
						IL_007a:
						num = 11;
						continue;
						IL_024c:
						num = 2;
						continue;
						IL_01e3:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
