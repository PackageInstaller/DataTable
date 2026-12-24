namespace Vcm.Protocol
{
	public sealed class ZoneActRunCmdResp : IMessage<ZoneActRunCmdResp>, IMessage, IEquatable<ZoneActRunCmdResp>, IDeepCloneable<ZoneActRunCmdResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneActRunCmdResp> _parser = new MessageParser<ZoneActRunCmdResp>(() => new ZoneActRunCmdResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CmdIdFieldNumber = 2;

		private int cmdId_;

		public const int CmdOutputFieldNumber = 3;

		private ZoneActRunCmdOutput cmdOutput_;

		public const int AwardNotifyFieldNumber = 4;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActRunCmdResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActRunCmdResp.Descriptor;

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
		public int CmdId
		{
			get
			{
				return cmdId_;
			}
			set
			{
				cmdId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdOutput CmdOutput
		{
			get
			{
				return cmdOutput_;
			}
			set
			{
				cmdOutput_ = value;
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
		public ZoneActRunCmdResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdResp(ZoneActRunCmdResp other)
		{
			int num = 6;
			ZoneActRunCmdResp zoneActRunCmdResp5 = default;
			ZoneActRunCmdResp zoneActRunCmdResp9 = default;
			ZoneActRunCmdResp zoneActRunCmdResp7 = default;
			object obj5 = default;
			ZoneActRunCmdResp zoneActRunCmdResp3 = default;
			ZoneActRunCmdResp zoneActRunCmdResp4 = default;
			object obj3 = default;
			ZoneActRunCmdResp zoneActRunCmdResp = default;
			object obj = default;
			while (true)
			{
				ZoneActRunCmdResp zoneActRunCmdResp6;
				object obj4;
				ZoneActRunCmdResp zoneActRunCmdResp8;
				object obj6;
				ZoneActRunCmdResp zoneActRunCmdResp2;
				object obj2;
				switch (num)
				{
				case 9:
					zoneActRunCmdResp6 = zoneActRunCmdResp5;
					obj4 = null;
					goto IL_011e;
				case 8:
					zoneActRunCmdResp8 = zoneActRunCmdResp9;
					obj6 = null;
					goto IL_0147;
				case 0:
					zoneActRunCmdResp7.cmdOutput_ = (ZoneActRunCmdOutput)obj5;
					if (other.awardNotify_ == null)
					{
						zoneActRunCmdResp9 = this;
						num = 8;
					}
					else
					{
						zoneActRunCmdResp9 = this;
						num = 1;
					}
					break;
				case 4:
					zoneActRunCmdResp2 = zoneActRunCmdResp3;
					obj2 = null;
					goto IL_00f7;
				case 7:
					zoneActRunCmdResp6 = zoneActRunCmdResp5;
					obj4 = ((ZoneActRunCmdOutput)(other.cmdOutput_)).Clone();
					goto IL_011e;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneActRunCmdResp3 = this;
						num = 4;
					}
					else
					{
						zoneActRunCmdResp3 = this;
						num = 3;
					}
					break;
				case 1:
					zoneActRunCmdResp8 = zoneActRunCmdResp9;
					obj6 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0147;
				case 2:
					zoneActRunCmdResp4.retInfo_ = (RetInfo)obj3;
					cmdId_ = other.cmdId_;
					if (other.cmdOutput_ == null)
					{
						zoneActRunCmdResp5 = this;
						num = 9;
					}
					else
					{
						zoneActRunCmdResp5 = this;
						num = 7;
					}
					break;
				case 3:
					zoneActRunCmdResp2 = zoneActRunCmdResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00f7;
				case 5:
					{
						zoneActRunCmdResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_011e:
					obj5 = obj4;
					zoneActRunCmdResp7 = zoneActRunCmdResp6;
					num = 0;
					break;
					IL_0147:
					obj = obj6;
					zoneActRunCmdResp = zoneActRunCmdResp8;
					num = 5;
					break;
					IL_00f7:
					obj3 = obj2;
					zoneActRunCmdResp4 = zoneActRunCmdResp2;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdResp Clone()
		{
			return new ZoneActRunCmdResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActRunCmdResp)(this)).Equals((ZoneActRunCmdResp)(other as ZoneActRunCmdResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActRunCmdResp other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneActRunCmdResp)(this)).AwardNotify, ((ZoneActRunCmdResp)(other)).AwardNotify)) ? 6 : 8);
					break;
				case 7:
					num = ((other != this) ? 1 : 10);
					break;
				case 10:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (object.Equals(((ZoneActRunCmdResp)(this)).CmdOutput, ((ZoneActRunCmdResp)(other)).CmdOutput) ? 3 : 4);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneActRunCmdResp)(this)).CmdId == ((ZoneActRunCmdResp)(other)).CmdId) ? 5 : 9);
					break;
				case 1:
					num = (object.Equals(((ZoneActRunCmdResp)(this)).RetInfo, ((ZoneActRunCmdResp)(other)).RetInfo) ? 2 : 11);
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdResp)(this)).AwardNotify.GetHashCode()));
					goto IL_0129;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdResp)(this)).CmdOutput.GetHashCode()));
					goto IL_0172;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdResp)(this)).CmdId.GetHashCode()));
					goto IL_0108;
				case 0:
					if (cmdOutput_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0172;
				case 3:
					if (((ZoneActRunCmdResp)(this)).CmdId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0108;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_005a;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdResp)(this)).RetInfo.GetHashCode()));
					goto IL_005a;
				case 8:
					{
						if (awardNotify_ != null)
						{
							num = 9;
							continue;
						}
						goto IL_0129;
					}
					IL_0108:
					num = 0;
					continue;
					IL_005a:
					num = 3;
					continue;
					IL_0172:
					num = 8;
					continue;
					IL_0129:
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
						goto __obf_state_349_default;
			__obf_state_349_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdResp)(this)).CmdOutput));
				goto IL_0110;
			__obf_state_349_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdResp)(this)).AwardNotify));
				goto IL_0194;
			__obf_state_349_4:
				if (((ZoneActRunCmdResp)(this)).CmdId != 0)
				{
					goto __obf_state_349_7;
				}
				goto IL_0039;
			__obf_state_349_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActRunCmdResp)(this)).CmdId));
				goto IL_0039;
			__obf_state_349_5:
				if (cmdOutput_ != null)
				{
					goto __obf_state_349_3;
				}
				goto IL_0110;
			__obf_state_349_1:
				if (_unknownFields != null)
				{
					goto __obf_state_349_9;
				}
				return;
			__obf_state_349_8:
				if (awardNotify_ != null)
				{
					goto __obf_state_349_2;
				}
				goto IL_0194;
			__obf_state_349_default:
				if (retInfo_ != null)
				{
					goto __obf_state_349_6;
				}
				goto IL_00b8;
			__obf_state_349_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_349_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdResp)(this)).RetInfo));
					goto IL_00b8;
				}
			IL_0039:
				goto __obf_state_349_5;
			IL_00b8:
				goto __obf_state_349_4;
			IL_0194:
				goto __obf_state_349_1;
			IL_0110:
				goto __obf_state_349_8;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 4:
					if (((ZoneActRunCmdResp)(this)).CmdId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c3;
				case 0:
					if (awardNotify_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdResp)(this)).CmdOutput))))));
					goto IL_0182;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdResp)(this)).RetInfo))));
					goto IL_004e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActRunCmdResp)(this)).CmdId));
					goto IL_00c3;
				case 5:
					if (cmdOutput_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0182;
				case 7:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdResp)(this)).AwardNotify))));
						goto IL_0056;
					}
					IL_0182:
					num = 0;
					continue;
					IL_004e:
					num = 4;
					continue;
					IL_0056:
					num = 8;
					continue;
					IL_00c3:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActRunCmdResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_350_default;
			__obf_state_350_7:
				if (cmdOutput_ == null)
				{
					goto __obf_state_350_4;
				}
				goto IL_0057;
			__obf_state_350_11:
				if (((ZoneActRunCmdResp)(other)).CmdId != 0)
				{
					goto __obf_state_350_14;
				}
				goto IL_0112;
			__obf_state_350_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_350_0;
				}
				goto IL_0149;
			__obf_state_350_13:
				((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(this)).CmdOutput)).MergeFrom((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(other)).CmdOutput));
				goto IL_0154;
			__obf_state_350_2:
				((AwardNotify)(((ZoneActRunCmdResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneActRunCmdResp)(other)).AwardNotify));
				goto IL_004f;
			__obf_state_350_3:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_350_9;
				}
				goto IL_004f;
			__obf_state_350_8:
				((RetInfo)(((ZoneActRunCmdResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneActRunCmdResp)(other)).RetInfo));
				goto IL_0149;
			__obf_state_350_0:
				if (retInfo_ == null)
				{
					goto __obf_state_350_1;
				}
				goto IL_008a;
			__obf_state_350_4:
				((ZoneActRunCmdResp)(this)).CmdOutput = (ZoneActRunCmdOutput)(new ZoneActRunCmdOutput());
				goto IL_0057;
			__obf_state_350_5:
				((ZoneActRunCmdResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0082;
			__obf_state_350_12:
				if (other.cmdOutput_ != null)
				{
					goto __obf_state_350_7;
				}
				goto IL_0154;
			__obf_state_350_1:
				((ZoneActRunCmdResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_008a;
			__obf_state_350_9:
				if (awardNotify_ == null)
				{
					goto __obf_state_350_5;
				}
				goto IL_0082;
			__obf_state_350_14:
				((ZoneActRunCmdResp)(this)).CmdId = (((ZoneActRunCmdResp)(other)).CmdId);
				goto IL_0112;
			__obf_state_350_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0149:
				goto __obf_state_350_11;
			IL_0082:
				goto __obf_state_350_2;
			IL_0057:
				goto __obf_state_350_13;
			IL_008a:
				goto __obf_state_350_8;
			IL_0112:
				goto __obf_state_350_12;
			IL_004f:
				goto __obf_state_350_6;
			IL_0154:
				goto __obf_state_350_3;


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
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActRunCmdResp)(this)).CmdOutput));
						break;
					case 0:
						num = ((num2 != (uint)(26)) ? 4 : 9);
						continue;
					case 9:
						if (cmdOutput_ == null)
						{
							num = 10;
							continue;
						}
						goto IL_00ad;
					case 6:
						num = ((num2 == (uint)(10)) ? 7 : 15);
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActRunCmdResp)(this)).AwardNotify));
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActRunCmdResp)(this)).RetInfo));
						break;
					case 14:
						if (awardNotify_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_010d;
					case 7:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_01c0;
					case 10:
						((ZoneActRunCmdResp)(this)).CmdOutput = (ZoneActRunCmdOutput)(new ZoneActRunCmdOutput());
						goto IL_00ad;
					case 2:
						((ZoneActRunCmdResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01c0;
					case 15:
						if (num2 != (uint)16)
						{
							goto IL_0153;
						}
						num = 8;
						continue;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 6 : 0);
						continue;
					case 8:
						((ZoneActRunCmdResp)(this)).CmdId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)34)
						{
							num = 14;
							continue;
						}
						goto IL_0153;
					case 1:
						{
							((ZoneActRunCmdResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
							goto IL_010d;
						}
						IL_0153:
						num = 11;
						continue;
						IL_01c0:
						num = 5;
						continue;
						IL_00ad:
						num = 13;
						continue;
						IL_010d:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
