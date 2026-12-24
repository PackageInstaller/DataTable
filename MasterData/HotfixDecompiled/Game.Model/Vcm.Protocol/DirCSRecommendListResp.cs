namespace Vcm.Protocol
{
	public sealed class DirCSRecommendListResp : IMessage<DirCSRecommendListResp>, IMessage, IEquatable<DirCSRecommendListResp>, IDeepCloneable<DirCSRecommendListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSRecommendListResp> _parser = new MessageParser<DirCSRecommendListResp>(() => new DirCSRecommendListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RecommendZoneFieldNumber = 2;

		private static readonly FieldCodec<DirZoneInfo> _repeated_recommendZone_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> recommendZone_;

		public const int RegZonesFieldNumber = 3;

		private static readonly FieldCodec<DirZoneInfo> _repeated_regZones_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<DirZoneInfo>)(DirZoneInfo.Parser));

		private readonly RepeatedField<DirZoneInfo> regZones_;

		public const int IsIosTishenFieldNumber = 4;

		private bool isIosTishen_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSRecommendListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSRecommendListResp.Descriptor;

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
		public RepeatedField<DirZoneInfo> RecommendZone => recommendZone_;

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
		public DirCSRecommendListResp()
		{
			recommendZone_ = new RepeatedField<DirZoneInfo>();
			regZones_ = new RepeatedField<DirZoneInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DirCSRecommendListResp(DirCSRecommendListResp other)
		{
			int num = 0;
			DirCSRecommendListResp dirCSRecommendListResp3 = default;
			DirCSRecommendListResp dirCSRecommendListResp = default;
			object obj = default;
			while (true)
			{
				DirCSRecommendListResp dirCSRecommendListResp2;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSRecommendListResp2 = dirCSRecommendListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					dirCSRecommendListResp2 = dirCSRecommendListResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					{
						dirCSRecommendListResp.retInfo_ = (RetInfo)obj;
						recommendZone_ = ((RepeatedField<DirZoneInfo>)(other.recommendZone_)).Clone();
						regZones_ = ((RepeatedField<DirZoneInfo>)(other.regZones_)).Clone();
						isIosTishen_ = other.isIosTishen_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSRecommendListResp = dirCSRecommendListResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					dirCSRecommendListResp3 = this;
					num = 2;
				}
				else
				{
					dirCSRecommendListResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSRecommendListResp Clone()
		{
			return new DirCSRecommendListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSRecommendListResp)(this)).Equals((DirCSRecommendListResp)(other as DirCSRecommendListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSRecommendListResp other)
		{
			int num = ((other != null) ? 10 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!((RepeatedField<DirZoneInfo>)(regZones_)).Equals((RepeatedField<DirZoneInfo>)(other.regZones_))) ? 8 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((((DirCSRecommendListResp)(this)).IsIosTishen != ((DirCSRecommendListResp)(other)).IsIosTishen) ? 3 : 11);
					break;
				case 0:
					num = (object.Equals(((DirCSRecommendListResp)(this)).RetInfo, ((DirCSRecommendListResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 2:
					num = ((!((RepeatedField<DirZoneInfo>)(recommendZone_)).Equals((RepeatedField<DirZoneInfo>)(other.recommendZone_))) ? 4 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((other == this) ? 7 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 11:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((DirCSRecommendListResp)(this)).IsIosTishen.GetHashCode()));
					goto IL_0029;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 ^= ((DirCSRecommendListResp)(this)).RetInfo.GetHashCode();
					goto IL_0031;
				case 4:
					num2 ^= recommendZone_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (regZones_.GetHashCode()));
					if (((DirCSRecommendListResp)(this)).IsIosTishen)
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0029:
					num = 5;
					continue;
					IL_0031:
					num = 4;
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((DirCSRecommendListResp)(this)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0029;
				case 5:
					((RepeatedField<DirZoneInfo>)(recommendZone_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_recommendZone_codec));
					((RepeatedField<DirZoneInfo>)(regZones_)).WriteTo(ref output, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
					if (((DirCSRecommendListResp)(this)).IsIosTishen)
					{
						num = 4;
						continue;
					}
					goto IL_0029;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSRecommendListResp)(this)).RetInfo));
					break;
				case 0:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_0029:
					num = 3;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0026;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSRecommendListResp)(this)).RetInfo))));
					goto IL_0059;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0059;
				case 4:
					num2 += ((RepeatedField<DirZoneInfo>)(recommendZone_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_recommendZone_codec));
					num2 += ((RepeatedField<DirZoneInfo>)(regZones_)).CalculateSize((FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
					if (((DirCSRecommendListResp)(this)).IsIosTishen)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0026:
					num = 0;
					continue;
					IL_0059:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSRecommendListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_313_default;
			__obf_state_313_4:
				((RetInfo)(((DirCSRecommendListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSRecommendListResp)(other)).RetInfo));
				goto IL_00a4;
			__obf_state_313_1:
				((RepeatedField<DirZoneInfo>)(recommendZone_)).Add((IEnumerable<DirZoneInfo>)(other.recommendZone_));
				((RepeatedField<DirZoneInfo>)(regZones_)).Add((IEnumerable<DirZoneInfo>)(other.regZones_));
				if (((DirCSRecommendListResp)(other)).IsIosTishen)
				{
					goto __obf_state_313_2;
				}
				goto IL_00c8;
			__obf_state_313_2:
				((DirCSRecommendListResp)(this)).IsIosTishen = ((((DirCSRecommendListResp)(other)).IsIosTishen ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c8;
			__obf_state_313_6:
				((DirCSRecommendListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0032;
			__obf_state_313_5:
				if (retInfo_ == null)
				{
					goto __obf_state_313_6;
				}
				goto IL_0032;
			__obf_state_313_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_313_5;
				}
				goto IL_00a4;
			__obf_state_313_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c8:
				goto __obf_state_313_3;
			IL_0032:
				goto __obf_state_313_4;
			IL_00a4:
				goto __obf_state_313_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 11:
						((DirCSRecommendListResp)(this)).IsIosTishen = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSRecommendListResp)(this)).RetInfo));
						break;
					case 12:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 3);
						continue;
					default:
						num = ((num2 <= (uint)18) ? 9 : 12);
						continue;
					case 7:
						((RepeatedField<DirZoneInfo>)(regZones_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_regZones_codec));
						break;
					case 8:
						((RepeatedField<DirZoneInfo>)(recommendZone_)).AddEntriesFrom(ref input, (FieldCodec<DirZoneInfo>)(_repeated_recommendZone_codec));
						break;
					case 1:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_004f;
					case 9:
						num = ((num2 != (uint)(10)) ? 5 : 1);
						continue;
					case 3:
						if (num2 == (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_01c4;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((DirCSRecommendListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_004f;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 5:
						{
							if (num2 != (uint)18)
							{
								goto IL_01c4;
							}
							num = 8;
							continue;
						}
						IL_01c4:
						num = 6;
						continue;
						IL_004f:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
