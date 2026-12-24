namespace Cfg.Commoneffect
{
	public sealed class GainChessBeforeStart : IMessage<GainChessBeforeStart>, IMessage, IEquatable<GainChessBeforeStart>, IDeepCloneable<GainChessBeforeStart>, IBufferMessage
	{
		private static readonly MessageParser<GainChessBeforeStart> _parser = new MessageParser<GainChessBeforeStart>(() => new GainChessBeforeStart());

		private UnknownFieldSet _unknownFields;

		public const int ObjIDFieldNumber = 1;

		private int objID_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<GainChessBeforeStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GainChessBeforeStart.Descriptor;

		[DebuggerNonUserCode]
		public int ObjID
		{
			get
			{
				return objID_;
			}
			set
			{
				objID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GainChessBeforeStart()
		{
		}

		[DebuggerNonUserCode]
		public GainChessBeforeStart(GainChessBeforeStart other)
			: this()
		{
			objID_ = other.objID_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GainChessBeforeStart Clone()
		{
			return new GainChessBeforeStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GainChessBeforeStart)(this)).Equals((Cfg.Commoneffect.GainChessBeforeStart)(other as GainChessBeforeStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(GainChessBeforeStart other)
		{
			int num = ((other == null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level != ((Cfg.Commoneffect.GainChessBeforeStart)(other)).Level) ? 0 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID != ((Cfg.Commoneffect.GainChessBeforeStart)(other)).ObjID) ? 7 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 6:
					num = ((other != this) ? 5 : 4);
					break;
				case 1:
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
				case 4:
					if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0079;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level.GetHashCode();
					goto IL_0079;
				case 0:
					{
						num2 ^= ((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID.GetHashCode();
						goto IL_0069;
					}
					IL_0079:
					num = 3;
					continue;
					IL_0069:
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
						goto __obf_state_1127_default;
			__obf_state_1127_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level));
				goto IL_004e;
			__obf_state_1127_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID));
				goto IL_00d5;
			__obf_state_1127_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1127_1;
				}
				return;
			__obf_state_1127_default:
				if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID != 0)
				{
					goto __obf_state_1127_0;
				}
				goto IL_00d5;
			__obf_state_1127_3:
				if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level != 0)
				{
					goto __obf_state_1127_5;
				}
				goto IL_004e;
			__obf_state_1127_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00d5:
				goto __obf_state_1127_3;
			IL_004e:
				goto __obf_state_1127_2;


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
				case 4:
					if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d8;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level));
					goto IL_00d8;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID));
						goto IL_0040;
					}
					IL_0040:
					num = 4;
					continue;
					IL_00d8:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GainChessBeforeStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1128_default;
			__obf_state_1128_4:
				if (((Cfg.Commoneffect.GainChessBeforeStart)(other)).Level != 0)
				{
					goto __obf_state_1128_0;
				}
				goto IL_003c;
			__obf_state_1128_1:
				((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID = (((Cfg.Commoneffect.GainChessBeforeStart)(other)).ObjID);
				goto IL_009b;
			__obf_state_1128_0:
				((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level = (((Cfg.Commoneffect.GainChessBeforeStart)(other)).Level);
				goto IL_003c;
			__obf_state_1128_default:
				if (((Cfg.Commoneffect.GainChessBeforeStart)(other)).ObjID != 0)
				{
					goto __obf_state_1128_1;
				}
				goto IL_009b;
			__obf_state_1128_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_1128_3;
			IL_009b:
				goto __obf_state_1128_4;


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
					case 0:
						((Cfg.Commoneffect.GainChessBeforeStart)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((Cfg.Commoneffect.GainChessBeforeStart)(this)).ObjID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
