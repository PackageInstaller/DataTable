namespace Vcm.Protocol
{
	public sealed class ZoneArenaSettleResp : IMessage<ZoneArenaSettleResp>, IMessage, IEquatable<ZoneArenaSettleResp>, IDeepCloneable<ZoneArenaSettleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaSettleResp> _parser = new MessageParser<ZoneArenaSettleResp>(() => new ZoneArenaSettleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSettleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSettleResp.Descriptor;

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
		public ZoneArenaSettleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSettleResp(ZoneArenaSettleResp other)
		{
			int num = 5;
			ZoneArenaSettleResp zoneArenaSettleResp3 = default;
			ZoneArenaSettleResp zoneArenaSettleResp5 = default;
			ZoneArenaSettleResp zoneArenaSettleResp2 = default;
			object obj2 = default;
			ZoneArenaSettleResp zoneArenaSettleResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaSettleResp zoneArenaSettleResp6;
				object obj4;
				ZoneArenaSettleResp zoneArenaSettleResp4;
				object obj3;
				switch (num)
				{
				case 6:
					zoneArenaSettleResp6 = zoneArenaSettleResp3;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00c7;
				case 1:
					zoneArenaSettleResp4 = zoneArenaSettleResp5;
					obj3 = null;
					goto IL_00a0;
				case 3:
					zoneArenaSettleResp6 = zoneArenaSettleResp3;
					obj4 = null;
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaSettleResp5 = this;
						num = 1;
					}
					else
					{
						zoneArenaSettleResp5 = this;
						num = 4;
					}
					break;
				case 4:
					zoneArenaSettleResp4 = zoneArenaSettleResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 0:
					zoneArenaSettleResp2.retInfo_ = (RetInfo)obj2;
					if (other.awardNotify_ == null)
					{
						zoneArenaSettleResp3 = this;
						num = 3;
					}
					else
					{
						zoneArenaSettleResp3 = this;
						num = 6;
					}
					break;
				case 2:
					{
						zoneArenaSettleResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj2 = obj3;
					zoneArenaSettleResp2 = zoneArenaSettleResp4;
					num = 0;
					break;
					IL_00c7:
					obj = obj4;
					zoneArenaSettleResp = zoneArenaSettleResp6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSettleResp Clone()
		{
			return new ZoneArenaSettleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSettleResp)(this)).Equals((ZoneArenaSettleResp)(other as ZoneArenaSettleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSettleResp other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((other != this) ? 1 : 0);
					break;
				case 6:
					num = (object.Equals(((ZoneArenaSettleResp)(this)).AwardNotify, ((ZoneArenaSettleResp)(other)).AwardNotify) ? 4 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((ZoneArenaSettleResp)(this)).RetInfo, ((ZoneArenaSettleResp)(other)).RetInfo) ? 6 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_008d;
				case 5:
					num2 ^= ((ZoneArenaSettleResp)(this)).AwardNotify.GetHashCode();
					goto IL_0072;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneArenaSettleResp)(this)).RetInfo.GetHashCode();
					goto IL_008d;
				case 2:
					{
						if (awardNotify_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0072;
					}
					IL_008d:
					num = 2;
					continue;
					IL_0072:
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
						goto __obf_state_435_default;
			__obf_state_435_0:
				if (_unknownFields != null)
				{
					goto __obf_state_435_2;
				}
				return;
			__obf_state_435_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSettleResp)(this)).RetInfo));
				goto IL_008b;
			__obf_state_435_default:
				if (retInfo_ != null)
				{
					goto __obf_state_435_5;
				}
				goto IL_008b;
			__obf_state_435_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSettleResp)(this)).AwardNotify));
				goto IL_0079;
			__obf_state_435_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_435_4:
				{
					if (awardNotify_ != null)
					{
						goto __obf_state_435_1;
					}
					goto IL_0079;
				}
			IL_008b:
				goto __obf_state_435_4;
			IL_0079:
				goto __obf_state_435_0;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSettleResp)(this)).AwardNotify))));
					goto IL_005f;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSettleResp)(this)).RetInfo))));
					goto IL_0067;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 1:
					{
						if (awardNotify_ != null)
						{
							num = 4;
							continue;
						}
						goto IL_005f;
					}
					IL_0067:
					num = 1;
					continue;
					IL_005f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSettleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_436_default;
			__obf_state_436_2:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_436_4;
				}
				goto IL_0055;
			__obf_state_436_4:
				if (awardNotify_ == null)
				{
					goto __obf_state_436_6;
				}
				goto IL_004d;
			__obf_state_436_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_436_8;
				}
				goto IL_00ab;
			__obf_state_436_8:
				if (retInfo_ == null)
				{
					goto __obf_state_436_7;
				}
				goto IL_0125;
			__obf_state_436_5:
				((AwardNotify)(((ZoneArenaSettleResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneArenaSettleResp)(other)).AwardNotify));
				goto IL_0055;
			__obf_state_436_3:
				((RetInfo)(((ZoneArenaSettleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaSettleResp)(other)).RetInfo));
				goto IL_00ab;
			__obf_state_436_7:
				((ZoneArenaSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0125;
			__obf_state_436_6:
				((ZoneArenaSettleResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_004d;
			__obf_state_436_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004d:
				goto __obf_state_436_5;
			IL_0125:
				goto __obf_state_436_3;
			IL_00ab:
				goto __obf_state_436_2;
			IL_0055:
				goto __obf_state_436_1;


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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 7);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((ZoneArenaSettleResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_005c;
					case 8:
						if (awardNotify_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_005c;
					case 5:
						num = ((num2 != (uint)18) ? 4 : 8);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSettleResp)(this)).RetInfo));
						break;
					case 6:
						((ZoneArenaSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_008d;
					case 7:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_008d;
					case 9:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSettleResp)(this)).AwardNotify));
							break;
						}
						IL_005c:
						num = 9;
						continue;
						IL_008d:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
