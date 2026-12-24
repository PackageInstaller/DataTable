namespace Vcm.Protocol
{
	public sealed class ZoneAct2BatchInfo : IMessage<ZoneAct2BatchInfo>, IMessage, IEquatable<ZoneAct2BatchInfo>, IDeepCloneable<ZoneAct2BatchInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2BatchInfo> _parser = new MessageParser<ZoneAct2BatchInfo>(() => new ZoneAct2BatchInfo());

		private UnknownFieldSet _unknownFields;

		public const int BatchIdFieldNumber = 1;

		private int batchId_;

		public const int ActivityInfoFieldNumber = 2;

		private CActivityInfo activityInfo_;

		public const int VtuberListFieldNumber = 11;

		private static readonly FieldCodec<ZoneAct2VtuberBrief> _repeated_vtuberList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneAct2VtuberBrief>)(ZoneAct2VtuberBrief.Parser));

		private readonly RepeatedField<ZoneAct2VtuberBrief> vtuberList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2BatchInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2BatchInfo.Descriptor;

		[DebuggerNonUserCode]
		public int BatchId
		{
			get
			{
				return batchId_;
			}
			set
			{
				batchId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CActivityInfo ActivityInfo
		{
			get
			{
				return activityInfo_;
			}
			set
			{
				activityInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAct2VtuberBrief> VtuberList => vtuberList_;

		[DebuggerNonUserCode]
		public ZoneAct2BatchInfo()
		{
			vtuberList_ = new RepeatedField<ZoneAct2VtuberBrief>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneAct2BatchInfo(ZoneAct2BatchInfo other)
		{
			int num = 3;
			ZoneAct2BatchInfo zoneAct2BatchInfo3 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			object obj = default;
			while (true)
			{
				ZoneAct2BatchInfo zoneAct2BatchInfo2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneAct2BatchInfo2 = zoneAct2BatchInfo3;
					obj2 = ((CActivityInfo)(other.activityInfo_)).Clone();
					goto IL_006c;
				case 1:
					zoneAct2BatchInfo2 = zoneAct2BatchInfo3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						zoneAct2BatchInfo.activityInfo_ = (CActivityInfo)obj;
						vtuberList_ = ((RepeatedField<ZoneAct2VtuberBrief>)(other.vtuberList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneAct2BatchInfo = zoneAct2BatchInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				batchId_ = other.batchId_;
				if (other.activityInfo_ == null)
				{
					zoneAct2BatchInfo3 = this;
					num = 1;
				}
				else
				{
					zoneAct2BatchInfo3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2BatchInfo Clone()
		{
			return new ZoneAct2BatchInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2BatchInfo)(this)).Equals((ZoneAct2BatchInfo)(other as ZoneAct2BatchInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2BatchInfo other)
		{
			int num = ((other == null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (object.Equals(((ZoneAct2BatchInfo)(this)).ActivityInfo, ((ZoneAct2BatchInfo)(other)).ActivityInfo) ? 3 : 7);
					break;
				case 5:
					num = ((((ZoneAct2BatchInfo)(this)).BatchId != ((ZoneAct2BatchInfo)(other)).BatchId) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<ZoneAct2VtuberBrief>)(vtuberList_)).Equals((RepeatedField<ZoneAct2VtuberBrief>)(other.vtuberList_)) ? 1 : 0);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 8 : 5);
					break;
				case 8:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneAct2BatchInfo)(this)).BatchId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a1;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((ZoneAct2BatchInfo)(this)).ActivityInfo.GetHashCode();
					goto IL_004a;
				case 2:
					if (activityInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004a;
				case 0:
					num2 ^= ((ZoneAct2BatchInfo)(this)).BatchId.GetHashCode();
					goto IL_00a1;
				case 3:
					{
						num2 ^= vtuberList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a1:
					num = 2;
					continue;
					IL_004a:
					num = 3;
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
						goto __obf_state_362_default;
			__obf_state_362_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2BatchInfo)(this)).BatchId));
				goto IL_00b5;
			__obf_state_362_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_362_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct2BatchInfo)(this)).ActivityInfo));
				goto IL_0029;
			__obf_state_362_default:
				if (((ZoneAct2BatchInfo)(this)).BatchId != 0)
				{
					goto __obf_state_362_5;
				}
				goto IL_00b5;
			__obf_state_362_1:
				((RepeatedField<ZoneAct2VtuberBrief>)(vtuberList_)).WriteTo(ref output, (FieldCodec<ZoneAct2VtuberBrief>)(_repeated_vtuberList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_362_0;
				}
				return;
			__obf_state_362_4:
				{
					if (activityInfo_ != null)
					{
						goto __obf_state_362_2;
					}
					goto IL_0029;
				}
			IL_00b5:
				goto __obf_state_362_4;
			IL_0029:
				goto __obf_state_362_1;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAct2BatchInfo)(this)).BatchId))));
					goto IL_0046;
				default:
					num2 = 0;
					if (((ZoneAct2BatchInfo)(this)).BatchId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 += ((RepeatedField<ZoneAct2VtuberBrief>)(vtuberList_)).CalculateSize((FieldCodec<ZoneAct2VtuberBrief>)(_repeated_vtuberList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct2BatchInfo)(this)).ActivityInfo))));
					goto IL_00c5;
				case 1:
					{
						if (activityInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 4;
					continue;
					IL_0046:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2BatchInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_363_default;
			__obf_state_363_1:
				((ZoneAct2BatchInfo)(this)).BatchId = (((ZoneAct2BatchInfo)(other)).BatchId);
				goto IL_00c8;
			__obf_state_363_0:
				if (other.activityInfo_ != null)
				{
					goto __obf_state_363_2;
				}
				goto IL_006b;
			__obf_state_363_2:
				if (activityInfo_ == null)
				{
					goto __obf_state_363_6;
				}
				goto IL_003a;
			__obf_state_363_5:
				((CActivityInfo)(((ZoneAct2BatchInfo)(this)).ActivityInfo)).MergeFrom((CActivityInfo)(((ZoneAct2BatchInfo)(other)).ActivityInfo));
				goto IL_006b;
			__obf_state_363_default:
				if (((ZoneAct2BatchInfo)(other)).BatchId != 0)
				{
					goto __obf_state_363_1;
				}
				goto IL_00c8;
			__obf_state_363_6:
				((ZoneAct2BatchInfo)(this)).ActivityInfo = (CActivityInfo)(new CActivityInfo());
				goto IL_003a;
			__obf_state_363_3:
				{
					((RepeatedField<ZoneAct2VtuberBrief>)(vtuberList_)).Add((IEnumerable<ZoneAct2VtuberBrief>)(other.vtuberList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_363_3;
			IL_003a:
				goto __obf_state_363_5;
			IL_00c8:
				goto __obf_state_363_0;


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
					case 6:
						((ZoneAct2BatchInfo)(this)).BatchId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneAct2BatchInfo)(this)).ActivityInfo = (CActivityInfo)(new CActivityInfo());
						goto IL_014f;
					default:
						num = ((num2 != (uint)8) ? 4 : 6);
						continue;
					case 9:
						num = ((num2 == (uint)90) ? 8 : 7);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct2BatchInfo)(this)).ActivityInfo));
						break;
					case 4:
						num = ((num2 == (uint)18) ? 2 : 9);
						continue;
					case 8:
						((RepeatedField<ZoneAct2VtuberBrief>)(vtuberList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAct2VtuberBrief>)(_repeated_vtuberList_codec));
						break;
					case 2:
						{
							if (activityInfo_ == null)
							{
								num = 3;
								continue;
							}
							goto IL_014f;
						}
						IL_014f:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
