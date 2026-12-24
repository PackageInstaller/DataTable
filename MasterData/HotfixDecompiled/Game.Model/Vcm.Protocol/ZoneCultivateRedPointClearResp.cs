namespace Vcm.Protocol
{
	public sealed class ZoneCultivateRedPointClearResp : IMessage<ZoneCultivateRedPointClearResp>, IMessage, IEquatable<ZoneCultivateRedPointClearResp>, IDeepCloneable<ZoneCultivateRedPointClearResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateRedPointClearResp> _parser = new MessageParser<ZoneCultivateRedPointClearResp>(() => new ZoneCultivateRedPointClearResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ClearedRedPointListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateRedPointClearItem> _repeated_clearedRedPointList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateRedPointClearItem>)(ZoneCultivateRedPointClearItem.Parser));

		private readonly RepeatedField<ZoneCultivateRedPointClearItem> clearedRedPointList_;

		public const int UnsupportedRedPointListFieldNumber = 3;

		private static readonly FieldCodec<ZoneCultivateRedPointClearItem> _repeated_unsupportedRedPointList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ZoneCultivateRedPointClearItem>)(ZoneCultivateRedPointClearItem.Parser));

		private readonly RepeatedField<ZoneCultivateRedPointClearItem> unsupportedRedPointList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateRedPointClearResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1701099547), (-457783901))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateRedPointClearResp.Descriptor;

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
		public RepeatedField<ZoneCultivateRedPointClearItem> ClearedRedPointList => clearedRedPointList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateRedPointClearItem> UnsupportedRedPointList => unsupportedRedPointList_;

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearResp()
		{
			clearedRedPointList_ = new RepeatedField<ZoneCultivateRedPointClearItem>();
			unsupportedRedPointList_ = new RepeatedField<ZoneCultivateRedPointClearItem>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearResp(ZoneCultivateRedPointClearResp other)
		{
			int num = 0;
			ZoneCultivateRedPointClearResp zoneCultivateRedPointClearResp3 = default;
			ZoneCultivateRedPointClearResp zoneCultivateRedPointClearResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateRedPointClearResp zoneCultivateRedPointClearResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateRedPointClearResp2 = zoneCultivateRedPointClearResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneCultivateRedPointClearResp2 = zoneCultivateRedPointClearResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					{
						zoneCultivateRedPointClearResp.retInfo_ = (RetInfo)obj;
						clearedRedPointList_ = ((RepeatedField<ZoneCultivateRedPointClearItem>)(other.clearedRedPointList_)).Clone();
						unsupportedRedPointList_ = ((RepeatedField<ZoneCultivateRedPointClearItem>)(other.unsupportedRedPointList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateRedPointClearResp = zoneCultivateRedPointClearResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateRedPointClearResp3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateRedPointClearResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearResp Clone()
		{
			return new ZoneCultivateRedPointClearResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateRedPointClearResp)(this)).Equals((ZoneCultivateRedPointClearResp)(other as ZoneCultivateRedPointClearResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateRedPointClearResp other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<ZoneCultivateRedPointClearItem>)(clearedRedPointList_)).Equals((RepeatedField<ZoneCultivateRedPointClearItem>)(other.clearedRedPointList_))) ? 2 : 4);
					break;
				case 0:
					num = (object.Equals(((ZoneCultivateRedPointClearResp)(this)).RetInfo, ((ZoneCultivateRedPointClearResp)(other)).RetInfo) ? 5 : 1);
					break;
				case 4:
					num = (((RepeatedField<ZoneCultivateRedPointClearItem>)(unsupportedRedPointList_)).Equals((RepeatedField<ZoneCultivateRedPointClearItem>)(other.unsupportedRedPointList_)) ? 7 : 3);
					break;
				case 6:
					return (byte)(1) != 0;
				case 8:
					num = ((other == this) ? 6 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateRedPointClearResp)(this)).RetInfo.GetHashCode()));
					goto IL_00af;
				case 1:
					num2 ^= clearedRedPointList_.GetHashCode();
					num2 ^= unsupportedRedPointList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00af;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00af:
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
						goto __obf_state_688_default;
			__obf_state_688_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateRedPointClearResp)(this)).RetInfo));
				goto IL_00bd;
			__obf_state_688_0:
				((RepeatedField<ZoneCultivateRedPointClearItem>)(clearedRedPointList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_clearedRedPointList_codec));
				((RepeatedField<ZoneCultivateRedPointClearItem>)(unsupportedRedPointList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_unsupportedRedPointList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_688_1;
				}
				return;
			__obf_state_688_default:
				if (retInfo_ != null)
				{
					goto __obf_state_688_3;
				}
				goto IL_00bd;
			__obf_state_688_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00bd:
				goto __obf_state_688_0;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateRedPointClearResp)(this)).RetInfo));
					goto IL_004c;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += ((RepeatedField<ZoneCultivateRedPointClearItem>)(clearedRedPointList_)).CalculateSize((FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_clearedRedPointList_codec));
						num2 += ((RepeatedField<ZoneCultivateRedPointClearItem>)(unsupportedRedPointList_)).CalculateSize((FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_unsupportedRedPointList_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_004c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateRedPointClearResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_689_default;
			__obf_state_689_0:
				((RetInfo)(((ZoneCultivateRedPointClearResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateRedPointClearResp)(other)).RetInfo));
				goto IL_0080;
			__obf_state_689_4:
				((ZoneCultivateRedPointClearResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_005b;
			__obf_state_689_2:
				if (retInfo_ == null)
				{
					goto __obf_state_689_4;
				}
				goto IL_005b;
			__obf_state_689_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_689_2;
				}
				goto IL_0080;
			__obf_state_689_1:
				{
					((RepeatedField<ZoneCultivateRedPointClearItem>)(clearedRedPointList_)).Add((IEnumerable<ZoneCultivateRedPointClearItem>)(other.clearedRedPointList_));
					((RepeatedField<ZoneCultivateRedPointClearItem>)(unsupportedRedPointList_)).Add((IEnumerable<ZoneCultivateRedPointClearItem>)(other.unsupportedRedPointList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_689_1;
			IL_005b:
				goto __obf_state_689_0;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00e5;
					case 1:
						num = ((num2 == (uint)18) ? 0 : 8);
						continue;
					case 2:
						((RepeatedField<ZoneCultivateRedPointClearItem>)(unsupportedRedPointList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_unsupportedRedPointList_codec));
						break;
					case 4:
						((ZoneCultivateRedPointClearResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00e5;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateRedPointClearResp)(this)).RetInfo));
						break;
					case 0:
						((RepeatedField<ZoneCultivateRedPointClearItem>)(clearedRedPointList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_clearedRedPointList_codec));
						break;
					case 8:
						{
							num = ((num2 != (uint)(26)) ? 6 : 2);
							continue;
						}
						IL_00e5:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
