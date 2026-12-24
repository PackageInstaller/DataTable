namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDungeonInfo : IMessage<ZoneCultivateDungeonInfo>, IMessage, IEquatable<ZoneCultivateDungeonInfo>, IDeepCloneable<ZoneCultivateDungeonInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDungeonInfo> _parser = new MessageParser<ZoneCultivateDungeonInfo>(() => new ZoneCultivateDungeonInfo());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonTypeFieldNumber = 2;

		private int dungeonType_;

		public const int LevelIdFieldNumber = 3;

		private int levelId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDungeonInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDungeonInfo.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonType
		{
			get
			{
				return dungeonType_;
			}
			set
			{
				dungeonType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LevelId
		{
			get
			{
				return levelId_;
			}
			set
			{
				levelId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDungeonInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDungeonInfo(ZoneCultivateDungeonInfo other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			dungeonType_ = other.dungeonType_;
			levelId_ = other.levelId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDungeonInfo Clone()
		{
			return new ZoneCultivateDungeonInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDungeonInfo)(this)).Equals((ZoneCultivateDungeonInfo)(other as ZoneCultivateDungeonInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDungeonInfo other)
		{
			int num = ((other == null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneCultivateDungeonInfo)(this)).DungeonId == ((ZoneCultivateDungeonInfo)(other)).DungeonId) ? 5 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((other != this) ? 0 : 6);
					break;
				case 4:
					num = ((((ZoneCultivateDungeonInfo)(this)).LevelId == ((ZoneCultivateDungeonInfo)(other)).LevelId) ? 3 : 9);
					break;
				case 5:
					num = ((((ZoneCultivateDungeonInfo)(this)).DungeonType == ((ZoneCultivateDungeonInfo)(other)).DungeonType) ? 4 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((ZoneCultivateDungeonInfo)(this)).DungeonId.GetHashCode();
					goto IL_00ba;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateDungeonInfo)(this)).DungeonType.GetHashCode()));
					goto IL_0031;
				case 2:
					num2 ^= ((ZoneCultivateDungeonInfo)(this)).LevelId.GetHashCode();
					goto IL_0039;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateDungeonInfo)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ba;
				case 1:
					if (((ZoneCultivateDungeonInfo)(this)).LevelId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 0:
					{
						if (((ZoneCultivateDungeonInfo)(this)).DungeonType != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					continue;
					IL_00ba:
					num = 0;
					continue;
					IL_0039:
					num = 5;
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
						goto __obf_state_629_default;
			__obf_state_629_6:
				if (((ZoneCultivateDungeonInfo)(this)).DungeonType != 0)
				{
					goto __obf_state_629_7;
				}
				goto IL_0050;
			__obf_state_629_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDungeonInfo)(this)).DungeonType));
				goto IL_0050;
			__obf_state_629_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDungeonInfo)(this)).LevelId));
				goto IL_00cf;
			__obf_state_629_0:
				if (_unknownFields != null)
				{
					goto __obf_state_629_3;
				}
				return;
			__obf_state_629_default:
				if (((ZoneCultivateDungeonInfo)(this)).DungeonId != 0)
				{
					goto __obf_state_629_4;
				}
				goto IL_0048;
			__obf_state_629_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_629_5:
				if (((ZoneCultivateDungeonInfo)(this)).LevelId != 0)
				{
					goto __obf_state_629_1;
				}
				goto IL_00cf;
			__obf_state_629_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateDungeonInfo)(this)).DungeonId));
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_629_6;
			IL_0050:
				goto __obf_state_629_5;
			IL_00cf:
				goto __obf_state_629_0;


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
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((ZoneCultivateDungeonInfo)(this)).DungeonType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0096;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDungeonInfo)(this)).LevelId));
					goto IL_0049;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDungeonInfo)(this)).DungeonId));
					goto IL_0163;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateDungeonInfo)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0163;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateDungeonInfo)(this)).DungeonType))));
					goto IL_0096;
				case 1:
					{
						if (((ZoneCultivateDungeonInfo)(this)).LevelId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0049;
					}
					IL_0163:
					num = 5;
					continue;
					IL_0096:
					num = 1;
					continue;
					IL_0049:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDungeonInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_630_default;
			__obf_state_630_1:
				((ZoneCultivateDungeonInfo)(this)).DungeonType = (((ZoneCultivateDungeonInfo)(other)).DungeonType);
				goto IL_00ae;
			__obf_state_630_5:
				((ZoneCultivateDungeonInfo)(this)).LevelId = (((ZoneCultivateDungeonInfo)(other)).LevelId);
				goto IL_00a3;
			__obf_state_630_0:
				if (((ZoneCultivateDungeonInfo)(other)).LevelId != 0)
				{
					goto __obf_state_630_5;
				}
				goto IL_00a3;
			__obf_state_630_default:
				if (((ZoneCultivateDungeonInfo)(other)).DungeonId != 0)
				{
					goto __obf_state_630_2;
				}
				goto IL_00c8;
			__obf_state_630_6:
				if (((ZoneCultivateDungeonInfo)(other)).DungeonType != 0)
				{
					goto __obf_state_630_1;
				}
				goto IL_00ae;
			__obf_state_630_2:
				((ZoneCultivateDungeonInfo)(this)).DungeonId = (((ZoneCultivateDungeonInfo)(other)).DungeonId);
				goto IL_00c8;
			__obf_state_630_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a3:
				goto __obf_state_630_3;
			IL_00c8:
				goto __obf_state_630_6;
			IL_00ae:
				goto __obf_state_630_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ZoneCultivateDungeonInfo)(this)).LevelId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivateDungeonInfo)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 3 : 1);
						continue;
					case 5:
						((ZoneCultivateDungeonInfo)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)(24)) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
