namespace Cfg.IpCharacter
{
	public sealed class RoomPerformance : IMessage<RoomPerformance>, IMessage, IEquatable<RoomPerformance>, IDeepCloneable<RoomPerformance>, IBufferMessage
	{
		private static readonly MessageParser<RoomPerformance> _parser = new MessageParser<RoomPerformance>(() => new RoomPerformance());

		private UnknownFieldSet _unknownFields;

		public const int AnimStateFieldNumber = 1;

		private RoomAnimState animState_;

		public const int PathFieldNumber = 2;

		private string path_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<RoomPerformance> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.RoomPerformance.Descriptor;

		[DebuggerNonUserCode]
		public RoomAnimState AnimState
		{
			get
			{
				return animState_;
			}
			set
			{
				animState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Path
		{
			get
			{
				return path_;
			}
			set
			{
				path_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RoomPerformance()
		{
		}

		[DebuggerNonUserCode]
		public RoomPerformance(RoomPerformance other)
			: this()
		{
			animState_ = other.animState_;
			path_ = other.path_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoomPerformance Clone()
		{
			return new RoomPerformance(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.RoomPerformance)(this)).Equals((Cfg.IpCharacter.RoomPerformance)(other as RoomPerformance));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoomPerformance other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.IpCharacter.RoomPerformance)(this)).Path != ((Cfg.IpCharacter.RoomPerformance)(other)).Path) ? 3 : 0);
					break;
				case 1:
					num = ((((Cfg.IpCharacter.RoomPerformance)(this)).AnimState != ((Cfg.IpCharacter.RoomPerformance)(other)).AnimState) ? 7 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((other != this) ? 1 : 4);
					break;
				case 0:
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
				case 1:
					if (((Cfg.IpCharacter.RoomPerformance)(this)).Path.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00db;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.IpCharacter.RoomPerformance)(this)).AnimState != RoomAnimState.LiveIdle)
					{
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.RoomPerformance)(this)).AnimState.GetHashCode()));
					goto IL_00e6;
				case 4:
					{
						num2 ^= ((Cfg.IpCharacter.RoomPerformance)(this)).Path.GetHashCode();
						goto IL_00db;
					}
					IL_00db:
					num = 5;
					continue;
					IL_00e6:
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
						goto __obf_state_817_default;
			__obf_state_817_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_817_2:
				if (((Cfg.IpCharacter.RoomPerformance)(this)).Path.Length != 0)
				{
					goto __obf_state_817_1;
				}
				goto IL_00d7;
			__obf_state_817_default:
				if (((Cfg.IpCharacter.RoomPerformance)(this)).AnimState != RoomAnimState.LiveIdle)
				{
					goto __obf_state_817_3;
				}
				goto IL_003c;
			__obf_state_817_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.RoomPerformance)(this)).AnimState));
				goto IL_003c;
			__obf_state_817_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.RoomPerformance)(this)).Path));
				goto IL_00d7;
			__obf_state_817_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_817_4;
					}
					return;
				}
			IL_00d7:
				goto __obf_state_817_5;
			IL_003c:
				goto __obf_state_817_2;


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
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.RoomPerformance)(this)).AnimState != RoomAnimState.LiveIdle)
					{
						num = 3;
						continue;
					}
					goto IL_0056;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.RoomPerformance)(this)).Path));
					goto IL_00bd;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.RoomPerformance)(this)).AnimState));
					goto IL_0056;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						if (((Cfg.IpCharacter.RoomPerformance)(this)).Path.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00bd;
					}
					IL_00bd:
					num = 1;
					continue;
					IL_0056:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoomPerformance other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_818_default;
			__obf_state_818_3:
				if (((Cfg.IpCharacter.RoomPerformance)(other)).Path.Length != 0)
				{
					goto __obf_state_818_4;
				}
				goto IL_00a6;
			__obf_state_818_default:
				if (((Cfg.IpCharacter.RoomPerformance)(other)).AnimState != RoomAnimState.LiveIdle)
				{
					goto __obf_state_818_1;
				}
				goto IL_0044;
			__obf_state_818_1:
				((Cfg.IpCharacter.RoomPerformance)(this)).AnimState = (Cfg.IpCharacter.RoomAnimState)((int)((Cfg.IpCharacter.RoomPerformance)(other)).AnimState);
				goto IL_0044;
			__obf_state_818_4:
				((Cfg.IpCharacter.RoomPerformance)(this)).Path = (string)(((Cfg.IpCharacter.RoomPerformance)(other)).Path);
				goto IL_00a6;
			__obf_state_818_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a6:
				goto __obf_state_818_2;
			IL_0044:
				goto __obf_state_818_3;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.IpCharacter.RoomPerformance)(this)).AnimState = (Cfg.IpCharacter.RoomAnimState)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)18) ? 0 : 3);
						continue;
					case 3:
						((Cfg.IpCharacter.RoomPerformance)(this)).Path = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
