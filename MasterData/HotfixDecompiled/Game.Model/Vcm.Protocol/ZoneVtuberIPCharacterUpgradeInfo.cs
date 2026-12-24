namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterUpgradeInfo : IMessage<ZoneVtuberIPCharacterUpgradeInfo>, IMessage, IEquatable<ZoneVtuberIPCharacterUpgradeInfo>, IDeepCloneable<ZoneVtuberIPCharacterUpgradeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterUpgradeInfo> _parser = new MessageParser<ZoneVtuberIPCharacterUpgradeInfo>(() => new ZoneVtuberIPCharacterUpgradeInfo());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int IpcharacterInfoFieldNumber = 2;

		private PlayerVtuberIpCharacterInfoMsg ipcharacterInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterUpgradeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterUpgradeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterInfoMsg IpcharacterInfo
		{
			get
			{
				return ipcharacterInfo_;
			}
			set
			{
				ipcharacterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeInfo(ZoneVtuberIPCharacterUpgradeInfo other)
		{
			int num = 2;
			ZoneVtuberIPCharacterUpgradeInfo zoneVtuberIPCharacterUpgradeInfo3 = default;
			ZoneVtuberIPCharacterUpgradeInfo zoneVtuberIPCharacterUpgradeInfo = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberIPCharacterUpgradeInfo zoneVtuberIPCharacterUpgradeInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneVtuberIPCharacterUpgradeInfo2 = zoneVtuberIPCharacterUpgradeInfo3;
					obj2 = null;
					goto IL_006c;
				case 3:
					zoneVtuberIPCharacterUpgradeInfo2 = zoneVtuberIPCharacterUpgradeInfo3;
					obj2 = ((PlayerVtuberIpCharacterInfoMsg)(other.ipcharacterInfo_)).Clone();
					goto IL_006c;
				case 0:
					{
						zoneVtuberIPCharacterUpgradeInfo.ipcharacterInfo_ = (PlayerVtuberIpCharacterInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneVtuberIPCharacterUpgradeInfo = zoneVtuberIPCharacterUpgradeInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				vtuberIpId_ = other.vtuberIpId_;
				if (other.ipcharacterInfo_ == null)
				{
					zoneVtuberIPCharacterUpgradeInfo3 = this;
					num = 1;
				}
				else
				{
					zoneVtuberIPCharacterUpgradeInfo3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeInfo Clone()
		{
			return new ZoneVtuberIPCharacterUpgradeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterUpgradeInfo)(this)).Equals((ZoneVtuberIPCharacterUpgradeInfo)(other as ZoneVtuberIPCharacterUpgradeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterUpgradeInfo other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId == ((ZoneVtuberIPCharacterUpgradeInfo)(other)).VtuberIpId) ? 1 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 7 : 6);
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					num = (object.Equals(((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo, ((ZoneVtuberIPCharacterUpgradeInfo)(other)).IpcharacterInfo) ? 3 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo.GetHashCode()));
					goto IL_003c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (ipcharacterInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_003c;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId.GetHashCode()));
					goto IL_0082;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0082;
					}
					IL_0082:
					num = 0;
					continue;
					IL_003c:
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
						goto __obf_state_1152_default;
			__obf_state_1152_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1152_0;
				}
				return;
			__obf_state_1152_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo));
				goto IL_004b;
			__obf_state_1152_default:
				if (((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1152_5;
				}
				goto IL_0083;
			__obf_state_1152_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId));
				goto IL_0083;
			__obf_state_1152_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1152_4:
				{
					if (ipcharacterInfo_ != null)
					{
						goto __obf_state_1152_2;
					}
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_1152_1;
			IL_0083:
				goto __obf_state_1152_4;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId));
					goto IL_003e;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo))));
					goto IL_0029;
				default:
					num2 = 0;
					if (((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 2:
					{
						if (ipcharacterInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0029;
					}
					IL_003e:
					num = 2;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterUpgradeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1153_default;
			__obf_state_1153_default:
				if (((ZoneVtuberIPCharacterUpgradeInfo)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1153_5;
				}
				goto IL_0046;
			__obf_state_1153_2:
				((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo)).MergeFrom((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUpgradeInfo)(other)).IpcharacterInfo));
				goto IL_0070;
			__obf_state_1153_5:
				((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId = (((ZoneVtuberIPCharacterUpgradeInfo)(other)).VtuberIpId);
				goto IL_0046;
			__obf_state_1153_6:
				((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
				goto IL_003e;
			__obf_state_1153_3:
				if (other.ipcharacterInfo_ != null)
				{
					goto __obf_state_1153_1;
				}
				goto IL_0070;
			__obf_state_1153_1:
				if (ipcharacterInfo_ == null)
				{
					goto __obf_state_1153_6;
				}
				goto IL_003e;
			__obf_state_1153_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_1153_3;
			IL_003e:
				goto __obf_state_1153_2;
			IL_0070:
				goto __obf_state_1153_0;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo));
						break;
					case 1:
						num = ((num2 != (uint)18) ? 3 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 0:
						((ZoneVtuberIPCharacterUpgradeInfo)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
						goto IL_0065;
					case 4:
						if (ipcharacterInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0065;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneVtuberIPCharacterUpgradeInfo)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 7;
								continue;
							}
							return;
						}
						IL_0065:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
