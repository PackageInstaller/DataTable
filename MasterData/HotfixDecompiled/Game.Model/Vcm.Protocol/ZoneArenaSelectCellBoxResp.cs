namespace Vcm.Protocol
{
	public sealed class ZoneArenaSelectCellBoxResp : IMessage<ZoneArenaSelectCellBoxResp>, IMessage, IEquatable<ZoneArenaSelectCellBoxResp>, IDeepCloneable<ZoneArenaSelectCellBoxResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaSelectCellBoxResp> _parser = new MessageParser<ZoneArenaSelectCellBoxResp>(() => new ZoneArenaSelectCellBoxResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MainInfoFieldNumber = 2;

		private ZoneArenaMainInfo mainInfo_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSelectCellBoxResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSelectCellBoxResp.Descriptor;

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
		public ZoneArenaMainInfo MainInfo
		{
			get
			{
				return mainInfo_;
			}
			set
			{
				mainInfo_ = value;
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
		public ZoneArenaSelectCellBoxResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectCellBoxResp(ZoneArenaSelectCellBoxResp other)
		{
			int num = 1;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp5 = default;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp7 = default;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp9 = default;
			object obj6 = default;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp3 = default;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp2 = default;
			object obj2 = default;
			ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp4;
				object obj3;
				ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp6;
				object obj4;
				ZoneArenaSelectCellBoxResp zoneArenaSelectCellBoxResp8;
				object obj5;
				switch (num)
				{
				case 2:
					zoneArenaSelectCellBoxResp4 = zoneArenaSelectCellBoxResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00eb;
				case 8:
					zoneArenaSelectCellBoxResp6 = zoneArenaSelectCellBoxResp7;
					obj4 = null;
					goto IL_013b;
				case 5:
					zoneArenaSelectCellBoxResp9.mainInfo_ = (ZoneArenaMainInfo)obj6;
					if (other.awardNotify_ == null)
					{
						zoneArenaSelectCellBoxResp7 = this;
						num = 8;
					}
					else
					{
						zoneArenaSelectCellBoxResp7 = this;
						num = 4;
					}
					break;
				case 0:
					zoneArenaSelectCellBoxResp8 = zoneArenaSelectCellBoxResp3;
					obj5 = ((ZoneArenaMainInfo)(other.mainInfo_)).Clone();
					goto IL_0112;
				case 6:
					zoneArenaSelectCellBoxResp4 = zoneArenaSelectCellBoxResp5;
					obj3 = null;
					goto IL_00eb;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaSelectCellBoxResp5 = this;
						num = 6;
					}
					else
					{
						zoneArenaSelectCellBoxResp5 = this;
						num = 2;
					}
					break;
				case 7:
					zoneArenaSelectCellBoxResp8 = zoneArenaSelectCellBoxResp3;
					obj5 = null;
					goto IL_0112;
				case 4:
					zoneArenaSelectCellBoxResp6 = zoneArenaSelectCellBoxResp7;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_013b;
				case 3:
					zoneArenaSelectCellBoxResp2.retInfo_ = (RetInfo)obj2;
					if (other.mainInfo_ == null)
					{
						zoneArenaSelectCellBoxResp3 = this;
						num = 7;
					}
					else
					{
						zoneArenaSelectCellBoxResp3 = this;
						num = 0;
					}
					break;
				case 9:
					{
						zoneArenaSelectCellBoxResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00eb:
					obj2 = obj3;
					zoneArenaSelectCellBoxResp2 = zoneArenaSelectCellBoxResp4;
					num = 3;
					break;
					IL_013b:
					obj = obj4;
					zoneArenaSelectCellBoxResp = zoneArenaSelectCellBoxResp6;
					num = 9;
					break;
					IL_0112:
					obj6 = obj5;
					zoneArenaSelectCellBoxResp9 = zoneArenaSelectCellBoxResp8;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectCellBoxResp Clone()
		{
			return new ZoneArenaSelectCellBoxResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSelectCellBoxResp)(this)).Equals((ZoneArenaSelectCellBoxResp)(other as ZoneArenaSelectCellBoxResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSelectCellBoxResp other)
		{
			int num = ((other == null) ? 9 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!object.Equals(((ZoneArenaSelectCellBoxResp)(this)).RetInfo, ((ZoneArenaSelectCellBoxResp)(other)).RetInfo)) ? 7 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((ZoneArenaSelectCellBoxResp)(this)).MainInfo, ((ZoneArenaSelectCellBoxResp)(other)).MainInfo) ? 3 : 0);
					break;
				case 6:
					return (byte)(1) != 0;
				case 3:
					num = (object.Equals(((ZoneArenaSelectCellBoxResp)(this)).AwardNotify, ((ZoneArenaSelectCellBoxResp)(other)).AwardNotify) ? 1 : 5);
					break;
				case 4:
					num = ((other == this) ? 6 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((ZoneArenaSelectCellBoxResp)(this)).RetInfo.GetHashCode();
					goto IL_00d9;
				case 4:
					if (mainInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0083;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((ZoneArenaSelectCellBoxResp)(this)).MainInfo.GetHashCode();
					goto IL_0083;
				case 1:
					num2 ^= ((ZoneArenaSelectCellBoxResp)(this)).AwardNotify.GetHashCode();
					goto IL_00ce;
				case 0:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00ce;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00d9;
					}
					IL_00d9:
					num = 4;
					continue;
					IL_0083:
					num = 0;
					continue;
					IL_00ce:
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
						goto __obf_state_429_default;
			__obf_state_429_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_429_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).AwardNotify));
				goto IL_00d1;
			__obf_state_429_4:
				if (awardNotify_ != null)
				{
					goto __obf_state_429_2;
				}
				goto IL_00d1;
			__obf_state_429_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).RetInfo));
				goto IL_0098;
			__obf_state_429_0:
				if (mainInfo_ != null)
				{
					goto __obf_state_429_6;
				}
				goto IL_00ff;
			__obf_state_429_1:
				if (_unknownFields != null)
				{
					goto __obf_state_429_3;
				}
				return;
			__obf_state_429_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).MainInfo));
				goto IL_00ff;
			__obf_state_429_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_429_5;
					}
					goto IL_0098;
				}
			IL_00d1:
				goto __obf_state_429_1;
			IL_00ff:
				goto __obf_state_429_4;
			IL_0098:
				goto __obf_state_429_0;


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
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).MainInfo));
					goto IL_012d;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 7:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_014d;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).RetInfo))));
					goto IL_002e;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).AwardNotify));
					goto IL_014d;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						if (mainInfo_ != null)
						{
							num = 6;
							continue;
						}
						goto IL_012d;
					}
					IL_002e:
					num = 0;
					continue;
					IL_014d:
					num = 1;
					continue;
					IL_012d:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSelectCellBoxResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_430_default;
			__obf_state_430_8:
				((ZoneArenaSelectCellBoxResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0084;
			__obf_state_430_7:
				if (other.mainInfo_ != null)
				{
					goto __obf_state_430_12;
				}
				goto IL_006a;
			__obf_state_430_6:
				if (retInfo_ == null)
				{
					goto __obf_state_430_4;
				}
				goto IL_01b6;
			__obf_state_430_4:
				((ZoneArenaSelectCellBoxResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01b6;
			__obf_state_430_11:
				((RetInfo)(((ZoneArenaSelectCellBoxResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaSelectCellBoxResp)(other)).RetInfo));
				goto IL_019b;
			__obf_state_430_3:
				((ZoneArenaSelectCellBoxResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
				goto IL_01c1;
			__obf_state_430_2:
				((AwardNotify)(((ZoneArenaSelectCellBoxResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneArenaSelectCellBoxResp)(other)).AwardNotify));
				goto IL_004a;
			__obf_state_430_10:
				if (awardNotify_ == null)
				{
					goto __obf_state_430_8;
				}
				goto IL_0084;
			__obf_state_430_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_430_6;
				}
				goto IL_019b;
			__obf_state_430_12:
				if (mainInfo_ == null)
				{
					goto __obf_state_430_3;
				}
				goto IL_01c1;
			__obf_state_430_0:
				((ZoneArenaMainInfo)(((ZoneArenaSelectCellBoxResp)(this)).MainInfo)).MergeFrom((ZoneArenaMainInfo)(((ZoneArenaSelectCellBoxResp)(other)).MainInfo));
				goto IL_006a;
			__obf_state_430_5:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_430_10;
				}
				goto IL_004a;
			__obf_state_430_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b6:
				goto __obf_state_430_11;
			IL_0084:
				goto __obf_state_430_2;
			IL_006a:
				goto __obf_state_430_5;
			IL_004a:
				goto __obf_state_430_9;
			IL_01c1:
				goto __obf_state_430_0;
			IL_019b:
				goto __obf_state_430_7;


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
						num = 1;
						continue;
					case 5:
						if (mainInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0066;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).AwardNotify));
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01d8;
					default:
						num = ((num2 != (uint)(10)) ? 9 : 0);
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).RetInfo));
						break;
					case 10:
						num = ((num2 == (uint)(26)) ? 13 : 6);
						continue;
					case 4:
						((ZoneArenaSelectCellBoxResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01d8;
					case 3:
						((ZoneArenaSelectCellBoxResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0164;
					case 13:
						if (awardNotify_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0164;
					case 7:
						((ZoneArenaSelectCellBoxResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
						goto IL_0066;
					case 9:
						num = ((num2 == (uint)18) ? 5 : 10);
						continue;
					case 8:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSelectCellBoxResp)(this)).MainInfo));
							break;
						}
						IL_0066:
						num = 8;
						continue;
						IL_01d8:
						num = 11;
						continue;
						IL_0164:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
