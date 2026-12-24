namespace Cfg.Commoneffect
{
	public sealed class IAmFreeByStory : IMessage<IAmFreeByStory>, IMessage, IEquatable<IAmFreeByStory>, IDeepCloneable<IAmFreeByStory>, IBufferMessage
	{
		private static readonly MessageParser<IAmFreeByStory> _parser = new MessageParser<IAmFreeByStory>(() => new IAmFreeByStory());

		private UnknownFieldSet _unknownFields;

		public const int AssistEffectIdFieldNumber = 1;

		private int assistEffectId_;

		public const int AssistEffectLvFieldNumber = 2;

		private int assistEffectLv_;

		[DebuggerNonUserCode]
		public static MessageParser<IAmFreeByStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.IAmFreeByStory.Descriptor;

		[DebuggerNonUserCode]
		public int AssistEffectId
		{
			get
			{
				return assistEffectId_;
			}
			set
			{
				assistEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistEffectLv
		{
			get
			{
				return assistEffectLv_;
			}
			set
			{
				assistEffectLv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IAmFreeByStory()
		{
		}

		[DebuggerNonUserCode]
		public IAmFreeByStory(IAmFreeByStory other)
			: this()
		{
			assistEffectId_ = other.assistEffectId_;
			assistEffectLv_ = other.assistEffectLv_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public IAmFreeByStory Clone()
		{
			return new IAmFreeByStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.IAmFreeByStory)(this)).Equals((Cfg.Commoneffect.IAmFreeByStory)(other as IAmFreeByStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(IAmFreeByStory other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId == ((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectId) ? 7 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv == ((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectLv) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 6 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 5:
					if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d5;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv.GetHashCode()));
					goto IL_00d5;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId.GetHashCode();
					goto IL_00e0;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00e0;
					}
					IL_00d5:
					num = 3;
					continue;
					IL_00e0:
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
						goto __obf_state_1107_default;
			__obf_state_1107_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId));
				goto IL_0060;
			__obf_state_1107_4:
				if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv != 0)
				{
					goto __obf_state_1107_3;
				}
				goto IL_00eb;
			__obf_state_1107_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1107_0;
				}
				return;
			__obf_state_1107_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1107_default:
				if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId != 0)
				{
					goto __obf_state_1107_2;
				}
				goto IL_0060;
			__obf_state_1107_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv));
					goto IL_00eb;
				}
			IL_00eb:
				goto __obf_state_1107_1;
			IL_0060:
				goto __obf_state_1107_4;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId));
					goto IL_0069;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0069;
				case 5:
					if (((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0104;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv))))));
					goto IL_0104;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0069:
					num = 5;
					continue;
					IL_0104:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(IAmFreeByStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1108_default;
			__obf_state_1108_4:
				((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv = (((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectLv);
				goto IL_004d;
			__obf_state_1108_default:
				if (((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectId != 0)
				{
					goto __obf_state_1108_3;
				}
				goto IL_003d;
			__obf_state_1108_0:
				if (((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectLv != 0)
				{
					goto __obf_state_1108_4;
				}
				goto IL_004d;
			__obf_state_1108_3:
				((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId = (((Cfg.Commoneffect.IAmFreeByStory)(other)).AssistEffectId);
				goto IL_003d;
			__obf_state_1108_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004d:
				goto __obf_state_1108_2;
			IL_003d:
				goto __obf_state_1108_0;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					case 2:
						((Cfg.Commoneffect.IAmFreeByStory)(this)).AssistEffectLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
