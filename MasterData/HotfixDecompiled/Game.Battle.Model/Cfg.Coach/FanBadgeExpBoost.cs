namespace Cfg.Coach
{
	public sealed class FanBadgeExpBoost : IMessage<FanBadgeExpBoost>, IMessage, IEquatable<FanBadgeExpBoost>, IDeepCloneable<FanBadgeExpBoost>, IBufferMessage
	{
		private static readonly MessageParser<FanBadgeExpBoost> _parser = new MessageParser<FanBadgeExpBoost>(() => new FanBadgeExpBoost());

		private UnknownFieldSet _unknownFields;

		public const int AddPointFieldNumber = 1;

		private int addPoint_;

		[DebuggerNonUserCode]
		public static MessageParser<FanBadgeExpBoost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.FanBadgeExpBoost.Descriptor;

		[DebuggerNonUserCode]
		public int AddPoint
		{
			get
			{
				return addPoint_;
			}
			set
			{
				addPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FanBadgeExpBoost()
		{
		}

		[DebuggerNonUserCode]
		public FanBadgeExpBoost(FanBadgeExpBoost other)
			: this()
		{
			addPoint_ = other.addPoint_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FanBadgeExpBoost Clone()
		{
			return new FanBadgeExpBoost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.FanBadgeExpBoost)(this)).Equals((Cfg.Coach.FanBadgeExpBoost)(other as FanBadgeExpBoost));
		}

		[DebuggerNonUserCode]
		public bool Equals(FanBadgeExpBoost other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint != ((Cfg.Coach.FanBadgeExpBoost)(other)).AddPoint) ? 5 : 4);
					break;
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint.GetHashCode()));
					goto IL_007a;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint != 0)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					}
					IL_007a:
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
						goto __obf_state_1348_default;
			__obf_state_1348_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint));
				goto IL_0056;
			__obf_state_1348_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1348_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1348_2;
				}
				return;
			__obf_state_1348_default:
				{
					if (((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint != 0)
					{
						goto __obf_state_1348_0;
					}
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_1348_3;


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
				default:
					num2 = 0;
					if (((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint));
					goto IL_0039;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0039:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FanBadgeExpBoost other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1349_default;
			__obf_state_1349_0:
				((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint = (((Cfg.Coach.FanBadgeExpBoost)(other)).AddPoint);
				goto IL_0059;
			__obf_state_1349_default:
				if (((Cfg.Coach.FanBadgeExpBoost)(other)).AddPoint != 0)
				{
					goto __obf_state_1349_0;
				}
				goto IL_0059;
			__obf_state_1349_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1349_2;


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
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Coach.FanBadgeExpBoost)(this)).AddPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
