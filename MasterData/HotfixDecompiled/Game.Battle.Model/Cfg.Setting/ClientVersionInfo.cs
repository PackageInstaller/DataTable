namespace Cfg.Setting
{
	public sealed class ClientVersionInfo : IMessage<ClientVersionInfo>, IMessage, IEquatable<ClientVersionInfo>, IDeepCloneable<ClientVersionInfo>, IBufferMessage
	{
		private static readonly MessageParser<ClientVersionInfo> _parser = new MessageParser<ClientVersionInfo>(() => new ClientVersionInfo());

		private UnknownFieldSet _unknownFields;

		public const int MinVersionFieldNumber = 1;

		private int minVersion_;

		public const int LatestVersionFieldNumber = 2;

		private int latestVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientVersionInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSettingReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientVersionInfo.Descriptor;

		[DebuggerNonUserCode]
		public int MinVersion
		{
			get
			{
				return minVersion_;
			}
			set
			{
				minVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LatestVersion
		{
			get
			{
				return latestVersion_;
			}
			set
			{
				latestVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo()
		{
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo(ClientVersionInfo other)
			: this()
		{
			minVersion_ = other.minVersion_;
			latestVersion_ = other.latestVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo Clone()
		{
			return new ClientVersionInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientVersionInfo)(this)).Equals((ClientVersionInfo)(other as ClientVersionInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientVersionInfo other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((ClientVersionInfo)(this)).MinVersion != ((ClientVersionInfo)(other)).MinVersion) ? 5 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ClientVersionInfo)(this)).LatestVersion == ((ClientVersionInfo)(other)).LatestVersion) ? 3 : 6);
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 4 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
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
				case 3:
					num2 ^= ((ClientVersionInfo)(this)).LatestVersion.GetHashCode();
					goto IL_00b7;
				default:
					num2 = 1;
					if (((ClientVersionInfo)(this)).MinVersion != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d1;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ClientVersionInfo)(this)).MinVersion.GetHashCode()));
					goto IL_00d1;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						if (((ClientVersionInfo)(this)).LatestVersion != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b7;
					}
					IL_00d1:
					num = 0;
					continue;
					IL_00b7:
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
						goto __obf_state_451_default;
			__obf_state_451_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientVersionInfo)(this)).MinVersion));
				goto IL_0026;
			__obf_state_451_default:
				if (((ClientVersionInfo)(this)).MinVersion != 0)
				{
					goto __obf_state_451_4;
				}
				goto IL_0026;
			__obf_state_451_1:
				if (_unknownFields != null)
				{
					goto __obf_state_451_0;
				}
				return;
			__obf_state_451_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_451_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientVersionInfo)(this)).LatestVersion));
				goto IL_00ad;
			__obf_state_451_2:
				{
					if (((ClientVersionInfo)(this)).LatestVersion != 0)
					{
						goto __obf_state_451_3;
					}
					goto IL_00ad;
				}
			IL_0026:
				goto __obf_state_451_2;
			IL_00ad:
				goto __obf_state_451_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientVersionInfo)(this)).MinVersion));
					goto IL_0061;
				case 5:
					if (((ClientVersionInfo)(this)).LatestVersion != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0080;
				default:
					num2 = 0;
					if (((ClientVersionInfo)(this)).MinVersion != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientVersionInfo)(this)).LatestVersion))));
					goto IL_0080;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0061:
					num = 5;
					continue;
					IL_0080:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientVersionInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_452_default;
			__obf_state_452_default:
				if (((ClientVersionInfo)(other)).MinVersion != 0)
				{
					goto __obf_state_452_0;
				}
				goto IL_0076;
			__obf_state_452_3:
				((ClientVersionInfo)(this)).LatestVersion = (((ClientVersionInfo)(other)).LatestVersion);
				goto IL_0036;
			__obf_state_452_0:
				((ClientVersionInfo)(this)).MinVersion = (((ClientVersionInfo)(other)).MinVersion);
				goto IL_0076;
			__obf_state_452_2:
				if (((ClientVersionInfo)(other)).LatestVersion != 0)
				{
					goto __obf_state_452_3;
				}
				goto IL_0036;
			__obf_state_452_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_452_2;
			IL_0036:
				goto __obf_state_452_4;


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
					case 5:
						((ClientVersionInfo)(this)).MinVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 2:
						((ClientVersionInfo)(this)).LatestVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
