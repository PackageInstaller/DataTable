namespace Vcm.Protocol
{
	public sealed class ZoneArenaRoundRewardItemInfo : IMessage<ZoneArenaRoundRewardItemInfo>, IMessage, IEquatable<ZoneArenaRoundRewardItemInfo>, IDeepCloneable<ZoneArenaRoundRewardItemInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaRoundRewardItemInfo> _parser = new MessageParser<ZoneArenaRoundRewardItemInfo>(() => new ZoneArenaRoundRewardItemInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int MinCountFieldNumber = 2;

		private int minCount_;

		public const int MaxCountFieldNumber = 3;

		private int maxCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaRoundRewardItemInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaRoundRewardItemInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinCount
		{
			get
			{
				return minCount_;
			}
			set
			{
				minCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxCount
		{
			get
			{
				return maxCount_;
			}
			set
			{
				maxCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardItemInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardItemInfo(ZoneArenaRoundRewardItemInfo other)
			: this()
		{
			id_ = other.id_;
			minCount_ = other.minCount_;
			maxCount_ = other.maxCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaRoundRewardItemInfo Clone()
		{
			return new ZoneArenaRoundRewardItemInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaRoundRewardItemInfo)(this)).Equals((ZoneArenaRoundRewardItemInfo)(other as ZoneArenaRoundRewardItemInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaRoundRewardItemInfo other)
		{
			int num = ((other == null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneArenaRoundRewardItemInfo)(this)).MinCount != ((ZoneArenaRoundRewardItemInfo)(other)).MinCount) ? 1 : 4);
					break;
				case 4:
					num = ((((ZoneArenaRoundRewardItemInfo)(this)).MaxCount != ((ZoneArenaRoundRewardItemInfo)(other)).MaxCount) ? 0 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 8 : 2);
					break;
				case 8:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneArenaRoundRewardItemInfo)(this)).Id != ((ZoneArenaRoundRewardItemInfo)(other)).Id) ? 3 : 7);
					break;
				case 6:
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
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaRoundRewardItemInfo)(this)).MinCount.GetHashCode()));
					goto IL_00ba;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((ZoneArenaRoundRewardItemInfo)(this)).MinCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ba;
				case 1:
					if (((ZoneArenaRoundRewardItemInfo)(this)).MaxCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0143;
				case 4:
					num2 ^= ((ZoneArenaRoundRewardItemInfo)(this)).Id.GetHashCode();
					goto IL_0052;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaRoundRewardItemInfo)(this)).MaxCount.GetHashCode()));
					goto IL_0143;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneArenaRoundRewardItemInfo)(this)).Id != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0052;
					}
					IL_00ba:
					num = 1;
					continue;
					IL_0052:
					num = 0;
					continue;
					IL_0143:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRoundRewardItemInfo)(this)).MinCount));
					goto IL_0105;
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((ZoneArenaRoundRewardItemInfo)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009e;
				case 5:
					if (((ZoneArenaRoundRewardItemInfo)(this)).MinCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0105;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRoundRewardItemInfo)(this)).Id));
					goto IL_009e;
				case 6:
					if (((ZoneArenaRoundRewardItemInfo)(this)).MaxCount != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRoundRewardItemInfo)(this)).MaxCount));
						break;
					}
					IL_0105:
					num = 6;
					continue;
					IL_009e:
					num = 5;
					continue;
				}
				num = 0;
			}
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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaRoundRewardItemInfo)(this)).MinCount))));
					goto IL_015e;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaRoundRewardItemInfo)(this)).MaxCount));
					goto IL_008c;
				default:
					num2 = 0;
					if (((ZoneArenaRoundRewardItemInfo)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0052;
				case 5:
					if (((ZoneArenaRoundRewardItemInfo)(this)).MinCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_015e;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaRoundRewardItemInfo)(this)).Id))))));
					goto IL_0052;
				case 2:
					{
						if (((ZoneArenaRoundRewardItemInfo)(this)).MaxCount != 0)
						{
							num = 0;
							continue;
						}
						goto IL_008c;
					}
					IL_015e:
					num = 2;
					continue;
					IL_0052:
					num = 5;
					continue;
					IL_008c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaRoundRewardItemInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_447_default;
			__obf_state_447_4:
				if (((ZoneArenaRoundRewardItemInfo)(other)).MaxCount != 0)
				{
					goto __obf_state_447_2;
				}
				goto IL_00e6;
			__obf_state_447_6:
				((ZoneArenaRoundRewardItemInfo)(this)).MinCount = (((ZoneArenaRoundRewardItemInfo)(other)).MinCount);
				goto IL_00a8;
			__obf_state_447_1:
				if (((ZoneArenaRoundRewardItemInfo)(other)).MinCount != 0)
				{
					goto __obf_state_447_6;
				}
				goto IL_00a8;
			__obf_state_447_3:
				((ZoneArenaRoundRewardItemInfo)(this)).Id = (((ZoneArenaRoundRewardItemInfo)(other)).Id);
				goto IL_0085;
			__obf_state_447_2:
				((ZoneArenaRoundRewardItemInfo)(this)).MaxCount = (((ZoneArenaRoundRewardItemInfo)(other)).MaxCount);
				goto IL_00e6;
			__obf_state_447_default:
				if (((ZoneArenaRoundRewardItemInfo)(other)).Id != 0)
				{
					goto __obf_state_447_3;
				}
				goto IL_0085;
			__obf_state_447_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0085:
				goto __obf_state_447_1;
			IL_00e6:
				goto __obf_state_447_0;
			IL_00a8:
				goto __obf_state_447_4;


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
					case 0:
						num = ((num2 == (uint)16) ? 7 : 1);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneArenaRoundRewardItemInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneArenaRoundRewardItemInfo)(this)).MinCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneArenaRoundRewardItemInfo)(this)).MaxCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
