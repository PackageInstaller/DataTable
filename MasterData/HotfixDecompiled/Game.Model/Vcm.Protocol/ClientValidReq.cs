namespace Vcm.Protocol
{
	public sealed class ClientValidReq : IMessage<ClientValidReq>, IMessage, IEquatable<ClientValidReq>, IDeepCloneable<ClientValidReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidReq> _parser = new MessageParser<ClientValidReq>(() => new ClientValidReq());

		private UnknownFieldSet _unknownFields;

		public const int ParamFieldNumber = 1;

		private DungeonParam param_;

		public const int FrameCountFieldNumber = 2;

		private int frameCount_;

		public const int FrameBuffFieldNumber = 3;

		private ByteString frameBuff_;

		public const int SettingFieldNumber = 4;

		private ClientValidSetting setting_;

		public const int NeedRespFieldNumber = 5;

		private bool needResp_;

		public const int IsZipFieldNumber = 6;

		private int isZip_;

		public const int ClientSegmentsFieldNumber = 7;

		private static readonly FieldCodec<FrameDataSegment> _repeated_clientSegments_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<FrameDataSegment>)(FrameDataSegment.Parser));

		private readonly RepeatedField<FrameDataSegment> clientSegments_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidReq.Descriptor;

		[DebuggerNonUserCode]
		public DungeonParam Param
		{
			get
			{
				return param_;
			}
			set
			{
				param_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FrameCount
		{
			get
			{
				return frameCount_;
			}
			set
			{
				frameCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString FrameBuff
		{
			get
			{
				return frameBuff_;
			}
			set
			{
				frameBuff_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ClientValidSetting Setting
		{
			get
			{
				return setting_;
			}
			set
			{
				setting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool NeedResp
		{
			get
			{
				return needResp_;
			}
			set
			{
				needResp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsZip
		{
			get
			{
				return isZip_;
			}
			set
			{
				isZip_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FrameDataSegment> ClientSegments => clientSegments_;

		[DebuggerNonUserCode]
		public ClientValidReq()
		{
			frameBuff_ = ByteString.Empty;
			clientSegments_ = new RepeatedField<FrameDataSegment>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ClientValidReq(ClientValidReq other)
		{
			int num = 1;
			ClientValidReq clientValidReq5 = default;
			ClientValidReq clientValidReq6 = default;
			object obj4 = default;
			ClientValidReq clientValidReq3 = default;
			ClientValidReq clientValidReq = default;
			object obj = default;
			while (true)
			{
				ClientValidReq clientValidReq4;
				object obj3;
				ClientValidReq clientValidReq2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.param_ == null)
					{
						clientValidReq5 = this;
						num = 5;
					}
					else
					{
						clientValidReq5 = this;
						num = 6;
					}
					break;
				case 6:
					clientValidReq4 = clientValidReq5;
					obj3 = ((DungeonParam)(other.param_)).Clone();
					goto IL_00b5;
				case 3:
					clientValidReq6.param_ = (DungeonParam)obj4;
					frameCount_ = other.frameCount_;
					frameBuff_ = other.frameBuff_;
					if (other.setting_ == null)
					{
						clientValidReq3 = this;
						num = 2;
					}
					else
					{
						clientValidReq3 = this;
						num = 4;
					}
					break;
				case 4:
					clientValidReq2 = clientValidReq3;
					obj2 = ((ClientValidSetting)(other.setting_)).Clone();
					goto IL_00dc;
				case 5:
					clientValidReq4 = clientValidReq5;
					obj3 = null;
					goto IL_00b5;
				case 2:
					clientValidReq2 = clientValidReq3;
					obj2 = null;
					goto IL_00dc;
				case 0:
					{
						clientValidReq.setting_ = (ClientValidSetting)obj;
						needResp_ = other.needResp_;
						isZip_ = other.isZip_;
						clientSegments_ = ((RepeatedField<FrameDataSegment>)(other.clientSegments_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00dc:
					obj = obj2;
					clientValidReq = clientValidReq2;
					num = 0;
					break;
					IL_00b5:
					obj4 = obj3;
					clientValidReq6 = clientValidReq4;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ClientValidReq Clone()
		{
			return new ClientValidReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidReq)(this)).Equals((ClientValidReq)(other as ClientValidReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidReq other)
		{
			int num = ((other == null) ? 11 : 7);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((!object.Equals(((ClientValidReq)(this)).Param, ((ClientValidReq)(other)).Param)) ? 9 : 12);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((((ClientValidReq)(this)).IsZip == ((ClientValidReq)(other)).IsZip) ? 2 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<FrameDataSegment>)(clientSegments_)).Equals((RepeatedField<FrameDataSegment>)(other.clientSegments_)) ? 0 : 4);
					break;
				case 7:
					num = ((other == this) ? 17 : 13);
					break;
				case 10:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 15:
					num = ((!(ByteString)(((ClientValidReq)(this)).FrameBuff) != (ByteString)(((ClientValidReq)(other)).FrameBuff)) ? 3 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((ClientValidReq)(this)).NeedResp == ((ClientValidReq)(other)).NeedResp) ? 14 : 1);
					break;
				case 12:
					num = ((((ClientValidReq)(this)).FrameCount == ((ClientValidReq)(other)).FrameCount) ? 15 : 5);
					break;
				case 17:
					return (byte)(1) != 0;
				case 3:
					num = ((!object.Equals(((ClientValidReq)(this)).Setting, ((ClientValidReq)(other)).Setting)) ? 16 : 6);
					break;
				case 0:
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
				case 8:
					num2 ^= ((ClientValidReq)(this)).Setting.GetHashCode();
					goto IL_0141;
				case 10:
					if (((ClientValidReq)(this)).IsZip != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0099;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ClientValidReq)(this)).IsZip.GetHashCode()));
					goto IL_0099;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (param_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00db;
				case 11:
					num2 ^= ((ClientValidReq)(this)).FrameBuff.GetHashCode();
					goto IL_0169;
				case 3:
					if (setting_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0141;
				case 4:
					num2 ^= clientSegments_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					if (((ClientValidReq)(this)).FrameCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01f4;
				case 12:
					if (((ClientValidReq)(this)).NeedResp)
					{
						num = 0;
						continue;
					}
					goto IL_0220;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ClientValidReq)(this)).FrameCount.GetHashCode()));
					goto IL_01f4;
				case 9:
					if (((ByteString)(((ClientValidReq)(this)).FrameBuff)).Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0169;
				case 2:
					num2 ^= ((ClientValidReq)(this)).Param.GetHashCode();
					goto IL_00db;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ClientValidReq)(this)).NeedResp.GetHashCode()));
						goto IL_0220;
					}
					IL_0220:
					num = 10;
					continue;
					IL_01f4:
					num = 9;
					continue;
					IL_0141:
					num = 12;
					continue;
					IL_0099:
					num = 4;
					continue;
					IL_0169:
					num = 3;
					continue;
					IL_00db:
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
						goto __obf_state_23_default;
			__obf_state_23_10:
				if (((ClientValidReq)(this)).FrameCount != 0)
				{
					goto __obf_state_23_13;
				}
				goto IL_00a2;
			__obf_state_23_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ClientValidReq)(this)).NeedResp ? ((byte)1) : ((byte)0))) != 0);
				goto IL_029a;
			__obf_state_23_0:
				if (setting_ != null)
				{
					goto __obf_state_23_4;
				}
				goto IL_00b7;
			__obf_state_23_12:
				((RepeatedField<FrameDataSegment>)(clientSegments_)).WriteTo(ref output, (FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_23_2;
				}
				return;
			__obf_state_23_8:
				if (((ClientValidReq)(this)).NeedResp)
				{
					goto __obf_state_23_11;
				}
				goto IL_029a;
			__obf_state_23_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidReq)(this)).Param));
				goto IL_0049;
			__obf_state_23_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidReq)(this)).FrameCount));
				goto IL_00a2;
			__obf_state_23_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ClientValidReq)(this)).FrameBuff));
				goto IL_0253;
			__obf_state_23_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidReq)(this)).Setting));
				goto IL_00b7;
			__obf_state_23_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_23_3:
				if (((ClientValidReq)(this)).IsZip != 0)
				{
					goto __obf_state_23_6;
				}
				goto IL_018d;
			__obf_state_23_9:
				if (((ByteString)(((ClientValidReq)(this)).FrameBuff)).Length != 0)
				{
					goto __obf_state_23_7;
				}
				goto IL_0253;
			__obf_state_23_default:
				if (param_ != null)
				{
					goto __obf_state_23_5;
				}
				goto IL_0049;
			__obf_state_23_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidReq)(this)).IsZip));
					goto IL_018d;
				}
			IL_00a2:
				goto __obf_state_23_9;
			IL_00b7:
				goto __obf_state_23_8;
			IL_018d:
				goto __obf_state_23_12;
			IL_0253:
				goto __obf_state_23_0;
			IL_0049:
				goto __obf_state_23_10;
			IL_029a:
				goto __obf_state_23_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((RepeatedField<FrameDataSegment>)(clientSegments_)).CalculateSize((FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientValidReq)(this)).FrameCount));
					goto IL_011e;
				case 8:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0129;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((ClientValidReq)(this)).FrameCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011e;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidReq)(this)).Setting))));
					goto IL_0258;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeBytesSize((ByteString)(((ClientValidReq)(this)).FrameBuff))));
					goto IL_01bb;
				case 12:
					if (((ByteString)(((ClientValidReq)(this)).FrameBuff)).Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01bb;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidReq)(this)).Param));
					goto IL_018a;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ClientValidReq)(this)).IsZip))));
					goto IL_0279;
				case 6:
					if (((ClientValidReq)(this)).NeedResp)
					{
						num = 8;
						continue;
					}
					goto IL_0129;
				default:
					num2 = 0;
					if (param_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_018a;
				case 9:
					if (((ClientValidReq)(this)).IsZip != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0279;
				case 3:
					{
						if (setting_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0258;
					}
					IL_0129:
					num = 9;
					continue;
					IL_0279:
					num = 2;
					continue;
					IL_018a:
					num = 10;
					continue;
					IL_011e:
					num = 12;
					continue;
					IL_01bb:
					num = 3;
					continue;
					IL_0258:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_24_default;
			__obf_state_24_14:
				((ClientValidReq)(this)).FrameBuff = (ByteString)(((ClientValidReq)(other)).FrameBuff);
				goto IL_01b8;
			__obf_state_24_1:
				((ClientValidReq)(this)).NeedResp = ((((ClientValidReq)(other)).NeedResp ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0193;
			__obf_state_24_7:
				if (other.setting_ != null)
				{
					goto __obf_state_24_15;
				}
				goto IL_00b6;
			__obf_state_24_16:
				((ClientValidReq)(this)).FrameCount = (((ClientValidReq)(other)).FrameCount);
				goto IL_01ce;
			__obf_state_24_2:
				if (((ClientValidReq)(other)).NeedResp)
				{
					goto __obf_state_24_1;
				}
				goto IL_0193;
			__obf_state_24_8:
				if (((ClientValidReq)(other)).IsZip != 0)
				{
					goto __obf_state_24_12;
				}
				goto IL_007d;
			__obf_state_24_0:
				((ClientValidReq)(this)).Param = (DungeonParam)(new DungeonParam());
				goto IL_013b;
			__obf_state_24_6:
				if (((ByteString)(((ClientValidReq)(other)).FrameBuff)).Length != 0)
				{
					goto __obf_state_24_14;
				}
				goto IL_01b8;
			__obf_state_24_12:
				((ClientValidReq)(this)).IsZip = (((ClientValidReq)(other)).IsZip);
				goto IL_007d;
			__obf_state_24_11:
				if (((ClientValidReq)(other)).FrameCount != 0)
				{
					goto __obf_state_24_16;
				}
				goto IL_01ce;
			__obf_state_24_13:
				((ClientValidReq)(this)).Setting = (ClientValidSetting)(new ClientValidSetting());
				goto IL_00ab;
			__obf_state_24_4:
				((ClientValidSetting)(((ClientValidReq)(this)).Setting)).MergeFrom((ClientValidSetting)(((ClientValidReq)(other)).Setting));
				goto IL_00b6;
			__obf_state_24_15:
				if (setting_ == null)
				{
					goto __obf_state_24_13;
				}
				goto IL_00ab;
			__obf_state_24_3:
				((DungeonParam)(((ClientValidReq)(this)).Param)).MergeFrom((DungeonParam)(((ClientValidReq)(other)).Param));
				goto IL_0253;
			__obf_state_24_default:
				if (other.param_ != null)
				{
					goto __obf_state_24_9;
				}
				goto IL_0253;
			__obf_state_24_9:
				if (param_ == null)
				{
					goto __obf_state_24_0;
				}
				goto IL_013b;
			__obf_state_24_10:
				{
					((RepeatedField<FrameDataSegment>)(clientSegments_)).Add((IEnumerable<FrameDataSegment>)(other.clientSegments_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01ce:
				goto __obf_state_24_6;
			IL_0253:
				goto __obf_state_24_11;
			IL_01b8:
				goto __obf_state_24_7;
			IL_00ab:
				goto __obf_state_24_4;
			IL_00b6:
				goto __obf_state_24_2;
			IL_013b:
				goto __obf_state_24_3;
			IL_0193:
				goto __obf_state_24_8;
			IL_007d:
				goto __obf_state_24_10;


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
				int num = 20;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (param_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_02cf;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_01e2;
						}
						num = 19;
						continue;
					case 13:
						if (setting_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0119;
					case 20:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 17);
						continue;
					case 11:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 21 : 2);
						continue;
					case 9:
						num = ((num2 != (uint)16) ? 12 : 3);
						continue;
					case 1:
						((ClientValidReq)(this)).Setting = (ClientValidSetting)(new ClientValidSetting());
						goto IL_0119;
					case 19:
						((ClientValidReq)(this)).NeedResp = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						((RepeatedField<FrameDataSegment>)(clientSegments_)).AddEntriesFrom(ref input, (FieldCodec<FrameDataSegment>)(_repeated_clientSegments_codec));
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidReq)(this)).Setting));
						break;
					case 21:
						((ClientValidReq)(this)).IsZip = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 == (uint)(10)) ? 10 : 9);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidReq)(this)).Param));
						break;
					case 14:
						num = ((num2 != (uint)34) ? 16 : 13);
						continue;
					case 2:
						if (num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 8;
							continue;
						}
						goto IL_01e2;
					case 7:
						num = ((num2 > (uint)(40)) ? 11 : 14);
						continue;
					case 12:
						if (num2 != (uint)(26))
						{
							goto IL_01e2;
						}
						num = 0;
						continue;
					case 0:
						((ClientValidReq)(this)).FrameBuff = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 15:
						((ClientValidReq)(this)).Param = (DungeonParam)(new DungeonParam());
						goto IL_02cf;
					case 3:
						{
							((ClientValidReq)(this)).FrameCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0119:
						num = 18;
						continue;
						IL_01e2:
						num = 4;
						continue;
						IL_02cf:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
