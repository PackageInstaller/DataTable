namespace Vcm.Protocol
{
	public sealed class DirCSEnterZoneResp : IMessage<DirCSEnterZoneResp>, IMessage, IEquatable<DirCSEnterZoneResp>, IDeepCloneable<DirCSEnterZoneResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSEnterZoneResp> _parser = new MessageParser<DirCSEnterZoneResp>(() => new DirCSEnterZoneResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ZoneInfoFieldNumber = 2;

		private DirPhysicalZoneAddr zoneInfo_;

		public const int RealIpListFieldNumber = 3;

		private string realIpList_;

		public const int IsIosTishenFieldNumber = 4;

		private bool isIosTishen_;

		public const int IsGrayFieldNumber = 5;

		private bool isGray_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSEnterZoneResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSEnterZoneResp.Descriptor;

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
		public DirPhysicalZoneAddr ZoneInfo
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
		public string RealIpList
		{
			get
			{
				return realIpList_;
			}
			set
			{
				realIpList_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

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
		public bool IsGray
		{
			get
			{
				return isGray_;
			}
			set
			{
				isGray_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneResp()
		{
			realIpList_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneResp(DirCSEnterZoneResp other)
		{
			int num = 1;
			DirCSEnterZoneResp dirCSEnterZoneResp5 = default;
			DirCSEnterZoneResp dirCSEnterZoneResp3 = default;
			DirCSEnterZoneResp dirCSEnterZoneResp4 = default;
			object obj3 = default;
			DirCSEnterZoneResp dirCSEnterZoneResp = default;
			object obj = default;
			while (true)
			{
				DirCSEnterZoneResp dirCSEnterZoneResp6;
				object obj4;
				DirCSEnterZoneResp dirCSEnterZoneResp2;
				object obj2;
				switch (num)
				{
				case 4:
					dirCSEnterZoneResp6 = dirCSEnterZoneResp5;
					obj4 = ((DirPhysicalZoneAddr)(other.zoneInfo_)).Clone();
					goto IL_00ca;
				case 2:
					dirCSEnterZoneResp6 = dirCSEnterZoneResp5;
					obj4 = null;
					goto IL_00ca;
				case 3:
					dirCSEnterZoneResp2 = dirCSEnterZoneResp3;
					obj2 = null;
					goto IL_00a3;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						dirCSEnterZoneResp3 = this;
						num = 3;
					}
					else
					{
						dirCSEnterZoneResp3 = this;
						num = 0;
					}
					break;
				case 6:
					dirCSEnterZoneResp4.retInfo_ = (RetInfo)obj3;
					if (other.zoneInfo_ == null)
					{
						dirCSEnterZoneResp5 = this;
						num = 2;
					}
					else
					{
						dirCSEnterZoneResp5 = this;
						num = 4;
					}
					break;
				case 0:
					dirCSEnterZoneResp2 = dirCSEnterZoneResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a3;
				case 5:
					{
						dirCSEnterZoneResp.zoneInfo_ = (DirPhysicalZoneAddr)obj;
						realIpList_ = other.realIpList_;
						isIosTishen_ = other.isIosTishen_;
						isGray_ = other.isGray_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a3:
					obj3 = obj2;
					dirCSEnterZoneResp4 = dirCSEnterZoneResp2;
					num = 6;
					break;
					IL_00ca:
					obj = obj4;
					dirCSEnterZoneResp = dirCSEnterZoneResp6;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneResp Clone()
		{
			return new DirCSEnterZoneResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSEnterZoneResp)(this)).Equals((DirCSEnterZoneResp)(other as DirCSEnterZoneResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSEnterZoneResp other)
		{
			int num = ((other == null) ? 0 : 12);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((DirCSEnterZoneResp)(this)).IsGray != ((DirCSEnterZoneResp)(other)).IsGray) ? 10 : 7);
					break;
				case 11:
					return (byte)(1) != 0;
				case 5:
					num = ((((DirCSEnterZoneResp)(this)).RealIpList != ((DirCSEnterZoneResp)(other)).RealIpList) ? 13 : 9);
					break;
				case 1:
					num = (object.Equals(((DirCSEnterZoneResp)(this)).RetInfo, ((DirCSEnterZoneResp)(other)).RetInfo) ? 4 : 2);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (object.Equals(((DirCSEnterZoneResp)(this)).ZoneInfo, ((DirCSEnterZoneResp)(other)).ZoneInfo) ? 5 : 8);
					break;
				case 12:
					num = ((other != this) ? 1 : 11);
					break;
				case 9:
					num = ((((DirCSEnterZoneResp)(this)).IsIosTishen == ((DirCSEnterZoneResp)(other)).IsIosTishen) ? 6 : 3);
					break;
				case 7:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (((DirCSEnterZoneResp)(this)).IsIosTishen.GetHashCode()));
					goto IL_01b6;
				case 0:
					num2 ^= ((DirCSEnterZoneResp)(this)).IsGray.GetHashCode();
					goto IL_01ab;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_009b;
				case 1:
					num2 ^= ((DirCSEnterZoneResp)(this)).RetInfo.GetHashCode();
					goto IL_009b;
				case 5:
					num2 ^= ((DirCSEnterZoneResp)(this)).ZoneInfo.GetHashCode();
					goto IL_003e;
				case 8:
					num2 ^= ((DirCSEnterZoneResp)(this)).RealIpList.GetHashCode();
					goto IL_0195;
				case 10:
					if (zoneInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_003e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((DirCSEnterZoneResp)(this)).IsIosTishen)
					{
						num = 7;
						continue;
					}
					goto IL_01b6;
				case 9:
					if (((DirCSEnterZoneResp)(this)).RealIpList.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0195;
				case 6:
					{
						if (((DirCSEnterZoneResp)(this)).IsGray)
						{
							num = 0;
							continue;
						}
						goto IL_01ab;
					}
					IL_01b6:
					num = 6;
					continue;
					IL_009b:
					num = 10;
					continue;
					IL_01ab:
					num = 11;
					continue;
					IL_0195:
					num = 4;
					continue;
					IL_003e:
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
						goto __obf_state_309_default;
			__obf_state_309_10:
				if (zoneInfo_ != null)
				{
					goto __obf_state_309_5;
				}
				goto IL_021e;
			__obf_state_309_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSEnterZoneResp)(this)).ZoneInfo));
				goto IL_021e;
			__obf_state_309_11:
				if (_unknownFields != null)
				{
					goto __obf_state_309_0;
				}
				return;
			__obf_state_309_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_309_default:
				if (retInfo_ != null)
				{
					goto __obf_state_309_6;
				}
				goto IL_0056;
			__obf_state_309_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSEnterZoneResp)(this)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00bf;
			__obf_state_309_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSEnterZoneResp)(this)).IsGray ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00ca;
			__obf_state_309_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirCSEnterZoneResp)(this)).RealIpList));
				goto IL_00e5;
			__obf_state_309_1:
				if (((DirCSEnterZoneResp)(this)).IsIosTishen)
				{
					goto __obf_state_309_7;
				}
				goto IL_00bf;
			__obf_state_309_9:
				if (((DirCSEnterZoneResp)(this)).IsGray)
				{
					goto __obf_state_309_4;
				}
				goto IL_00ca;
			__obf_state_309_2:
				if (((DirCSEnterZoneResp)(this)).RealIpList.Length != 0)
				{
					goto __obf_state_309_8;
				}
				goto IL_00e5;
			__obf_state_309_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSEnterZoneResp)(this)).RetInfo));
					goto IL_0056;
				}
			IL_021e:
				goto __obf_state_309_2;
			IL_00e5:
				goto __obf_state_309_1;
			IL_00ca:
				goto __obf_state_309_11;
			IL_00bf:
				goto __obf_state_309_9;
			IL_0056:
				goto __obf_state_309_10;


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
				case 7:
					if (((DirCSEnterZoneResp)(this)).IsGray)
					{
						num = 4;
						continue;
					}
					goto IL_00ec;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_01f0;
				case 0:
					if (((DirCSEnterZoneResp)(this)).IsIosTishen)
					{
						num = 6;
						continue;
					}
					goto IL_01b3;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((DirCSEnterZoneResp)(this)).RealIpList))))));
					goto IL_010b;
				case 9:
					if (((DirCSEnterZoneResp)(this)).RealIpList.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_010b;
				case 6:
					num2 += 2;
					goto IL_01b3;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSEnterZoneResp)(this)).RetInfo))));
					goto IL_01f0;
				case 4:
					num2 += 2;
					goto IL_00ec;
				case 11:
					if (zoneInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00a9;
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 10:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSEnterZoneResp)(this)).ZoneInfo));
						goto IL_00a9;
					}
					IL_00ec:
					num = 8;
					continue;
					IL_00a9:
					num = 9;
					continue;
					IL_01f0:
					num = 11;
					continue;
					IL_010b:
					num = 0;
					continue;
					IL_01b3:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSEnterZoneResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_310_default;
			__obf_state_310_14:
				((DirCSEnterZoneResp)(this)).IsGray = ((((DirCSEnterZoneResp)(other)).IsGray ? ((byte)1) : ((byte)0))) != 0;
				goto IL_021e;
			__obf_state_310_12:
				((DirCSEnterZoneResp)(this)).RealIpList = (string)(((DirCSEnterZoneResp)(other)).RealIpList);
				goto IL_012c;
			__obf_state_310_11:
				((DirPhysicalZoneAddr)(((DirCSEnterZoneResp)(this)).ZoneInfo)).MergeFrom((DirPhysicalZoneAddr)(((DirCSEnterZoneResp)(other)).ZoneInfo));
				goto IL_0213;
			__obf_state_310_3:
				if (((DirCSEnterZoneResp)(other)).IsIosTishen)
				{
					goto __obf_state_310_5;
				}
				goto IL_0229;
			__obf_state_310_7:
				if (other.zoneInfo_ != null)
				{
					goto __obf_state_310_0;
				}
				goto IL_0213;
			__obf_state_310_10:
				((RetInfo)(((DirCSEnterZoneResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSEnterZoneResp)(other)).RetInfo));
				goto IL_0121;
			__obf_state_310_5:
				((DirCSEnterZoneResp)(this)).IsIosTishen = ((((DirCSEnterZoneResp)(other)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0229;
			__obf_state_310_9:
				if (((DirCSEnterZoneResp)(other)).IsGray)
				{
					goto __obf_state_310_14;
				}
				goto IL_021e;
			__obf_state_310_1:
				if (((DirCSEnterZoneResp)(other)).RealIpList.Length != 0)
				{
					goto __obf_state_310_12;
				}
				goto IL_012c;
			__obf_state_310_8:
				if (retInfo_ == null)
				{
					goto __obf_state_310_6;
				}
				goto IL_01fd;
			__obf_state_310_0:
				if (zoneInfo_ == null)
				{
					goto __obf_state_310_13;
				}
				goto IL_010b;
			__obf_state_310_13:
				((DirCSEnterZoneResp)(this)).ZoneInfo = (DirPhysicalZoneAddr)(new DirPhysicalZoneAddr());
				goto IL_010b;
			__obf_state_310_6:
				((DirCSEnterZoneResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01fd;
			__obf_state_310_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_310_8;
				}
				goto IL_0121;
			__obf_state_310_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0229:
				goto __obf_state_310_9;
			IL_010b:
				goto __obf_state_310_11;
			IL_0213:
				goto __obf_state_310_1;
			IL_01fd:
				goto __obf_state_310_10;
			IL_012c:
				goto __obf_state_310_3;
			IL_0121:
				goto __obf_state_310_7;
			IL_021e:
				goto __obf_state_310_2;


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
					case 15:
						((DirCSEnterZoneResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_019c;
					case 5:
						((DirCSEnterZoneResp)(this)).IsIosTishen = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 10:
						if (zoneInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_01f4;
					default:
						num = ((num2 > (uint)18) ? 14 : 1);
						continue;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSEnterZoneResp)(this)).ZoneInfo));
						break;
					case 13:
						((DirCSEnterZoneResp)(this)).IsGray = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						((DirCSEnterZoneResp)(this)).RealIpList = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_00f0;
						}
						num = 13;
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 1:
						num = ((num2 == (uint)(10)) ? 6 : 3);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSEnterZoneResp)(this)).RetInfo));
						break;
					case 14:
						num = ((num2 != (uint)(26)) ? 7 : 2);
						continue;
					case 11:
						((DirCSEnterZoneResp)(this)).ZoneInfo = (DirPhysicalZoneAddr)(new DirPhysicalZoneAddr());
						goto IL_01f4;
					case 6:
						if (retInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_019c;
					case 3:
						if (num2 != (uint)18)
						{
							goto IL_00f0;
						}
						num = 10;
						continue;
					case 7:
						num = ((num2 != (uint)32) ? 16 : 5);
						continue;
					case 4:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_01f4:
						num = 12;
						continue;
						IL_019c:
						num = 0;
						continue;
						IL_00f0:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
