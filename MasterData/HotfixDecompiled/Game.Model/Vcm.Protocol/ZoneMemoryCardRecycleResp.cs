namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRecycleResp : IMessage<ZoneMemoryCardRecycleResp>, IMessage, IEquatable<ZoneMemoryCardRecycleResp>, IDeepCloneable<ZoneMemoryCardRecycleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRecycleResp> _parser = new MessageParser<ZoneMemoryCardRecycleResp>(() => new ZoneMemoryCardRecycleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRecycleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRecycleResp.Descriptor;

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
		public ZoneMemoryCardRecycleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRecycleResp(ZoneMemoryCardRecycleResp other)
		{
			int num = 5;
			ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp3 = default;
			ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp6 = default;
			ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp4 = default;
			object obj3 = default;
			ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp5;
				object obj4;
				ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneMemoryCardRecycleResp3 = this;
						num = 2;
					}
					else
					{
						zoneMemoryCardRecycleResp3 = this;
						num = 3;
					}
					break;
				case 6:
					zoneMemoryCardRecycleResp5 = zoneMemoryCardRecycleResp6;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00c4;
				case 1:
					zoneMemoryCardRecycleResp4.retInfo_ = (RetInfo)obj3;
					if (other.awardNotify_ == null)
					{
						zoneMemoryCardRecycleResp6 = this;
						num = 0;
					}
					else
					{
						zoneMemoryCardRecycleResp6 = this;
						num = 6;
					}
					break;
				case 0:
					zoneMemoryCardRecycleResp5 = zoneMemoryCardRecycleResp6;
					obj4 = null;
					goto IL_00c4;
				case 3:
					zoneMemoryCardRecycleResp2 = zoneMemoryCardRecycleResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 2:
					zoneMemoryCardRecycleResp2 = zoneMemoryCardRecycleResp3;
					obj2 = null;
					goto IL_009d;
				case 4:
					{
						zoneMemoryCardRecycleResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj2;
					zoneMemoryCardRecycleResp4 = zoneMemoryCardRecycleResp2;
					num = 1;
					break;
					IL_00c4:
					obj = obj4;
					zoneMemoryCardRecycleResp = zoneMemoryCardRecycleResp5;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRecycleResp Clone()
		{
			return new ZoneMemoryCardRecycleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRecycleResp)(this)).Equals((ZoneMemoryCardRecycleResp)(other as ZoneMemoryCardRecycleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRecycleResp other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (object.Equals(((ZoneMemoryCardRecycleResp)(this)).AwardNotify, ((ZoneMemoryCardRecycleResp)(other)).AwardNotify) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 6 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneMemoryCardRecycleResp)(this)).RetInfo, ((ZoneMemoryCardRecycleResp)(other)).RetInfo) ? 0 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00b2;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardRecycleResp)(this)).AwardNotify.GetHashCode()));
					goto IL_00b2;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004a;
				case 5:
					{
						num2 ^= ((ZoneMemoryCardRecycleResp)(this)).RetInfo.GetHashCode();
						goto IL_004a;
					}
					IL_004a:
					num = 3;
					continue;
					IL_00b2:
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
						goto __obf_state_988_default;
			__obf_state_988_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardRecycleResp)(this)).RetInfo));
				goto IL_0076;
			__obf_state_988_default:
				if (retInfo_ != null)
				{
					goto __obf_state_988_5;
				}
				goto IL_0076;
			__obf_state_988_3:
				if (_unknownFields != null)
				{
					goto __obf_state_988_0;
				}
				return;
			__obf_state_988_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardRecycleResp)(this)).AwardNotify));
				goto IL_00c5;
			__obf_state_988_4:
				if (awardNotify_ != null)
				{
					goto __obf_state_988_1;
				}
				goto IL_00c5;
			__obf_state_988_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0076:
				goto __obf_state_988_4;
			IL_00c5:
				goto __obf_state_988_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardRecycleResp)(this)).RetInfo))));
					goto IL_0071;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 3:
					if (awardNotify_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardRecycleResp)(this)).AwardNotify));
						goto IL_0079;
					}
					IL_0079:
					num = 1;
					continue;
					IL_0071:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRecycleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_989_default;
			__obf_state_989_3:
				((RetInfo)(((ZoneMemoryCardRecycleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardRecycleResp)(other)).RetInfo));
				goto IL_006e;
			__obf_state_989_7:
				((ZoneMemoryCardRecycleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00d1;
			__obf_state_989_4:
				if (retInfo_ == null)
				{
					goto __obf_state_989_7;
				}
				goto IL_00d1;
			__obf_state_989_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_989_4;
				}
				goto IL_006e;
			__obf_state_989_1:
				if (awardNotify_ == null)
				{
					goto __obf_state_989_5;
				}
				goto IL_011c;
			__obf_state_989_6:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_989_1;
				}
				goto IL_00fe;
			__obf_state_989_0:
				((AwardNotify)(((ZoneMemoryCardRecycleResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneMemoryCardRecycleResp)(other)).AwardNotify));
				goto IL_00fe;
			__obf_state_989_5:
				((ZoneMemoryCardRecycleResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_011c;
			__obf_state_989_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fe:
				goto __obf_state_989_2;
			IL_00d1:
				goto __obf_state_989_3;
			IL_011c:
				goto __obf_state_989_0;
			IL_006e:
				goto __obf_state_989_6;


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
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardRecycleResp)(this)).AwardNotify));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardRecycleResp)(this)).RetInfo));
						break;
					case 3:
						if (awardNotify_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0125;
					case 7:
						num = ((num2 != (uint)18) ? 4 : 3);
						continue;
					case 5:
						((ZoneMemoryCardRecycleResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0125;
					default:
						num = ((num2 != (uint)(10)) ? 7 : 6);
						continue;
					case 6:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0141;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneMemoryCardRecycleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0141;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 9;
								continue;
							}
							return;
						}
						IL_0125:
						num = 8;
						continue;
						IL_0141:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
