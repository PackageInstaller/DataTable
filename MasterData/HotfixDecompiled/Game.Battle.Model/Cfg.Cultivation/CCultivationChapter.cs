namespace Cfg.Cultivation
{
	public sealed class CCultivationChapter : IMessage<CCultivationChapter>, IMessage, IEquatable<CCultivationChapter>, IDeepCloneable<CCultivationChapter>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationChapter> _parser = new MessageParser<CCultivationChapter>(() => new CCultivationChapter());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int OrderFieldNumber = 2;

		private int order_;

		public const int CultivationScriptIDFieldNumber = 3;

		private int cultivationScriptID_;

		public const int StoryScriptIDFieldNumber = 4;

		private int storyScriptID_;

		public const int NameTextIDFieldNumber = 5;

		private int nameTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationChapter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationChapter.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Order
		{
			get
			{
				return order_;
			}
			set
			{
				order_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivationScriptID
		{
			get
			{
				return cultivationScriptID_;
			}
			set
			{
				cultivationScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryScriptID
		{
			get
			{
				return storyScriptID_;
			}
			set
			{
				storyScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NameTextID
		{
			get
			{
				return nameTextID_;
			}
			set
			{
				nameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationChapter()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationChapter(CCultivationChapter other)
			: this()
		{
			iD_ = other.iD_;
			order_ = other.order_;
			cultivationScriptID_ = other.cultivationScriptID_;
			storyScriptID_ = other.storyScriptID_;
			nameTextID_ = other.nameTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationChapter Clone()
		{
			return new CCultivationChapter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationChapter)(this)).Equals((Cfg.Cultivation.CCultivationChapter)(other as CCultivationChapter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationChapter other)
		{
			int num = ((other != null) ? 11 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Cultivation.CCultivationChapter)(this)).ID != ((Cfg.Cultivation.CCultivationChapter)(other)).ID) ? 3 : 7);
					break;
				case 11:
					num = ((other != this) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationChapter)(this)).Order != ((Cfg.Cultivation.CCultivationChapter)(other)).Order) ? 8 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID != ((Cfg.Cultivation.CCultivationChapter)(other)).CultivationScriptID) ? 0 : 13);
					break;
				case 13:
					num = ((((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID == ((Cfg.Cultivation.CCultivationChapter)(other)).StoryScriptID) ? 10 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID != ((Cfg.Cultivation.CCultivationChapter)(other)).NameTextID) ? 2 : 12);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).Order != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0181;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationChapter)(this)).ID.GetHashCode()));
					goto IL_01c0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationChapter)(this)).ID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01c0;
				case 9:
					num2 ^= ((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID.GetHashCode();
					goto IL_00f2;
				case 4:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00f2;
				case 5:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				case 1:
					num2 ^= ((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID.GetHashCode();
					goto IL_0155;
				case 3:
					num2 ^= ((Cfg.Cultivation.CCultivationChapter)(this)).Order.GetHashCode();
					goto IL_0181;
				case 6:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0155;
				case 2:
					num2 ^= ((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID.GetHashCode();
					goto IL_008a;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 10:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0181:
					num = 5;
					continue;
					IL_0155:
					num = 10;
					continue;
					IL_01c0:
					num = 8;
					continue;
					IL_008a:
					num = 4;
					continue;
					IL_00f2:
					num = 6;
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
						goto __obf_state_909_default;
			__obf_state_909_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID));
				goto IL_0192;
			__obf_state_909_6:
				if (((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID != 0)
				{
					goto __obf_state_909_2;
				}
				goto IL_0129;
			__obf_state_909_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationChapter)(this)).ID));
				goto IL_007e;
			__obf_state_909_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationChapter)(this)).Order));
				goto IL_01ce;
			__obf_state_909_default:
				if (((Cfg.Cultivation.CCultivationChapter)(this)).ID != 0)
				{
					goto __obf_state_909_9;
				}
				goto IL_007e;
			__obf_state_909_8:
				if (((Cfg.Cultivation.CCultivationChapter)(this)).Order != 0)
				{
					goto __obf_state_909_10;
				}
				goto IL_01ce;
			__obf_state_909_1:
				if (((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID != 0)
				{
					goto __obf_state_909_11;
				}
				goto IL_0134;
			__obf_state_909_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID));
				goto IL_0134;
			__obf_state_909_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID));
				goto IL_0129;
			__obf_state_909_5:
				if (((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID != 0)
				{
					goto __obf_state_909_4;
				}
				goto IL_0192;
			__obf_state_909_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_909_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_909_0;
					}
					return;
				}
			IL_007e:
				goto __obf_state_909_8;
			IL_0192:
				goto __obf_state_909_6;
			IL_0134:
				goto __obf_state_909_5;
			IL_0129:
				goto __obf_state_909_3;
			IL_01ce:
				goto __obf_state_909_1;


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
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID));
					goto IL_007f;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationChapter)(this)).ID));
					goto IL_019e;
				case 7:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01a9;
				case 4:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).Order != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01b4;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID))));
					goto IL_011f;
				case 10:
					if (((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_007f;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationChapter)(this)).Order))));
					goto IL_01b4;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationChapter)(this)).ID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_019e;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID))));
					goto IL_01a9;
				case 8:
					{
						if (((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID != 0)
						{
							num = 6;
							continue;
						}
						goto IL_011f;
					}
					IL_007f:
					num = 8;
					continue;
					IL_01a9:
					num = 10;
					continue;
					IL_019e:
					num = 4;
					continue;
					IL_011f:
					num = 2;
					continue;
					IL_01b4:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationChapter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_910_default;
			__obf_state_910_6:
				((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID = (((Cfg.Cultivation.CCultivationChapter)(other)).NameTextID);
				goto IL_0176;
			__obf_state_910_9:
				((Cfg.Cultivation.CCultivationChapter)(this)).ID = (((Cfg.Cultivation.CCultivationChapter)(other)).ID);
				goto IL_010a;
			__obf_state_910_0:
				if (((Cfg.Cultivation.CCultivationChapter)(other)).NameTextID != 0)
				{
					goto __obf_state_910_6;
				}
				goto IL_0176;
			__obf_state_910_4:
				if (((Cfg.Cultivation.CCultivationChapter)(other)).StoryScriptID != 0)
				{
					goto __obf_state_910_8;
				}
				goto IL_00c2;
			__obf_state_910_7:
				((Cfg.Cultivation.CCultivationChapter)(this)).Order = (((Cfg.Cultivation.CCultivationChapter)(other)).Order);
				goto IL_00ff;
			__obf_state_910_5:
				if (((Cfg.Cultivation.CCultivationChapter)(other)).CultivationScriptID != 0)
				{
					goto __obf_state_910_10;
				}
				goto IL_0124;
			__obf_state_910_3:
				if (((Cfg.Cultivation.CCultivationChapter)(other)).Order != 0)
				{
					goto __obf_state_910_7;
				}
				goto IL_00ff;
			__obf_state_910_8:
				((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID = (((Cfg.Cultivation.CCultivationChapter)(other)).StoryScriptID);
				goto IL_00c2;
			__obf_state_910_10:
				((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID = (((Cfg.Cultivation.CCultivationChapter)(other)).CultivationScriptID);
				goto IL_0124;
			__obf_state_910_default:
				if (((Cfg.Cultivation.CCultivationChapter)(other)).ID != 0)
				{
					goto __obf_state_910_9;
				}
				goto IL_010a;
			__obf_state_910_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0176:
				goto __obf_state_910_1;
			IL_010a:
				goto __obf_state_910_3;
			IL_0124:
				goto __obf_state_910_4;
			IL_00ff:
				goto __obf_state_910_5;
			IL_00c2:
				goto __obf_state_910_0;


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
					case 5:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					case 10:
						((Cfg.Cultivation.CCultivationChapter)(this)).Order = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)32) ? 12 : 2);
						continue;
					case 1:
						((Cfg.Cultivation.CCultivationChapter)(this)).NameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 7 : 5);
						continue;
					case 4:
						((Cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)(40))
						{
							goto IL_0075;
						}
						num = 1;
						continue;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0075;
						}
						num = 10;
						continue;
					case 3:
						((Cfg.Cultivation.CCultivationChapter)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((Cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)8) ? 3 : 11);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 8:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0075:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
