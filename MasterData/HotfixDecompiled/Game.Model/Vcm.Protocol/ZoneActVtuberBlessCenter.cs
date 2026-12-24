namespace Vcm.Protocol
{
	public sealed class ZoneActVtuberBlessCenter : IMessage<ZoneActVtuberBlessCenter>, IMessage, IEquatable<ZoneActVtuberBlessCenter>, IDeepCloneable<ZoneActVtuberBlessCenter>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActVtuberBlessCenter> _parser = new MessageParser<ZoneActVtuberBlessCenter>(() => new ZoneActVtuberBlessCenter());

		private UnknownFieldSet _unknownFields;

		public const int IpIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_ipIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> ipIdList_;

		public const int FirstBlessInfoFieldNumber = 2;

		private ZoneActVtuberBlessIpID firstBlessInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActVtuberBlessCenter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1715253908), (1715253903))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActVtuberBlessCenter.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessIpID FirstBlessInfo
		{
			get
			{
				return firstBlessInfo_;
			}
			set
			{
				firstBlessInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessCenter()
		{
			ipIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessCenter(ZoneActVtuberBlessCenter other)
		{
			int num = 0;
			ZoneActVtuberBlessCenter zoneActVtuberBlessCenter3 = default;
			ZoneActVtuberBlessCenter zoneActVtuberBlessCenter = default;
			object obj = default;
			while (true)
			{
				ZoneActVtuberBlessCenter zoneActVtuberBlessCenter2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneActVtuberBlessCenter2 = zoneActVtuberBlessCenter3;
					obj2 = null;
					goto IL_0076;
				case 3:
					zoneActVtuberBlessCenter2 = zoneActVtuberBlessCenter3;
					obj2 = ((ZoneActVtuberBlessIpID)(other.firstBlessInfo_)).Clone();
					goto IL_0076;
				case 1:
					{
						zoneActVtuberBlessCenter.firstBlessInfo_ = (ZoneActVtuberBlessIpID)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0076:
					obj = obj2;
					zoneActVtuberBlessCenter = zoneActVtuberBlessCenter2;
					num = 1;
					continue;
				}
				this..ctor();
				ipIdList_ = ((RepeatedField<int>)(other.ipIdList_)).Clone();
				if (other.firstBlessInfo_ == null)
				{
					zoneActVtuberBlessCenter3 = this;
					num = 2;
				}
				else
				{
					zoneActVtuberBlessCenter3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessCenter Clone()
		{
			return new ZoneActVtuberBlessCenter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActVtuberBlessCenter)(this)).Equals((ZoneActVtuberBlessCenter)(other as ZoneActVtuberBlessCenter));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActVtuberBlessCenter other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!object.Equals(((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo, ((ZoneActVtuberBlessCenter)(other)).FirstBlessInfo)) ? 7 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<int>)(ipIdList_)).Equals((RepeatedField<int>)(other.ipIdList_)) ? 0 : 6);
					break;
				case 2:
					num = ((other == this) ? 3 : 5);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (ipIdList_.GetHashCode()));
					if (firstBlessInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0030;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 ^= ((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo.GetHashCode();
						goto IL_0030;
					}
					IL_0030:
					num = 0;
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
						goto __obf_state_377_default;
			__obf_state_377_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_377_0:
				if (_unknownFields != null)
				{
					goto __obf_state_377_1;
				}
				return;
			__obf_state_377_default:
				((RepeatedField<int>)(ipIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIdList_codec));
				if (firstBlessInfo_ != null)
				{
					goto __obf_state_377_2;
				}
				goto IL_001e;
			__obf_state_377_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_377_0;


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
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo));
					goto IL_00a6;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<int>)(ipIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ipIdList_codec));
					if (firstBlessInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a6;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00a6:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActVtuberBlessCenter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_378_default;
			__obf_state_378_4:
				if (firstBlessInfo_ == null)
				{
					goto __obf_state_378_2;
				}
				goto IL_003e;
			__obf_state_378_2:
				((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo = (ZoneActVtuberBlessIpID)(new ZoneActVtuberBlessIpID());
				goto IL_003e;
			__obf_state_378_default:
				((RepeatedField<int>)(ipIdList_)).Add((IEnumerable<int>)(other.ipIdList_));
				if (other.firstBlessInfo_ != null)
				{
					goto __obf_state_378_4;
				}
				goto IL_007d;
			__obf_state_378_0:
				((ZoneActVtuberBlessIpID)(((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo)).MergeFrom((ZoneActVtuberBlessIpID)(((ZoneActVtuberBlessCenter)(other)).FirstBlessInfo));
				goto IL_007d;
			__obf_state_378_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003e:
				goto __obf_state_378_0;
			IL_007d:
				goto __obf_state_378_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						if (firstBlessInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0099;
					case 3:
						((ZoneActVtuberBlessCenter)(this)).FirstBlessInfo = (ZoneActVtuberBlessIpID)(new ZoneActVtuberBlessIpID());
						goto IL_0099;
					default:
						if (num2 != (uint)8)
						{
							num = 6;
							continue;
						}
						goto IL_00cc;
					case 6:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 1;
							continue;
						}
						goto IL_00cc;
					case 1:
						num = ((num2 == (uint)18) ? 0 : 2);
						continue;
					case 7:
						{
							((RepeatedField<int>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIdList_codec));
							break;
						}
						IL_0099:
						num = 8;
						continue;
						IL_00cc:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
