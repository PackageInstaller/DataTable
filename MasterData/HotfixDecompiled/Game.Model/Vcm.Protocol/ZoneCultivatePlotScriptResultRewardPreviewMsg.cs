namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotScriptResultRewardPreviewMsg : IMessage<ZoneCultivatePlotScriptResultRewardPreviewMsg>, IMessage, IEquatable<ZoneCultivatePlotScriptResultRewardPreviewMsg>, IDeepCloneable<ZoneCultivatePlotScriptResultRewardPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotScriptResultRewardPreviewMsg> _parser = new MessageParser<ZoneCultivatePlotScriptResultRewardPreviewMsg>(() => new ZoneCultivatePlotScriptResultRewardPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int ResultTypeFieldNumber = 1;

		private int resultType_;

		public const int ItemIdFieldNumber = 2;

		private int itemId_;

		public const int ItemCountFieldNumber = 3;

		private int itemCount_;

		public const int ResultCountFieldNumber = 4;

		private int resultCount_;

		public const int RewardGainCountFieldNumber = 5;

		private int rewardGainCount_;

		public const int RewardTagDescFieldNumber = 6;

		private int rewardTagDesc_;

		public const int IpIdFieldNumber = 7;

		private int ipId_;

		public const int ScriptResultIdFieldNumber = 8;

		private int scriptResultId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotScriptResultRewardPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[124];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotScriptResultRewardPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ResultType
		{
			get
			{
				return resultType_;
			}
			set
			{
				resultType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemCount
		{
			get
			{
				return itemCount_;
			}
			set
			{
				itemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResultCount
		{
			get
			{
				return resultCount_;
			}
			set
			{
				resultCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardGainCount
		{
			get
			{
				return rewardGainCount_;
			}
			set
			{
				rewardGainCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardTagDesc
		{
			get
			{
				return rewardTagDesc_;
			}
			set
			{
				rewardTagDesc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptResultId
		{
			get
			{
				return scriptResultId_;
			}
			set
			{
				scriptResultId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptResultRewardPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptResultRewardPreviewMsg(ZoneCultivatePlotScriptResultRewardPreviewMsg other)
			: this()
		{
			resultType_ = other.resultType_;
			itemId_ = other.itemId_;
			itemCount_ = other.itemCount_;
			resultCount_ = other.resultCount_;
			rewardGainCount_ = other.rewardGainCount_;
			rewardTagDesc_ = other.rewardTagDesc_;
			ipId_ = other.ipId_;
			scriptResultId_ = other.scriptResultId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptResultRewardPreviewMsg Clone()
		{
			return new ZoneCultivatePlotScriptResultRewardPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).Equals((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other as ZoneCultivatePlotScriptResultRewardPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotScriptResultRewardPreviewMsg other)
		{
			int num = ((other != null) ? 13 : 11);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount != ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemCount) ? 14 : 16);
					break;
				case 1:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount == ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardGainCount) ? 9 : 18);
					break;
				case 9:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc != ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardTagDesc) ? 6 : 19);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId != ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).IpId) ? 17 : 10);
					break;
				case 10:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId == ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ScriptResultId) ? 5 : 15);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId != ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemId) ? 7 : 12);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType == ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultType) ? 8 : 3);
					break;
				case 4:
					return (byte)(1) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount != ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultCount) ? 2 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((other == this) ? 4 : 0);
					break;
				case 5:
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
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId.GetHashCode()));
					goto IL_0263;
				case 13:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0263;
				default:
					num2 = 1;
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_015a;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_014f;
				case 6:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ef;
				case 15:
					num2 ^= ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount.GetHashCode();
					goto IL_0279;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId.GetHashCode()));
					goto IL_014f;
				case 9:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0279;
				case 11:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00c3;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId.GetHashCode()));
					goto IL_00ef;
				case 14:
					num2 ^= ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount.GetHashCode();
					goto IL_00c3;
				case 2:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01df;
				case 12:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 ^= ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount.GetHashCode();
					goto IL_01df;
				case 16:
					num2 ^= ((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc.GetHashCode();
					goto IL_026e;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType.GetHashCode()));
					goto IL_015a;
				case 8:
					{
						if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc != 0)
						{
							num = 16;
							continue;
						}
						goto IL_026e;
					}
					IL_014f:
					num = 9;
					continue;
					IL_026e:
					num = 6;
					continue;
					IL_01df:
					num = 8;
					continue;
					IL_00c3:
					num = 2;
					continue;
					IL_015a:
					num = 17;
					continue;
					IL_0279:
					num = 11;
					continue;
					IL_00ef:
					num = 13;
					continue;
					IL_0263:
					num = 12;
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
						goto __obf_state_789_default;
			__obf_state_789_7:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount != 0)
				{
					goto __obf_state_789_14;
				}
				goto IL_0078;
			__obf_state_789_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId));
				goto IL_02ff;
			__obf_state_789_default:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType != 0)
				{
					goto __obf_state_789_3;
				}
				goto IL_0197;
			__obf_state_789_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc));
				goto IL_0104;
			__obf_state_789_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId));
				goto IL_00ab;
			__obf_state_789_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId));
				goto IL_00f9;
			__obf_state_789_9:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount != 0)
				{
					goto __obf_state_789_16;
				}
				goto IL_02da;
			__obf_state_789_6:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId != 0)
				{
					goto __obf_state_789_10;
				}
				goto IL_00f9;
			__obf_state_789_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount));
				goto IL_02da;
			__obf_state_789_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount));
				goto IL_0056;
			__obf_state_789_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType));
				goto IL_0197;
			__obf_state_789_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_789_12:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount != 0)
				{
					goto __obf_state_789_0;
				}
				goto IL_0056;
			__obf_state_789_11:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc != 0)
				{
					goto __obf_state_789_8;
				}
				goto IL_0104;
			__obf_state_789_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount));
				goto IL_0078;
			__obf_state_789_4:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId != 0)
				{
					goto __obf_state_789_13;
				}
				goto IL_02ff;
			__obf_state_789_1:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId != 0)
				{
					goto __obf_state_789_2;
				}
				goto IL_00ab;
			__obf_state_789_15:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_789_5;
					}
					return;
				}
			IL_0104:
				goto __obf_state_789_4;
			IL_0078:
				goto __obf_state_789_11;
			IL_0197:
				goto __obf_state_789_6;
			IL_0056:
				goto __obf_state_789_7;
			IL_02ff:
				goto __obf_state_789_1;
			IL_02da:
				goto __obf_state_789_12;
			IL_00f9:
				goto __obf_state_789_9;
			IL_00ab:
				goto __obf_state_789_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0335;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc))));
					goto IL_0247;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType));
					goto IL_02f5;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId));
					goto IL_0121;
				case 8:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0121;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount));
					goto IL_02ea;
				default:
					num2 = 0;
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02f5;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount));
					goto IL_017f;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId))));
					goto IL_02a2;
				case 9:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0247;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId));
					goto IL_0335;
				case 7:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02a2;
				case 16:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_017f;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount))));
					goto IL_01bb;
				case 14:
					if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01bb;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 11:
					{
						if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount != 0)
						{
							num = 12;
							continue;
						}
						goto IL_02ea;
					}
					IL_0121:
					num = 7;
					continue;
					IL_02f5:
					num = 17;
					continue;
					IL_01bb:
					num = 9;
					continue;
					IL_0247:
					num = 8;
					continue;
					IL_02a2:
					num = 5;
					continue;
					IL_017f:
					num = 11;
					continue;
					IL_02ea:
					num = 14;
					continue;
					IL_0335:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotScriptResultRewardPreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_790_default;
			__obf_state_790_1:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).IpId != 0)
				{
					goto __obf_state_790_10;
				}
				goto IL_006c;
			__obf_state_790_0:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ScriptResultId);
				goto IL_0207;
			__obf_state_790_16:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardGainCount != 0)
				{
					goto __obf_state_790_3;
				}
				goto IL_022f;
			__obf_state_790_11:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultCount != 0)
				{
					goto __obf_state_790_12;
				}
				goto IL_0074;
			__obf_state_790_5:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemCount != 0)
				{
					goto __obf_state_790_7;
				}
				goto IL_025a;
			__obf_state_790_2:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ScriptResultId != 0)
				{
					goto __obf_state_790_0;
				}
				goto IL_0207;
			__obf_state_790_15:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardTagDesc);
				goto IL_01a8;
			__obf_state_790_3:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardGainCount);
				goto IL_022f;
			__obf_state_790_9:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultType);
				goto IL_01b3;
			__obf_state_790_6:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemId);
				goto IL_01be;
			__obf_state_790_12:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultCount);
				goto IL_0074;
			__obf_state_790_7:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemCount);
				goto IL_025a;
			__obf_state_790_10:
				((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).IpId);
				goto IL_006c;
			__obf_state_790_default:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ResultType != 0)
				{
					goto __obf_state_790_9;
				}
				goto IL_01b3;
			__obf_state_790_13:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).ItemId != 0)
				{
					goto __obf_state_790_6;
				}
				goto IL_01be;
			__obf_state_790_4:
				if (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(other)).RewardTagDesc != 0)
				{
					goto __obf_state_790_15;
				}
				goto IL_01a8;
			__obf_state_790_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006c:
				goto __obf_state_790_2;
			IL_022f:
				goto __obf_state_790_4;
			IL_01be:
				goto __obf_state_790_5;
			IL_01b3:
				goto __obf_state_790_13;
			IL_01a8:
				goto __obf_state_790_1;
			IL_0207:
				goto __obf_state_790_8;
			IL_025a:
				goto __obf_state_790_11;
			IL_0074:
				goto __obf_state_790_16;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						if (num2 != (uint)64)
						{
							goto IL_0262;
						}
						num = 7;
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 1 : 18);
						continue;
					case 3:
						if (num2 != (uint)32)
						{
							goto IL_0262;
						}
						num = 17;
						continue;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					case 13:
						num = ((num2 == (uint)(24)) ? 11 : 3);
						continue;
					case 12:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardTagDesc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 6 : 16);
						continue;
					case 7:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ScriptResultId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)56) ? 20 : 8);
						continue;
					case 16:
						num = ((num2 == (uint)(40)) ? 19 : 9);
						continue;
					case 1:
						if (num2 == (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_0262;
					case 9:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0262;
						}
						num = 12;
						continue;
					case 5:
						num = ((num2 > (uint)16) ? 13 : 10);
						continue;
					default:
						num = ((num2 <= (uint)32) ? 5 : 4);
						continue;
					case 19:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).RewardGainCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						{
							((ZoneCultivatePlotScriptResultRewardPreviewMsg)(this)).ResultCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0262:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
