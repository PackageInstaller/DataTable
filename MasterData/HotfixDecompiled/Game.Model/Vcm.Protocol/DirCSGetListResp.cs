namespace Vcm.Protocol
{
	public sealed class DirCSGetListResp : IMessage<DirCSGetListResp>, IMessage, IEquatable<DirCSGetListResp>, IDeepCloneable<DirCSGetListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSGetListResp> _parser = new MessageParser<DirCSGetListResp>(() => new DirCSGetListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ListBeginFieldNumber = 2;

		private int listBegin_;

		public const int ZoneNumFieldNumber = 3;

		private int zoneNum_;

		public const int ZoneInfoFieldNumber = 4;

		private static readonly FieldCodec<DirZoneInfo> _repeated_zoneInfo_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> zoneInfo_;

		public const int RegZonesFieldNumber = 5;

		private static readonly FieldCodec<DirZoneInfo> _repeated_regZones_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> regZones_;

		public const int IsIosTishenFieldNumber = 6;

		private bool isIosTishen_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetListResp.Descriptor;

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
		public int ListBegin
		{
			get
			{
				return listBegin_;
			}
			set
			{
				listBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ZoneNum
		{
			get
			{
				return zoneNum_;
			}
			set
			{
				zoneNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DirZoneInfo> ZoneInfo => zoneInfo_;

		[DebuggerNonUserCode]
		public RepeatedField<DirZoneInfo> RegZones => regZones_;

		[DebuggerNonUserCode]
		public bool IsIosTishen
		{
			get
			{
				return isIosTishen_;
			}
			set
			{
				isIosTishen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetListResp()
		{
			zoneInfo_ = new RepeatedField<DirZoneInfo>();
			regZones_ = new RepeatedField<DirZoneInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DirCSGetListResp(DirCSGetListResp other)
		{
			int num = 1;
			DirCSGetListResp dirCSGetListResp2 = default;
			DirCSGetListResp dirCSGetListResp = default;
			object obj = default;
			while (true)
			{
				DirCSGetListResp dirCSGetListResp3;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSGetListResp3 = dirCSGetListResp2;
					obj2 = null;
					goto IL_0060;
				case 2:
					dirCSGetListResp3 = dirCSGetListResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						dirCSGetListResp2 = this;
						num = 3;
					}
					else
					{
						dirCSGetListResp2 = this;
						num = 2;
					}
					break;
				case 0:
					{
						dirCSGetListResp.retInfo_ = (RetInfo)obj;
						listBegin_ = other.listBegin_;
						zoneNum_ = other.zoneNum_;
						zoneInfo_ = ((RepeatedField<DirZoneInfo>)(other.zoneInfo_)).Clone();
						regZones_ = ((RepeatedField<DirZoneInfo>)(other.regZones_)).Clone();
						isIosTishen_ = other.isIosTishen_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSGetListResp = dirCSGetListResp3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetListResp Clone()
		{
			return new DirCSGetListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetListResp)(this)).Equals((DirCSGetListResp)(other as DirCSGetListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetListResp other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((!((RepeatedField<DirZoneInfo>)(zoneInfo_)).Equals((RepeatedField<DirZoneInfo>)(other.zoneInfo_))) ? 8 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((DirCSGetListResp)(this)).ZoneNum == ((DirCSGetListResp)(other)).ZoneNum) ? 13 : 6);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((DirCSGetListResp)(this)).IsIosTishen != ((DirCSGetListResp)(other)).IsIosTishen) ? 1 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 2 : 10);
					break;
				case 0:
					num = ((!((RepeatedField<DirZoneInfo>)(regZones_)).Equals((RepeatedField<DirZoneInfo>)(other.regZones_))) ? 11 : 3);
					break;
				case 10:
					num = ((!object.Equals(((DirCSGetListResp)(this)).RetInfo, ((DirCSGetListResp)(other)).RetInfo)) ? 15 : 12);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((DirCSGetListResp)(this)).ListBegin == ((DirCSGetListResp)(other)).ListBegin) ? 4 : 9);
					break;
				case 14:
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
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d9;
				case 0:
					num2 ^= ((DirCSGetListResp)(this)).IsIosTishen.GetHashCode();
					goto IL_0053;
				case 5:
					if (((DirCSGetListResp)(this)).ListBegin != 0)
					{
						num = 9;
						continue;
					}
					goto IL_005b;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((DirCSGetListResp)(this)).ZoneNum.GetHashCode();
					goto IL_00e4;
				case 9:
					num2 ^= ((DirCSGetListResp)(this)).ListBegin.GetHashCode();
					goto IL_005b;
				case 8:
					if (((DirCSGetListResp)(this)).ZoneNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 4:
					num2 ^= ((DirCSGetListResp)(this)).RetInfo.GetHashCode();
					goto IL_00d9;
				case 1:
					{
						num2 ^= zoneInfo_.GetHashCode();
						num2 ^= regZones_.GetHashCode();
						if (((DirCSGetListResp)(this)).IsIosTishen)
						{
							num = 0;
							continue;
						}
						goto IL_0053;
					}
					IL_00e4:
					num = 1;
					continue;
					IL_00d9:
					num = 5;
					continue;
					IL_005b:
					num = 8;
					continue;
					IL_0053:
					num = 6;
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
						goto __obf_state_305_default;
			__obf_state_305_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetListResp)(this)).ZoneNum));
				goto IL_01b0;
			__obf_state_305_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_305_8:
				if (((DirCSGetListResp)(this)).ListBegin != 0)
				{
					goto __obf_state_305_7;
				}
				goto IL_01a5;
			__obf_state_305_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSGetListResp)(this)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0);
				goto IL_010c;
			__obf_state_305_default:
				if (retInfo_ != null)
				{
					goto __obf_state_305_9;
				}
				goto IL_0049;
			__obf_state_305_5:
				if (_unknownFields != null)
				{
					goto __obf_state_305_1;
				}
				return;
			__obf_state_305_4:
				if (((DirCSGetListResp)(this)).ZoneNum != 0)
				{
					goto __obf_state_305_6;
				}
				goto IL_01b0;
			__obf_state_305_3:
				((RepeatedField<DirZoneInfo>)(zoneInfo_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_zoneInfo_codec));
				((RepeatedField<DirZoneInfo>)(regZones_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
				if (((DirCSGetListResp)(this)).IsIosTishen)
				{
					goto __obf_state_305_0;
				}
				goto IL_010c;
			__obf_state_305_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSGetListResp)(this)).RetInfo));
				goto IL_0049;
			__obf_state_305_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetListResp)(this)).ListBegin));
					goto IL_01a5;
				}
			IL_01b0:
				goto __obf_state_305_3;
			IL_01a5:
				goto __obf_state_305_4;
			IL_0049:
				goto __obf_state_305_8;
			IL_010c:
				goto __obf_state_305_5;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DirCSGetListResp)(this)).ZoneNum));
					goto IL_006c;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					num2 += 2;
					goto IL_01a7;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (((DirCSGetListResp)(this)).ZoneNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				case 5:
					num2 += ((RepeatedField<DirZoneInfo>)(zoneInfo_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_zoneInfo_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<DirZoneInfo>)(regZones_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_regZones_codec))));
					if (((DirCSGetListResp)(this)).IsIosTishen)
					{
						num = 7;
						continue;
					}
					goto IL_01a7;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSGetListResp)(this)).RetInfo))));
					goto IL_0074;
				case 8:
					if (((DirCSGetListResp)(this)).ListBegin != 0)
					{
						num = 2;
						continue;
					}
					goto IL_012a;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((DirCSGetListResp)(this)).ListBegin));
						goto IL_012a;
					}
					IL_01a7:
					num = 4;
					continue;
					IL_012a:
					num = 6;
					continue;
					IL_006c:
					num = 5;
					continue;
					IL_0074:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_306_default;
			__obf_state_306_4:
				if (retInfo_ == null)
				{
					goto __obf_state_306_6;
				}
				goto IL_0085;
			__obf_state_306_7:
				((DirCSGetListResp)(this)).IsIosTishen = ((((DirCSGetListResp)(other)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0135;
			__obf_state_306_6:
				((DirCSGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0085;
			__obf_state_306_3:
				if (((DirCSGetListResp)(other)).ZoneNum != 0)
				{
					goto __obf_state_306_2;
				}
				goto IL_014b;
			__obf_state_306_5:
				if (((DirCSGetListResp)(other)).ListBegin != 0)
				{
					goto __obf_state_306_1;
				}
				goto IL_012a;
			__obf_state_306_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_306_4;
				}
				goto IL_0140;
			__obf_state_306_10:
				((RepeatedField<DirZoneInfo>)(zoneInfo_)).Add((IEnumerable<DirZoneInfo>)(other.zoneInfo_));
				((RepeatedField<DirZoneInfo>)(regZones_)).Add((IEnumerable<DirZoneInfo>)(other.regZones_));
				if (((DirCSGetListResp)(other)).IsIosTishen)
				{
					goto __obf_state_306_7;
				}
				goto IL_0135;
			__obf_state_306_2:
				((DirCSGetListResp)(this)).ZoneNum = (((DirCSGetListResp)(other)).ZoneNum);
				goto IL_014b;
			__obf_state_306_1:
				((DirCSGetListResp)(this)).ListBegin = (((DirCSGetListResp)(other)).ListBegin);
				goto IL_012a;
			__obf_state_306_9:
				((RetInfo)(((DirCSGetListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSGetListResp)(other)).RetInfo));
				goto IL_0140;
			__obf_state_306_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0135:
				goto __obf_state_306_8;
			IL_0140:
				goto __obf_state_306_5;
			IL_012a:
				goto __obf_state_306_3;
			IL_0085:
				goto __obf_state_306_9;
			IL_014b:
				goto __obf_state_306_10;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((DirCSGetListResp)(this)).ListBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_01ad;
						}
						num = 12;
						continue;
					case 0:
						((RepeatedField<DirZoneInfo>)(regZones_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
						break;
					case 12:
						((DirCSGetListResp)(this)).IsIosTishen = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 15 : 2);
						continue;
					case 1:
						num = ((num2 == (uint)34) ? 10 : 14);
						continue;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_01ad;
						}
						num = 8;
						continue;
					case 10:
						((RepeatedField<DirZoneInfo>)(zoneInfo_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_zoneInfo_codec));
						break;
					case 8:
						((DirCSGetListResp)(this)).ZoneNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (retInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_0124;
					case 14:
						num = ((num2 == (uint)(42)) ? 0 : 7);
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 4 : 1);
						continue;
					case 11:
						((DirCSGetListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0124;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSGetListResp)(this)).RetInfo));
						break;
					case 15:
						{
							num = ((num2 == (uint)16) ? 9 : 5);
							continue;
						}
						IL_01ad:
						num = 3;
						continue;
						IL_0124:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
