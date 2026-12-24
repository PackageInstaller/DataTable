namespace Cfg.Script
{
	public sealed class AT_AddBuff : IMessage<AT_AddBuff>, IMessage, IEquatable<AT_AddBuff>, IDeepCloneable<AT_AddBuff>, IBufferMessage
	{
		private static readonly MessageParser<AT_AddBuff> _parser = new MessageParser<AT_AddBuff>(() => new AT_AddBuff());

		private UnknownFieldSet _unknownFields;

		public const int BuffIdFieldNumber = 1;

		private int buffId_;

		public const int IsTeamFieldNumber = 2;

		private bool isTeam_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_AddBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_AddBuff.Descriptor;

		[DebuggerNonUserCode]
		public int BuffId
		{
			get
			{
				return buffId_;
			}
			set
			{
				buffId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsTeam
		{
			get
			{
				return isTeam_;
			}
			set
			{
				isTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_AddBuff()
		{
		}

		[DebuggerNonUserCode]
		public AT_AddBuff(AT_AddBuff other)
			: this()
		{
			buffId_ = other.buffId_;
			isTeam_ = other.isTeam_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_AddBuff Clone()
		{
			return new AT_AddBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_AddBuff)(this)).Equals((Cfg.Script.AT_AddBuff)(other as AT_AddBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_AddBuff other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.AT_AddBuff)(this)).IsTeam == ((Cfg.Script.AT_AddBuff)(other)).IsTeam) ? 4 : 3);
					break;
				case 2:
					num = ((other != this) ? 0 : 7);
					break;
				case 0:
					num = ((((Cfg.Script.AT_AddBuff)(this)).BuffId == ((Cfg.Script.AT_AddBuff)(other)).BuffId) ? 5 : 6);
					break;
				case 7:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_AddBuff)(this)).BuffId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0064;
				case 0:
					if (((Cfg.Script.AT_AddBuff)(this)).IsTeam)
					{
						num = 1;
						continue;
					}
					goto IL_00c7;
				case 1:
					num2 ^= ((Cfg.Script.AT_AddBuff)(this)).IsTeam.GetHashCode();
					goto IL_00c7;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_AddBuff)(this)).BuffId.GetHashCode()));
						goto IL_0064;
					}
					IL_00c7:
					num = 4;
					continue;
					IL_0064:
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
						goto __obf_state_457_default;
			__obf_state_457_default:
				if (((Cfg.Script.AT_AddBuff)(this)).BuffId != 0)
				{
					goto __obf_state_457_4;
				}
				goto IL_0026;
			__obf_state_457_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_AddBuff)(this)).IsTeam ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0050;
			__obf_state_457_0:
				if (((Cfg.Script.AT_AddBuff)(this)).IsTeam)
				{
					goto __obf_state_457_1;
				}
				goto IL_0050;
			__obf_state_457_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddBuff)(this)).BuffId));
				goto IL_0026;
			__obf_state_457_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_457_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_457_3;
					}
					return;
				}
			IL_0026:
				goto __obf_state_457_0;
			IL_0050:
				goto __obf_state_457_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_AddBuff)(this)).BuffId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddBuff)(this)).BuffId));
					goto IL_0061;
				case 1:
					num2 += 2;
					goto IL_00b4;
				case 0:
					{
						if (((Cfg.Script.AT_AddBuff)(this)).IsTeam)
						{
							num = 1;
							continue;
						}
						goto IL_00b4;
					}
					IL_00b4:
					num = 2;
					continue;
					IL_0061:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_AddBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_458_default;
			__obf_state_458_2:
				if (((Cfg.Script.AT_AddBuff)(other)).IsTeam)
				{
					goto __obf_state_458_0;
				}
				goto IL_0042;
			__obf_state_458_default:
				if (((Cfg.Script.AT_AddBuff)(other)).BuffId != 0)
				{
					goto __obf_state_458_1;
				}
				goto IL_0088;
			__obf_state_458_1:
				((Cfg.Script.AT_AddBuff)(this)).BuffId = (((Cfg.Script.AT_AddBuff)(other)).BuffId);
				goto IL_0088;
			__obf_state_458_0:
				((Cfg.Script.AT_AddBuff)(this)).IsTeam = ((((Cfg.Script.AT_AddBuff)(other)).IsTeam ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0042;
			__obf_state_458_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_458_3;
			IL_0088:
				goto __obf_state_458_2;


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
					case 3:
						((Cfg.Script.AT_AddBuff)(this)).IsTeam = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((Cfg.Script.AT_AddBuff)(this)).BuffId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
