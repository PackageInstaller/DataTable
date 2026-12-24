namespace Cfg.Commoneffect
{
	public sealed class GossipAttrRow : IMessage<GossipAttrRow>, IMessage, IEquatable<GossipAttrRow>, IDeepCloneable<GossipAttrRow>, IBufferMessage
	{
		private static readonly MessageParser<GossipAttrRow> _parser = new MessageParser<GossipAttrRow>(() => new GossipAttrRow());

		private UnknownFieldSet _unknownFields;

		public const int WeightFieldNumber = 1;

		private int weight_;

		public const int WillpowerFieldNumber = 2;

		private int willpower_;

		public const int LogicFieldNumber = 3;

		private int logic_;

		public const int PerceptionFieldNumber = 4;

		private int perception_;

		[DebuggerNonUserCode]
		public static MessageParser<GossipAttrRow> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GossipAttrRow.Descriptor;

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
		public int Willpower
		{
			get
			{
				return willpower_;
			}
			set
			{
				willpower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Logic
		{
			get
			{
				return logic_;
			}
			set
			{
				logic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Perception
		{
			get
			{
				return perception_;
			}
			set
			{
				perception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GossipAttrRow()
		{
		}

		[DebuggerNonUserCode]
		public GossipAttrRow(GossipAttrRow other)
			: this()
		{
			weight_ = other.weight_;
			willpower_ = other.willpower_;
			logic_ = other.logic_;
			perception_ = other.perception_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GossipAttrRow Clone()
		{
			return new GossipAttrRow(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GossipAttrRow)(this)).Equals((Cfg.Commoneffect.GossipAttrRow)(other as GossipAttrRow));
		}

		[DebuggerNonUserCode]
		public bool Equals(GossipAttrRow other)
		{
			int num = ((other != null) ? 9 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 0 : 8);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Commoneffect.GossipAttrRow)(this)).Perception != ((Cfg.Commoneffect.GossipAttrRow)(other)).Perception) ? 1 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.GossipAttrRow)(this)).Weight != ((Cfg.Commoneffect.GossipAttrRow)(other)).Weight) ? 5 : 6);
					break;
				case 10:
					num = ((((Cfg.Commoneffect.GossipAttrRow)(this)).Logic != ((Cfg.Commoneffect.GossipAttrRow)(other)).Logic) ? 3 : 11);
					break;
				case 6:
					num = ((((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower != ((Cfg.Commoneffect.GossipAttrRow)(other)).Willpower) ? 2 : 10);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Logic != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 2:
					num2 ^= ((Cfg.Commoneffect.GossipAttrRow)(this)).Logic.GetHashCode();
					goto IL_0068;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower.GetHashCode();
					goto IL_00f8;
				case 1:
					num2 ^= ((Cfg.Commoneffect.GossipAttrRow)(this)).Perception.GetHashCode();
					goto IL_010e;
				case 9:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f8;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Perception != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010e;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Weight != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0083;
				case 8:
					{
						num2 ^= ((Cfg.Commoneffect.GossipAttrRow)(this)).Weight.GetHashCode();
						goto IL_0083;
					}
					IL_0083:
					num = 9;
					continue;
					IL_0068:
					num = 3;
					continue;
					IL_010e:
					num = 6;
					continue;
					IL_00f8:
					num = 7;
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
						goto __obf_state_1159_default;
			__obf_state_1159_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GossipAttrRow)(this)).Logic));
				goto IL_0194;
			__obf_state_1159_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GossipAttrRow)(this)).Weight));
				goto IL_0104;
			__obf_state_1159_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower));
				goto IL_010f;
			__obf_state_1159_7:
				if (((Cfg.Commoneffect.GossipAttrRow)(this)).Logic != 0)
				{
					goto __obf_state_1159_5;
				}
				goto IL_0194;
			__obf_state_1159_3:
				if (((Cfg.Commoneffect.GossipAttrRow)(this)).Perception != 0)
				{
					goto __obf_state_1159_0;
				}
				goto IL_009a;
			__obf_state_1159_default:
				if (((Cfg.Commoneffect.GossipAttrRow)(this)).Weight != 0)
				{
					goto __obf_state_1159_6;
				}
				goto IL_0104;
			__obf_state_1159_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GossipAttrRow)(this)).Perception));
				goto IL_009a;
			__obf_state_1159_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1159_8;
				}
				return;
			__obf_state_1159_1:
				if (((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower != 0)
				{
					goto __obf_state_1159_4;
				}
				goto IL_010f;
			__obf_state_1159_8:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_010f:
				goto __obf_state_1159_7;
			IL_0104:
				goto __obf_state_1159_1;
			IL_009a:
				goto __obf_state_1159_2;
			IL_0194:
				goto __obf_state_1159_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GossipAttrRow)(this)).Weight));
					goto IL_0150;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower));
					goto IL_013a;
				case 1:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Perception != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0062;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Weight != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0150;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GossipAttrRow)(this)).Perception))));
					goto IL_0062;
				case 0:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower != 0)
					{
						num = 5;
						continue;
					}
					goto IL_013a;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GossipAttrRow)(this)).Logic))));
					goto IL_0145;
				case 9:
					if (((Cfg.Commoneffect.GossipAttrRow)(this)).Logic != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0145;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0150:
					num = 0;
					continue;
					IL_0145:
					num = 3;
					continue;
					IL_013a:
					num = 9;
					continue;
					IL_0062:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GossipAttrRow other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1160_default;
			__obf_state_1160_2:
				((Cfg.Commoneffect.GossipAttrRow)(this)).Weight = (((Cfg.Commoneffect.GossipAttrRow)(other)).Weight);
				goto IL_00ea;
			__obf_state_1160_1:
				if (((Cfg.Commoneffect.GossipAttrRow)(other)).Perception != 0)
				{
					goto __obf_state_1160_5;
				}
				goto IL_00cd;
			__obf_state_1160_8:
				((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower = (((Cfg.Commoneffect.GossipAttrRow)(other)).Willpower);
				goto IL_0104;
			__obf_state_1160_4:
				if (((Cfg.Commoneffect.GossipAttrRow)(other)).Logic != 0)
				{
					goto __obf_state_1160_7;
				}
				goto IL_0127;
			__obf_state_1160_7:
				((Cfg.Commoneffect.GossipAttrRow)(this)).Logic = (((Cfg.Commoneffect.GossipAttrRow)(other)).Logic);
				goto IL_0127;
			__obf_state_1160_0:
				if (((Cfg.Commoneffect.GossipAttrRow)(other)).Willpower != 0)
				{
					goto __obf_state_1160_8;
				}
				goto IL_0104;
			__obf_state_1160_default:
				if (((Cfg.Commoneffect.GossipAttrRow)(other)).Weight != 0)
				{
					goto __obf_state_1160_2;
				}
				goto IL_00ea;
			__obf_state_1160_5:
				((Cfg.Commoneffect.GossipAttrRow)(this)).Perception = (((Cfg.Commoneffect.GossipAttrRow)(other)).Perception);
				goto IL_00cd;
			__obf_state_1160_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ea:
				goto __obf_state_1160_0;
			IL_00cd:
				goto __obf_state_1160_6;
			IL_0127:
				goto __obf_state_1160_1;
			IL_0104:
				goto __obf_state_1160_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Commoneffect.GossipAttrRow)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 4);
						continue;
					case 4:
						if (num2 == (uint)32)
						{
							num = 0;
							continue;
						}
						goto IL_010f;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_010f;
						}
						num = 7;
						continue;
					case 2:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 7:
						((Cfg.Commoneffect.GossipAttrRow)(this)).Willpower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((Cfg.Commoneffect.GossipAttrRow)(this)).Logic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)16) ? 2 : 9);
						continue;
					case 0:
						{
							((Cfg.Commoneffect.GossipAttrRow)(this)).Perception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_010f:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
