namespace Vcm.Protocol
{
	public sealed class ZoneArenaBattleInfo : IMessage<ZoneArenaBattleInfo>, IMessage, IEquatable<ZoneArenaBattleInfo>, IDeepCloneable<ZoneArenaBattleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaBattleInfo> _parser = new MessageParser<ZoneArenaBattleInfo>(() => new ZoneArenaBattleInfo());

		private UnknownFieldSet _unknownFields;

		public const int BattleResultFieldNumber = 1;

		private int battleResult_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaBattleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaBattleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaBattleInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaBattleInfo(ZoneArenaBattleInfo other)
			: this()
		{
			battleResult_ = other.battleResult_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaBattleInfo Clone()
		{
			return new ZoneArenaBattleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaBattleInfo)(this)).Equals((ZoneArenaBattleInfo)(other as ZoneArenaBattleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaBattleInfo other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneArenaBattleInfo)(this)).BattleResult == ((ZoneArenaBattleInfo)(other)).BattleResult) ? 5 : 0);
					break;
				case 5:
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
				default:
					num2 = 1;
					if (((ZoneArenaBattleInfo)(this)).BattleResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007a;
				case 1:
					num2 ^= ((ZoneArenaBattleInfo)(this)).BattleResult.GetHashCode();
					goto IL_007a;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_007a:
					num = 0;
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
						goto __obf_state_409_default;
			__obf_state_409_0:
				if (_unknownFields != null)
				{
					goto __obf_state_409_3;
				}
				return;
			__obf_state_409_default:
				if (((ZoneArenaBattleInfo)(this)).BattleResult != 0)
				{
					goto __obf_state_409_1;
				}
				goto IL_0067;
			__obf_state_409_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaBattleInfo)(this)).BattleResult));
				goto IL_0067;
			__obf_state_409_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0067:
				goto __obf_state_409_0;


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
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneArenaBattleInfo)(this)).BattleResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaBattleInfo)(this)).BattleResult));
					goto IL_0074;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0074:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaBattleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_410_default;
			__obf_state_410_1:
				((ZoneArenaBattleInfo)(this)).BattleResult = (((ZoneArenaBattleInfo)(other)).BattleResult);
				goto IL_0059;
			__obf_state_410_default:
				if (((ZoneArenaBattleInfo)(other)).BattleResult != 0)
				{
					goto __obf_state_410_1;
				}
				goto IL_0059;
			__obf_state_410_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_410_0;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((ZoneArenaBattleInfo)(this)).BattleResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
