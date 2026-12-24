namespace Vcm.Protocol
{
	public sealed class ZoneStreamerMyidolGetResp : IMessage<ZoneStreamerMyidolGetResp>, IMessage, IEquatable<ZoneStreamerMyidolGetResp>, IDeepCloneable<ZoneStreamerMyidolGetResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStreamerMyidolGetResp> _parser = new MessageParser<ZoneStreamerMyidolGetResp>(() => new ZoneStreamerMyidolGetResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int LetterNumFieldNumber = 2;

		private long letterNum_;

		public const int TagDistributionFieldNumber = 4;

		private static readonly FieldCodec<MyidolTagDistributionItem> _repeated_tagDistribution_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<MyidolTagDistributionItem>)(MyidolTagDistributionItem.Parser));

		private readonly RepeatedField<MyidolTagDistributionItem> tagDistribution_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStreamerMyidolGetResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStreamerMyidolGetResp.Descriptor;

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
		public long LetterNum
		{
			get
			{
				return letterNum_;
			}
			set
			{
				letterNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<MyidolTagDistributionItem> TagDistribution => tagDistribution_;

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolGetResp()
		{
			tagDistribution_ = new RepeatedField<MyidolTagDistributionItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolGetResp(ZoneStreamerMyidolGetResp other)
		{
			int num = 1;
			ZoneStreamerMyidolGetResp zoneStreamerMyidolGetResp3 = default;
			ZoneStreamerMyidolGetResp zoneStreamerMyidolGetResp = default;
			object obj = default;
			while (true)
			{
				ZoneStreamerMyidolGetResp zoneStreamerMyidolGetResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneStreamerMyidolGetResp2 = zoneStreamerMyidolGetResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneStreamerMyidolGetResp2 = zoneStreamerMyidolGetResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneStreamerMyidolGetResp.retInfo_ = (RetInfo)obj;
						letterNum_ = other.letterNum_;
						tagDistribution_ = ((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneStreamerMyidolGetResp = zoneStreamerMyidolGetResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneStreamerMyidolGetResp3 = this;
					num = 3;
				}
				else
				{
					zoneStreamerMyidolGetResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStreamerMyidolGetResp Clone()
		{
			return new ZoneStreamerMyidolGetResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStreamerMyidolGetResp)(this)).Equals((ZoneStreamerMyidolGetResp)(other as ZoneStreamerMyidolGetResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStreamerMyidolGetResp other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Equals((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_))) ? 5 : 9);
					break;
				case 4:
					num = ((!object.Equals(((ZoneStreamerMyidolGetResp)(this)).RetInfo, ((ZoneStreamerMyidolGetResp)(other)).RetInfo)) ? 0 : 7);
					break;
				case 7:
					num = ((((ZoneStreamerMyidolGetResp)(this)).LetterNum != ((ZoneStreamerMyidolGetResp)(other)).LetterNum) ? 6 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 8);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneStreamerMyidolGetResp)(this)).RetInfo.GetHashCode()));
					goto IL_006e;
				case 2:
					num2 ^= tagDistribution_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneStreamerMyidolGetResp)(this)).LetterNum.GetHashCode();
					goto IL_0026;
				case 5:
					if (((ZoneStreamerMyidolGetResp)(this)).LetterNum != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0026:
					num = 2;
					continue;
					IL_006e:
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
						goto __obf_state_1015_default;
			__obf_state_1015_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStreamerMyidolGetResp)(this)).RetInfo));
				goto IL_00aa;
			__obf_state_1015_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneStreamerMyidolGetResp)(this)).LetterNum));
				goto IL_00ff;
			__obf_state_1015_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1015_1:
				if (((ZoneStreamerMyidolGetResp)(this)).LetterNum != 0L)
				{
					goto __obf_state_1015_3;
				}
				goto IL_00ff;
			__obf_state_1015_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1015_2;
				}
				goto IL_00aa;
			__obf_state_1015_5:
				{
					((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).WriteTo(ref output, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1015_4;
					}
					return;
				}
			IL_00ff:
				goto __obf_state_1015_5;
			IL_00aa:
				goto __obf_state_1015_1;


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
					if (((ZoneStreamerMyidolGetResp)(this)).LetterNum != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0123;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneStreamerMyidolGetResp)(this)).LetterNum));
					goto IL_0123;
				case 5:
					num2 += ((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).CalculateSize((FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStreamerMyidolGetResp)(this)).RetInfo))));
					goto IL_0102;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0102;
					}
					IL_0102:
					num = 1;
					continue;
					IL_0123:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStreamerMyidolGetResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1016_default;
			__obf_state_1016_1:
				((ZoneStreamerMyidolGetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0058;
			__obf_state_1016_3:
				if (((ZoneStreamerMyidolGetResp)(other)).LetterNum != 0L)
				{
					goto __obf_state_1016_2;
				}
				goto IL_007f;
			__obf_state_1016_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1016_1;
				}
				goto IL_0058;
			__obf_state_1016_2:
				((ZoneStreamerMyidolGetResp)(this)).LetterNum = (((ZoneStreamerMyidolGetResp)(other)).LetterNum);
				goto IL_007f;
			__obf_state_1016_0:
				((RetInfo)(((ZoneStreamerMyidolGetResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStreamerMyidolGetResp)(other)).RetInfo));
				goto IL_00ab;
			__obf_state_1016_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1016_4;
				}
				goto IL_00ab;
			__obf_state_1016_6:
				{
					((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Add((IEnumerable<MyidolTagDistributionItem>)(other.tagDistribution_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_1016_6;
			IL_00ab:
				goto __obf_state_1016_3;
			IL_0058:
				goto __obf_state_1016_0;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 6:
						num = ((num2 == (uint)16) ? 2 : 8);
						continue;
					case 3:
						((ZoneStreamerMyidolGetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0161;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 6 : 4);
						continue;
					case 2:
						((ZoneStreamerMyidolGetResp)(this)).LetterNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).AddEntriesFrom(ref input, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0161;
					case 8:
						num = ((num2 == (uint)34) ? 7 : 9);
						continue;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStreamerMyidolGetResp)(this)).RetInfo));
							break;
						}
						IL_0161:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
