namespace Cfg.Glorymemory
{
	public sealed class CGloryMemoryStory : IMessage<CGloryMemoryStory>, IMessage, IEquatable<CGloryMemoryStory>, IDeepCloneable<CGloryMemoryStory>, IBufferMessage
	{
		private static readonly MessageParser<CGloryMemoryStory> _parser = new MessageParser<CGloryMemoryStory>(() => new CGloryMemoryStory());

		private UnknownFieldSet _unknownFields;

		public const int ChapterIDFieldNumber = 1;

		private int chapterID_;

		public const int TeamIDFieldNumber = 2;

		private global::Cfg.Teamname.TeamID teamID_;

		public const int TitleFieldNumber = 3;

		private string title_ = "";

		public const int TextFieldNumber = 4;

		private string text_ = "";

		public const int Image1FieldNumber = 5;

		private string image1_ = "";

		public const int Image2FieldNumber = 6;

		private string image2_ = "";

		public const int Image3FieldNumber = 7;

		private string image3_ = "";

		public const int RequireBadgeListFieldNumber = 8;

		private static readonly FieldCodec<int> _repeated_requireBadgeList_codec = FieldCodec.ForInt32(((uint)66));

		private readonly RepeatedField<int> requireBadgeList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CGloryMemoryStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Glorymemory.CGloryMemoryStory.Descriptor;

		[DebuggerNonUserCode]
		public int ChapterID
		{
			get
			{
				return chapterID_;
			}
			set
			{
				chapterID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Teamname.TeamID TeamID
		{
			get
			{
				return teamID_;
			}
			set
			{
				teamID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Title
		{
			get
			{
				return title_;
			}
			set
			{
				title_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Image1
		{
			get
			{
				return image1_;
			}
			set
			{
				image1_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Image2
		{
			get
			{
				return image2_;
			}
			set
			{
				image2_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Image3
		{
			get
			{
				return image3_;
			}
			set
			{
				image3_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RequireBadgeList => requireBadgeList_;

		[DebuggerNonUserCode]
		public CGloryMemoryStory()
		{
		}

		[DebuggerNonUserCode]
		public CGloryMemoryStory(CGloryMemoryStory other)
			: this()
		{
			chapterID_ = other.chapterID_;
			teamID_ = other.teamID_;
			title_ = other.title_;
			text_ = other.text_;
			image1_ = other.image1_;
			image2_ = other.image2_;
			image3_ = other.image3_;
			requireBadgeList_ = ((RepeatedField<int>)(other.requireBadgeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CGloryMemoryStory Clone()
		{
			return new CGloryMemoryStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Glorymemory.CGloryMemoryStory)(this)).Equals((Cfg.Glorymemory.CGloryMemoryStory)(other as CGloryMemoryStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CGloryMemoryStory other)
		{
			int num = ((other == null) ? 12 : 11);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title != ((Cfg.Glorymemory.CGloryMemoryStory)(other)).Title)) ? 1 : 9);
					break;
				case 6:
					return (byte)(1) != 0;
				case 11:
					num = ((other == this) ? 6 : 16);
					break;
				case 4:
					num = (((RepeatedField<int>)(requireBadgeList_)).Equals((RepeatedField<int>)(other.requireBadgeList_)) ? 18 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text != ((Cfg.Glorymemory.CGloryMemoryStory)(other)).Text) ? 13 : 17);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID == ((Cfg.Glorymemory.CGloryMemoryStory)(other)).TeamID) ? 7 : 14);
					break;
				case 19:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 15:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2 != ((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image2)) ? 10 : 19);
					break;
				case 10:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3 != ((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image3)) ? 4 : 3);
					break;
				case 16:
					num = ((((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID == ((Cfg.Glorymemory.CGloryMemoryStory)(other)).ChapterID) ? 8 : 2);
					break;
				case 14:
					return (byte)(0) != 0;
				case 17:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1 != ((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image1)) ? 15 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_011b;
				case 10:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 7;
						continue;
					}
					goto IL_0246;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text.GetHashCode()));
					goto IL_0195;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2.GetHashCode()));
					goto IL_01ab;
				case 12:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title.GetHashCode();
					goto IL_0078;
				case 9:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1.GetHashCode();
					goto IL_01d4;
				case 0:
					num2 ^= requireBadgeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01d4;
				case 13:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0080;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID.GetHashCode();
					goto IL_0246;
				case 1:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID.GetHashCode();
					goto IL_011b;
				case 14:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3.GetHashCode();
					goto IL_0080;
				case 5:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0078;
				case 6:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0195;
				case 11:
					{
						if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01ab;
					}
					IL_0195:
					num = 3;
					continue;
					IL_011b:
					num = 10;
					continue;
					IL_0080:
					num = 0;
					continue;
					IL_0246:
					num = 5;
					continue;
					IL_01d4:
					num = 11;
					continue;
					IL_0078:
					num = 6;
					continue;
					IL_01ab:
					num = 13;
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
						goto __obf_state_877_default;
			__obf_state_877_13:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title.Length != 0)
				{
					goto __obf_state_877_2;
				}
				goto IL_01aa;
			__obf_state_877_9:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2.Length != 0)
				{
					goto __obf_state_877_12;
				}
				goto IL_00b1;
			__obf_state_877_11:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text.Length != 0)
				{
					goto __obf_state_877_15;
				}
				goto IL_02a0;
			__obf_state_877_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID));
				goto IL_007b;
			__obf_state_877_0:
				((RepeatedField<int>)(requireBadgeList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_requireBadgeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_877_14;
				}
				return;
			__obf_state_877_7:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1.Length != 0)
				{
					goto __obf_state_877_8;
				}
				goto IL_006b;
			__obf_state_877_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_877_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2));
				goto IL_00b1;
			__obf_state_877_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text));
				goto IL_02a0;
			__obf_state_877_default:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID != 0)
				{
					goto __obf_state_877_6;
				}
				goto IL_0295;
			__obf_state_877_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1));
				goto IL_006b;
			__obf_state_877_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID));
				goto IL_0295;
			__obf_state_877_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3));
				goto IL_0115;
			__obf_state_877_1:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3.Length != 0)
				{
					goto __obf_state_877_5;
				}
				goto IL_0115;
			__obf_state_877_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title));
				goto IL_01aa;
			__obf_state_877_4:
				{
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
					{
						goto __obf_state_877_10;
					}
					goto IL_007b;
				}
			IL_02a0:
				goto __obf_state_877_7;
			IL_0115:
				goto __obf_state_877_0;
			IL_0295:
				goto __obf_state_877_4;
			IL_01aa:
				goto __obf_state_877_11;
			IL_006b:
				goto __obf_state_877_9;
			IL_00b1:
				goto __obf_state_877_1;
			IL_007b:
				goto __obf_state_877_13;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0209;
				case 6:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 15;
						continue;
					}
					goto IL_032f;
				case 8:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_025b;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title));
					goto IL_01fe;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID))))));
					goto IL_032f;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1));
					goto IL_02ae;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID))));
					goto IL_01f3;
				case 2:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0245;
				default:
					num2 = 0;
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01f3;
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(requireBadgeList_)).CalculateSize((FieldCodec<int>)(_repeated_requireBadgeList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3));
					goto IL_025b;
				case 3:
					if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02ae;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text))))));
					goto IL_0245;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2))));
					goto IL_0209;
				case 10:
					{
						if (((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title.Length != 0)
						{
							num = 12;
							continue;
						}
						goto IL_01fe;
					}
					IL_025b:
					num = 7;
					continue;
					IL_0209:
					num = 8;
					continue;
					IL_032f:
					num = 10;
					continue;
					IL_0245:
					num = 3;
					continue;
					IL_01f3:
					num = 6;
					continue;
					IL_02ae:
					num = 11;
					continue;
					IL_01fe:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CGloryMemoryStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_878_default;
			__obf_state_878_12:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).TeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_878_13;
				}
				goto IL_01da;
			__obf_state_878_4:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1 = (string)(((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image1);
				goto IL_023a;
			__obf_state_878_9:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2 = (string)(((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image2);
				goto IL_01a3;
			__obf_state_878_14:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title = (string)(((Cfg.Glorymemory.CGloryMemoryStory)(other)).Title);
				goto IL_0114;
			__obf_state_878_7:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text = (string)(((Cfg.Glorymemory.CGloryMemoryStory)(other)).Text);
				goto IL_006f;
			__obf_state_878_default:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).ChapterID != 0)
				{
					goto __obf_state_878_0;
				}
				goto IL_01e5;
			__obf_state_878_6:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image3.Length != 0)
				{
					goto __obf_state_878_2;
				}
				goto IL_01ae;
			__obf_state_878_3:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image2.Length != 0)
				{
					goto __obf_state_878_9;
				}
				goto IL_01a3;
			__obf_state_878_8:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image1.Length != 0)
				{
					goto __obf_state_878_4;
				}
				goto IL_023a;
			__obf_state_878_1:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).Text.Length != 0)
				{
					goto __obf_state_878_7;
				}
				goto IL_006f;
			__obf_state_878_0:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID = (((Cfg.Glorymemory.CGloryMemoryStory)(other)).ChapterID);
				goto IL_01e5;
			__obf_state_878_2:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3 = (string)(((Cfg.Glorymemory.CGloryMemoryStory)(other)).Image3);
				goto IL_01ae;
			__obf_state_878_13:
				((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID = (Cfg.Teamname.TeamID)((int)((Cfg.Glorymemory.CGloryMemoryStory)(other)).TeamID);
				goto IL_01da;
			__obf_state_878_11:
				if (((Cfg.Glorymemory.CGloryMemoryStory)(other)).Title.Length != 0)
				{
					goto __obf_state_878_14;
				}
				goto IL_0114;
			__obf_state_878_5:
				{
					((RepeatedField<int>)(requireBadgeList_)).Add((IEnumerable<int>)(other.requireBadgeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01a3:
				goto __obf_state_878_6;
			IL_023a:
				goto __obf_state_878_3;
			IL_01ae:
				goto __obf_state_878_5;
			IL_01da:
				goto __obf_state_878_11;
			IL_01e5:
				goto __obf_state_878_12;
			IL_006f:
				goto __obf_state_878_8;
			IL_0114:
				goto __obf_state_878_1;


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
					case 20:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).TeamID = (Cfg.Teamname.TeamID)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						if (num2 == (uint)66)
						{
							goto IL_01b1;
						}
						goto IL_029b;
					case 15:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						((RepeatedField<int>)(requireBadgeList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_requireBadgeList_codec));
						break;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_029b;
						}
						num = 20;
						continue;
					case 21:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						num = ((num2 > (uint)16) ? 10 : 9);
						continue;
					default:
						num = ((num2 > (uint)34) ? 6 : 3);
						continue;
					case 18:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image1 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 10:
						num = ((num2 != (uint)(26)) ? 1 : 15);
						continue;
					case 12:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 7 : 13);
						continue;
					case 1:
						if (num2 == (uint)34)
						{
							num = 4;
							continue;
						}
						goto IL_029b;
					case 7:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image3 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((Cfg.Glorymemory.CGloryMemoryStory)(this)).Image2 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 <= (uint)(50)) ? 19 : 12);
						continue;
					case 5:
						if (num2 != (uint)(50))
						{
							goto IL_029b;
						}
						num = 16;
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 0 : 14);
						continue;
					case 19:
						num = ((num2 != (uint)(42)) ? 5 : 18);
						continue;
					case 13:
						if (num2 != (uint)64)
						{
							num = 8;
							continue;
						}
						goto IL_01b1;
					case 14:
						{
							((Cfg.Glorymemory.CGloryMemoryStory)(this)).ChapterID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_029b:
						num = 21;
						continue;
						IL_01b1:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
