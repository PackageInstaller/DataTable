namespace Cfg.Script
{
	public sealed class CT_CheckEventState : IMessage<CT_CheckEventState>, IMessage, IEquatable<CT_CheckEventState>, IDeepCloneable<CT_CheckEventState>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckEventState> _parser = new MessageParser<CT_CheckEventState>(() => new CT_CheckEventState());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int StateFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.BattlePointEvent.EStateTag> _repeated_state_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.BattlePointEvent.EStateTag, int>)((Func<global::Cfg.BattlePointEvent.EStateTag, int>)((global::Cfg.BattlePointEvent.EStateTag x) => (int)x)), (Func<int, Cfg.BattlePointEvent.EStateTag>)((Func<int, global::Cfg.BattlePointEvent.EStateTag>)((int x) => (global::Cfg.BattlePointEvent.EStateTag)x)));

		private readonly RepeatedField<global::Cfg.BattlePointEvent.EStateTag> state_ = new RepeatedField<global::Cfg.BattlePointEvent.EStateTag>();

		public const int BEnemyFieldNumber = 3;

		private bool bEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckEventState> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckEventState.Descriptor;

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
		public RepeatedField<global::Cfg.BattlePointEvent.EStateTag> State => state_;

		[DebuggerNonUserCode]
		public bool BEnemy
		{
			get
			{
				return bEnemy_;
			}
			set
			{
				bEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckEventState()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckEventState(CT_CheckEventState other)
			: this()
		{
			invert_ = other.invert_;
			state_ = ((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(other.state_)).Clone();
			bEnemy_ = other.bEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckEventState Clone()
		{
			return new CT_CheckEventState(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckEventState)(this)).Equals((Cfg.Script.CT_CheckEventState)(other as CT_CheckEventState));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckEventState other)
		{
			int num = ((other != null) ? 8 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 5 : 2);
					break;
				case 2:
					num = ((((Cfg.Script.CT_CheckEventState)(this)).Invert != ((Cfg.Script.CT_CheckEventState)(other)).Invert) ? 4 : 6);
					break;
				case 9:
					num = ((((Cfg.Script.CT_CheckEventState)(this)).BEnemy == ((Cfg.Script.CT_CheckEventState)(other)).BEnemy) ? 1 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(state_)).Equals((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(other.state_))) ? 0 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckEventState)(this)).BEnemy.GetHashCode();
					goto IL_007d;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckEventState)(this)).Invert.GetHashCode();
					goto IL_00de;
				case 0:
					num2 ^= state_.GetHashCode();
					if (((Cfg.Script.CT_CheckEventState)(this)).BEnemy)
					{
						num = 5;
						continue;
					}
					goto IL_007d;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckEventState)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_00de;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_007d:
					num = 4;
					continue;
					IL_00de:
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
						goto __obf_state_539_default;
			__obf_state_539_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_539_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckEventState)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00b0;
			__obf_state_539_4:
				((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(state_)).WriteTo(ref output, (FieldCodec<Cfg.BattlePointEvent.EStateTag>)(_repeated_state_codec));
				if (((Cfg.Script.CT_CheckEventState)(this)).BEnemy)
				{
					goto __obf_state_539_5;
				}
				goto IL_00b0;
			__obf_state_539_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckEventState)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00a5;
			__obf_state_539_default:
				if (((Cfg.Script.CT_CheckEventState)(this)).Invert)
				{
					goto __obf_state_539_0;
				}
				goto IL_00a5;
			__obf_state_539_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_539_1;
					}
					return;
				}
			IL_00b0:
				goto __obf_state_539_2;
			IL_00a5:
				goto __obf_state_539_4;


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
				case 1:
					num2 += 2;
					goto IL_007f;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_008a;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(state_)).CalculateSize((FieldCodec<Cfg.BattlePointEvent.EStateTag>)(_repeated_state_codec))));
					if (((Cfg.Script.CT_CheckEventState)(this)).BEnemy)
					{
						num = 1;
						continue;
					}
					goto IL_007f;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckEventState)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_008a;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_007f:
					num = 2;
					continue;
					IL_008a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckEventState other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_540_default;
			__obf_state_540_4:
				((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(state_)).Add((IEnumerable<Cfg.BattlePointEvent.EStateTag>)(other.state_));
				if (((Cfg.Script.CT_CheckEventState)(other)).BEnemy)
				{
					goto __obf_state_540_3;
				}
				goto IL_0057;
			__obf_state_540_3:
				((Cfg.Script.CT_CheckEventState)(this)).BEnemy = ((((Cfg.Script.CT_CheckEventState)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0057;
			__obf_state_540_2:
				((Cfg.Script.CT_CheckEventState)(this)).Invert = ((((Cfg.Script.CT_CheckEventState)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004f;
			__obf_state_540_default:
				if (((Cfg.Script.CT_CheckEventState)(other)).Invert)
				{
					goto __obf_state_540_2;
				}
				goto IL_004f;
			__obf_state_540_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_540_0;
			IL_004f:
				goto __obf_state_540_4;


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
					case 8:
						if (num2 != (uint)(24))
						{
							goto IL_0129;
						}
						num = 0;
						continue;
					case 0:
						((Cfg.Script.CT_CheckEventState)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						num = ((num2 != (uint)8) ? 3 : 9);
						continue;
					case 4:
						if (num2 != (uint)18)
						{
							num = 8;
							continue;
						}
						goto IL_0134;
					case 9:
						((Cfg.Script.CT_CheckEventState)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 <= (uint)16) ? 5 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0129;
						}
						goto IL_0134;
					case 7:
						((RepeatedField<Cfg.BattlePointEvent.EStateTag>)(state_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.BattlePointEvent.EStateTag>)(_repeated_state_codec));
						break;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 6;
								continue;
							}
							return;
						}
						IL_0129:
						num = 2;
						continue;
						IL_0134:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
