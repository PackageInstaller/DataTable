namespace Cfg.Presetteam
{
	public sealed class SceneFeatureRandomData : IMessage<SceneFeatureRandomData>, IMessage, IEquatable<SceneFeatureRandomData>, IDeepCloneable<SceneFeatureRandomData>, IBufferMessage
	{
		private static readonly MessageParser<SceneFeatureRandomData> _parser = new MessageParser<SceneFeatureRandomData>(() => new SceneFeatureRandomData());

		private UnknownFieldSet _unknownFields;

		public const int RoundFieldNumber = 1;

		private int round_;

		public const int WeightFieldNumber = 2;

		private int weight_;

		public const int PassiveIdFieldNumber = 3;

		private int passiveId_;

		[DebuggerNonUserCode]
		public static MessageParser<SceneFeatureRandomData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.SceneFeatureRandomData.Descriptor;

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Weight
		{
			get
			{
				return weight_;
			}
			set
			{
				weight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PassiveId
		{
			get
			{
				return passiveId_;
			}
			set
			{
				passiveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public SceneFeatureRandomData()
		{
		}

		[DebuggerNonUserCode]
		public SceneFeatureRandomData(SceneFeatureRandomData other)
			: this()
		{
			round_ = other.round_;
			weight_ = other.weight_;
			passiveId_ = other.passiveId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SceneFeatureRandomData Clone()
		{
			return new SceneFeatureRandomData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.SceneFeatureRandomData)(this)).Equals((Cfg.Presetteam.SceneFeatureRandomData)(other as SceneFeatureRandomData));
		}

		[DebuggerNonUserCode]
		public bool Equals(SceneFeatureRandomData other)
		{
			int num = ((other == null) ? 9 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId == ((Cfg.Presetteam.SceneFeatureRandomData)(other)).PassiveId) ? 1 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 8 : 7);
					break;
				case 5:
					num = ((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight != ((Cfg.Presetteam.SceneFeatureRandomData)(other)).Weight) ? 0 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round != ((Cfg.Presetteam.SceneFeatureRandomData)(other)).Round) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId.GetHashCode()));
					goto IL_00ea;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0121;
				default:
					num2 = 1;
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012c;
				case 5:
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ea;
				case 3:
					num2 ^= ((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round.GetHashCode();
					goto IL_012c;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight.GetHashCode()));
						goto IL_0121;
					}
					IL_00ea:
					num = 0;
					continue;
					IL_012c:
					num = 4;
					continue;
					IL_0121:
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
						goto __obf_state_620_default;
			__obf_state_620_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_620_default:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round != 0)
				{
					goto __obf_state_620_3;
				}
				goto IL_004c;
			__obf_state_620_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId));
				goto IL_0094;
			__obf_state_620_4:
				if (_unknownFields != null)
				{
					goto __obf_state_620_6;
				}
				return;
			__obf_state_620_0:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId != 0)
				{
					goto __obf_state_620_7;
				}
				goto IL_0094;
			__obf_state_620_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round));
				goto IL_004c;
			__obf_state_620_2:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight != 0)
				{
					goto __obf_state_620_1;
				}
				goto IL_00ac;
			__obf_state_620_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight));
					goto IL_00ac;
				}
			IL_00ac:
				goto __obf_state_620_0;
			IL_004c:
				goto __obf_state_620_2;
			IL_0094:
				goto __obf_state_620_4;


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
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0135;
				default:
					num2 = 0;
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0078;
				case 5:
					if (((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004b;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round))));
					goto IL_0078;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight))))));
					goto IL_004b;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId))))));
						goto IL_0135;
					}
					IL_004b:
					num = 1;
					continue;
					IL_0135:
					num = 3;
					continue;
					IL_0078:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SceneFeatureRandomData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_621_default;
			__obf_state_621_1:
				((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId = (((Cfg.Presetteam.SceneFeatureRandomData)(other)).PassiveId);
				goto IL_00d5;
			__obf_state_621_6:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(other)).PassiveId != 0)
				{
					goto __obf_state_621_1;
				}
				goto IL_00d5;
			__obf_state_621_default:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(other)).Round != 0)
				{
					goto __obf_state_621_5;
				}
				goto IL_003f;
			__obf_state_621_2:
				((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight = (((Cfg.Presetteam.SceneFeatureRandomData)(other)).Weight);
				goto IL_0037;
			__obf_state_621_5:
				((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round = (((Cfg.Presetteam.SceneFeatureRandomData)(other)).Round);
				goto IL_003f;
			__obf_state_621_4:
				if (((Cfg.Presetteam.SceneFeatureRandomData)(other)).Weight != 0)
				{
					goto __obf_state_621_2;
				}
				goto IL_0037;
			__obf_state_621_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d5:
				goto __obf_state_621_0;
			IL_0037:
				goto __obf_state_621_6;
			IL_003f:
				goto __obf_state_621_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Presetteam.SceneFeatureRandomData)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 1 : 7);
						continue;
					case 1:
						((Cfg.Presetteam.SceneFeatureRandomData)(this)).PassiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						((Cfg.Presetteam.SceneFeatureRandomData)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
