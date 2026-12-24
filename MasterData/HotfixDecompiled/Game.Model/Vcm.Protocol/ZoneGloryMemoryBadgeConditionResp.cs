namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBadgeConditionResp : IMessage<ZoneGloryMemoryBadgeConditionResp>, IMessage, IEquatable<ZoneGloryMemoryBadgeConditionResp>, IDeepCloneable<ZoneGloryMemoryBadgeConditionResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBadgeConditionResp> _parser = new MessageParser<ZoneGloryMemoryBadgeConditionResp>(() => new ZoneGloryMemoryBadgeConditionResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int BadgeIdFieldNumber = 2;

		private int badgeId_;

		public const int ConditionListFieldNumber = 11;

		private static readonly FieldCodec<ZoneTaskDataItemMsg> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneTaskDataItemMsg>)(ZoneTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneTaskDataItemMsg> conditionList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBadgeConditionResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBadgeConditionResp.Descriptor;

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
		public int BadgeId
		{
			get
			{
				return badgeId_;
			}
			set
			{
				badgeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneTaskDataItemMsg> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeConditionResp()
		{
			conditionList_ = new RepeatedField<ZoneTaskDataItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeConditionResp(ZoneGloryMemoryBadgeConditionResp other)
		{
			int num = 3;
			ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp3 = default;
			ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGloryMemoryBadgeConditionResp2 = zoneGloryMemoryBadgeConditionResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneGloryMemoryBadgeConditionResp2 = zoneGloryMemoryBadgeConditionResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneGloryMemoryBadgeConditionResp.retInfo_ = (RetInfo)obj;
						badgeId_ = other.badgeId_;
						conditionList_ = ((RepeatedField<ZoneTaskDataItemMsg>)(other.conditionList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryBadgeConditionResp = zoneGloryMemoryBadgeConditionResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryBadgeConditionResp3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemoryBadgeConditionResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeConditionResp Clone()
		{
			return new ZoneGloryMemoryBadgeConditionResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBadgeConditionResp)(this)).Equals((ZoneGloryMemoryBadgeConditionResp)(other as ZoneGloryMemoryBadgeConditionResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBadgeConditionResp other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<ZoneTaskDataItemMsg>)(conditionList_)).Equals((RepeatedField<ZoneTaskDataItemMsg>)(other.conditionList_))) ? 8 : 7);
					break;
				case 3:
					num = ((((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId != ((ZoneGloryMemoryBadgeConditionResp)(other)).BadgeId) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 9 : 5);
					break;
				case 9:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!object.Equals(((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo, ((ZoneGloryMemoryBadgeConditionResp)(other)).RetInfo)) ? 6 : 3);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo.GetHashCode()));
					goto IL_009f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_009f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId.GetHashCode()));
					goto IL_004c;
				case 3:
					if (((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_004c;
				case 2:
					num2 = ExprUtility.Xor((num2), (conditionList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009f:
					num = 3;
					continue;
					IL_004c:
					num = 2;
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
						goto __obf_state_915_default;
			__obf_state_915_default:
				if (retInfo_ != null)
				{
					goto __obf_state_915_5;
				}
				goto IL_0076;
			__obf_state_915_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo));
				goto IL_0076;
			__obf_state_915_1:
				((RepeatedField<ZoneTaskDataItemMsg>)(conditionList_)).WriteTo(ref output, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_conditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_915_0;
				}
				return;
			__obf_state_915_3:
				if (((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId != 0)
				{
					goto __obf_state_915_4;
				}
				goto IL_00a9;
			__obf_state_915_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_915_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId));
					goto IL_00a9;
				}
			IL_00a9:
				goto __obf_state_915_1;
			IL_0076:
				goto __obf_state_915_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				case 1:
					num2 += ((RepeatedField<ZoneTaskDataItemMsg>)(conditionList_)).CalculateSize((FieldCodec<ZoneTaskDataItemMsg>)(_repeated_conditionList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0054;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo))))));
					goto IL_0081;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId))));
						goto IL_0054;
					}
					IL_0054:
					num = 1;
					continue;
					IL_0081:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBadgeConditionResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_916_default;
			__obf_state_916_2:
				if (((ZoneGloryMemoryBadgeConditionResp)(other)).BadgeId != 0)
				{
					goto __obf_state_916_1;
				}
				goto IL_0043;
			__obf_state_916_0:
				((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_006e;
			__obf_state_916_4:
				((RetInfo)(((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryBadgeConditionResp)(other)).RetInfo));
				goto IL_00d2;
			__obf_state_916_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_916_6;
				}
				goto IL_00d2;
			__obf_state_916_6:
				if (retInfo_ == null)
				{
					goto __obf_state_916_0;
				}
				goto IL_006e;
			__obf_state_916_1:
				((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId = (((ZoneGloryMemoryBadgeConditionResp)(other)).BadgeId);
				goto IL_0043;
			__obf_state_916_5:
				{
					((RepeatedField<ZoneTaskDataItemMsg>)(conditionList_)).Add((IEnumerable<ZoneTaskDataItemMsg>)(other.conditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_916_5;
			IL_00d2:
				goto __obf_state_916_2;
			IL_006e:
				goto __obf_state_916_4;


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
					case 5:
						((ZoneGloryMemoryBadgeConditionResp)(this)).BadgeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)90) ? 3 : 8);
						continue;
					case 8:
						((RepeatedField<ZoneTaskDataItemMsg>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_conditionList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 7);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo));
						break;
					case 2:
						((ZoneGloryMemoryBadgeConditionResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0121;
					case 0:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0121;
					case 7:
						{
							num = ((num2 == (uint)16) ? 5 : 4);
							continue;
						}
						IL_0121:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
