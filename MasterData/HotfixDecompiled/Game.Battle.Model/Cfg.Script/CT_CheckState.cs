namespace Cfg.Script
{
	public sealed class CT_CheckState : IMessage<CT_CheckState>, IMessage, IEquatable<CT_CheckState>, IDeepCloneable<CT_CheckState>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckState> _parser = new MessageParser<CT_CheckState>(() => new CT_CheckState());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int TargetFieldNumber = 2;

		private ECheckUnitTarget target_;

		public const int StateListFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.Action.EActionType> _repeated_stateList_codec = FieldCodec.ForEnum(((uint)(24)), (Func<Cfg.Action.EActionType, int>)((Func<global::Cfg.Action.EActionType, int>)((global::Cfg.Action.EActionType x) => (int)x)), (Func<int, Cfg.Action.EActionType>)((Func<int, global::Cfg.Action.EActionType>)((int x) => (global::Cfg.Action.EActionType)x)));

		private readonly RepeatedField<global::Cfg.Action.EActionType> stateList_ = new RepeatedField<global::Cfg.Action.EActionType>();

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckState> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[31];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckState.Descriptor;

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
		public ECheckUnitTarget Target
		{
			get
			{
				return target_;
			}
			set
			{
				target_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Action.EActionType> StateList => stateList_;

		[DebuggerNonUserCode]
		public CT_CheckState()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckState(CT_CheckState other)
			: this()
		{
			invert_ = other.invert_;
			target_ = other.target_;
			stateList_ = ((RepeatedField<Cfg.Action.EActionType>)(other.stateList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckState Clone()
		{
			return new CT_CheckState(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckState)(this)).Equals((Cfg.Script.CT_CheckState)(other as CT_CheckState));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckState other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 3 : 9);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CheckState)(this)).Target != ((Cfg.Script.CT_CheckState)(other)).Target) ? 8 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<Cfg.Action.EActionType>)(stateList_)).Equals((RepeatedField<Cfg.Action.EActionType>)(other.stateList_))) ? 1 : 7);
					break;
				case 3:
					num = ((((Cfg.Script.CT_CheckState)(this)).Invert != ((Cfg.Script.CT_CheckState)(other)).Invert) ? 4 : 5);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckState)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_00a6;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckState)(this)).Invert.GetHashCode();
					goto IL_00a6;
				case 3:
					num2 ^= stateList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckState)(this)).Target.GetHashCode();
					goto IL_009b;
				case 2:
					{
						if (((Cfg.Script.CT_CheckState)(this)).Target != ECheckUnitTarget.Self)
						{
							num = 5;
							continue;
						}
						goto IL_009b;
					}
					IL_009b:
					num = 3;
					continue;
					IL_00a6:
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
						goto __obf_state_512_default;
			__obf_state_512_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckState)(this)).Target));
				goto IL_00c3;
			__obf_state_512_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_512_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckState)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00b8;
			__obf_state_512_1:
				((RepeatedField<Cfg.Action.EActionType>)(stateList_)).WriteTo(ref output, (FieldCodec<Cfg.Action.EActionType>)(_repeated_stateList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_512_5;
				}
				return;
			__obf_state_512_default:
				if (((Cfg.Script.CT_CheckState)(this)).Invert)
				{
					goto __obf_state_512_0;
				}
				goto IL_00b8;
			__obf_state_512_2:
				{
					if (((Cfg.Script.CT_CheckState)(this)).Target != ECheckUnitTarget.Self)
					{
						goto __obf_state_512_4;
					}
					goto IL_00c3;
				}
			IL_00c3:
				goto __obf_state_512_1;
			IL_00b8:
				goto __obf_state_512_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckState)(this)).Target));
					goto IL_006e;
				case 5:
					num2 += 2;
					goto IL_009c;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckState)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_009c;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Action.EActionType>)(stateList_)).CalculateSize((FieldCodec<Cfg.Action.EActionType>)(_repeated_stateList_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					{
						if (((Cfg.Script.CT_CheckState)(this)).Target != ECheckUnitTarget.Self)
						{
							num = 4;
							continue;
						}
						goto IL_006e;
					}
					IL_009c:
					num = 1;
					continue;
					IL_006e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckState other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_513_default;
			__obf_state_513_3:
				if (((Cfg.Script.CT_CheckState)(other)).Target != ECheckUnitTarget.Self)
				{
					goto __obf_state_513_1;
				}
				goto IL_0096;
			__obf_state_513_1:
				((Cfg.Script.CT_CheckState)(this)).Target = (Cfg.Script.ECheckUnitTarget)((int)((Cfg.Script.CT_CheckState)(other)).Target);
				goto IL_0096;
			__obf_state_513_default:
				if (((Cfg.Script.CT_CheckState)(other)).Invert)
				{
					goto __obf_state_513_4;
				}
				goto IL_007e;
			__obf_state_513_4:
				((Cfg.Script.CT_CheckState)(this)).Invert = ((((Cfg.Script.CT_CheckState)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007e;
			__obf_state_513_2:
				{
					((RepeatedField<Cfg.Action.EActionType>)(stateList_)).Add((IEnumerable<Cfg.Action.EActionType>)(other.stateList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_513_2;
			IL_007e:
				goto __obf_state_513_3;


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
					case 3:
						((Cfg.Script.CT_CheckState)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						if (num2 != (uint)(26))
						{
							goto IL_0093;
						}
						goto IL_0106;
					default:
						num = ((num2 <= (uint)16) ? 8 : 7);
						continue;
					case 8:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					case 7:
						if (num2 != (uint)(24))
						{
							num = 2;
							continue;
						}
						goto IL_0106;
					case 4:
						((Cfg.Script.CT_CheckState)(this)).Target = (Cfg.Script.ECheckUnitTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0093;
						}
						num = 4;
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 5:
						{
							((RepeatedField<Cfg.Action.EActionType>)(stateList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Action.EActionType>)(_repeated_stateList_codec));
							break;
						}
						IL_0106:
						num = 5;
						continue;
						IL_0093:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
