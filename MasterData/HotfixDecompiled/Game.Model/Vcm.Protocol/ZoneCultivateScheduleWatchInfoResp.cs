namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScheduleWatchInfoResp : IMessage<ZoneCultivateScheduleWatchInfoResp>, IMessage, IEquatable<ZoneCultivateScheduleWatchInfoResp>, IDeepCloneable<ZoneCultivateScheduleWatchInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScheduleWatchInfoResp> _parser = new MessageParser<ZoneCultivateScheduleWatchInfoResp>(() => new ZoneCultivateScheduleWatchInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ResultInfoFieldNumber = 2;

		private ZoneCultivateScheduleWatchInfo resultInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScheduleWatchInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[62];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScheduleWatchInfoResp.Descriptor;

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
		public ZoneCultivateScheduleWatchInfo ResultInfo
		{
			get
			{
				return resultInfo_;
			}
			set
			{
				resultInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfoResp(ZoneCultivateScheduleWatchInfoResp other)
		{
			int num = 5;
			ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp2 = default;
			ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp4 = default;
			ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp6 = default;
			object obj4 = default;
			ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp5;
				object obj3;
				ZoneCultivateScheduleWatchInfoResp zoneCultivateScheduleWatchInfoResp3;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateScheduleWatchInfoResp5 = zoneCultivateScheduleWatchInfoResp2;
					obj3 = null;
					goto IL_00a6;
				case 0:
					zoneCultivateScheduleWatchInfoResp3 = zoneCultivateScheduleWatchInfoResp4;
					obj2 = ((ZoneCultivateScheduleWatchInfo)(other.resultInfo_)).Clone();
					goto IL_00cd;
				case 6:
					zoneCultivateScheduleWatchInfoResp3 = zoneCultivateScheduleWatchInfoResp4;
					obj2 = null;
					goto IL_00cd;
				case 2:
					zoneCultivateScheduleWatchInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.resultInfo_ == null)
					{
						zoneCultivateScheduleWatchInfoResp4 = this;
						num = 6;
					}
					else
					{
						zoneCultivateScheduleWatchInfoResp4 = this;
						num = 0;
					}
					break;
				case 3:
					zoneCultivateScheduleWatchInfoResp5 = zoneCultivateScheduleWatchInfoResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a6;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateScheduleWatchInfoResp2 = this;
						num = 1;
					}
					else
					{
						zoneCultivateScheduleWatchInfoResp2 = this;
						num = 3;
					}
					break;
				case 4:
					{
						zoneCultivateScheduleWatchInfoResp.resultInfo_ = (ZoneCultivateScheduleWatchInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00cd:
					obj = obj2;
					zoneCultivateScheduleWatchInfoResp = zoneCultivateScheduleWatchInfoResp3;
					num = 4;
					break;
					IL_00a6:
					obj4 = obj3;
					zoneCultivateScheduleWatchInfoResp6 = zoneCultivateScheduleWatchInfoResp5;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleWatchInfoResp Clone()
		{
			return new ZoneCultivateScheduleWatchInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScheduleWatchInfoResp)(this)).Equals((ZoneCultivateScheduleWatchInfoResp)(other as ZoneCultivateScheduleWatchInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScheduleWatchInfoResp other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo, ((ZoneCultivateScheduleWatchInfoResp)(other)).RetInfo) ? 0 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 6 : 1);
					break;
				case 0:
					num = ((!object.Equals(((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo, ((ZoneCultivateScheduleWatchInfoResp)(other)).ResultInfo)) ? 2 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					if (resultInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0065;
				case 3:
					num2 ^= ((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo.GetHashCode();
					goto IL_0065;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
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
					goto IL_0055;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo.GetHashCode()));
						goto IL_0055;
					}
					IL_0055:
					num = 1;
					continue;
					IL_0065:
					num = 5;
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
						goto __obf_state_708_default;
			__obf_state_708_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo));
				goto IL_00ba;
			__obf_state_708_1:
				if (_unknownFields != null)
				{
					goto __obf_state_708_2;
				}
				return;
			__obf_state_708_0:
				if (resultInfo_ != null)
				{
					goto __obf_state_708_3;
				}
				goto IL_00ba;
			__obf_state_708_default:
				if (retInfo_ != null)
				{
					goto __obf_state_708_4;
				}
				goto IL_00d8;
			__obf_state_708_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo));
				goto IL_00d8;
			__obf_state_708_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00ba:
				goto __obf_state_708_1;
			IL_00d8:
				goto __obf_state_708_0;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo));
					goto IL_004c;
				case 5:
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
					goto IL_004c;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo));
					goto IL_00e5;
				case 2:
					if (resultInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e5;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_004c:
					num = 2;
					continue;
					IL_00e5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScheduleWatchInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_709_default;
			__obf_state_709_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_709_1;
				}
				goto IL_0064;
			__obf_state_709_8:
				((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo = (ZoneCultivateScheduleWatchInfo)(new ZoneCultivateScheduleWatchInfo());
				goto IL_00b8;
			__obf_state_709_0:
				if (resultInfo_ == null)
				{
					goto __obf_state_709_8;
				}
				goto IL_00b8;
			__obf_state_709_1:
				if (retInfo_ == null)
				{
					goto __obf_state_709_7;
				}
				goto IL_0054;
			__obf_state_709_4:
				if (other.resultInfo_ != null)
				{
					goto __obf_state_709_0;
				}
				goto IL_00a2;
			__obf_state_709_2:
				((ZoneCultivateScheduleWatchInfo)(((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo)).MergeFrom((ZoneCultivateScheduleWatchInfo)(((ZoneCultivateScheduleWatchInfoResp)(other)).ResultInfo));
				goto IL_00a2;
			__obf_state_709_3:
				((RetInfo)(((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateScheduleWatchInfoResp)(other)).RetInfo));
				goto IL_0064;
			__obf_state_709_7:
				((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0054;
			__obf_state_709_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b8:
				goto __obf_state_709_2;
			IL_00a2:
				goto __obf_state_709_5;
			IL_0054:
				goto __obf_state_709_3;
			IL_0064:
				goto __obf_state_709_4;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_009a;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo));
						break;
					case 4:
						num = ((num2 == (uint)18) ? 7 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 6:
						((ZoneCultivateScheduleWatchInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_009a;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 9);
						continue;
					case 7:
						if (resultInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00c2;
					case 2:
						((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo = (ZoneCultivateScheduleWatchInfo)(new ZoneCultivateScheduleWatchInfo());
						goto IL_00c2;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScheduleWatchInfoResp)(this)).ResultInfo));
							break;
						}
						IL_00c2:
						num = 3;
						continue;
						IL_009a:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
