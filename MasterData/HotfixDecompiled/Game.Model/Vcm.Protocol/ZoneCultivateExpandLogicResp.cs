namespace Vcm.Protocol
{
	public sealed class ZoneCultivateExpandLogicResp : IMessage<ZoneCultivateExpandLogicResp>, IMessage, IEquatable<ZoneCultivateExpandLogicResp>, IDeepCloneable<ZoneCultivateExpandLogicResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateExpandLogicResp> _parser = new MessageParser<ZoneCultivateExpandLogicResp>(() => new ZoneCultivateExpandLogicResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int LogicInfoMsgFieldNumber = 2;

		private ZoneCultivatePlotStoryInfoMsg logicInfoMsg_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		public const int OtherChangeLogicFieldNumber = 4;

		private ZoneCultivateChangeLogicMsg otherChangeLogic_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateExpandLogicResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[108];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateExpandLogicResp.Descriptor;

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
		public ZoneCultivatePlotStoryInfoMsg LogicInfoMsg
		{
			get
			{
				return logicInfoMsg_;
			}
			set
			{
				logicInfoMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg OtherChangeLogic
		{
			get
			{
				return otherChangeLogic_;
			}
			set
			{
				otherChangeLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicResp(ZoneCultivateExpandLogicResp other)
		{
			int num = 0;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp9 = default;
			object obj6 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp10 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp7 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp5 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp3 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp8 = default;
			object obj5 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp2 = default;
			object obj2 = default;
			ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp4;
				object obj3;
				ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp12;
				object obj8;
				ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp6;
				object obj4;
				ZoneCultivateExpandLogicResp zoneCultivateExpandLogicResp11;
				object obj7;
				switch (num)
				{
				case 6:
					zoneCultivateExpandLogicResp9.retInfo_ = (RetInfo)obj6;
					if (other.logicInfoMsg_ == null)
					{
						zoneCultivateExpandLogicResp10 = this;
						num = 5;
					}
					else
					{
						zoneCultivateExpandLogicResp10 = this;
						num = 7;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateExpandLogicResp7 = this;
						num = 1;
					}
					else
					{
						zoneCultivateExpandLogicResp7 = this;
						num = 8;
					}
					break;
				case 12:
					zoneCultivateExpandLogicResp4 = zoneCultivateExpandLogicResp5;
					obj3 = null;
					goto IL_01b2;
				case 4:
					zoneCultivateExpandLogicResp12 = zoneCultivateExpandLogicResp3;
					obj8 = null;
					goto IL_0189;
				case 1:
					zoneCultivateExpandLogicResp6 = zoneCultivateExpandLogicResp7;
					obj4 = null;
					goto IL_0139;
				case 11:
					zoneCultivateExpandLogicResp12 = zoneCultivateExpandLogicResp3;
					obj8 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0189;
				case 7:
					zoneCultivateExpandLogicResp11 = zoneCultivateExpandLogicResp10;
					obj7 = ((ZoneCultivatePlotStoryInfoMsg)(other.logicInfoMsg_)).Clone();
					goto IL_0160;
				case 5:
					zoneCultivateExpandLogicResp11 = zoneCultivateExpandLogicResp10;
					obj7 = null;
					goto IL_0160;
				case 10:
					zoneCultivateExpandLogicResp8.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj5;
					if (other.otherChangeLogic_ == null)
					{
						zoneCultivateExpandLogicResp5 = this;
						num = 12;
					}
					else
					{
						zoneCultivateExpandLogicResp5 = this;
						num = 9;
					}
					break;
				case 8:
					zoneCultivateExpandLogicResp6 = zoneCultivateExpandLogicResp7;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0139;
				case 9:
					zoneCultivateExpandLogicResp4 = zoneCultivateExpandLogicResp5;
					obj3 = ((ZoneCultivateChangeLogicMsg)(other.otherChangeLogic_)).Clone();
					goto IL_01b2;
				case 2:
					zoneCultivateExpandLogicResp2.logicInfoMsg_ = (ZoneCultivatePlotStoryInfoMsg)obj2;
					if (other.videoKeyInfo_ == null)
					{
						zoneCultivateExpandLogicResp3 = this;
						num = 4;
					}
					else
					{
						zoneCultivateExpandLogicResp3 = this;
						num = 11;
					}
					break;
				case 3:
					{
						zoneCultivateExpandLogicResp.otherChangeLogic_ = (ZoneCultivateChangeLogicMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01b2:
					obj = obj3;
					zoneCultivateExpandLogicResp = zoneCultivateExpandLogicResp4;
					num = 3;
					break;
					IL_0160:
					obj2 = obj7;
					zoneCultivateExpandLogicResp2 = zoneCultivateExpandLogicResp11;
					num = 2;
					break;
					IL_0139:
					obj6 = obj4;
					zoneCultivateExpandLogicResp9 = zoneCultivateExpandLogicResp6;
					num = 6;
					break;
					IL_0189:
					obj5 = obj8;
					zoneCultivateExpandLogicResp8 = zoneCultivateExpandLogicResp12;
					num = 10;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicResp Clone()
		{
			return new ZoneCultivateExpandLogicResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateExpandLogicResp)(this)).Equals((ZoneCultivateExpandLogicResp)(other as ZoneCultivateExpandLogicResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateExpandLogicResp other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic, ((ZoneCultivateExpandLogicResp)(other)).OtherChangeLogic) ? 9 : 11);
					break;
				case 5:
					num = ((other != this) ? 0 : 10);
					break;
				case 1:
					num = ((!object.Equals(((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg, ((ZoneCultivateExpandLogicResp)(other)).LogicInfoMsg)) ? 8 : 7);
					break;
				case 7:
					num = (object.Equals(((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo, ((ZoneCultivateExpandLogicResp)(other)).VideoKeyInfo) ? 6 : 4);
					break;
				case 10:
					return (byte)(1) != 0;
				case 0:
					num = (object.Equals(((ZoneCultivateExpandLogicResp)(this)).RetInfo, ((ZoneCultivateExpandLogicResp)(other)).RetInfo) ? 1 : 2);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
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
				case 3:
					num2 ^= ((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_0114;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg.GetHashCode()));
					goto IL_00f1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_003e;
				case 4:
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0114;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateExpandLogicResp)(this)).RetInfo.GetHashCode()));
					goto IL_003e;
				case 1:
					if (otherChangeLogic_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				case 5:
					if (logicInfoMsg_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_00f1;
				case 7:
					num2 ^= ((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic.GetHashCode();
					goto IL_0036;
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_003e:
					num = 5;
					continue;
					IL_00f1:
					num = 4;
					continue;
					IL_0036:
					num = 8;
					continue;
					IL_0114:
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
						goto __obf_state_770_default;
			__obf_state_770_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).RetInfo));
				goto IL_00ec;
			__obf_state_770_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo));
				goto IL_0118;
			__obf_state_770_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg));
				goto IL_0182;
			__obf_state_770_4:
				if (otherChangeLogic_ != null)
				{
					goto __obf_state_770_7;
				}
				goto IL_0130;
			__obf_state_770_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_770_default:
				if (retInfo_ != null)
				{
					goto __obf_state_770_1;
				}
				goto IL_00ec;
			__obf_state_770_8:
				if (logicInfoMsg_ != null)
				{
					goto __obf_state_770_2;
				}
				goto IL_0182;
			__obf_state_770_6:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_770_0;
				}
				goto IL_0118;
			__obf_state_770_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic));
				goto IL_0130;
			__obf_state_770_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_770_9;
					}
					return;
				}
			IL_0182:
				goto __obf_state_770_6;
			IL_0118:
				goto __obf_state_770_4;
			IL_00ec:
				goto __obf_state_770_8;
			IL_0130:
				goto __obf_state_770_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0108;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg));
					goto IL_004e;
				case 8:
					if (logicInfoMsg_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_004e;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo))));
					goto IL_0036;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic));
					goto IL_0184;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateExpandLogicResp)(this)).RetInfo));
					goto IL_0108;
				case 6:
					if (videoKeyInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 1:
					{
						if (otherChangeLogic_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0184;
					}
					IL_004e:
					num = 6;
					continue;
					IL_0184:
					num = 3;
					continue;
					IL_0036:
					num = 1;
					continue;
					IL_0108:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateExpandLogicResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_771_default;
			__obf_state_771_16:
				if (other.logicInfoMsg_ != null)
				{
					goto __obf_state_771_8;
				}
				goto IL_005a;
			__obf_state_771_6:
				((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
				goto IL_01c3;
			__obf_state_771_0:
				((VideoSecretKeyInfoMsg)(((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneCultivateExpandLogicResp)(other)).VideoKeyInfo));
				goto IL_0170;
			__obf_state_771_12:
				((ZoneCultivateExpandLogicResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0138;
			__obf_state_771_2:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_771_15;
				}
				goto IL_015b;
			__obf_state_771_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_771_5;
				}
				goto IL_01f1;
			__obf_state_771_9:
				((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
				goto IL_01ad;
			__obf_state_771_10:
				((ZoneCultivateChangeLogicMsg)(((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic)).MergeFrom((ZoneCultivateChangeLogicMsg)(((ZoneCultivateExpandLogicResp)(other)).OtherChangeLogic));
				goto IL_00ce;
			__obf_state_771_1:
				if (other.otherChangeLogic_ != null)
				{
					goto __obf_state_771_11;
				}
				goto IL_00ce;
			__obf_state_771_8:
				if (logicInfoMsg_ == null)
				{
					goto __obf_state_771_9;
				}
				goto IL_01ad;
			__obf_state_771_11:
				if (otherChangeLogic_ == null)
				{
					goto __obf_state_771_6;
				}
				goto IL_01c3;
			__obf_state_771_13:
				((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg)).MergeFrom((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivateExpandLogicResp)(other)).LogicInfoMsg));
				goto IL_005a;
			__obf_state_771_5:
				if (retInfo_ == null)
				{
					goto __obf_state_771_12;
				}
				goto IL_0138;
			__obf_state_771_4:
				((RetInfo)(((ZoneCultivateExpandLogicResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateExpandLogicResp)(other)).RetInfo));
				goto IL_01f1;
			__obf_state_771_14:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_771_2;
				}
				goto IL_0170;
			__obf_state_771_15:
				((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_015b;
			__obf_state_771_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0138:
				goto __obf_state_771_4;
			IL_0170:
				goto __obf_state_771_1;
			IL_01c3:
				goto __obf_state_771_10;
			IL_00ce:
				goto __obf_state_771_7;
			IL_01ad:
				goto __obf_state_771_13;
			IL_01f1:
				goto __obf_state_771_16;
			IL_005a:
				goto __obf_state_771_14;
			IL_015b:
				goto __obf_state_771_0;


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
					case 7:
						num = ((num2 != (uint)(10)) ? 13 : 5);
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0284;
					case 14:
						if (num2 != (uint)34)
						{
							goto IL_029a;
						}
						num = 16;
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic));
						break;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).RetInfo));
						break;
					case 16:
						if (otherChangeLogic_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00b8;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((ZoneCultivateExpandLogicResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0284;
					case 18:
						((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
						goto IL_0092;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (logicInfoMsg_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_0092;
					case 13:
						if (num2 == (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_029a;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).LogicInfoMsg));
						break;
					case 17:
						((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_01eb;
					case 3:
						if (videoKeyInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_01eb;
					default:
						num = ((num2 <= (uint)18) ? 7 : 6);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateExpandLogicResp)(this)).VideoKeyInfo));
						break;
					case 9:
						((ZoneCultivateExpandLogicResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
						goto IL_00b8;
					case 6:
						{
							num = ((num2 == (uint)(26)) ? 3 : 14);
							continue;
						}
						IL_00b8:
						num = 15;
						continue;
						IL_01eb:
						num = 8;
						continue;
						IL_029a:
						num = 10;
						continue;
						IL_0284:
						num = 4;
						continue;
						IL_0092:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
