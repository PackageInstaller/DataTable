namespace Vcm.Protocol
{
	public sealed class ZoneFightExplosionPointDetailInfo : IMessage<ZoneFightExplosionPointDetailInfo>, IMessage, IEquatable<ZoneFightExplosionPointDetailInfo>, IDeepCloneable<ZoneFightExplosionPointDetailInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightExplosionPointDetailInfo> _parser = new MessageParser<ZoneFightExplosionPointDetailInfo>(() => new ZoneFightExplosionPointDetailInfo());

		private UnknownFieldSet _unknownFields;

		public const int RoundFieldNumber = 1;

		private int round_;

		public const int ExplosionPointIdFieldNumber = 2;

		private int explosionPointId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightExplosionPointDetailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[111];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightExplosionPointDetailInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplosionPointId
		{
			get
			{
				return explosionPointId_;
			}
			set
			{
				explosionPointId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointDetailInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointDetailInfo(ZoneFightExplosionPointDetailInfo other)
			: this()
		{
			round_ = other.round_;
			explosionPointId_ = other.explosionPointId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointDetailInfo Clone()
		{
			return new ZoneFightExplosionPointDetailInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightExplosionPointDetailInfo)(this)).Equals((ZoneFightExplosionPointDetailInfo)(other as ZoneFightExplosionPointDetailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightExplosionPointDetailInfo other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId == ((ZoneFightExplosionPointDetailInfo)(other)).ExplosionPointId) ? 6 : 4);
					break;
				case 0:
					num = ((other != this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneFightExplosionPointDetailInfo)(this)).Round != ((ZoneFightExplosionPointDetailInfo)(other)).Round) ? 3 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneFightExplosionPointDetailInfo)(this)).Round.GetHashCode();
					goto IL_007f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFightExplosionPointDetailInfo)(this)).Round != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007f;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0033;
				case 5:
					{
						num2 ^= ((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId.GetHashCode();
						goto IL_0033;
					}
					IL_007f:
					num = 3;
					continue;
					IL_0033:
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
						goto __obf_state_223_default;
			__obf_state_223_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId));
				goto IL_0086;
			__obf_state_223_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightExplosionPointDetailInfo)(this)).Round));
				goto IL_0091;
			__obf_state_223_default:
				if (((ZoneFightExplosionPointDetailInfo)(this)).Round != 0)
				{
					goto __obf_state_223_0;
				}
				goto IL_0091;
			__obf_state_223_4:
				if (_unknownFields != null)
				{
					goto __obf_state_223_5;
				}
				return;
			__obf_state_223_3:
				if (((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
				{
					goto __obf_state_223_2;
				}
				goto IL_0086;
			__obf_state_223_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0091:
				goto __obf_state_223_3;
			IL_0086:
				goto __obf_state_223_4;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneFightExplosionPointDetailInfo)(this)).Round != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a3;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId));
					goto IL_0098;
				case 3:
					if (((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0098;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightExplosionPointDetailInfo)(this)).Round));
						goto IL_00a3;
					}
					IL_00a3:
					num = 3;
					continue;
					IL_0098:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightExplosionPointDetailInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_224_default;
			__obf_state_224_3:
				if (((ZoneFightExplosionPointDetailInfo)(other)).ExplosionPointId != 0)
				{
					goto __obf_state_224_0;
				}
				goto IL_0027;
			__obf_state_224_default:
				if (((ZoneFightExplosionPointDetailInfo)(other)).Round != 0)
				{
					goto __obf_state_224_4;
				}
				goto IL_0091;
			__obf_state_224_4:
				((ZoneFightExplosionPointDetailInfo)(this)).Round = (((ZoneFightExplosionPointDetailInfo)(other)).Round);
				goto IL_0091;
			__obf_state_224_0:
				((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId = (((ZoneFightExplosionPointDetailInfo)(other)).ExplosionPointId);
				goto IL_0027;
			__obf_state_224_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_224_1;
			IL_0091:
				goto __obf_state_224_3;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((ZoneFightExplosionPointDetailInfo)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneFightExplosionPointDetailInfo)(this)).ExplosionPointId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
