namespace Cfg.Storyarchive
{
	public sealed class CPlotProgress : IMessage<CPlotProgress>, IMessage, IEquatable<CPlotProgress>, IDeepCloneable<CPlotProgress>, IBufferMessage
	{
		private static readonly MessageParser<CPlotProgress> _parser = new MessageParser<CPlotProgress>(() => new CPlotProgress());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ModuleSystemFieldNumber = 2;

		private ModuleSystem moduleSystem_;

		public const int TagListFieldNumber = 3;

		private static readonly FieldCodec<TagType> _repeated_tagList_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.Storyarchive.TagType, int>)((Func<TagType, int>)((TagType x) => (int)x)), (Func<int, Cfg.Storyarchive.TagType>)((Func<int, TagType>)((int x) => (TagType)x)));

		private readonly RepeatedField<TagType> tagList_;

		public const int NotFillStoryIDFieldNumber = 4;

		private int notFillStoryID_;

		public const int ProgressTaskFieldNumber = 5;

		private static readonly FieldCodec<ProgressTask> _repeated_progressTask_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Storyarchive.ProgressTask>)(Cfg.Storyarchive.ProgressTask.Parser));

		private readonly RepeatedField<ProgressTask> progressTask_;

		[DebuggerNonUserCode]
		public static MessageParser<CPlotProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.CPlotProgress.Descriptor;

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
		public ModuleSystem ModuleSystem
		{
			get
			{
				return moduleSystem_;
			}
			set
			{
				moduleSystem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<TagType> TagList => tagList_;

		[DebuggerNonUserCode]
		public int NotFillStoryID
		{
			get
			{
				return notFillStoryID_;
			}
			set
			{
				notFillStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ProgressTask> ProgressTask => progressTask_;

		[DebuggerNonUserCode]
		public CPlotProgress()
		{
			tagList_ = new RepeatedField<TagType>();
			progressTask_ = new RepeatedField<ProgressTask>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CPlotProgress(CPlotProgress other)
		{
			int num = 0;
			CPlotProgress cPlotProgress3 = default;
			CPlotProgress cPlotProgress = default;
			object obj = default;
			while (true)
			{
				CPlotProgress cPlotProgress2;
				object obj2;
				switch (num)
				{
				case 2:
					cPlotProgress2 = cPlotProgress3;
					obj2 = null;
					goto IL_006c;
				case 3:
					cPlotProgress2 = cPlotProgress3;
					obj2 = ((Cfg.Storyarchive.ModuleSystem)(other.moduleSystem_)).Clone();
					goto IL_006c;
				case 1:
					{
						cPlotProgress.moduleSystem_ = (ModuleSystem)obj;
						tagList_ = ((RepeatedField<Cfg.Storyarchive.TagType>)(other.tagList_)).Clone();
						notFillStoryID_ = other.notFillStoryID_;
						progressTask_ = ((RepeatedField<Cfg.Storyarchive.ProgressTask>)(other.progressTask_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					cPlotProgress = cPlotProgress2;
					num = 1;
					continue;
				}
				this..ctor();
				iD_ = other.iD_;
				if (other.moduleSystem_ == null)
				{
					cPlotProgress3 = this;
					num = 2;
				}
				else
				{
					cPlotProgress3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public CPlotProgress Clone()
		{
			return new CPlotProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.CPlotProgress)(this)).Equals((Cfg.Storyarchive.CPlotProgress)(other as CPlotProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPlotProgress other)
		{
			int num = ((other == null) ? 5 : 8);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = (((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).Equals((RepeatedField<Cfg.Storyarchive.TagType>)(other.tagList_)) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 12 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Storyarchive.CPlotProgress)(this)).ID == ((Cfg.Storyarchive.CPlotProgress)(other)).ID) ? 4 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (((RepeatedField<Cfg.Storyarchive.ProgressTask>)(progressTask_)).Equals((RepeatedField<Cfg.Storyarchive.ProgressTask>)(other.progressTask_)) ? 6 : 0);
					break;
				case 4:
					num = ((!object.Equals(((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem, ((Cfg.Storyarchive.CPlotProgress)(other)).ModuleSystem)) ? 13 : 10);
					break;
				case 2:
					num = ((((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID == ((Cfg.Storyarchive.CPlotProgress)(other)).NotFillStoryID) ? 7 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (moduleSystem_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00b8;
				case 6:
					num2 ^= ((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID.GetHashCode();
					goto IL_0113;
				case 4:
					num2 = ExprUtility.Xor((num2), (tagList_.GetHashCode()));
					if (((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0113;
				case 0:
					num2 ^= ((Cfg.Storyarchive.CPlotProgress)(this)).ID.GetHashCode();
					goto IL_00ad;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Storyarchive.CPlotProgress)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ad;
				case 1:
					num2 = ExprUtility.Xor((num2), (progressTask_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					{
						num2 ^= ((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem.GetHashCode();
						goto IL_00b8;
					}
					IL_00ad:
					num = 7;
					continue;
					IL_00b8:
					num = 4;
					continue;
					IL_0113:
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
						goto __obf_state_424_default;
			__obf_state_424_5:
				((RepeatedField<Cfg.Storyarchive.ProgressTask>)(progressTask_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.ProgressTask>)(_repeated_progressTask_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_424_3;
				}
				return;
			__obf_state_424_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_424_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CPlotProgress)(this)).ID));
				goto IL_00cf;
			__obf_state_424_default:
				if (((Cfg.Storyarchive.CPlotProgress)(this)).ID != 0)
				{
					goto __obf_state_424_2;
				}
				goto IL_00cf;
			__obf_state_424_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID));
				goto IL_0082;
			__obf_state_424_1:
				((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
				if (((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID != 0)
				{
					goto __obf_state_424_6;
				}
				goto IL_0082;
			__obf_state_424_7:
				if (moduleSystem_ != null)
				{
					goto __obf_state_424_0;
				}
				goto IL_00b5;
			__obf_state_424_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem));
					goto IL_00b5;
				}
			IL_00cf:
				goto __obf_state_424_7;
			IL_00b5:
				goto __obf_state_424_1;
			IL_0082:
				goto __obf_state_424_5;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Storyarchive.CPlotProgress)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009f;
				case 7:
					num2 += ((RepeatedField<Cfg.Storyarchive.ProgressTask>)(progressTask_)).CalculateSize((FieldCodec<Cfg.Storyarchive.ProgressTask>)(_repeated_progressTask_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (moduleSystem_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 6:
					num2 += ((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
					if (((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CPlotProgress)(this)).ID))));
					goto IL_009f;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem))));
					goto IL_00ca;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID));
						goto IL_0072;
					}
					IL_0072:
					num = 7;
					continue;
					IL_00ca:
					num = 6;
					continue;
					IL_009f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPlotProgress other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_425_default;
			__obf_state_425_0:
				((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).Add((IEnumerable<Cfg.Storyarchive.TagType>)(other.tagList_));
				if (((Cfg.Storyarchive.CPlotProgress)(other)).NotFillStoryID != 0)
				{
					goto __obf_state_425_7;
				}
				goto IL_003f;
			__obf_state_425_default:
				if (((Cfg.Storyarchive.CPlotProgress)(other)).ID != 0)
				{
					goto __obf_state_425_6;
				}
				goto IL_0129;
			__obf_state_425_4:
				if (moduleSystem_ == null)
				{
					goto __obf_state_425_2;
				}
				goto IL_0047;
			__obf_state_425_2:
				((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem = (Cfg.Storyarchive.ModuleSystem)(new ModuleSystem());
				goto IL_0047;
			__obf_state_425_6:
				((Cfg.Storyarchive.CPlotProgress)(this)).ID = (((Cfg.Storyarchive.CPlotProgress)(other)).ID);
				goto IL_0129;
			__obf_state_425_3:
				if (other.moduleSystem_ != null)
				{
					goto __obf_state_425_4;
				}
				goto IL_0093;
			__obf_state_425_8:
				((Cfg.Storyarchive.ModuleSystem)(((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem)).MergeFrom((Cfg.Storyarchive.ModuleSystem)(((Cfg.Storyarchive.CPlotProgress)(other)).ModuleSystem));
				goto IL_0093;
			__obf_state_425_7:
				((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID = (((Cfg.Storyarchive.CPlotProgress)(other)).NotFillStoryID);
				goto IL_003f;
			__obf_state_425_5:
				{
					((RepeatedField<Cfg.Storyarchive.ProgressTask>)(progressTask_)).Add((IEnumerable<Cfg.Storyarchive.ProgressTask>)(other.progressTask_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0129:
				goto __obf_state_425_3;
			IL_0093:
				goto __obf_state_425_0;
			IL_0047:
				goto __obf_state_425_8;
			IL_003f:
				goto __obf_state_425_5;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 13:
						((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
						break;
					case 3:
						if (num2 != (uint)(26))
						{
							num = 11;
							continue;
						}
						goto IL_015c;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem));
						break;
					case 10:
						if (moduleSystem_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0217;
					case 2:
						num = ((num2 == (uint)8) ? 0 : 7);
						continue;
					case 4:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_015c;
						}
						goto IL_01c6;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 15;
							continue;
						}
						goto IL_01c6;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 2);
						continue;
					case 7:
						num = ((num2 == (uint)18) ? 10 : 4);
						continue;
					case 12:
						((Cfg.Storyarchive.CPlotProgress)(this)).NotFillStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Storyarchive.CPlotProgress)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 != (uint)32) ? 8 : 12);
						continue;
					case 15:
						((RepeatedField<Cfg.Storyarchive.ProgressTask>)(progressTask_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.ProgressTask>)(_repeated_progressTask_codec));
						break;
					case 9:
						((Cfg.Storyarchive.CPlotProgress)(this)).ModuleSystem = (Cfg.Storyarchive.ModuleSystem)(new ModuleSystem());
						goto IL_0217;
					case 5:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_01c6:
						num = 14;
						continue;
						IL_015c:
						num = 13;
						continue;
						IL_0217:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
