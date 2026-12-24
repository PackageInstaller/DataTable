namespace Cfg.Commoneffect
{
	public sealed class ReducePressurePill : IMessage<ReducePressurePill>, IMessage, IEquatable<ReducePressurePill>, IDeepCloneable<ReducePressurePill>, IBufferMessage
	{
		private static readonly MessageParser<ReducePressurePill> _parser = new MessageParser<ReducePressurePill>(() => new ReducePressurePill());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int ReduceValueFieldNumber = 2;

		private int reduceValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ReducePressurePill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ReducePressurePill.Descriptor;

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
		public int ReduceValue
		{
			get
			{
				return reduceValue_;
			}
			set
			{
				reduceValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ReducePressurePill()
		{
		}

		[DebuggerNonUserCode]
		public ReducePressurePill(ReducePressurePill other)
			: this()
		{
			storyID_ = other.storyID_;
			reduceValue_ = other.reduceValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ReducePressurePill Clone()
		{
			return new ReducePressurePill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ReducePressurePill)(this)).Equals((Cfg.Commoneffect.ReducePressurePill)(other as ReducePressurePill));
		}

		[DebuggerNonUserCode]
		public bool Equals(ReducePressurePill other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue != ((Cfg.Commoneffect.ReducePressurePill)(other)).ReduceValue) ? 3 : 1);
					break;
				case 6:
					num = ((other == this) ? 5 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID == ((Cfg.Commoneffect.ReducePressurePill)(other)).StoryID) ? 7 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID.GetHashCode();
					goto IL_0094;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue.GetHashCode()));
					goto IL_0026;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0094;
				case 3:
					if (((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0094:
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
						goto __obf_state_1135_default;
			__obf_state_1135_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1135_4;
				}
				return;
			__obf_state_1135_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue));
				goto IL_0041;
			__obf_state_1135_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID));
				goto IL_0031;
			__obf_state_1135_default:
				if (((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID != 0)
				{
					goto __obf_state_1135_2;
				}
				goto IL_0031;
			__obf_state_1135_3:
				if (((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue != 0)
				{
					goto __obf_state_1135_5;
				}
				goto IL_0041;
			__obf_state_1135_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0041:
				goto __obf_state_1135_0;
			IL_0031:
				goto __obf_state_1135_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID))));
					goto IL_008d;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f2;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue));
					goto IL_00f2;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_008d:
					num = 3;
					continue;
					IL_00f2:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ReducePressurePill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1136_default;
			__obf_state_1136_1:
				if (((Cfg.Commoneffect.ReducePressurePill)(other)).ReduceValue != 0)
				{
					goto __obf_state_1136_0;
				}
				goto IL_003c;
			__obf_state_1136_0:
				((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue = (((Cfg.Commoneffect.ReducePressurePill)(other)).ReduceValue);
				goto IL_003c;
			__obf_state_1136_default:
				if (((Cfg.Commoneffect.ReducePressurePill)(other)).StoryID != 0)
				{
					goto __obf_state_1136_4;
				}
				goto IL_0034;
			__obf_state_1136_4:
				((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID = (((Cfg.Commoneffect.ReducePressurePill)(other)).StoryID);
				goto IL_0034;
			__obf_state_1136_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_1136_3;
			IL_0034:
				goto __obf_state_1136_1;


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
					case 0:
						((Cfg.Commoneffect.ReducePressurePill)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((Cfg.Commoneffect.ReducePressurePill)(this)).ReduceValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
