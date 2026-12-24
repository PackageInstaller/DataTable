namespace Cfg.Commoneffect
{
	public sealed class GossipTogether : IMessage<GossipTogether>, IMessage, IEquatable<GossipTogether>, IDeepCloneable<GossipTogether>, IBufferMessage
	{
		private static readonly MessageParser<GossipTogether> _parser = new MessageParser<GossipTogether>(() => new GossipTogether());

		private UnknownFieldSet _unknownFields;

		public const int StepProbabilityListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_stepProbabilityList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> stepProbabilityList_ = new RepeatedField<int>();

		public const int UnifiedFieldNumber = 2;

		private int unified_;

		public const int AttrPoolFieldNumber = 3;

		private static readonly FieldCodec<GossipAttrRow> _repeated_attrPool_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Commoneffect.GossipAttrRow>)(Cfg.Commoneffect.GossipAttrRow.Parser));

		private readonly RepeatedField<GossipAttrRow> attrPool_ = new RepeatedField<GossipAttrRow>();

		[DebuggerNonUserCode]
		public static MessageParser<GossipTogether> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[71];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GossipTogether.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> StepProbabilityList => stepProbabilityList_;

		[DebuggerNonUserCode]
		public int Unified
		{
			get
			{
				return unified_;
			}
			set
			{
				unified_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<GossipAttrRow> AttrPool => attrPool_;

		[DebuggerNonUserCode]
		public GossipTogether()
		{
		}

		[DebuggerNonUserCode]
		public GossipTogether(GossipTogether other)
			: this()
		{
			stepProbabilityList_ = ((RepeatedField<int>)(other.stepProbabilityList_)).Clone();
			unified_ = other.unified_;
			attrPool_ = ((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(other.attrPool_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GossipTogether Clone()
		{
			return new GossipTogether(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GossipTogether)(this)).Equals((Cfg.Commoneffect.GossipTogether)(other as GossipTogether));
		}

		[DebuggerNonUserCode]
		public bool Equals(GossipTogether other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(attrPool_)).Equals((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(other.attrPool_)) ? 1 : 8);
					break;
				case 0:
					num = ((other == this) ? 7 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<int>)(stepProbabilityList_)).Equals((RepeatedField<int>)(other.stepProbabilityList_))) ? 9 : 3);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.GossipTogether)(this)).Unified != ((Cfg.Commoneffect.GossipTogether)(other)).Unified) ? 6 : 2);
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
				case 0:
					num2 = ExprUtility.Xor((num2), (attrPool_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= stepProbabilityList_.GetHashCode();
					if (((Cfg.Commoneffect.GossipTogether)(this)).Unified != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004a;
				case 1:
					{
						num2 ^= ((Cfg.Commoneffect.GossipTogether)(this)).Unified.GetHashCode();
						goto IL_004a;
					}
					IL_004a:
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
						goto __obf_state_1157_default;
			__obf_state_1157_2:
				((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(attrPool_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.GossipAttrRow>)(_repeated_attrPool_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1157_3;
				}
				return;
			__obf_state_1157_default:
				((RepeatedField<int>)(stepProbabilityList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_stepProbabilityList_codec));
				if (((Cfg.Commoneffect.GossipTogether)(this)).Unified != 0)
				{
					goto __obf_state_1157_1;
				}
				goto IL_001e;
			__obf_state_1157_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GossipTogether)(this)).Unified));
				goto IL_001e;
			__obf_state_1157_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1157_2;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(attrPool_)).CalculateSize((FieldCodec<Cfg.Commoneffect.GossipAttrRow>)(_repeated_attrPool_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(stepProbabilityList_)).CalculateSize((FieldCodec<int>)(_repeated_stepProbabilityList_codec));
					if (((Cfg.Commoneffect.GossipTogether)(this)).Unified != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00df;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GossipTogether)(this)).Unified))))));
					goto IL_00df;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00df:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GossipTogether other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1158_default;
			__obf_state_1158_default:
				((RepeatedField<int>)(stepProbabilityList_)).Add((IEnumerable<int>)(other.stepProbabilityList_));
				if (((Cfg.Commoneffect.GossipTogether)(other)).Unified != 0)
				{
					goto __obf_state_1158_2;
				}
				goto IL_001c;
			__obf_state_1158_2:
				((Cfg.Commoneffect.GossipTogether)(this)).Unified = (((Cfg.Commoneffect.GossipTogether)(other)).Unified);
				goto IL_001c;
			__obf_state_1158_1:
				{
					((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(attrPool_)).Add((IEnumerable<Cfg.Commoneffect.GossipAttrRow>)(other.attrPool_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1158_1;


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
					case 4:
						if (num2 == (uint)(10))
						{
							goto IL_0090;
						}
						goto IL_00f1;
					case 5:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_00f1;
						}
						num = 8;
						continue;
					case 8:
						((RepeatedField<Cfg.Commoneffect.GossipAttrRow>)(attrPool_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.GossipAttrRow>)(_repeated_attrPool_codec));
						break;
					case 7:
						((RepeatedField<int>)(stepProbabilityList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_stepProbabilityList_codec));
						break;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					default:
						num = ((num2 <= (uint)(10)) ? 1 : 3);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						((Cfg.Commoneffect.GossipTogether)(this)).Unified = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						{
							if (num2 != (uint)8)
							{
								num = 4;
								continue;
							}
							goto IL_0090;
						}
						IL_0090:
						num = 7;
						continue;
						IL_00f1:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
