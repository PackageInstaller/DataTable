namespace Cfg.Cultivation
{
	public sealed class StoryDungeonMapping : IMessage<StoryDungeonMapping>, IMessage, IEquatable<StoryDungeonMapping>, IDeepCloneable<StoryDungeonMapping>, IBufferMessage
	{
		private static readonly MessageParser<StoryDungeonMapping> _parser = new MessageParser<StoryDungeonMapping>(() => new StoryDungeonMapping());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int DungeonIDFieldNumber = 2;

		private int dungeonID_;

		public const int NightDungeonIDFieldNumber = 3;

		private int nightDungeonID_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryDungeonMapping> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.StoryDungeonMapping.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonID
		{
			get
			{
				return dungeonID_;
			}
			set
			{
				dungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightDungeonID
		{
			get
			{
				return nightDungeonID_;
			}
			set
			{
				nightDungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryDungeonMapping()
		{
		}

		[DebuggerNonUserCode]
		public StoryDungeonMapping(StoryDungeonMapping other)
			: this()
		{
			storyID_ = other.storyID_;
			dungeonID_ = other.dungeonID_;
			nightDungeonID_ = other.nightDungeonID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryDungeonMapping Clone()
		{
			return new StoryDungeonMapping(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.StoryDungeonMapping)(this)).Equals((Cfg.Cultivation.StoryDungeonMapping)(other as StoryDungeonMapping));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryDungeonMapping other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID == ((Cfg.Cultivation.StoryDungeonMapping)(other)).StoryID) ? 5 : 3);
					break;
				case 5:
					num = ((((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID == ((Cfg.Cultivation.StoryDungeonMapping)(other)).DungeonID) ? 0 : 7);
					break;
				case 0:
					num = ((((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID != ((Cfg.Cultivation.StoryDungeonMapping)(other)).NightDungeonID) ? 9 : 8);
					break;
				case 6:
					num = ((other == this) ? 1 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID.GetHashCode();
					goto IL_009e;
				case 4:
					if (((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0064;
				case 2:
					if (((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID.GetHashCode()));
					goto IL_0064;
				case 7:
					num2 ^= ((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID.GetHashCode();
					goto IL_0031;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_009e;
					}
					IL_009e:
					num = 4;
					continue;
					IL_0031:
					num = 1;
					continue;
					IL_0064:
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
						goto __obf_state_971_default;
			__obf_state_971_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_971_default:
				if (((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID != 0)
				{
					goto __obf_state_971_3;
				}
				goto IL_013b;
			__obf_state_971_6:
				if (((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID != 0)
				{
					goto __obf_state_971_4;
				}
				goto IL_004c;
			__obf_state_971_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID));
				goto IL_0130;
			__obf_state_971_1:
				if (((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID != 0)
				{
					goto __obf_state_971_7;
				}
				goto IL_0130;
			__obf_state_971_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID));
				goto IL_004c;
			__obf_state_971_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID));
				goto IL_013b;
			__obf_state_971_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_971_2;
					}
					return;
				}
			IL_0130:
				goto __obf_state_971_0;
			IL_013b:
				goto __obf_state_971_6;
			IL_004c:
				goto __obf_state_971_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0109;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ef;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID))));
					goto IL_00e4;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID));
					goto IL_0109;
				case 1:
					if (((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e4;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID));
					goto IL_00ef;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00e4:
					num = 0;
					continue;
					IL_0109:
					num = 1;
					continue;
					IL_00ef:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryDungeonMapping other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_972_default;
			__obf_state_972_default:
				if (((Cfg.Cultivation.StoryDungeonMapping)(other)).StoryID != 0)
				{
					goto __obf_state_972_4;
				}
				goto IL_0086;
			__obf_state_972_0:
				((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID = (((Cfg.Cultivation.StoryDungeonMapping)(other)).DungeonID);
				goto IL_0046;
			__obf_state_972_4:
				((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID = (((Cfg.Cultivation.StoryDungeonMapping)(other)).StoryID);
				goto IL_0086;
			__obf_state_972_6:
				if (((Cfg.Cultivation.StoryDungeonMapping)(other)).DungeonID != 0)
				{
					goto __obf_state_972_0;
				}
				goto IL_0046;
			__obf_state_972_2:
				if (((Cfg.Cultivation.StoryDungeonMapping)(other)).NightDungeonID != 0)
				{
					goto __obf_state_972_5;
				}
				goto IL_00c6;
			__obf_state_972_5:
				((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID = (((Cfg.Cultivation.StoryDungeonMapping)(other)).NightDungeonID);
				goto IL_00c6;
			__obf_state_972_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c6:
				goto __obf_state_972_1;
			IL_0086:
				goto __obf_state_972_6;
			IL_0046:
				goto __obf_state_972_2;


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
					case 0:
						((Cfg.Cultivation.StoryDungeonMapping)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 7 : 4);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 2:
						((Cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
