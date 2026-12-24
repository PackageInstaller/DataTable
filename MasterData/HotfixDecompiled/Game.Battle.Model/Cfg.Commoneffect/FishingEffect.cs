namespace Cfg.Commoneffect
{
	public sealed class FishingEffect : IMessage<FishingEffect>, IMessage, IEquatable<FishingEffect>, IDeepCloneable<FishingEffect>, IBufferMessage
	{
		private static readonly MessageParser<FishingEffect> _parser = new MessageParser<FishingEffect>(() => new FishingEffect());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		[DebuggerNonUserCode]
		public static MessageParser<FishingEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2022886147), (-1018384833))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.FishingEffect.Descriptor;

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
		public FishingEffect()
		{
		}

		[DebuggerNonUserCode]
		public FishingEffect(FishingEffect other)
			: this()
		{
			storyID_ = other.storyID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FishingEffect Clone()
		{
			return new FishingEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.FishingEffect)(this)).Equals((Cfg.Commoneffect.FishingEffect)(other as FishingEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(FishingEffect other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.FishingEffect)(this)).StoryID != ((Cfg.Commoneffect.FishingEffect)(other)).StoryID) ? 1 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.FishingEffect)(this)).StoryID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0084;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.FishingEffect)(this)).StoryID.GetHashCode()));
					goto IL_0084;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0084:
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
						goto __obf_state_1149_default;
			__obf_state_1149_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1149_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1149_3;
				}
				return;
			__obf_state_1149_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.FishingEffect)(this)).StoryID));
				goto IL_0031;
			__obf_state_1149_default:
				{
					if (((Cfg.Commoneffect.FishingEffect)(this)).StoryID != 0)
					{
						goto __obf_state_1149_1;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_1149_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.FishingEffect)(this)).StoryID))));
					goto IL_004e;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.FishingEffect)(this)).StoryID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FishingEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1150_default;
			__obf_state_1150_default:
				if (((Cfg.Commoneffect.FishingEffect)(other)).StoryID != 0)
				{
					goto __obf_state_1150_2;
				}
				goto IL_0059;
			__obf_state_1150_2:
				((Cfg.Commoneffect.FishingEffect)(this)).StoryID = (((Cfg.Commoneffect.FishingEffect)(other)).StoryID);
				goto IL_0059;
			__obf_state_1150_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1150_1;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 3:
						((Cfg.Commoneffect.FishingEffect)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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
