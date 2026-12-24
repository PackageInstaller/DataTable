namespace Cfg.IpCharacter
{
	public sealed class CUpgradeIPCharacterCost : IMessage<CUpgradeIPCharacterCost>, IMessage, IEquatable<CUpgradeIPCharacterCost>, IDeepCloneable<CUpgradeIPCharacterCost>, IBufferMessage
	{
		private static readonly MessageParser<CUpgradeIPCharacterCost> _parser = new MessageParser<CUpgradeIPCharacterCost>(() => new CUpgradeIPCharacterCost());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int IpCharacterLevelCostListFieldNumber = 2;

		private static readonly FieldCodec<IpCharacterLevelCostInfo> _repeated_ipCharacterLevelCostList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<IpCharacterLevelCostInfo>)(IpCharacterLevelCostInfo.Parser));

		private readonly RepeatedField<IpCharacterLevelCostInfo> ipCharacterLevelCostList_ = new RepeatedField<IpCharacterLevelCostInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CUpgradeIPCharacterCost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CUpgradeIPCharacterCost.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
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
		public RepeatedField<IpCharacterLevelCostInfo> IpCharacterLevelCostList => ipCharacterLevelCostList_;

		[DebuggerNonUserCode]
		public CUpgradeIPCharacterCost()
		{
		}

		[DebuggerNonUserCode]
		public CUpgradeIPCharacterCost(CUpgradeIPCharacterCost other)
			: this()
		{
			id_ = other.id_;
			ipCharacterLevelCostList_ = ((RepeatedField<IpCharacterLevelCostInfo>)(other.ipCharacterLevelCostList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CUpgradeIPCharacterCost Clone()
		{
			return new CUpgradeIPCharacterCost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CUpgradeIPCharacterCost)(this)).Equals((CUpgradeIPCharacterCost)(other as CUpgradeIPCharacterCost));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUpgradeIPCharacterCost other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (((RepeatedField<IpCharacterLevelCostInfo>)(ipCharacterLevelCostList_)).Equals((RepeatedField<IpCharacterLevelCostInfo>)(other.ipCharacterLevelCostList_)) ? 3 : 1);
					break;
				case 2:
					num = ((other == this) ? 4 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((((CUpgradeIPCharacterCost)(this)).Id == ((CUpgradeIPCharacterCost)(other)).Id) ? 0 : 6);
					break;
				case 3:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((CUpgradeIPCharacterCost)(this)).Id != IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CUpgradeIPCharacterCost)(this)).Id.GetHashCode()));
					goto IL_002e;
				case 3:
					{
						num2 ^= ipCharacterLevelCostList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_002e:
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
						goto __obf_state_856_default;
			__obf_state_856_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_856_default:
				if (((CUpgradeIPCharacterCost)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_856_0;
				}
				goto IL_001e;
			__obf_state_856_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CUpgradeIPCharacterCost)(this)).Id));
				goto IL_001e;
			__obf_state_856_3:
				{
					((RepeatedField<IpCharacterLevelCostInfo>)(ipCharacterLevelCostList_)).WriteTo(ref output, (FieldCodec<IpCharacterLevelCostInfo>)(_repeated_ipCharacterLevelCostList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_856_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_856_3;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CUpgradeIPCharacterCost)(this)).Id));
					goto IL_00a2;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<IpCharacterLevelCostInfo>)(ipCharacterLevelCostList_)).CalculateSize((FieldCodec<IpCharacterLevelCostInfo>)(_repeated_ipCharacterLevelCostList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CUpgradeIPCharacterCost)(this)).Id != IPCharacterEnum.None)
						{
							num = 0;
							continue;
						}
						goto IL_00a2;
					}
					IL_00a2:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUpgradeIPCharacterCost other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_857_default;
			__obf_state_857_default:
				if (((CUpgradeIPCharacterCost)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_857_2;
				}
				goto IL_0038;
			__obf_state_857_2:
				((CUpgradeIPCharacterCost)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((CUpgradeIPCharacterCost)(other)).Id);
				goto IL_0038;
			__obf_state_857_0:
				{
					((RepeatedField<IpCharacterLevelCostInfo>)(ipCharacterLevelCostList_)).Add((IEnumerable<IpCharacterLevelCostInfo>)(other.ipCharacterLevelCostList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_857_0;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((CUpgradeIPCharacterCost)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 != (uint)18) ? 1 : 5);
						continue;
					case 5:
						((RepeatedField<IpCharacterLevelCostInfo>)(ipCharacterLevelCostList_)).AddEntriesFrom(ref input, (FieldCodec<IpCharacterLevelCostInfo>)(_repeated_ipCharacterLevelCostList_codec));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
