namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePhoneGorupCharacterInfo : IMessage<ZoneCultivatePhoneGorupCharacterInfo>, IMessage, IEquatable<ZoneCultivatePhoneGorupCharacterInfo>, IDeepCloneable<ZoneCultivatePhoneGorupCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePhoneGorupCharacterInfo> _parser = new MessageParser<ZoneCultivatePhoneGorupCharacterInfo>(() => new ZoneCultivatePhoneGorupCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePhoneGorupCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[168];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePhoneGorupCharacterInfo.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupCharacterInfo(ZoneCultivatePhoneGorupCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupCharacterInfo Clone()
		{
			return new ZoneCultivatePhoneGorupCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePhoneGorupCharacterInfo)(this)).Equals((ZoneCultivatePhoneGorupCharacterInfo)(other as ZoneCultivatePhoneGorupCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePhoneGorupCharacterInfo other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId == ((ZoneCultivatePhoneGorupCharacterInfo)(other)).IpId) ? 2 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 2:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId.GetHashCode();
					goto IL_0050;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 2;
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
						goto __obf_state_864_default;
			__obf_state_864_default:
				if (((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId != 0)
				{
					goto __obf_state_864_2;
				}
				goto IL_001e;
			__obf_state_864_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId));
				goto IL_001e;
			__obf_state_864_1:
				if (_unknownFields != null)
				{
					goto __obf_state_864_3;
				}
				return;
			__obf_state_864_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_864_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005b;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId))));
						goto IL_005b;
					}
					IL_005b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePhoneGorupCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_865_default;
			__obf_state_865_2:
				((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId = (((ZoneCultivatePhoneGorupCharacterInfo)(other)).IpId);
				goto IL_0059;
			__obf_state_865_default:
				if (((ZoneCultivatePhoneGorupCharacterInfo)(other)).IpId != 0)
				{
					goto __obf_state_865_2;
				}
				goto IL_0059;
			__obf_state_865_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_865_0;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneCultivatePhoneGorupCharacterInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
