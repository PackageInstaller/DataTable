namespace Cfg.Logiccondition
{
	public sealed class ConditionCompleteStoryIDInScript : IMessage<ConditionCompleteStoryIDInScript>, IMessage, IEquatable<ConditionCompleteStoryIDInScript>, IDeepCloneable<ConditionCompleteStoryIDInScript>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCompleteStoryIDInScript> _parser = new MessageParser<ConditionCompleteStoryIDInScript>(() => new ConditionCompleteStoryIDInScript());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int MustCompleteFieldNumber = 2;

		private bool mustComplete_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCompleteStoryIDInScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCompleteStoryIDInScript.Descriptor;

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
		public bool MustComplete
		{
			get
			{
				return mustComplete_;
			}
			set
			{
				mustComplete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCompleteStoryIDInScript()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCompleteStoryIDInScript(ConditionCompleteStoryIDInScript other)
			: this()
		{
			storyID_ = other.storyID_;
			mustComplete_ = other.mustComplete_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCompleteStoryIDInScript Clone()
		{
			return new ConditionCompleteStoryIDInScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).Equals((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other as ConditionCompleteStoryIDInScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCompleteStoryIDInScript other)
		{
			int num = ((other == null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 5 : 3);
					break;
				case 3:
					num = ((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID != ((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).StoryID) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete == ((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).MustComplete) ? 7 : 2);
					break;
				case 7:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005f;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete.GetHashCode();
					goto IL_00ba;
				case 0:
					if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete)
					{
						num = 1;
						continue;
					}
					goto IL_00ba;
				case 4:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID.GetHashCode();
						goto IL_005f;
					}
					IL_005f:
					num = 0;
					continue;
					IL_00ba:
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
						goto __obf_state_784_default;
			__obf_state_784_3:
				if (_unknownFields != null)
				{
					goto __obf_state_784_0;
				}
				return;
			__obf_state_784_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID));
				goto IL_0029;
			__obf_state_784_5:
				if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete)
				{
					goto __obf_state_784_1;
				}
				goto IL_00c7;
			__obf_state_784_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c7;
			__obf_state_784_default:
				if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID != 0)
				{
					goto __obf_state_784_4;
				}
				goto IL_0029;
			__obf_state_784_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0029:
				goto __obf_state_784_5;
			IL_00c7:
				goto __obf_state_784_3;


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
				case 1:
					num2 += 2;
					goto IL_0050;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete)
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d1;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID))));
						goto IL_00d1;
					}
					IL_00d1:
					num = 4;
					continue;
					IL_0050:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCompleteStoryIDInScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_785_default;
			__obf_state_785_default:
				if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).StoryID != 0)
				{
					goto __obf_state_785_0;
				}
				goto IL_0098;
			__obf_state_785_4:
				if (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).MustComplete)
				{
					goto __obf_state_785_3;
				}
				goto IL_005a;
			__obf_state_785_0:
				((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID = (((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).StoryID);
				goto IL_0098;
			__obf_state_785_3:
				((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete = ((((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(other)).MustComplete ? ((byte)1) : ((byte)0))) != 0;
				goto IL_005a;
			__obf_state_785_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_785_4;
			IL_005a:
				goto __obf_state_785_2;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 2:
						((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(this)).MustComplete = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
