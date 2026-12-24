namespace Vcm.Protocol
{
	public sealed class DirCSGetInfoResp : IMessage<DirCSGetInfoResp>, IMessage, IEquatable<DirCSGetInfoResp>, IDeepCloneable<DirCSGetInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSGetInfoResp> _parser = new MessageParser<DirCSGetInfoResp>(() => new DirCSGetInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TotalZoneNumFieldNumber = 2;

		private int totalZoneNum_;

		public const int ZoneInfoFieldNumber = 3;

		private DirZoneInfo zoneInfo_;

		public const int RegZonesFieldNumber = 4;

		private static readonly FieldCodec<DirZoneInfo> _repeated_regZones_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> regZones_;

		public const int GrayZonesFieldNumber = 5;

		private static readonly FieldCodec<DirZoneInfo> _repeated_grayZones_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> grayZones_;

		public const int IsIosTishenFieldNumber = 6;

		private bool isIosTishen_;

		public const int IsWhiteListFieldNumber = 7;

		private bool isWhiteList_;

		public const int CdnVersionFieldNumber = 8;

		private uint cdnVersion_;

		public const int ShowZoneListFieldNumber = 9;

		private int showZoneList_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetInfoResp.Descriptor;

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
		public int TotalZoneNum
		{
			get
			{
				return totalZoneNum_;
			}
			set
			{
				totalZoneNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirZoneInfo ZoneInfo
		{
			get
			{
				return zoneInfo_;
			}
			set
			{
				zoneInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DirZoneInfo> RegZones => regZones_;

		[DebuggerNonUserCode]
		public RepeatedField<DirZoneInfo> GrayZones => grayZones_;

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
		public bool IsWhiteList
		{
			get
			{
				return isWhiteList_;
			}
			set
			{
				isWhiteList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint CdnVersion
		{
			get
			{
				return cdnVersion_;
			}
			set
			{
				cdnVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowZoneList
		{
			get
			{
				return showZoneList_;
			}
			set
			{
				showZoneList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetInfoResp()
		{
			regZones_ = new RepeatedField<DirZoneInfo>();
			grayZones_ = new RepeatedField<DirZoneInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DirCSGetInfoResp(DirCSGetInfoResp other)
		{
			int num = 1;
			DirCSGetInfoResp dirCSGetInfoResp3 = default;
			DirCSGetInfoResp dirCSGetInfoResp5 = default;
			DirCSGetInfoResp dirCSGetInfoResp4 = default;
			object obj3 = default;
			DirCSGetInfoResp dirCSGetInfoResp = default;
			object obj = default;
			while (true)
			{
				DirCSGetInfoResp dirCSGetInfoResp2;
				object obj2;
				DirCSGetInfoResp dirCSGetInfoResp6;
				object obj4;
				switch (num)
				{
				case 0:
					dirCSGetInfoResp2 = dirCSGetInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00ac;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						dirCSGetInfoResp3 = this;
						num = 5;
					}
					else
					{
						dirCSGetInfoResp3 = this;
						num = 0;
					}
					break;
				case 2:
					dirCSGetInfoResp6 = dirCSGetInfoResp5;
					obj4 = ((DirZoneInfo)(other.zoneInfo_)).Clone();
					goto IL_00d3;
				case 4:
					dirCSGetInfoResp6 = dirCSGetInfoResp5;
					obj4 = null;
					goto IL_00d3;
				case 3:
					dirCSGetInfoResp4.retInfo_ = (RetInfo)obj3;
					totalZoneNum_ = other.totalZoneNum_;
					if (other.zoneInfo_ == null)
					{
						dirCSGetInfoResp5 = this;
						num = 4;
					}
					else
					{
						dirCSGetInfoResp5 = this;
						num = 2;
					}
					break;
				case 5:
					dirCSGetInfoResp2 = dirCSGetInfoResp3;
					obj2 = null;
					goto IL_00ac;
				case 6:
					{
						dirCSGetInfoResp.zoneInfo_ = (DirZoneInfo)obj;
						regZones_ = ((RepeatedField<DirZoneInfo>)(other.regZones_)).Clone();
						grayZones_ = ((RepeatedField<DirZoneInfo>)(other.grayZones_)).Clone();
						isIosTishen_ = other.isIosTishen_;
						isWhiteList_ = other.isWhiteList_;
						cdnVersion_ = other.cdnVersion_;
						showZoneList_ = other.showZoneList_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ac:
					obj3 = obj2;
					dirCSGetInfoResp4 = dirCSGetInfoResp2;
					num = 3;
					break;
					IL_00d3:
					obj = obj4;
					dirCSGetInfoResp = dirCSGetInfoResp6;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetInfoResp Clone()
		{
			return new DirCSGetInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetInfoResp)(this)).Equals((DirCSGetInfoResp)(other as DirCSGetInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetInfoResp other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 18:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((DirCSGetInfoResp)(this)).ShowZoneList == ((DirCSGetInfoResp)(other)).ShowZoneList) ? 13 : 10);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 20:
					num = ((!((RepeatedField<DirZoneInfo>)(grayZones_)).Equals((RepeatedField<DirZoneInfo>)(other.grayZones_))) ? 3 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((((DirCSGetInfoResp)(this)).IsWhiteList == ((DirCSGetInfoResp)(other)).IsWhiteList) ? 2 : 14);
					break;
				case 21:
					return (byte)(0) != 0;
				case 5:
					num = ((((DirCSGetInfoResp)(this)).IsIosTishen == ((DirCSGetInfoResp)(other)).IsIosTishen) ? 12 : 21);
					break;
				case 19:
					num = ((((DirCSGetInfoResp)(this)).TotalZoneNum == ((DirCSGetInfoResp)(other)).TotalZoneNum) ? 11 : 17);
					break;
				case 0:
					num = ((other == this) ? 18 : 15);
					break;
				case 16:
					return (byte)(0) != 0;
				case 15:
					num = ((!object.Equals(((DirCSGetInfoResp)(this)).RetInfo, ((DirCSGetInfoResp)(other)).RetInfo)) ? 9 : 19);
					break;
				case 11:
					num = (object.Equals(((DirCSGetInfoResp)(this)).ZoneInfo, ((DirCSGetInfoResp)(other)).ZoneInfo) ? 1 : 7);
					break;
				case 1:
					num = ((!((RepeatedField<DirZoneInfo>)(regZones_)).Equals((RepeatedField<DirZoneInfo>)(other.regZones_))) ? 16 : 20);
					break;
				case 2:
					num = ((((DirCSGetInfoResp)(this)).CdnVersion != ((DirCSGetInfoResp)(other)).CdnVersion) ? 8 : 4);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (regZones_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (grayZones_.GetHashCode()));
					if (((DirCSGetInfoResp)(this)).IsIosTishen)
					{
						num = 12;
						continue;
					}
					goto IL_0175;
				case 14:
					num2 = ExprUtility.Xor((num2), (((DirCSGetInfoResp)(this)).TotalZoneNum.GetHashCode()));
					goto IL_012c;
				case 5:
					num2 = ExprUtility.Xor((num2), (((DirCSGetInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_0213;
				case 11:
					num2 ^= ((DirCSGetInfoResp)(this)).CdnVersion.GetHashCode();
					goto IL_00ae;
				case 10:
					num2 = ExprUtility.Xor((num2), (((DirCSGetInfoResp)(this)).ZoneInfo.GetHashCode()));
					goto IL_0277;
				case 13:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0213;
				case 1:
					if (((DirCSGetInfoResp)(this)).TotalZoneNum != 0)
					{
						num = 14;
						continue;
					}
					goto IL_012c;
				case 0:
					if (((DirCSGetInfoResp)(this)).IsWhiteList)
					{
						num = 2;
						continue;
					}
					goto IL_01ac;
				case 2:
					num2 = ExprUtility.Xor((num2), (((DirCSGetInfoResp)(this)).IsWhiteList.GetHashCode()));
					goto IL_01ac;
				case 15:
					if (((DirCSGetInfoResp)(this)).CdnVersion != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ae;
				case 3:
					if (zoneInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0277;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					num2 ^= ((DirCSGetInfoResp)(this)).IsIosTishen.GetHashCode();
					goto IL_0175;
				case 6:
					if (((DirCSGetInfoResp)(this)).ShowZoneList != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00fc;
				case 8:
					{
						num2 ^= ((DirCSGetInfoResp)(this)).ShowZoneList.GetHashCode();
						goto IL_00fc;
					}
					IL_00ae:
					num = 6;
					continue;
					IL_00fc:
					num = 13;
					continue;
					IL_0213:
					num = 1;
					continue;
					IL_01ac:
					num = 15;
					continue;
					IL_012c:
					num = 3;
					continue;
					IL_0175:
					num = 0;
					continue;
					IL_0277:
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
						goto __obf_state_301_default;
			__obf_state_301_0:
				if (_unknownFields != null)
				{
					goto __obf_state_301_7;
				}
				return;
			__obf_state_301_4:
				if (((DirCSGetInfoResp)(this)).ShowZoneList != 0)
				{
					goto __obf_state_301_11;
				}
				goto IL_0199;
			__obf_state_301_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSGetInfoResp)(this)).CdnVersion));
				goto IL_00b9;
			__obf_state_301_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSGetInfoResp)(this)).ZoneInfo));
				goto IL_0134;
			__obf_state_301_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_301_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSGetInfoResp)(this)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00a3;
			__obf_state_301_2:
				if (((DirCSGetInfoResp)(this)).TotalZoneNum != 0)
				{
					goto __obf_state_301_12;
				}
				goto IL_00c4;
			__obf_state_301_8:
				((RepeatedField<DirZoneInfo>)(regZones_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
				((RepeatedField<DirZoneInfo>)(grayZones_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_grayZones_codec));
				if (((DirCSGetInfoResp)(this)).IsIosTishen)
				{
					goto __obf_state_301_13;
				}
				goto IL_00a3;
			__obf_state_301_10:
				if (((DirCSGetInfoResp)(this)).IsWhiteList)
				{
					goto __obf_state_301_6;
				}
				goto IL_0237;
			__obf_state_301_9:
				if (zoneInfo_ != null)
				{
					goto __obf_state_301_3;
				}
				goto IL_0134;
			__obf_state_301_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSGetInfoResp)(this)).IsWhiteList ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0237;
			__obf_state_301_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetInfoResp)(this)).TotalZoneNum));
				goto IL_00c4;
			__obf_state_301_15:
				if (((DirCSGetInfoResp)(this)).CdnVersion != 0)
				{
					goto __obf_state_301_14;
				}
				goto IL_00b9;
			__obf_state_301_default:
				if (retInfo_ != null)
				{
					goto __obf_state_301_5;
				}
				goto IL_02e5;
			__obf_state_301_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetInfoResp)(this)).ShowZoneList));
				goto IL_0199;
			__obf_state_301_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSGetInfoResp)(this)).RetInfo));
					goto IL_02e5;
				}
			IL_0134:
				goto __obf_state_301_8;
			IL_02e5:
				goto __obf_state_301_2;
			IL_00b9:
				goto __obf_state_301_4;
			IL_0237:
				goto __obf_state_301_15;
			IL_0199:
				goto __obf_state_301_0;
			IL_00c4:
				goto __obf_state_301_9;
			IL_00a3:
				goto __obf_state_301_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0187;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSGetInfoResp)(this)).ZoneInfo));
					goto IL_00a8;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DirCSGetInfoResp)(this)).TotalZoneNum));
					goto IL_00eb;
				case 9:
					if (((DirCSGetInfoResp)(this)).ShowZoneList != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02bb;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (zoneInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00a8;
				case 6:
					num2 += 2;
					goto IL_021a;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((DirCSGetInfoResp)(this)).ShowZoneList))))));
					goto IL_02bb;
				case 4:
					if (((DirCSGetInfoResp)(this)).IsWhiteList)
					{
						num = 8;
						continue;
					}
					goto IL_004e;
				case 7:
					if (((DirCSGetInfoResp)(this)).TotalZoneNum != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00eb;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSGetInfoResp)(this)).RetInfo))));
					goto IL_0187;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((DirCSGetInfoResp)(this)).CdnVersion != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0119;
				case 15:
					num2 += ((RepeatedField<DirZoneInfo>)(regZones_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
					num2 += ((RepeatedField<DirZoneInfo>)(grayZones_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_grayZones_codec));
					if (((DirCSGetInfoResp)(this)).IsIosTishen)
					{
						num = 6;
						continue;
					}
					goto IL_021a;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((DirCSGetInfoResp)(this)).CdnVersion))));
					goto IL_0119;
				case 8:
					{
						num2 += 2;
						goto IL_004e;
					}
					IL_02bb:
					num = 5;
					continue;
					IL_0119:
					num = 9;
					continue;
					IL_00eb:
					num = 10;
					continue;
					IL_00a8:
					num = 15;
					continue;
					IL_004e:
					num = 1;
					continue;
					IL_021a:
					num = 4;
					continue;
					IL_0187:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_302_default;
			__obf_state_302_2:
				((DirCSGetInfoResp)(this)).CdnVersion = (((DirCSGetInfoResp)(other)).CdnVersion);
				goto IL_020c;
			__obf_state_302_13:
				((RetInfo)(((DirCSGetInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSGetInfoResp)(other)).RetInfo));
				goto IL_015f;
			__obf_state_302_9:
				if (zoneInfo_ == null)
				{
					goto __obf_state_302_17;
				}
				goto IL_0222;
			__obf_state_302_5:
				if (((DirCSGetInfoResp)(other)).CdnVersion != 0)
				{
					goto __obf_state_302_2;
				}
				goto IL_020c;
			__obf_state_302_3:
				((DirZoneInfo)(((DirCSGetInfoResp)(this)).ZoneInfo)).MergeFrom((DirZoneInfo)(((DirCSGetInfoResp)(other)).ZoneInfo));
				goto IL_02dc;
			__obf_state_302_12:
				if (((DirCSGetInfoResp)(other)).TotalZoneNum != 0)
				{
					goto __obf_state_302_6;
				}
				goto IL_00cd;
			__obf_state_302_15:
				if (((DirCSGetInfoResp)(other)).ShowZoneList != 0)
				{
					goto __obf_state_302_4;
				}
				goto IL_02b1;
			__obf_state_302_10:
				if (other.zoneInfo_ != null)
				{
					goto __obf_state_302_9;
				}
				goto IL_02dc;
			__obf_state_302_17:
				((DirCSGetInfoResp)(this)).ZoneInfo = (DirZoneInfo)(new DirZoneInfo());
				goto IL_0222;
			__obf_state_302_1:
				((RepeatedField<DirZoneInfo>)(regZones_)).Add((IEnumerable<DirZoneInfo>)(other.regZones_));
				((RepeatedField<DirZoneInfo>)(grayZones_)).Add((IEnumerable<DirZoneInfo>)(other.grayZones_));
				if (((DirCSGetInfoResp)(other)).IsIosTishen)
				{
					goto __obf_state_302_0;
				}
				goto IL_01d6;
			__obf_state_302_7:
				((DirCSGetInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e3;
			__obf_state_302_6:
				((DirCSGetInfoResp)(this)).TotalZoneNum = (((DirCSGetInfoResp)(other)).TotalZoneNum);
				goto IL_00cd;
			__obf_state_302_14:
				((DirCSGetInfoResp)(this)).IsWhiteList = ((((DirCSGetInfoResp)(other)).IsWhiteList ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007d;
			__obf_state_302_0:
				((DirCSGetInfoResp)(this)).IsIosTishen = ((((DirCSGetInfoResp)(other)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01d6;
			__obf_state_302_4:
				((DirCSGetInfoResp)(this)).ShowZoneList = (((DirCSGetInfoResp)(other)).ShowZoneList);
				goto IL_02b1;
			__obf_state_302_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_302_16;
				}
				goto IL_015f;
			__obf_state_302_11:
				if (((DirCSGetInfoResp)(other)).IsWhiteList)
				{
					goto __obf_state_302_14;
				}
				goto IL_007d;
			__obf_state_302_16:
				if (retInfo_ == null)
				{
					goto __obf_state_302_7;
				}
				goto IL_00e3;
			__obf_state_302_18:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007d:
				goto __obf_state_302_5;
			IL_00e3:
				goto __obf_state_302_13;
			IL_020c:
				goto __obf_state_302_15;
			IL_01d6:
				goto __obf_state_302_11;
			IL_0222:
				goto __obf_state_302_3;
			IL_02b1:
				goto __obf_state_302_18;
			IL_015f:
				goto __obf_state_302_12;
			IL_00cd:
				goto __obf_state_302_10;
			IL_02dc:
				goto __obf_state_302_1;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 15:
						if (num2 != (uint)72)
						{
							goto IL_0146;
						}
						num = 4;
						continue;
					case 21:
						num = ((num2 != (uint)64) ? 15 : 8);
						continue;
					case 3:
						num = ((num2 != (uint)(42)) ? 26 : 6);
						continue;
					case 26:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0146;
						}
						num = 16;
						continue;
					case 18:
						((DirCSGetInfoResp)(this)).IsWhiteList = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_03f3;
					case 4:
						((DirCSGetInfoResp)(this)).ShowZoneList = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSGetInfoResp)(this)).ZoneInfo));
						break;
					case 13:
						((DirCSGetInfoResp)(this)).TotalZoneNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						num = ((num2 != (uint)(10)) ? 7 : 0);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 24;
						continue;
					case 11:
						if (num2 != (uint)34)
						{
							goto IL_0146;
						}
						num = 5;
						continue;
					case 5:
						((RepeatedField<DirZoneInfo>)(regZones_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
						break;
					case 23:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 3 : 17);
						continue;
					case 7:
						if (num2 == (uint)16)
						{
							num = 13;
							continue;
						}
						goto IL_0146;
					case 16:
						((DirCSGetInfoResp)(this)).IsIosTishen = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 > (uint)34) ? 23 : 20);
						continue;
					case 8:
						((DirCSGetInfoResp)(this)).CdnVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 1:
						((DirCSGetInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_03f3;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSGetInfoResp)(this)).RetInfo));
						break;
					case 14:
						((DirCSGetInfoResp)(this)).ZoneInfo = (DirZoneInfo)(new DirZoneInfo());
						goto IL_0115;
					case 2:
						if (zoneInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_0115;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((RepeatedField<DirZoneInfo>)(grayZones_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_grayZones_codec));
						break;
					case 22:
						num = ((num2 == (uint)(26)) ? 2 : 11);
						continue;
					case 20:
						num = ((num2 > (uint)16) ? 22 : 25);
						continue;
					case 17:
						{
							num = ((num2 == (uint)56) ? 18 : 21);
							continue;
						}
						IL_0115:
						num = 9;
						continue;
						IL_0146:
						num = 19;
						continue;
						IL_03f3:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
