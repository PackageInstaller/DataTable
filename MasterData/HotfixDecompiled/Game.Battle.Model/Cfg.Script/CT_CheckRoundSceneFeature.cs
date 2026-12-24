namespace Cfg.Script
{
	public sealed class CT_CheckRoundSceneFeature : IMessage<CT_CheckRoundSceneFeature>, IMessage, IEquatable<CT_CheckRoundSceneFeature>, IDeepCloneable<CT_CheckRoundSceneFeature>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRoundSceneFeature> _parser = new MessageParser<CT_CheckRoundSceneFeature>(() => new CT_CheckRoundSceneFeature());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int TagsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Passive.EPSkillTag> _repeated_tags_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Passive.EPSkillTag, int>)((Func<global::Cfg.Passive.EPSkillTag, int>)((global::Cfg.Passive.EPSkillTag x) => (int)x)), (Func<int, Cfg.Passive.EPSkillTag>)((Func<int, global::Cfg.Passive.EPSkillTag>)((int x) => (global::Cfg.Passive.EPSkillTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EPSkillTag> tags_ = new RepeatedField<global::Cfg.Passive.EPSkillTag>();

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRoundSceneFeature> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[44];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRoundSceneFeature.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Passive.EPSkillTag> Tags => tags_;

		[DebuggerNonUserCode]
		public CT_CheckRoundSceneFeature()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundSceneFeature(CT_CheckRoundSceneFeature other)
			: this()
		{
			invert_ = other.invert_;
			tags_ = ((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundSceneFeature Clone()
		{
			return new CT_CheckRoundSceneFeature(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Equals((Cfg.Script.CT_CheckRoundSceneFeature)(other as CT_CheckRoundSceneFeature));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRoundSceneFeature other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert != ((Cfg.Script.CT_CheckRoundSceneFeature)(other)).Invert) ? 4 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_)) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert.GetHashCode()));
					goto IL_0097;
				case 2:
					num2 ^= tags_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert)
						{
							num = 3;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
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
						goto __obf_state_537_default;
			__obf_state_537_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_537_1:
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_537_2;
				}
				return;
			__obf_state_537_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_007c;
			__obf_state_537_default:
				{
					if (((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert)
					{
						goto __obf_state_537_3;
					}
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_537_1;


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
				case 3:
					num2 += 2;
					goto IL_009e;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_009e;
				case 0:
					num2 += ((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_009e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRoundSceneFeature other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_538_default;
			__obf_state_538_0:
				((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert = ((((Cfg.Script.CT_CheckRoundSceneFeature)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0058;
			__obf_state_538_default:
				if (((Cfg.Script.CT_CheckRoundSceneFeature)(other)).Invert)
				{
					goto __obf_state_538_0;
				}
				goto IL_0058;
			__obf_state_538_2:
				{
					((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillTag>)(other.tags_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_538_2;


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
						((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
						break;
					case 1:
						((Cfg.Script.CT_CheckRoundSceneFeature)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_0037;
					case 6:
						{
							if (num2 != (uint)18)
							{
								num = 2;
								continue;
							}
							goto IL_0037;
						}
						IL_0037:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
