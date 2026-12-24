namespace Vcm.Protocol
{
	public sealed class ZoneArenaEnterResp : IMessage<ZoneArenaEnterResp>, IMessage, IEquatable<ZoneArenaEnterResp>, IDeepCloneable<ZoneArenaEnterResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaEnterResp> _parser = new MessageParser<ZoneArenaEnterResp>(() => new ZoneArenaEnterResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		public const int MainInfoFieldNumber = 3;

		private ZoneArenaMainInfo mainInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaEnterResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaEnterResp.Descriptor;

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
		public ZoneArenaEnterResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaEnterResp(ZoneArenaEnterResp other)
		{
			int num = 6;
			ZoneArenaEnterResp zoneArenaEnterResp2 = default;
			ZoneArenaEnterResp zoneArenaEnterResp7 = default;
			ZoneArenaEnterResp zoneArenaEnterResp9 = default;
			object obj6 = default;
			ZoneArenaEnterResp zoneArenaEnterResp5 = default;
			ZoneArenaEnterResp zoneArenaEnterResp4 = default;
			object obj3 = default;
			ZoneArenaEnterResp zoneArenaEnterResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaEnterResp zoneArenaEnterResp3;
				object obj2;
				ZoneArenaEnterResp zoneArenaEnterResp6;
				object obj4;
				ZoneArenaEnterResp zoneArenaEnterResp8;
				object obj5;
				switch (num)
				{
				case 0:
					zoneArenaEnterResp3 = zoneArenaEnterResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00eb;
				case 4:
					zoneArenaEnterResp6 = zoneArenaEnterResp7;
					obj4 = ((ZoneArenaMainInfo)(other.mainInfo_)).Clone();
					goto IL_013b;
				case 3:
					zoneArenaEnterResp9.awardNotify_ = (AwardNotify)obj6;
					if (other.mainInfo_ == null)
					{
						zoneArenaEnterResp7 = this;
						num = 8;
					}
					else
					{
						zoneArenaEnterResp7 = this;
						num = 4;
					}
					break;
				case 2:
					zoneArenaEnterResp8 = zoneArenaEnterResp5;
					obj5 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0112;
				case 1:
					zoneArenaEnterResp3 = zoneArenaEnterResp2;
					obj2 = null;
					goto IL_00eb;
				case 8:
					zoneArenaEnterResp6 = zoneArenaEnterResp7;
					obj4 = null;
					goto IL_013b;
				case 9:
					zoneArenaEnterResp8 = zoneArenaEnterResp5;
					obj5 = null;
					goto IL_0112;
				case 7:
					zoneArenaEnterResp4.retInfo_ = (RetInfo)obj3;
					if (other.awardNotify_ == null)
					{
						zoneArenaEnterResp5 = this;
						num = 9;
					}
					else
					{
						zoneArenaEnterResp5 = this;
						num = 2;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaEnterResp2 = this;
						num = 1;
					}
					else
					{
						zoneArenaEnterResp2 = this;
						num = 0;
					}
					break;
				case 5:
					{
						zoneArenaEnterResp.mainInfo_ = (ZoneArenaMainInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00eb:
					obj3 = obj2;
					zoneArenaEnterResp4 = zoneArenaEnterResp3;
					num = 7;
					break;
					IL_013b:
					obj = obj4;
					zoneArenaEnterResp = zoneArenaEnterResp6;
					num = 5;
					break;
					IL_0112:
					obj6 = obj5;
					zoneArenaEnterResp9 = zoneArenaEnterResp8;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaEnterResp Clone()
		{
			return new ZoneArenaEnterResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaEnterResp)(this)).Equals((ZoneArenaEnterResp)(other as ZoneArenaEnterResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaEnterResp other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneArenaEnterResp)(this)).MainInfo, ((ZoneArenaEnterResp)(other)).MainInfo) ? 9 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					num = ((!object.Equals(((ZoneArenaEnterResp)(this)).RetInfo, ((ZoneArenaEnterResp)(other)).RetInfo)) ? 0 : 7);
					break;
				case 7:
					num = (object.Equals(((ZoneArenaEnterResp)(this)).AwardNotify, ((ZoneArenaEnterResp)(other)).AwardNotify) ? 4 : 3);
					break;
				case 9:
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
				case 5:
					if (mainInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00f6;
				case 2:
					if (awardNotify_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaEnterResp)(this)).MainInfo.GetHashCode()));
					goto IL_00f6;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00eb;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaEnterResp)(this)).RetInfo.GetHashCode()));
					goto IL_00eb;
				case 6:
					{
						num2 ^= ((ZoneArenaEnterResp)(this)).AwardNotify.GetHashCode();
						goto IL_0046;
					}
					IL_0046:
					num = 5;
					continue;
					IL_00eb:
					num = 2;
					continue;
					IL_00f6:
					num = 4;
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
						goto __obf_state_419_default;
			__obf_state_419_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaEnterResp)(this)).AwardNotify));
				goto IL_0097;
			__obf_state_419_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_419_2:
				if (awardNotify_ != null)
				{
					goto __obf_state_419_1;
				}
				goto IL_0097;
			__obf_state_419_0:
				if (_unknownFields != null)
				{
					goto __obf_state_419_6;
				}
				return;
			__obf_state_419_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaEnterResp)(this)).MainInfo));
				goto IL_007f;
			__obf_state_419_default:
				if (retInfo_ != null)
				{
					goto __obf_state_419_3;
				}
				goto IL_006f;
			__obf_state_419_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaEnterResp)(this)).RetInfo));
				goto IL_006f;
			__obf_state_419_5:
				{
					if (mainInfo_ != null)
					{
						goto __obf_state_419_7;
					}
					goto IL_007f;
				}
			IL_0097:
				goto __obf_state_419_5;
			IL_006f:
				goto __obf_state_419_2;
			IL_007f:
				goto __obf_state_419_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaEnterResp)(this)).MainInfo))))));
					goto IL_002e;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (mainInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00cd;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaEnterResp)(this)).AwardNotify))));
					goto IL_00d8;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaEnterResp)(this)).RetInfo))))));
					goto IL_00cd;
				case 5:
					{
						if (awardNotify_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00d8;
					}
					IL_00d8:
					num = 1;
					continue;
					IL_002e:
					num = 4;
					continue;
					IL_00cd:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaEnterResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_420_default;
			__obf_state_420_9:
				if (other.mainInfo_ != null)
				{
					goto __obf_state_420_5;
				}
				goto IL_00e0;
			__obf_state_420_11:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_420_2;
				}
				goto IL_0069;
			__obf_state_420_3:
				((ZoneArenaEnterResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
				goto IL_008b;
			__obf_state_420_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_420_4;
				}
				goto IL_0118;
			__obf_state_420_10:
				((ZoneArenaEnterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0079;
			__obf_state_420_7:
				((RetInfo)(((ZoneArenaEnterResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaEnterResp)(other)).RetInfo));
				goto IL_0118;
			__obf_state_420_8:
				((ZoneArenaEnterResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0071;
			__obf_state_420_1:
				((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(this)).MainInfo)).MergeFrom((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(other)).MainInfo));
				goto IL_00e0;
			__obf_state_420_4:
				if (retInfo_ == null)
				{
					goto __obf_state_420_10;
				}
				goto IL_0079;
			__obf_state_420_2:
				if (awardNotify_ == null)
				{
					goto __obf_state_420_8;
				}
				goto IL_0071;
			__obf_state_420_5:
				if (mainInfo_ == null)
				{
					goto __obf_state_420_3;
				}
				goto IL_008b;
			__obf_state_420_0:
				((AwardNotify)(((ZoneArenaEnterResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneArenaEnterResp)(other)).AwardNotify));
				goto IL_0069;
			__obf_state_420_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e0:
				goto __obf_state_420_6;
			IL_0069:
				goto __obf_state_420_9;
			IL_0071:
				goto __obf_state_420_0;
			IL_0079:
				goto __obf_state_420_7;
			IL_0118:
				goto __obf_state_420_11;
			IL_008b:
				goto __obf_state_420_1;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ZoneArenaEnterResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
						goto IL_007d;
					case 4:
						if (mainInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_007d;
					case 8:
						num = ((num2 != (uint)(26)) ? 0 : 4);
						continue;
					case 1:
						((ZoneArenaEnterResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_018b;
					case 10:
						num = ((num2 == (uint)18) ? 13 : 8);
						continue;
					case 13:
						if (awardNotify_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_018b;
					case 5:
						if (retInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_015d;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 10 : 5);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaEnterResp)(this)).RetInfo));
						break;
					case 11:
						((ZoneArenaEnterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_015d;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaEnterResp)(this)).AwardNotify));
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaEnterResp)(this)).MainInfo));
						break;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_018b:
						num = 3;
						continue;
						IL_015d:
						num = 7;
						continue;
						IL_007d:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
