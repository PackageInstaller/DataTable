namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetExplosionPointReq : IMessage<ZoneRoomSetExplosionPointReq>, IMessage, IEquatable<ZoneRoomSetExplosionPointReq>, IDeepCloneable<ZoneRoomSetExplosionPointReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetExplosionPointReq> _parser = new MessageParser<ZoneRoomSetExplosionPointReq>(() => new ZoneRoomSetExplosionPointReq());

		private UnknownFieldSet _unknownFields;

		public const int ExplosionPointInfoFieldNumber = 1;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetExplosionPointReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetExplosionPointReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetExplosionPointReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetExplosionPointReq(ZoneRoomSetExplosionPointReq other)
		{
			int num = 0;
			ZoneRoomSetExplosionPointReq zoneRoomSetExplosionPointReq3 = default;
			ZoneRoomSetExplosionPointReq zoneRoomSetExplosionPointReq = default;
			object obj = default;
			while (true)
			{
				ZoneRoomSetExplosionPointReq zoneRoomSetExplosionPointReq2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneRoomSetExplosionPointReq2 = zoneRoomSetExplosionPointReq3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneRoomSetExplosionPointReq2 = zoneRoomSetExplosionPointReq3;
					obj2 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneRoomSetExplosionPointReq.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomSetExplosionPointReq = zoneRoomSetExplosionPointReq2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.explosionPointInfo_ == null)
				{
					zoneRoomSetExplosionPointReq3 = this;
					num = 1;
				}
				else
				{
					zoneRoomSetExplosionPointReq3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetExplosionPointReq Clone()
		{
			return new ZoneRoomSetExplosionPointReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetExplosionPointReq)(this)).Equals((ZoneRoomSetExplosionPointReq)(other as ZoneRoomSetExplosionPointReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetExplosionPointReq other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo, ((ZoneRoomSetExplosionPointReq)(other)).ExplosionPointInfo) ? 4 : 0);
					break;
				case 2:
					num = ((other == this) ? 3 : 5);
					break;
				case 4:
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
				default:
					num2 = 1;
					if (explosionPointInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0034;
				case 0:
					num2 ^= ((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_0034;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0034:
					num = 3;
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
						goto __obf_state_1095_default;
			__obf_state_1095_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo));
				goto IL_0054;
			__obf_state_1095_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1095_default:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_1095_2;
				}
				goto IL_0054;
			__obf_state_1095_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1095_0;
					}
					return;
				}
			IL_0054:
				goto __obf_state_1095_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo));
					goto IL_005c;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (explosionPointInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetExplosionPointReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1096_default;
			__obf_state_1096_default:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_1096_1;
				}
				goto IL_0098;
			__obf_state_1096_0:
				((ZoneFightExplosionPointInfo)(((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneRoomSetExplosionPointReq)(other)).ExplosionPointInfo));
				goto IL_0098;
			__obf_state_1096_1:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_1096_4;
				}
				goto IL_008d;
			__obf_state_1096_4:
				((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_008d;
			__obf_state_1096_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1096_2;
			IL_008d:
				goto __obf_state_1096_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo));
						break;
					case 1:
						((ZoneRoomSetExplosionPointReq)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_00a3;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						{
							if (explosionPointInfo_ == null)
							{
								num = 1;
								continue;
							}
							goto IL_00a3;
						}
						IL_00a3:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
