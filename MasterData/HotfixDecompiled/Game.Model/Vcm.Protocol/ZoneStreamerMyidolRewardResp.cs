namespace Vcm.Protocol
{
	public sealed class ZoneStreamerMyidolRewardResp : IMessage<ZoneStreamerMyidolRewardResp>, IMessage, IEquatable<ZoneStreamerMyidolRewardResp>, IDeepCloneable<ZoneStreamerMyidolRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStreamerMyidolRewardResp> _parser = new MessageParser<ZoneStreamerMyidolRewardResp>(() => new ZoneStreamerMyidolRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MaxRewardLevelFieldNumber = 2;

		private bool maxRewardLevel_;

		public const int LastCalcTimestampFieldNumber = 3;

		private long lastCalcTimestamp_;

		public const int TotalDisplayLetterNumFieldNumber = 4;

		private long totalDisplayLetterNum_;

		public const int AwardNotifyFieldNumber = 11;

		private AwardNotify awardNotify_;

		public const int TagDistributionFieldNumber = 12;

		private static readonly FieldCodec<MyidolTagDistributionItem> _repeated_tagDistribution_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<MyidolTagDistributionItem>)(MyidolTagDistributionItem.Parser));

		private readonly RepeatedField<MyidolTagDistributionItem> tagDistribution_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStreamerMyidolRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[ExprUtility.Add((1343776737), (-1343776723))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStreamerMyidolRewardResp.Descriptor;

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
		public bool MaxRewardLevel
		{
			get
			{
				return maxRewardLevel_;
			}
			set
			{
				maxRewardLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastCalcTimestamp
		{
			get
			{
				return lastCalcTimestamp_;
			}
			set
			{
				lastCalcTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long TotalDisplayLetterNum
		{
			get
			{
				return totalDisplayLetterNum_;
			}
			set
			{
				totalDisplayLetterNum_ = value;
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
		public RepeatedField<MyidolTagDistributionItem> TagDistribution => tagDistribution_;

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolRewardResp()
		{
			tagDistribution_ = new RepeatedField<MyidolTagDistributionItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolRewardResp(ZoneStreamerMyidolRewardResp other)
		{
			int num = 4;
			ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp3 = default;
			ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp5 = default;
			ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp6 = default;
			object obj4 = default;
			ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp2;
				object obj2;
				ZoneStreamerMyidolRewardResp zoneStreamerMyidolRewardResp4;
				object obj3;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneStreamerMyidolRewardResp3 = this;
						num = 6;
					}
					else
					{
						zoneStreamerMyidolRewardResp3 = this;
						num = 5;
					}
					break;
				case 6:
					zoneStreamerMyidolRewardResp2 = zoneStreamerMyidolRewardResp3;
					obj2 = null;
					goto IL_00ca;
				case 3:
					zoneStreamerMyidolRewardResp4 = zoneStreamerMyidolRewardResp5;
					obj3 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00f1;
				case 2:
					zoneStreamerMyidolRewardResp6.retInfo_ = (RetInfo)obj4;
					maxRewardLevel_ = other.maxRewardLevel_;
					lastCalcTimestamp_ = other.lastCalcTimestamp_;
					totalDisplayLetterNum_ = other.totalDisplayLetterNum_;
					if (other.awardNotify_ == null)
					{
						zoneStreamerMyidolRewardResp5 = this;
						num = 0;
					}
					else
					{
						zoneStreamerMyidolRewardResp5 = this;
						num = 3;
					}
					break;
				case 0:
					zoneStreamerMyidolRewardResp4 = zoneStreamerMyidolRewardResp5;
					obj3 = null;
					goto IL_00f1;
				case 5:
					zoneStreamerMyidolRewardResp2 = zoneStreamerMyidolRewardResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00ca;
				case 1:
					{
						zoneStreamerMyidolRewardResp.awardNotify_ = (AwardNotify)obj;
						tagDistribution_ = ((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ca:
					obj4 = obj2;
					zoneStreamerMyidolRewardResp6 = zoneStreamerMyidolRewardResp2;
					num = 2;
					break;
					IL_00f1:
					obj = obj3;
					zoneStreamerMyidolRewardResp = zoneStreamerMyidolRewardResp4;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolRewardResp Clone()
		{
			return new ZoneStreamerMyidolRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStreamerMyidolRewardResp)(this)).Equals((ZoneStreamerMyidolRewardResp)(other as ZoneStreamerMyidolRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStreamerMyidolRewardResp other)
		{
			int num = ((other != null) ? 12 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!object.Equals(((ZoneStreamerMyidolRewardResp)(this)).RetInfo, ((ZoneStreamerMyidolRewardResp)(other)).RetInfo)) ? 1 : 13);
					break;
				case 8:
					num = ((!object.Equals(((ZoneStreamerMyidolRewardResp)(this)).AwardNotify, ((ZoneStreamerMyidolRewardResp)(other)).AwardNotify)) ? 3 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel != ((ZoneStreamerMyidolRewardResp)(other)).MaxRewardLevel) ? 10 : 11);
					break;
				case 2:
					num = (((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Equals((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_)) ? 7 : 9);
					break;
				case 15:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp == ((ZoneStreamerMyidolRewardResp)(other)).LastCalcTimestamp) ? 6 : 14);
					break;
				case 14:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 10:
					return (byte)(0) != 0;
				case 12:
					num = ((other != this) ? 5 : 0);
					break;
				case 6:
					num = ((((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum == ((ZoneStreamerMyidolRewardResp)(other)).TotalDisplayLetterNum) ? 8 : 15);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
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
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel.GetHashCode()));
					goto IL_00c3;
				case 4:
					num2 ^= ((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp.GetHashCode();
					goto IL_01c4;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (awardNotify_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00ab;
				case 6:
					if (((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 7:
					if (((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_01c4;
				case 8:
					num2 ^= tagDistribution_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneStreamerMyidolRewardResp)(this)).AwardNotify.GetHashCode()));
					goto IL_00ab;
				case 11:
					num2 = ExprUtility.Xor((num2), (((ZoneStreamerMyidolRewardResp)(this)).RetInfo.GetHashCode()));
					goto IL_0199;
				case 0:
					num2 ^= ((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum.GetHashCode();
					goto IL_0049;
				case 5:
					if (((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel)
					{
						num = 9;
						continue;
					}
					goto IL_00c3;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 11;
							continue;
						}
						goto IL_0199;
					}
					IL_00ab:
					num = 8;
					continue;
					IL_0199:
					num = 5;
					continue;
					IL_01c4:
					num = 6;
					continue;
					IL_0049:
					num = 3;
					continue;
					IL_00c3:
					num = 7;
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
						goto __obf_state_1017_default;
			__obf_state_1017_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1017_11;
				}
				goto IL_0205;
			__obf_state_1017_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).AwardNotify));
				goto IL_003e;
			__obf_state_1017_7:
				((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).WriteTo(ref output, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1017_4;
				}
				return;
			__obf_state_1017_8:
				if (awardNotify_ != null)
				{
					goto __obf_state_1017_9;
				}
				goto IL_003e;
			__obf_state_1017_1:
				if (((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel)
				{
					goto __obf_state_1017_3;
				}
				goto IL_01ca;
			__obf_state_1017_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).RetInfo));
				goto IL_0205;
			__obf_state_1017_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp));
				goto IL_01bf;
			__obf_state_1017_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1017_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01ca;
			__obf_state_1017_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum));
				goto IL_01d5;
			__obf_state_1017_0:
				if (((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum != 0L)
				{
					goto __obf_state_1017_6;
				}
				goto IL_01d5;
			__obf_state_1017_10:
				{
					if (((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp != 0L)
					{
						goto __obf_state_1017_2;
					}
					goto IL_01bf;
				}
			IL_0205:
				goto __obf_state_1017_1;
			IL_01d5:
				goto __obf_state_1017_8;
			IL_01bf:
				goto __obf_state_1017_0;
			IL_003e:
				goto __obf_state_1017_7;
			IL_01ca:
				goto __obf_state_1017_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).RetInfo));
					goto IL_006c;
				case 10:
					if (((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0083;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_006c;
				case 1:
					if (((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_00c1;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).AwardNotify));
					goto IL_00d7;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp));
					goto IL_0083;
				case 7:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00d7;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum))))));
					goto IL_00c1;
				case 4:
					num2 += 2;
					goto IL_018e;
				case 0:
					if (((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel)
					{
						num = 4;
						continue;
					}
					goto IL_018e;
				case 3:
					{
						num2 += ((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).CalculateSize((FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_018e:
					num = 10;
					continue;
					IL_006c:
					num = 0;
					continue;
					IL_00d7:
					num = 3;
					continue;
					IL_0083:
					num = 1;
					continue;
					IL_00c1:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStreamerMyidolRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1018_default;
			__obf_state_1018_0:
				((ZoneStreamerMyidolRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_010e;
			__obf_state_1018_11:
				if (((ZoneStreamerMyidolRewardResp)(other)).TotalDisplayLetterNum != 0L)
				{
					goto __obf_state_1018_4;
				}
				goto IL_0165;
			__obf_state_1018_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1018_12;
				}
				goto IL_014d;
			__obf_state_1018_3:
				if (((ZoneStreamerMyidolRewardResp)(other)).MaxRewardLevel)
				{
					goto __obf_state_1018_10;
				}
				goto IL_00e8;
			__obf_state_1018_4:
				((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum = (((ZoneStreamerMyidolRewardResp)(other)).TotalDisplayLetterNum);
				goto IL_0165;
			__obf_state_1018_14:
				((ZoneStreamerMyidolRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0215;
			__obf_state_1018_1:
				((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp = (((ZoneStreamerMyidolRewardResp)(other)).LastCalcTimestamp);
				goto IL_01ce;
			__obf_state_1018_7:
				((AwardNotify)(((ZoneStreamerMyidolRewardResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneStreamerMyidolRewardResp)(other)).AwardNotify));
				goto IL_01a1;
			__obf_state_1018_5:
				if (((ZoneStreamerMyidolRewardResp)(other)).LastCalcTimestamp != 0L)
				{
					goto __obf_state_1018_1;
				}
				goto IL_01ce;
			__obf_state_1018_12:
				if (retInfo_ == null)
				{
					goto __obf_state_1018_14;
				}
				goto IL_0215;
			__obf_state_1018_10:
				((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel = ((((ZoneStreamerMyidolRewardResp)(other)).MaxRewardLevel ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e8;
			__obf_state_1018_6:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_1018_8;
				}
				goto IL_01a1;
			__obf_state_1018_8:
				if (awardNotify_ == null)
				{
					goto __obf_state_1018_0;
				}
				goto IL_010e;
			__obf_state_1018_13:
				((RetInfo)(((ZoneStreamerMyidolRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStreamerMyidolRewardResp)(other)).RetInfo));
				goto IL_014d;
			__obf_state_1018_2:
				{
					((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Add((IEnumerable<MyidolTagDistributionItem>)(other.tagDistribution_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014d:
				goto __obf_state_1018_3;
			IL_010e:
				goto __obf_state_1018_7;
			IL_01a1:
				goto __obf_state_1018_2;
			IL_01ce:
				goto __obf_state_1018_11;
			IL_0215:
				goto __obf_state_1018_13;
			IL_0165:
				goto __obf_state_1018_6;
			IL_00e8:
				goto __obf_state_1018_5;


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
						((ZoneStreamerMyidolRewardResp)(this)).MaxRewardLevel = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).AwardNotify));
						break;
					case 4:
						((ZoneStreamerMyidolRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_020d;
					case 15:
						if (awardNotify_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_0286;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStreamerMyidolRewardResp)(this)).RetInfo));
						break;
					case 8:
						((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).AddEntriesFrom(ref input, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
						break;
					case 12:
						num = ((num2 != (uint)32) ? 3 : 2);
						continue;
					case 14:
						((ZoneStreamerMyidolRewardResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0286;
					case 17:
						if (num2 != (uint)98)
						{
							goto IL_0108;
						}
						num = 8;
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneStreamerMyidolRewardResp)(this)).LastCalcTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_0108;
						}
						num = 1;
						continue;
					case 10:
						num = ((num2 != (uint)(10)) ? 7 : 18);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 12 : 10);
						continue;
					case 2:
						((ZoneStreamerMyidolRewardResp)(this)).TotalDisplayLetterNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 3:
						num = ((num2 != (uint)90) ? 17 : 15);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 5 : 9);
						continue;
					case 18:
						{
							if (retInfo_ == null)
							{
								num = 4;
								continue;
							}
							goto IL_020d;
						}
						IL_0108:
						num = 16;
						continue;
						IL_020d:
						num = 0;
						continue;
						IL_0286:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
