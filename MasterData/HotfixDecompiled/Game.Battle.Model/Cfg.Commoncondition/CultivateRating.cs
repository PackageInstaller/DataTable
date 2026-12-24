namespace Cfg.Commoncondition
{
	public sealed class CultivateRating : IMessage<CultivateRating>, IMessage, IEquatable<CultivateRating>, IDeepCloneable<CultivateRating>, IBufferMessage
	{
		private static readonly MessageParser<CultivateRating> _parser = new MessageParser<CultivateRating>(() => new CultivateRating());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScoreValueFieldNumber = 2;

		private int scoreValue_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateRating> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CultivateRating.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreValue
		{
			get
			{
				return scoreValue_;
			}
			set
			{
				scoreValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateRating()
		{
		}

		[DebuggerNonUserCode]
		public CultivateRating(CultivateRating other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scoreValue_ = other.scoreValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateRating Clone()
		{
			return new CultivateRating(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CultivateRating)(this)).Equals((Cfg.Commoncondition.CultivateRating)(other as CultivateRating));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateRating other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.CultivateRating)(this)).ScriptID != ((Cfg.Commoncondition.CultivateRating)(other)).ScriptID) ? 7 : 2);
					break;
				case 4:
					num = ((other == this) ? 1 : 5);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue == ((Cfg.Commoncondition.CultivateRating)(other)).ScoreValue) ? 0 : 6);
					break;
				case 0:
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
				case 5:
					num2 ^= ((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue.GetHashCode();
					goto IL_0066;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0066;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CultivateRating)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= ((Cfg.Commoncondition.CultivateRating)(this)).ScriptID.GetHashCode();
						goto IL_0056;
					}
					IL_0056:
					num = 3;
					continue;
					IL_0066:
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
						goto __obf_state_1219_default;
			__obf_state_1219_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1219_0;
				}
				return;
			__obf_state_1219_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue));
				goto IL_0073;
			__obf_state_1219_default:
				if (((Cfg.Commoncondition.CultivateRating)(this)).ScriptID != 0)
				{
					goto __obf_state_1219_4;
				}
				goto IL_006b;
			__obf_state_1219_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1219_3:
				if (((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue != 0)
				{
					goto __obf_state_1219_5;
				}
				goto IL_0073;
			__obf_state_1219_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CultivateRating)(this)).ScriptID));
					goto IL_006b;
				}
			IL_0073:
				goto __obf_state_1219_2;
			IL_006b:
				goto __obf_state_1219_3;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue));
					goto IL_00b7;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.CultivateRating)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0096;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b7;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CultivateRating)(this)).ScriptID))));
						goto IL_0096;
					}
					IL_00b7:
					num = 4;
					continue;
					IL_0096:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateRating other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1220_default;
			__obf_state_1220_default:
				if (((Cfg.Commoncondition.CultivateRating)(other)).ScriptID != 0)
				{
					goto __obf_state_1220_1;
				}
				goto IL_009b;
			__obf_state_1220_3:
				if (((Cfg.Commoncondition.CultivateRating)(other)).ScoreValue != 0)
				{
					goto __obf_state_1220_2;
				}
				goto IL_0047;
			__obf_state_1220_2:
				((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue = (((Cfg.Commoncondition.CultivateRating)(other)).ScoreValue);
				goto IL_0047;
			__obf_state_1220_1:
				((Cfg.Commoncondition.CultivateRating)(this)).ScriptID = (((Cfg.Commoncondition.CultivateRating)(other)).ScriptID);
				goto IL_009b;
			__obf_state_1220_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1220_3;
			IL_0047:
				goto __obf_state_1220_0;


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
						((Cfg.Commoncondition.CultivateRating)(this)).ScoreValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 2:
						((Cfg.Commoncondition.CultivateRating)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
