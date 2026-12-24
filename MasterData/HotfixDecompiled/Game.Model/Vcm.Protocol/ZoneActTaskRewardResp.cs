namespace Vcm.Protocol
{
	public sealed class ZoneActTaskRewardResp : IMessage<ZoneActTaskRewardResp>, IMessage, IEquatable<ZoneActTaskRewardResp>, IDeepCloneable<ZoneActTaskRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneActTaskRewardResp> _parser = new MessageParser<ZoneActTaskRewardResp>(() => new ZoneActTaskRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActTaskRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActTaskRewardResp.Descriptor;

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
		public ZoneActTaskRewardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActTaskRewardResp(ZoneActTaskRewardResp other)
		{
			int num = 1;
			ZoneActTaskRewardResp zoneActTaskRewardResp5 = default;
			ZoneActTaskRewardResp zoneActTaskRewardResp6 = default;
			object obj4 = default;
			ZoneActTaskRewardResp zoneActTaskRewardResp3 = default;
			ZoneActTaskRewardResp zoneActTaskRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneActTaskRewardResp zoneActTaskRewardResp4;
				object obj3;
				ZoneActTaskRewardResp zoneActTaskRewardResp2;
				object obj2;
				switch (num)
				{
				case 6:
					zoneActTaskRewardResp4 = zoneActTaskRewardResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 5:
					zoneActTaskRewardResp6.retInfo_ = (RetInfo)obj4;
					if (other.awardNotify_ == null)
					{
						zoneActTaskRewardResp3 = this;
						num = 3;
					}
					else
					{
						zoneActTaskRewardResp3 = this;
						num = 0;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneActTaskRewardResp5 = this;
						num = 4;
					}
					else
					{
						zoneActTaskRewardResp5 = this;
						num = 6;
					}
					break;
				case 0:
					zoneActTaskRewardResp2 = zoneActTaskRewardResp3;
					obj2 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00c4;
				case 4:
					zoneActTaskRewardResp4 = zoneActTaskRewardResp5;
					obj3 = null;
					goto IL_009d;
				case 3:
					zoneActTaskRewardResp2 = zoneActTaskRewardResp3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					{
						zoneActTaskRewardResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneActTaskRewardResp = zoneActTaskRewardResp2;
					num = 2;
					break;
					IL_009d:
					obj4 = obj3;
					zoneActTaskRewardResp6 = zoneActTaskRewardResp4;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActTaskRewardResp Clone()
		{
			return new ZoneActTaskRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActTaskRewardResp)(this)).Equals((ZoneActTaskRewardResp)(other as ZoneActTaskRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActTaskRewardResp other)
		{
			int num = ((other == null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (object.Equals(((ZoneActTaskRewardResp)(this)).AwardNotify, ((ZoneActTaskRewardResp)(other)).AwardNotify) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 1:
					num = ((!object.Equals(((ZoneActTaskRewardResp)(this)).RetInfo, ((ZoneActTaskRewardResp)(other)).RetInfo)) ? 0 : 5);
					break;
				case 4:
					num = ((other == this) ? 6 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0086;
				case 4:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0076;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneActTaskRewardResp)(this)).AwardNotify.GetHashCode()));
					goto IL_0076;
				case 5:
					{
						num2 ^= ((ZoneActTaskRewardResp)(this)).RetInfo.GetHashCode();
						goto IL_0086;
					}
					IL_0076:
					num = 3;
					continue;
					IL_0086:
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
						goto __obf_state_345_default;
			__obf_state_345_3:
				if (awardNotify_ != null)
				{
					goto __obf_state_345_5;
				}
				goto IL_0040;
			__obf_state_345_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActTaskRewardResp)(this)).RetInfo));
				goto IL_0038;
			__obf_state_345_0:
				if (_unknownFields != null)
				{
					goto __obf_state_345_1;
				}
				return;
			__obf_state_345_default:
				if (retInfo_ != null)
				{
					goto __obf_state_345_4;
				}
				goto IL_0038;
			__obf_state_345_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActTaskRewardResp)(this)).AwardNotify));
				goto IL_0040;
			__obf_state_345_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0040:
				goto __obf_state_345_0;
			IL_0038:
				goto __obf_state_345_3;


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
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_003e;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActTaskRewardResp)(this)).RetInfo));
					goto IL_002e;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActTaskRewardResp)(this)).AwardNotify));
						goto IL_003e;
					}
					IL_003e:
					num = 0;
					continue;
					IL_002e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActTaskRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_346_default;
			__obf_state_346_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_346_7;
				}
				goto IL_0041;
			__obf_state_346_7:
				if (retInfo_ == null)
				{
					goto __obf_state_346_1;
				}
				goto IL_00ce;
			__obf_state_346_4:
				((ZoneActTaskRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_00ac;
			__obf_state_346_8:
				((AwardNotify)(((ZoneActTaskRewardResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneActTaskRewardResp)(other)).AwardNotify));
				goto IL_010a;
			__obf_state_346_6:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_346_0;
				}
				goto IL_010a;
			__obf_state_346_1:
				((ZoneActTaskRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00ce;
			__obf_state_346_2:
				((RetInfo)(((ZoneActTaskRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneActTaskRewardResp)(other)).RetInfo));
				goto IL_0041;
			__obf_state_346_0:
				if (awardNotify_ == null)
				{
					goto __obf_state_346_4;
				}
				goto IL_00ac;
			__obf_state_346_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ce:
				goto __obf_state_346_2;
			IL_010a:
				goto __obf_state_346_5;
			IL_00ac:
				goto __obf_state_346_8;
			IL_0041:
				goto __obf_state_346_6;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)(10)) ? 0 : 5);
						continue;
					case 0:
						num = ((num2 == (uint)18) ? 8 : 1);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActTaskRewardResp)(this)).AwardNotify));
						break;
					case 8:
						if (awardNotify_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0045;
					case 3:
						((ZoneActTaskRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0045;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActTaskRewardResp)(this)).RetInfo));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 2:
						((ZoneActTaskRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0038;
					case 5:
						{
							if (retInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_0038;
						}
						IL_0038:
						num = 7;
						continue;
						IL_0045:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
