namespace Vcm.Protocol
{
	public sealed class ZoneHeartBeatResp : IMessage<ZoneHeartBeatResp>, IMessage, IEquatable<ZoneHeartBeatResp>, IDeepCloneable<ZoneHeartBeatResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneHeartBeatResp> _parser = new MessageParser<ZoneHeartBeatResp>(() => new ZoneHeartBeatResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SvrTimeFieldNumber = 2;

		private ulong svrTime_;

		public const int RandSeedFieldNumber = 3;

		private int randSeed_;

		public const int ClientCdnVersionFieldNumber = 4;

		private uint clientCdnVersion_;

		public const int ApkVersionFieldNumber = 5;

		private uint apkVersion_;

		public const int FixVersionFieldNumber = 6;

		private uint fixVersion_;

		public const int ClientUserDataFieldNumber = 7;

		private uint clientUserData_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneHeartBeatResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneHeartBeatResp.Descriptor;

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
		public ulong SvrTime
		{
			get
			{
				return svrTime_;
			}
			set
			{
				svrTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandSeed
		{
			get
			{
				return randSeed_;
			}
			set
			{
				randSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ClientCdnVersion
		{
			get
			{
				return clientCdnVersion_;
			}
			set
			{
				clientCdnVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ApkVersion
		{
			get
			{
				return apkVersion_;
			}
			set
			{
				apkVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint FixVersion
		{
			get
			{
				return fixVersion_;
			}
			set
			{
				fixVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ClientUserData
		{
			get
			{
				return clientUserData_;
			}
			set
			{
				clientUserData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatResp(ZoneHeartBeatResp other)
		{
			int num = 2;
			ZoneHeartBeatResp zoneHeartBeatResp3 = default;
			ZoneHeartBeatResp zoneHeartBeatResp = default;
			object obj = default;
			while (true)
			{
				ZoneHeartBeatResp zoneHeartBeatResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneHeartBeatResp3 = this;
						num = 1;
					}
					else
					{
						zoneHeartBeatResp3 = this;
						num = 3;
					}
					break;
				case 1:
					zoneHeartBeatResp2 = zoneHeartBeatResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneHeartBeatResp2 = zoneHeartBeatResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneHeartBeatResp.retInfo_ = (RetInfo)obj;
						svrTime_ = other.svrTime_;
						randSeed_ = other.randSeed_;
						clientCdnVersion_ = other.clientCdnVersion_;
						apkVersion_ = other.apkVersion_;
						fixVersion_ = other.fixVersion_;
						clientUserData_ = other.clientUserData_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneHeartBeatResp = zoneHeartBeatResp2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneHeartBeatResp Clone()
		{
			return new ZoneHeartBeatResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneHeartBeatResp)(this)).Equals((ZoneHeartBeatResp)(other as ZoneHeartBeatResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneHeartBeatResp other)
		{
			int num = ((other != null) ? 7 : 12);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneHeartBeatResp)(this)).ApkVersion == ((ZoneHeartBeatResp)(other)).ApkVersion) ? 0 : 16);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((ZoneHeartBeatResp)(this)).ClientCdnVersion != ((ZoneHeartBeatResp)(other)).ClientCdnVersion) ? 6 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneHeartBeatResp)(this)).RandSeed == ((ZoneHeartBeatResp)(other)).RandSeed) ? 8 : 9);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((ZoneHeartBeatResp)(this)).SvrTime == ((ZoneHeartBeatResp)(other)).SvrTime) ? 15 : 17);
					break;
				case 17:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneHeartBeatResp)(this)).FixVersion != ((ZoneHeartBeatResp)(other)).FixVersion) ? 3 : 4);
					break;
				case 16:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneHeartBeatResp)(this)).RetInfo, ((ZoneHeartBeatResp)(other)).RetInfo)) ? 11 : 13);
					break;
				case 7:
					num = ((other == this) ? 1 : 10);
					break;
				case 4:
					num = ((((ZoneHeartBeatResp)(this)).ClientUserData == ((ZoneHeartBeatResp)(other)).ClientUserData) ? 14 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((ZoneHeartBeatResp)(this)).RandSeed != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0224;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneHeartBeatResp)(this)).RandSeed.GetHashCode()));
					goto IL_0224;
				case 11:
					if (((ZoneHeartBeatResp)(this)).ClientCdnVersion != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01cd;
				case 15:
					num2 ^= ((ZoneHeartBeatResp)(this)).SvrTime.GetHashCode();
					goto IL_018d;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_011b;
				case 9:
					num2 ^= ((ZoneHeartBeatResp)(this)).ClientUserData.GetHashCode();
					goto IL_00d2;
				case 10:
					if (((ZoneHeartBeatResp)(this)).SvrTime != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_018d;
				case 1:
					if (((ZoneHeartBeatResp)(this)).FixVersion != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0078;
				case 4:
					num2 ^= ((ZoneHeartBeatResp)(this)).RetInfo.GetHashCode();
					goto IL_011b;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					if (((ZoneHeartBeatResp)(this)).ApkVersion != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0257;
				case 3:
					num2 ^= ((ZoneHeartBeatResp)(this)).FixVersion.GetHashCode();
					goto IL_0078;
				case 7:
					num2 ^= ((ZoneHeartBeatResp)(this)).ApkVersion.GetHashCode();
					goto IL_0257;
				case 12:
					num2 ^= ((ZoneHeartBeatResp)(this)).ClientCdnVersion.GetHashCode();
					goto IL_01cd;
				case 13:
					{
						if (((ZoneHeartBeatResp)(this)).ClientUserData != 0)
						{
							num = 9;
							continue;
						}
						goto IL_00d2;
					}
					IL_01cd:
					num = 14;
					continue;
					IL_0257:
					num = 1;
					continue;
					IL_0078:
					num = 13;
					continue;
					IL_00d2:
					num = 2;
					continue;
					IL_0224:
					num = 11;
					continue;
					IL_011b:
					num = 10;
					continue;
					IL_018d:
					num = 8;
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
						goto __obf_state_495_default;
			__obf_state_495_default:
				if (retInfo_ != null)
				{
					goto __obf_state_495_6;
				}
				goto IL_0214;
			__obf_state_495_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneHeartBeatResp)(this)).ApkVersion));
				goto IL_027a;
			__obf_state_495_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_495_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneHeartBeatResp)(this)).RetInfo));
				goto IL_0214;
			__obf_state_495_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneHeartBeatResp)(this)).SvrTime));
				goto IL_023e;
			__obf_state_495_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneHeartBeatResp)(this)).ClientUserData));
				goto IL_014b;
			__obf_state_495_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneHeartBeatResp)(this)).FixVersion));
				goto IL_0285;
			__obf_state_495_3:
				if (((ZoneHeartBeatResp)(this)).FixVersion != 0)
				{
					goto __obf_state_495_12;
				}
				goto IL_0285;
			__obf_state_495_5:
				if (((ZoneHeartBeatResp)(this)).ClientUserData != 0)
				{
					goto __obf_state_495_4;
				}
				goto IL_014b;
			__obf_state_495_11:
				if (((ZoneHeartBeatResp)(this)).SvrTime != 0L)
				{
					goto __obf_state_495_15;
				}
				goto IL_023e;
			__obf_state_495_0:
				if (_unknownFields != null)
				{
					goto __obf_state_495_8;
				}
				return;
			__obf_state_495_2:
				if (((ZoneHeartBeatResp)(this)).ApkVersion != 0)
				{
					goto __obf_state_495_7;
				}
				goto IL_027a;
			__obf_state_495_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneHeartBeatResp)(this)).RandSeed));
				goto IL_0140;
			__obf_state_495_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ZoneHeartBeatResp)(this)).ClientCdnVersion));
				goto IL_00d9;
			__obf_state_495_13:
				if (((ZoneHeartBeatResp)(this)).ClientCdnVersion != 0)
				{
					goto __obf_state_495_9;
				}
				goto IL_00d9;
			__obf_state_495_1:
				{
					if (((ZoneHeartBeatResp)(this)).RandSeed != 0)
					{
						goto __obf_state_495_14;
					}
					goto IL_0140;
				}
			IL_023e:
				goto __obf_state_495_1;
			IL_00d9:
				goto __obf_state_495_2;
			IL_0140:
				goto __obf_state_495_13;
			IL_027a:
				goto __obf_state_495_3;
			IL_0214:
				goto __obf_state_495_11;
			IL_0285:
				goto __obf_state_495_5;
			IL_014b:
				goto __obf_state_495_0;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 0:
					if (((ZoneHeartBeatResp)(this)).ClientUserData != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((ZoneHeartBeatResp)(this)).ClientCdnVersion))));
					goto IL_0096;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt32Size((((ZoneHeartBeatResp)(this)).ClientUserData))));
					goto IL_0071;
				case 13:
					if (((ZoneHeartBeatResp)(this)).ApkVersion != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00a1;
				case 15:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((ZoneHeartBeatResp)(this)).RandSeed != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0263;
				case 5:
					if (((ZoneHeartBeatResp)(this)).FixVersion != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0051;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ZoneHeartBeatResp)(this)).SvrTime));
					goto IL_01d2;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneHeartBeatResp)(this)).RandSeed));
					goto IL_0263;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneHeartBeatResp)(this)).RetInfo))))));
					goto IL_024d;
				case 10:
					if (((ZoneHeartBeatResp)(this)).SvrTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_01d2;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((ZoneHeartBeatResp)(this)).ApkVersion));
					goto IL_00a1;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((ZoneHeartBeatResp)(this)).FixVersion))))));
					goto IL_0051;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_024d;
				case 11:
					{
						if (((ZoneHeartBeatResp)(this)).ClientCdnVersion != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0096;
					}
					IL_0096:
					num = 13;
					continue;
					IL_024d:
					num = 10;
					continue;
					IL_01d2:
					num = 1;
					continue;
					IL_0051:
					num = 0;
					continue;
					IL_0263:
					num = 11;
					continue;
					IL_0071:
					num = 4;
					continue;
					IL_00a1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneHeartBeatResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_496_default;
			__obf_state_496_6:
				((ZoneHeartBeatResp)(this)).ClientUserData = (((ZoneHeartBeatResp)(other)).ClientUserData);
				goto IL_01e3;
			__obf_state_496_9:
				((RetInfo)(((ZoneHeartBeatResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneHeartBeatResp)(other)).RetInfo));
				goto IL_0214;
			__obf_state_496_15:
				((ZoneHeartBeatResp)(this)).ClientCdnVersion = (((ZoneHeartBeatResp)(other)).ClientCdnVersion);
				goto IL_00c5;
			__obf_state_496_8:
				((ZoneHeartBeatResp)(this)).ApkVersion = (((ZoneHeartBeatResp)(other)).ApkVersion);
				goto IL_0246;
			__obf_state_496_11:
				if (((ZoneHeartBeatResp)(other)).SvrTime != 0L)
				{
					goto __obf_state_496_3;
				}
				goto IL_0269;
			__obf_state_496_16:
				((ZoneHeartBeatResp)(this)).FixVersion = (((ZoneHeartBeatResp)(other)).FixVersion);
				goto IL_0171;
			__obf_state_496_13:
				if (((ZoneHeartBeatResp)(other)).FixVersion != 0)
				{
					goto __obf_state_496_16;
				}
				goto IL_0171;
			__obf_state_496_4:
				if (((ZoneHeartBeatResp)(other)).ClientUserData != 0)
				{
					goto __obf_state_496_6;
				}
				goto IL_01e3;
			__obf_state_496_10:
				if (((ZoneHeartBeatResp)(other)).ClientCdnVersion != 0)
				{
					goto __obf_state_496_15;
				}
				goto IL_00c5;
			__obf_state_496_12:
				((ZoneHeartBeatResp)(this)).RandSeed = (((ZoneHeartBeatResp)(other)).RandSeed);
				goto IL_00d0;
			__obf_state_496_0:
				((ZoneHeartBeatResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_025e;
			__obf_state_496_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_496_2;
				}
				goto IL_0214;
			__obf_state_496_3:
				((ZoneHeartBeatResp)(this)).SvrTime = (((ZoneHeartBeatResp)(other)).SvrTime);
				goto IL_0269;
			__obf_state_496_14:
				if (((ZoneHeartBeatResp)(other)).RandSeed != 0)
				{
					goto __obf_state_496_12;
				}
				goto IL_00d0;
			__obf_state_496_5:
				if (((ZoneHeartBeatResp)(other)).ApkVersion != 0)
				{
					goto __obf_state_496_8;
				}
				goto IL_0246;
			__obf_state_496_2:
				if (retInfo_ == null)
				{
					goto __obf_state_496_0;
				}
				goto IL_025e;
			__obf_state_496_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0246:
				goto __obf_state_496_13;
			IL_00c5:
				goto __obf_state_496_5;
			IL_025e:
				goto __obf_state_496_9;
			IL_00d0:
				goto __obf_state_496_10;
			IL_0214:
				goto __obf_state_496_11;
			IL_0171:
				goto __obf_state_496_4;
			IL_01e3:
				goto __obf_state_496_7;
			IL_0269:
				goto __obf_state_496_14;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 9 : 17);
						continue;
					case 3:
						if (num2 == (uint)(24))
						{
							num = 19;
							continue;
						}
						goto IL_0130;
					case 2:
						((ZoneHeartBeatResp)(this)).ClientUserData = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 8:
						num = ((num2 == (uint)32) ? 7 : 11);
						continue;
					case 10:
						num = ((num2 != (uint)(10)) ? 14 : 16);
						continue;
					case 11:
						if (num2 != (uint)(40))
						{
							goto IL_0130;
						}
						num = 6;
						continue;
					case 6:
						((ZoneHeartBeatResp)(this)).ApkVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 13:
						((ZoneHeartBeatResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_02ca;
					case 16:
						if (retInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_02ca;
					case 14:
						num = ((num2 != (uint)16) ? 3 : 12);
						continue;
					case 17:
						((ZoneHeartBeatResp)(this)).FixVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 19:
						((ZoneHeartBeatResp)(this)).RandSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneHeartBeatResp)(this)).RetInfo));
						break;
					case 7:
						((ZoneHeartBeatResp)(this)).ClientCdnVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if (num2 == (uint)56)
						{
							num = 2;
							continue;
						}
						goto IL_0130;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 15);
						continue;
					case 12:
						((ZoneHeartBeatResp)(this)).SvrTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 15:
						{
							num = ((num2 <= (uint)(40)) ? 8 : 4);
							continue;
						}
						IL_02ca:
						num = 18;
						continue;
						IL_0130:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
