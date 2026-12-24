namespace Vcm.Protocol
{
	public sealed class OssInfo : IMessage<OssInfo>, IMessage, IEquatable<OssInfo>, IDeepCloneable<OssInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<OssInfo> _parser = new MessageParser<OssInfo>(() => new OssInfo());

		private UnknownFieldSet _unknownFields;

		public const int ClientVersionFieldNumber = 1;

		private string clientVersion_ = "";

		public const int SysSofrwareFieldNumber = 2;

		private string sysSofrware_ = "";

		public const int SysHardwareFieldNumber = 3;

		private string sysHardware_ = "";

		public const int TelecomOperFieldNumber = 4;

		private string telecomOper_ = "";

		public const int NetworkFieldNumber = 5;

		private string network_ = "";

		public const int ScreenWidthFieldNumber = 6;

		private int screenWidth_;

		public const int ScreenHeightFieldNumber = 7;

		private int screenHeight_;

		public const int DensityFieldNumber = 8;

		private float density_;

		public const int RegChannelFieldNumber = 9;

		private string regChannel_ = "";

		public const int CpuFieldNumber = 10;

		private string cpu_ = "";

		public const int MemoryFieldNumber = 11;

		private string memory_ = "";

		public const int GlRenderFieldNumber = 12;

		private string glRender_ = "";

		public const int GlVersionFieldNumber = 13;

		private string glVersion_ = "";

		public const int DeviceIdFieldNumber = 14;

		private string deviceId_ = "";

		public const int IdfaFieldNumber = 15;

		private string idfa_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<OssInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => OssInfo.Descriptor;

		[DebuggerNonUserCode]
		public string ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SysSofrware
		{
			get
			{
				return sysSofrware_;
			}
			set
			{
				sysSofrware_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SysHardware
		{
			get
			{
				return sysHardware_;
			}
			set
			{
				sysHardware_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TelecomOper
		{
			get
			{
				return telecomOper_;
			}
			set
			{
				telecomOper_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Network
		{
			get
			{
				return network_;
			}
			set
			{
				network_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ScreenWidth
		{
			get
			{
				return screenWidth_;
			}
			set
			{
				screenWidth_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScreenHeight
		{
			get
			{
				return screenHeight_;
			}
			set
			{
				screenHeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float Density
		{
			get
			{
				return density_;
			}
			set
			{
				density_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string RegChannel
		{
			get
			{
				return regChannel_;
			}
			set
			{
				regChannel_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Cpu
		{
			get
			{
				return cpu_;
			}
			set
			{
				cpu_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Memory
		{
			get
			{
				return memory_;
			}
			set
			{
				memory_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string GlRender
		{
			get
			{
				return glRender_;
			}
			set
			{
				glRender_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string GlVersion
		{
			get
			{
				return glVersion_;
			}
			set
			{
				glVersion_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string DeviceId
		{
			get
			{
				return deviceId_;
			}
			set
			{
				deviceId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Idfa
		{
			get
			{
				return idfa_;
			}
			set
			{
				idfa_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public OssInfo()
		{
		}

		[DebuggerNonUserCode]
		public OssInfo(OssInfo other)
			: this()
		{
			clientVersion_ = other.clientVersion_;
			sysSofrware_ = other.sysSofrware_;
			sysHardware_ = other.sysHardware_;
			telecomOper_ = other.telecomOper_;
			network_ = other.network_;
			screenWidth_ = other.screenWidth_;
			screenHeight_ = other.screenHeight_;
			density_ = other.density_;
			regChannel_ = other.regChannel_;
			cpu_ = other.cpu_;
			memory_ = other.memory_;
			glRender_ = other.glRender_;
			glVersion_ = other.glVersion_;
			deviceId_ = other.deviceId_;
			idfa_ = other.idfa_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public OssInfo Clone()
		{
			return new OssInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((OssInfo)(this)).Equals((OssInfo)(other as OssInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(OssInfo other)
		{
			int num = ((other == null) ? 2 : 26);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((!(((OssInfo)(this)).DeviceId != ((OssInfo)(other)).DeviceId)) ? 13 : 28);
					break;
				case 31:
					num = ((((OssInfo)(this)).ScreenWidth != ((OssInfo)(other)).ScreenWidth) ? 4 : 19);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((OssInfo)(this)).ClientVersion != ((OssInfo)(other)).ClientVersion) ? 0 : 7);
					break;
				case 8:
					num = ((((OssInfo)(this)).Memory != ((OssInfo)(other)).Memory) ? 18 : 12);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 23:
					num = ((!(((OssInfo)(this)).RegChannel != ((OssInfo)(other)).RegChannel)) ? 25 : 33);
					break;
				case 5:
					return (byte)(0) != 0;
				case 15:
					num = ((((OssInfo)(this)).TelecomOper != ((OssInfo)(other)).TelecomOper) ? 29 : 20);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 12:
					num = ((!(((OssInfo)(this)).GlRender != ((OssInfo)(other)).GlRender)) ? 30 : 6);
					break;
				case 19:
					num = ((((OssInfo)(this)).ScreenHeight == ((OssInfo)(other)).ScreenHeight) ? 24 : 16);
					break;
				case 30:
					num = ((((OssInfo)(this)).GlVersion != ((OssInfo)(other)).GlVersion) ? 5 : 14);
					break;
				case 21:
					num = ((((OssInfo)(this)).SysHardware != ((OssInfo)(other)).SysHardware) ? 1 : 15);
					break;
				case 22:
					return (byte)(0) != 0;
				case 26:
					num = ((other == this) ? 9 : 3);
					break;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					return (byte)(0) != 0;
				case 24:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((OssInfo)(this)).Density, ((OssInfo)(other)).Density)) ? 17 : 23);
					break;
				case 7:
					num = ((((OssInfo)(this)).SysSofrware != ((OssInfo)(other)).SysSofrware) ? 22 : 21);
					break;
				case 13:
					num = ((!(((OssInfo)(this)).Idfa != ((OssInfo)(other)).Idfa)) ? 32 : 10);
					break;
				case 20:
					num = ((!(((OssInfo)(this)).Network != ((OssInfo)(other)).Network)) ? 31 : 27);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					num = ((!(((OssInfo)(this)).Cpu != ((OssInfo)(other)).Cpu)) ? 8 : 11);
					break;
				case 16:
					return (byte)(0) != 0;
				case 32:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 22;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((OssInfo)(this)).Memory.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_03c0;
				case 25:
					if (((OssInfo)(this)).Density != 1913848805)
					{
						num = 24;
						continue;
					}
					goto IL_0368;
				case 30:
					if (((OssInfo)(this)).ScreenWidth != 0)
					{
						num = 23;
						continue;
					}
					goto IL_033c;
				case 3:
					num2 ^= ((OssInfo)(this)).SysSofrware.GetHashCode();
					goto IL_051e;
				case 9:
					if (((OssInfo)(this)).GlVersion.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0453;
				case 13:
					if (((OssInfo)(this)).DeviceId.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_042a;
				case 4:
					num2 ^= ((OssInfo)(this)).Memory.GetHashCode();
					goto IL_03c0;
				case 29:
					if (((OssInfo)(this)).GlRender.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_04c5;
				case 26:
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 28:
					if (((OssInfo)(this)).Cpu.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0480;
				case 17:
					num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).GlVersion.GetHashCode()));
					goto IL_0453;
				case 19:
					if (((OssInfo)(this)).Network.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_025d;
				case 23:
					num2 ^= ((OssInfo)(this)).ScreenWidth.GetHashCode();
					goto IL_033c;
				case 27:
					num2 ^= ((OssInfo)(this)).RegChannel.GetHashCode();
					goto IL_0268;
				case 12:
					if (((OssInfo)(this)).Idfa.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01ad;
				case 10:
					num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).DeviceId.GetHashCode()));
					goto IL_042a;
				case 20:
					num2 ^= ((OssInfo)(this)).Network.GetHashCode();
					goto IL_025d;
				default:
					num2 = 1;
					if (((OssInfo)(this)).ClientVersion.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_013c;
				case 11:
					if (((OssInfo)(this)).TelecomOper.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0331;
				case 5:
					num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).GlRender.GetHashCode()));
					goto IL_04c5;
				case 15:
					if (((OssInfo)(this)).SysSofrware.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_051e;
				case 6:
					if (((OssInfo)(this)).ScreenHeight != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02b9;
				case 18:
					num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).ClientVersion.GetHashCode()));
					goto IL_013c;
				case 0:
					num2 ^= ((OssInfo)(this)).ScreenHeight.GetHashCode();
					goto IL_02b9;
				case 14:
					num2 ^= ((OssInfo)(this)).TelecomOper.GetHashCode();
					goto IL_0331;
				case 31:
					num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).Cpu.GetHashCode()));
					goto IL_0480;
				case 24:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((OssInfo)(this)).Density);
					goto IL_0368;
				case 2:
					num2 ^= ((OssInfo)(this)).SysHardware.GetHashCode();
					goto IL_04e7;
				case 16:
					if (((OssInfo)(this)).RegChannel.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0268;
				case 1:
					if (((OssInfo)(this)).SysHardware.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_04e7;
				case 8:
					{
						num2 = ExprUtility.Xor((num2), (((OssInfo)(this)).Idfa.GetHashCode()));
						goto IL_01ad;
					}
					IL_042a:
					num = 12;
					continue;
					IL_04e7:
					num = 11;
					continue;
					IL_02b9:
					num = 25;
					continue;
					IL_0453:
					num = 13;
					continue;
					IL_0331:
					num = 19;
					continue;
					IL_051e:
					num = 1;
					continue;
					IL_013c:
					num = 15;
					continue;
					IL_01ad:
					num = 26;
					continue;
					IL_0268:
					num = 28;
					continue;
					IL_025d:
					num = 30;
					continue;
					IL_033c:
					num = 6;
					continue;
					IL_0480:
					num = 7;
					continue;
					IL_03c0:
					num = 29;
					continue;
					IL_04c5:
					num = 9;
					continue;
					IL_0368:
					num = 16;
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
						goto __obf_state_60_default;
			__obf_state_60_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).ClientVersion));
				goto IL_059f;
			__obf_state_60_14:
				if (_unknownFields != null)
				{
					goto __obf_state_60_6;
				}
				return;
			__obf_state_60_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).SysHardware));
				goto IL_0465;
			__obf_state_60_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).GlRender));
				goto IL_0635;
			__obf_state_60_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).Network));
				goto IL_02a9;
			__obf_state_60_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssInfo)(this)).ScreenWidth));
				goto IL_031b;
			__obf_state_60_19:
				if (((OssInfo)(this)).ScreenHeight != 0)
				{
					goto __obf_state_60_26;
				}
				goto IL_052e;
			__obf_state_60_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).TelecomOper));
				goto IL_03f4;
			__obf_state_60_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).Memory));
				goto IL_05d5;
			__obf_state_60_29:
				if (((OssInfo)(this)).ScreenWidth != 0)
				{
					goto __obf_state_60_24;
				}
				goto IL_031b;
			__obf_state_60_9:
				if (((OssInfo)(this)).GlVersion.Length != 0)
				{
					goto __obf_state_60_3;
				}
				goto IL_0539;
			__obf_state_60_25:
				if (((OssInfo)(this)).RegChannel.Length != 0)
				{
					goto __obf_state_60_0;
				}
				goto IL_0413;
			__obf_state_60_15:
				if (((OssInfo)(this)).SysSofrware.Length != 0)
				{
					goto __obf_state_60_31;
				}
				goto IL_0137;
			__obf_state_60_default:
				if (((OssInfo)(this)).ClientVersion.Length != 0)
				{
					goto __obf_state_60_30;
				}
				goto IL_059f;
			__obf_state_60_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).RegChannel));
				goto IL_0413;
			__obf_state_60_22:
				if (((OssInfo)(this)).Idfa.Length != 0)
				{
					goto __obf_state_60_11;
				}
				goto IL_0544;
			__obf_state_60_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).DeviceId));
				goto IL_0640;
			__obf_state_60_20:
				if (((OssInfo)(this)).Network.Length != 0)
				{
					goto __obf_state_60_28;
				}
				goto IL_02a9;
			__obf_state_60_17:
				if (((OssInfo)(this)).Cpu.Length != 0)
				{
					goto __obf_state_60_23;
				}
				goto IL_047b;
			__obf_state_60_2:
				if (((OssInfo)(this)).DeviceId.Length != 0)
				{
					goto __obf_state_60_1;
				}
				goto IL_0640;
			__obf_state_60_4:
				if (((OssInfo)(this)).SysHardware.Length != 0)
				{
					goto __obf_state_60_16;
				}
				goto IL_0465;
			__obf_state_60_10:
				if (((OssInfo)(this)).TelecomOper.Length != 0)
				{
					goto __obf_state_60_21;
				}
				goto IL_03f4;
			__obf_state_60_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).Idfa));
				goto IL_0544;
			__obf_state_60_18:
				if (((OssInfo)(this)).Density != 1913848805)
				{
					goto __obf_state_60_8;
				}
				goto IL_017e;
			__obf_state_60_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).GlVersion));
				goto IL_0539;
			__obf_state_60_5:
				if (((OssInfo)(this)).GlRender.Length != 0)
				{
					goto __obf_state_60_7;
				}
				goto IL_0635;
			__obf_state_60_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).SysSofrware));
				goto IL_0137;
			__obf_state_60_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1442610990), (-1442610921)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((OssInfo)(this)).Density));
				goto IL_017e;
			__obf_state_60_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((OssInfo)(this)).Cpu));
				goto IL_047b;
			__obf_state_60_12:
				if (((OssInfo)(this)).Memory.Length != 0)
				{
					goto __obf_state_60_27;
				}
				goto IL_05d5;
			__obf_state_60_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssInfo)(this)).ScreenHeight));
				goto IL_052e;
			__obf_state_60_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_03f4:
				goto __obf_state_60_20;
			IL_017e:
				goto __obf_state_60_25;
			IL_052e:
				goto __obf_state_60_18;
			IL_031b:
				goto __obf_state_60_19;
			IL_047b:
				goto __obf_state_60_12;
			IL_02a9:
				goto __obf_state_60_29;
			IL_0640:
				goto __obf_state_60_22;
			IL_0544:
				goto __obf_state_60_14;
			IL_0635:
				goto __obf_state_60_9;
			IL_0137:
				goto __obf_state_60_4;
			IL_0465:
				goto __obf_state_60_10;
			IL_0413:
				goto __obf_state_60_17;
			IL_0539:
				goto __obf_state_60_2;
			IL_059f:
				goto __obf_state_60_15;
			IL_05d5:
				goto __obf_state_60_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).SysSofrware))));
					goto IL_01f3;
				case 30:
					if (((OssInfo)(this)).Memory.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02e8;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).Cpu))));
					goto IL_00d9;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((OssInfo)(this)).ScreenHeight));
					goto IL_00c3;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).SysHardware))))));
					goto IL_00ce;
				case 25:
					if (((OssInfo)(this)).Network.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0175;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).GlVersion));
					goto IL_00e4;
				case 26:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).GlRender));
					goto IL_05ec;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).Memory))));
					goto IL_02e8;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).RegChannel));
					goto IL_037b;
				case 2:
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 29:
					if (((OssInfo)(this)).SysHardware.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_00ce;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).DeviceId))));
					goto IL_0410;
				case 16:
					if (((OssInfo)(this)).ScreenWidth != 0)
					{
						num = 12;
						continue;
					}
					goto IL_018b;
				case 31:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					if (((OssInfo)(this)).Density != 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_0441;
				case 28:
					if (((OssInfo)(this)).Idfa.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0620;
				case 1:
					if (((OssInfo)(this)).RegChannel.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_037b;
				case 7:
					if (((OssInfo)(this)).TelecomOper.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_03fa;
				case 22:
					if (((OssInfo)(this)).ScreenHeight != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00c3;
				case 23:
					if (((OssInfo)(this)).DeviceId.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0410;
				case 4:
					num2 += 5;
					goto IL_0441;
				case 3:
					if (((OssInfo)(this)).Cpu.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00d9;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).TelecomOper));
					goto IL_03fa;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((OssInfo)(this)).ScreenWidth))));
					goto IL_018b;
				case 24:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).Network))));
					goto IL_0175;
				case 11:
					if (((OssInfo)(this)).SysSofrware.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01f3;
				case 19:
					if (((OssInfo)(this)).GlRender.Length != 0)
					{
						num = 26;
						continue;
					}
					goto IL_05ec;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((OssInfo)(this)).ClientVersion.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_01fe;
				case 6:
					if (((OssInfo)(this)).GlVersion.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00e4;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).Idfa))));
					goto IL_0620;
				case 27:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((OssInfo)(this)).ClientVersion));
						goto IL_01fe;
					}
					IL_00e4:
					num = 23;
					continue;
					IL_01fe:
					num = 11;
					continue;
					IL_0175:
					num = 16;
					continue;
					IL_00ce:
					num = 7;
					continue;
					IL_03fa:
					num = 25;
					continue;
					IL_00c3:
					num = 15;
					continue;
					IL_0620:
					num = 2;
					continue;
					IL_00d9:
					num = 30;
					continue;
					IL_0441:
					num = 1;
					continue;
					IL_018b:
					num = 22;
					continue;
					IL_0410:
					num = 28;
					continue;
					IL_01f3:
					num = 29;
					continue;
					IL_02e8:
					num = 19;
					continue;
					IL_037b:
					num = 3;
					continue;
					IL_05ec:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(OssInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_61_default;
			__obf_state_61_14:
				if (((OssInfo)(other)).Idfa.Length != 0)
				{
					goto __obf_state_61_16;
				}
				goto IL_0092;
			__obf_state_61_25:
				((OssInfo)(this)).Density = (((OssInfo)(other)).Density);
				goto IL_0117;
			__obf_state_61_4:
				if (((OssInfo)(other)).GlVersion.Length != 0)
				{
					goto __obf_state_61_21;
				}
				goto IL_019b;
			__obf_state_61_28:
				((OssInfo)(this)).Cpu = (string)(((OssInfo)(other)).Cpu);
				goto IL_010c;
			__obf_state_61_12:
				if (((OssInfo)(other)).DeviceId.Length != 0)
				{
					goto __obf_state_61_15;
				}
				goto IL_0356;
			__obf_state_61_8:
				((OssInfo)(this)).TelecomOper = (string)(((OssInfo)(other)).TelecomOper);
				goto IL_04c1;
			__obf_state_61_default:
				if (((OssInfo)(other)).ClientVersion.Length != 0)
				{
					goto __obf_state_61_20;
				}
				goto IL_04b6;
			__obf_state_61_18:
				((OssInfo)(this)).SysSofrware = (string)(((OssInfo)(other)).SysSofrware);
				goto IL_0234;
			__obf_state_61_16:
				((OssInfo)(this)).Idfa = (string)(((OssInfo)(other)).Idfa);
				goto IL_0092;
			__obf_state_61_17:
				((OssInfo)(this)).GlRender = (string)(((OssInfo)(other)).GlRender);
				goto IL_0442;
			__obf_state_61_7:
				((OssInfo)(this)).ScreenWidth = (((OssInfo)(other)).ScreenWidth);
				goto IL_02b8;
			__obf_state_61_20:
				((OssInfo)(this)).ClientVersion = (string)(((OssInfo)(other)).ClientVersion);
				goto IL_04b6;
			__obf_state_61_27:
				if (((OssInfo)(other)).ScreenWidth != 0)
				{
					goto __obf_state_61_7;
				}
				goto IL_02b8;
			__obf_state_61_22:
				((OssInfo)(this)).Network = (string)(((OssInfo)(other)).Network);
				goto IL_012d;
			__obf_state_61_11:
				((OssInfo)(this)).Memory = (string)(((OssInfo)(other)).Memory);
				goto IL_034b;
			__obf_state_61_24:
				((OssInfo)(this)).SysHardware = (string)(((OssInfo)(other)).SysHardware);
				goto IL_048d;
			__obf_state_61_30:
				if (((OssInfo)(other)).RegChannel.Length != 0)
				{
					goto __obf_state_61_29;
				}
				goto IL_03b8;
			__obf_state_61_19:
				if (((OssInfo)(other)).GlRender.Length != 0)
				{
					goto __obf_state_61_17;
				}
				goto IL_0442;
			__obf_state_61_21:
				((OssInfo)(this)).GlVersion = (string)(((OssInfo)(other)).GlVersion);
				goto IL_019b;
			__obf_state_61_1:
				if (((OssInfo)(other)).Memory.Length != 0)
				{
					goto __obf_state_61_11;
				}
				goto IL_034b;
			__obf_state_61_5:
				((OssInfo)(this)).ScreenHeight = (((OssInfo)(other)).ScreenHeight);
				goto IL_00c7;
			__obf_state_61_3:
				if (((OssInfo)(other)).Cpu.Length != 0)
				{
					goto __obf_state_61_28;
				}
				goto IL_010c;
			__obf_state_61_15:
				((OssInfo)(this)).DeviceId = (string)(((OssInfo)(other)).DeviceId);
				goto IL_0356;
			__obf_state_61_13:
				if (((OssInfo)(other)).SysSofrware.Length != 0)
				{
					goto __obf_state_61_18;
				}
				goto IL_0234;
			__obf_state_61_9:
				if (((OssInfo)(other)).TelecomOper.Length != 0)
				{
					goto __obf_state_61_8;
				}
				goto IL_04c1;
			__obf_state_61_26:
				if (((OssInfo)(other)).Network.Length != 0)
				{
					goto __obf_state_61_22;
				}
				goto IL_012d;
			__obf_state_61_29:
				((OssInfo)(this)).RegChannel = (string)(((OssInfo)(other)).RegChannel);
				goto IL_03b8;
			__obf_state_61_6:
				if (((OssInfo)(other)).Density != 1913848805)
				{
					goto __obf_state_61_25;
				}
				goto IL_0117;
			__obf_state_61_0:
				if (((OssInfo)(other)).ScreenHeight != 0)
				{
					goto __obf_state_61_5;
				}
				goto IL_00c7;
			__obf_state_61_23:
				if (((OssInfo)(other)).SysHardware.Length != 0)
				{
					goto __obf_state_61_24;
				}
				goto IL_048d;
			__obf_state_61_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_04c1:
				goto __obf_state_61_26;
			IL_0356:
				goto __obf_state_61_14;
			IL_010c:
				goto __obf_state_61_1;
			IL_00c7:
				goto __obf_state_61_6;
			IL_0092:
				goto __obf_state_61_2;
			IL_019b:
				goto __obf_state_61_12;
			IL_03b8:
				goto __obf_state_61_3;
			IL_048d:
				goto __obf_state_61_9;
			IL_034b:
				goto __obf_state_61_19;
			IL_012d:
				goto __obf_state_61_27;
			IL_02b8:
				goto __obf_state_61_0;
			IL_0442:
				goto __obf_state_61_4;
			IL_0234:
				goto __obf_state_61_23;
			IL_0117:
				goto __obf_state_61_30;
			IL_04b6:
				goto __obf_state_61_13;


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
				int num = 36;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0406;
						}
						num = 11;
						continue;
					case 10:
						((OssInfo)(this)).Idfa = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 34:
						if (num2 != (uint)106)
						{
							goto IL_0406;
						}
						num = 25;
						continue;
					case 21:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_0406;
						}
						num = 37;
						continue;
					default:
						num = ((num2 > (uint)56) ? 20 : 18);
						continue;
					case 13:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 6 : 19);
						continue;
					case 15:
						num = ((num2 != (uint)82) ? 2 : 3);
						continue;
					case 29:
						num = ((num2 != (uint)(10)) ? 16 : 22);
						continue;
					case 27:
						((OssInfo)(this)).Density = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 37:
						((OssInfo)(this)).SysHardware = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 24:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 8 : 15);
						continue;
					case 2:
						if (num2 != (uint)90)
						{
							goto IL_0406;
						}
						num = 33;
						continue;
					case 26:
						num = ((num2 == (uint)98) ? 12 : 34);
						continue;
					case 6:
						((OssInfo)(this)).ScreenWidth = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((OssInfo)(this)).RegChannel = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 25:
						((OssInfo)(this)).GlVersion = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 35:
						num = ((num2 > (uint)(42)) ? 13 : 17);
						continue;
					case 31:
						num = ((num2 > (uint)106) ? 4 : 26);
						continue;
					case 5:
						((OssInfo)(this)).TelecomOper = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 30:
						if (num2 == (uint)(122))
						{
							num = 10;
							continue;
						}
						goto IL_0406;
					case 1:
						if (num2 == (uint)(42))
						{
							num = 23;
							continue;
						}
						goto IL_0406;
					case 19:
						if (num2 == (uint)56)
						{
							num = 14;
							continue;
						}
						goto IL_0406;
					case 36:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((OssInfo)(this)).Cpu = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((OssInfo)(this)).ScreenHeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						((OssInfo)(this)).Memory = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 32:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						num = ((num2 == (uint)18) ? 7 : 21);
						continue;
					case 28:
						((OssInfo)(this)).DeviceId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)(114)) ? 30 : 28);
						continue;
					case 17:
						num = ((num2 == (uint)34) ? 5 : 1);
						continue;
					case 18:
						num = ((num2 <= (uint)(26)) ? 29 : 35);
						continue;
					case 20:
						num = ((num2 > (uint)90) ? 31 : 24);
						continue;
					case 12:
						((OssInfo)(this)).GlRender = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						((OssInfo)(this)).ClientVersion = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 23:
						((OssInfo)(this)).Network = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						((OssInfo)(this)).SysSofrware = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						{
							num = ((num2 == (uint)(69)) ? 27 : 9);
							continue;
						}
						IL_0406:
						num = 32;
						continue;
					}
					break;
				}
			}
		}
	}
}
