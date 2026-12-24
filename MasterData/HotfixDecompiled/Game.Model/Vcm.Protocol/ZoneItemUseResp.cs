namespace Vcm.Protocol
{
	public sealed class ZoneItemUseResp : IMessage<ZoneItemUseResp>, IMessage, IEquatable<ZoneItemUseResp>, IDeepCloneable<ZoneItemUseResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneItemUseResp> _parser = new MessageParser<ZoneItemUseResp>(() => new ZoneItemUseResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int PosFieldNumber = 2;

		private uint pos_;

		public const int UseCountFieldNumber = 3;

		private int useCount_;

		public const int AwardNotifyFieldNumber = 4;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemUseResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemUseResp.Descriptor;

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
		public uint Pos
		{
			get
			{
				return pos_;
			}
			set
			{
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UseCount
		{
			get
			{
				return useCount_;
			}
			set
			{
				useCount_ = value;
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
		public ZoneItemUseResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemUseResp(ZoneItemUseResp other)
		{
			int num = 3;
			ZoneItemUseResp zoneItemUseResp5 = default;
			ZoneItemUseResp zoneItemUseResp6 = default;
			object obj4 = default;
			ZoneItemUseResp zoneItemUseResp3 = default;
			ZoneItemUseResp zoneItemUseResp = default;
			object obj = default;
			while (true)
			{
				ZoneItemUseResp zoneItemUseResp4;
				object obj3;
				ZoneItemUseResp zoneItemUseResp2;
				object obj2;
				switch (num)
				{
				case 5:
					zoneItemUseResp4 = zoneItemUseResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00b5;
				case 2:
					zoneItemUseResp6.retInfo_ = (RetInfo)obj4;
					pos_ = other.pos_;
					useCount_ = other.useCount_;
					if (other.awardNotify_ == null)
					{
						zoneItemUseResp3 = this;
						num = 6;
					}
					else
					{
						zoneItemUseResp3 = this;
						num = 0;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneItemUseResp5 = this;
						num = 1;
					}
					else
					{
						zoneItemUseResp5 = this;
						num = 5;
					}
					break;
				case 1:
					zoneItemUseResp4 = zoneItemUseResp5;
					obj3 = null;
					goto IL_00b5;
				case 0:
					zoneItemUseResp2 = zoneItemUseResp3;
					obj2 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00dc;
				case 6:
					zoneItemUseResp2 = zoneItemUseResp3;
					obj2 = null;
					goto IL_00dc;
				case 4:
					{
						zoneItemUseResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00dc:
					obj = obj2;
					zoneItemUseResp = zoneItemUseResp2;
					num = 4;
					break;
					IL_00b5:
					obj4 = obj3;
					zoneItemUseResp6 = zoneItemUseResp4;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneItemUseResp Clone()
		{
			return new ZoneItemUseResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemUseResp)(this)).Equals((ZoneItemUseResp)(other as ZoneItemUseResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemUseResp other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneItemUseResp)(this)).UseCount != ((ZoneItemUseResp)(other)).UseCount) ? 10 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 11 : 7);
					break;
				case 4:
					num = ((!object.Equals(((ZoneItemUseResp)(this)).AwardNotify, ((ZoneItemUseResp)(other)).AwardNotify)) ? 9 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = (object.Equals(((ZoneItemUseResp)(this)).RetInfo, ((ZoneItemUseResp)(other)).RetInfo) ? 5 : 8);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 5:
					num = ((((ZoneItemUseResp)(this)).Pos == ((ZoneItemUseResp)(other)).Pos) ? 0 : 6);
					break;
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
				case 9:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00dc;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00e7;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneItemUseResp)(this)).UseCount.GetHashCode()));
					goto IL_015a;
				case 1:
					num2 ^= ((ZoneItemUseResp)(this)).AwardNotify.GetHashCode();
					goto IL_00dc;
				case 8:
					if (((ZoneItemUseResp)(this)).UseCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015a;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneItemUseResp)(this)).RetInfo.GetHashCode();
					goto IL_00e7;
				case 0:
					if (((ZoneItemUseResp)(this)).Pos != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0108;
				case 6:
					{
						num2 ^= ((ZoneItemUseResp)(this)).Pos.GetHashCode();
						goto IL_0108;
					}
					IL_00dc:
					num = 2;
					continue;
					IL_0108:
					num = 8;
					continue;
					IL_00e7:
					num = 0;
					continue;
					IL_015a:
					num = 9;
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
						goto __obf_state_945_default;
			__obf_state_945_default:
				if (retInfo_ != null)
				{
					goto __obf_state_945_3;
				}
				goto IL_013f;
			__obf_state_945_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_945_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneItemUseResp)(this)).UseCount));
				goto IL_004e;
			__obf_state_945_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneItemUseResp)(this)).AwardNotify));
				goto IL_006c;
			__obf_state_945_1:
				if (((ZoneItemUseResp)(this)).UseCount != 0)
				{
					goto __obf_state_945_5;
				}
				goto IL_004e;
			__obf_state_945_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneItemUseResp)(this)).RetInfo));
				goto IL_013f;
			__obf_state_945_4:
				if (_unknownFields != null)
				{
					goto __obf_state_945_7;
				}
				return;
			__obf_state_945_8:
				if (((ZoneItemUseResp)(this)).Pos != 0)
				{
					goto __obf_state_945_0;
				}
				goto IL_00eb;
			__obf_state_945_6:
				if (awardNotify_ != null)
				{
					goto __obf_state_945_2;
				}
				goto IL_006c;
			__obf_state_945_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneItemUseResp)(this)).Pos));
					goto IL_00eb;
				}
			IL_004e:
				goto __obf_state_945_6;
			IL_00eb:
				goto __obf_state_945_1;
			IL_013f:
				goto __obf_state_945_8;
			IL_006c:
				goto __obf_state_945_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_008a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((ZoneItemUseResp)(this)).Pos));
					goto IL_005c;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (awardNotify_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_00d2;
				case 7:
					if (((ZoneItemUseResp)(this)).UseCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00dd;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneItemUseResp)(this)).AwardNotify))))));
					goto IL_00d2;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneItemUseResp)(this)).UseCount));
					goto IL_00dd;
				case 8:
					if (((ZoneItemUseResp)(this)).Pos != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005c;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneItemUseResp)(this)).RetInfo))));
						goto IL_008a;
					}
					IL_005c:
					num = 7;
					continue;
					IL_00dd:
					num = 4;
					continue;
					IL_00d2:
					num = 1;
					continue;
					IL_008a:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemUseResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_946_default;
			__obf_state_946_6:
				((ZoneItemUseResp)(this)).UseCount = (((ZoneItemUseResp)(other)).UseCount);
				goto IL_00de;
			__obf_state_946_8:
				((RetInfo)(((ZoneItemUseResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneItemUseResp)(other)).RetInfo));
				goto IL_015c;
			__obf_state_946_2:
				if (((ZoneItemUseResp)(other)).UseCount != 0)
				{
					goto __obf_state_946_6;
				}
				goto IL_00de;
			__obf_state_946_3:
				((ZoneItemUseResp)(this)).Pos = (((ZoneItemUseResp)(other)).Pos);
				goto IL_0172;
			__obf_state_946_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_946_4;
				}
				goto IL_015c;
			__obf_state_946_7:
				if (awardNotify_ == null)
				{
					goto __obf_state_946_10;
				}
				goto IL_0187;
			__obf_state_946_9:
				((AwardNotify)(((ZoneItemUseResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneItemUseResp)(other)).AwardNotify));
				goto IL_012d;
			__obf_state_946_5:
				((ZoneItemUseResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00f5;
			__obf_state_946_10:
				((ZoneItemUseResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0187;
			__obf_state_946_11:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_946_7;
				}
				goto IL_012d;
			__obf_state_946_4:
				if (retInfo_ == null)
				{
					goto __obf_state_946_5;
				}
				goto IL_00f5;
			__obf_state_946_1:
				if (((ZoneItemUseResp)(other)).Pos != 0)
				{
					goto __obf_state_946_3;
				}
				goto IL_0172;
			__obf_state_946_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00de:
				goto __obf_state_946_11;
			IL_00f5:
				goto __obf_state_946_8;
			IL_012d:
				goto __obf_state_946_12;
			IL_015c:
				goto __obf_state_946_1;
			IL_0187:
				goto __obf_state_946_9;
			IL_0172:
				goto __obf_state_946_2;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)16) ? 7 : 9);
						continue;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_00d1;
						}
						num = 10;
						continue;
					case 4:
						if (num2 != (uint)34)
						{
							goto IL_00d1;
						}
						num = 13;
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneItemUseResp)(this)).AwardNotify));
						break;
					case 10:
						((ZoneItemUseResp)(this)).Pos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 2:
						((ZoneItemUseResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01db;
					case 9:
						num = ((num2 != (uint)(24)) ? 4 : 0);
						continue;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneItemUseResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_00bb;
					case 7:
						num = ((num2 != (uint)(10)) ? 1 : 5);
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_01db;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneItemUseResp)(this)).RetInfo));
						break;
					case 0:
						((ZoneItemUseResp)(this)).UseCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						{
							if (awardNotify_ == null)
							{
								num = 3;
								continue;
							}
							goto IL_00bb;
						}
						IL_00d1:
						num = 12;
						continue;
						IL_00bb:
						num = 11;
						continue;
						IL_01db:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
