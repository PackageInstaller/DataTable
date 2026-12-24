namespace Cfg.Presetteam
{
	public sealed class EnemyTeamRandomData : IMessage<EnemyTeamRandomData>, IMessage, IEquatable<EnemyTeamRandomData>, IDeepCloneable<EnemyTeamRandomData>, IBufferMessage
	{
		private static readonly MessageParser<EnemyTeamRandomData> _parser = new MessageParser<EnemyTeamRandomData>(() => new EnemyTeamRandomData());

		private UnknownFieldSet _unknownFields;

		public const int WeightFieldNumber = 1;

		private int weight_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<EnemyTeamRandomData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => EnemyTeamRandomData.Descriptor;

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
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EnemyTeamRandomData()
		{
		}

		[DebuggerNonUserCode]
		public EnemyTeamRandomData(EnemyTeamRandomData other)
			: this()
		{
			weight_ = other.weight_;
			teamId_ = other.teamId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public EnemyTeamRandomData Clone()
		{
			return new EnemyTeamRandomData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((EnemyTeamRandomData)(this)).Equals((EnemyTeamRandomData)(other as EnemyTeamRandomData));
		}

		[DebuggerNonUserCode]
		public bool Equals(EnemyTeamRandomData other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((EnemyTeamRandomData)(this)).Weight == ((EnemyTeamRandomData)(other)).Weight) ? 5 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((EnemyTeamRandomData)(this)).TeamId != ((EnemyTeamRandomData)(other)).TeamId) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 6 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((EnemyTeamRandomData)(this)).Weight.GetHashCode();
					goto IL_008f;
				case 0:
					if (((EnemyTeamRandomData)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009a;
				case 5:
					num2 = ExprUtility.Xor((num2), (((EnemyTeamRandomData)(this)).TeamId.GetHashCode()));
					goto IL_009a;
				default:
					num2 = 1;
					if (((EnemyTeamRandomData)(this)).Weight != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008f;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_008f:
					num = 0;
					continue;
					IL_009a:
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
						goto __obf_state_616_default;
			__obf_state_616_default:
				if (((EnemyTeamRandomData)(this)).Weight != 0)
				{
					goto __obf_state_616_0;
				}
				goto IL_008f;
			__obf_state_616_4:
				if (((EnemyTeamRandomData)(this)).TeamId != 0)
				{
					goto __obf_state_616_5;
				}
				goto IL_007c;
			__obf_state_616_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((EnemyTeamRandomData)(this)).Weight));
				goto IL_008f;
			__obf_state_616_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_616_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((EnemyTeamRandomData)(this)).TeamId));
				goto IL_007c;
			__obf_state_616_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_616_2;
					}
					return;
				}
			IL_008f:
				goto __obf_state_616_4;
			IL_007c:
				goto __obf_state_616_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((EnemyTeamRandomData)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009b;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((EnemyTeamRandomData)(this)).TeamId));
					goto IL_009b;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((EnemyTeamRandomData)(this)).Weight))));
					goto IL_00e0;
				default:
					{
						num2 = 0;
						if (((EnemyTeamRandomData)(this)).Weight != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00e0;
					}
					IL_00e0:
					num = 0;
					continue;
					IL_009b:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(EnemyTeamRandomData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_617_default;
			__obf_state_617_1:
				((EnemyTeamRandomData)(this)).Weight = (((EnemyTeamRandomData)(other)).Weight);
				goto IL_0091;
			__obf_state_617_4:
				if (((EnemyTeamRandomData)(other)).TeamId != 0)
				{
					goto __obf_state_617_0;
				}
				goto IL_0047;
			__obf_state_617_default:
				if (((EnemyTeamRandomData)(other)).Weight != 0)
				{
					goto __obf_state_617_1;
				}
				goto IL_0091;
			__obf_state_617_0:
				((EnemyTeamRandomData)(this)).TeamId = (((EnemyTeamRandomData)(other)).TeamId);
				goto IL_0047;
			__obf_state_617_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0091:
				goto __obf_state_617_4;
			IL_0047:
				goto __obf_state_617_3;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((EnemyTeamRandomData)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((EnemyTeamRandomData)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
