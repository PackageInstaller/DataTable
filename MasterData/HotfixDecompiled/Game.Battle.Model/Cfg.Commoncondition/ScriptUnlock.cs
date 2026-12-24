namespace Cfg.Commoncondition
{
	public sealed class ScriptUnlock : IMessage<ScriptUnlock>, IMessage, IEquatable<ScriptUnlock>, IDeepCloneable<ScriptUnlock>, IBufferMessage
	{
		private static readonly MessageParser<ScriptUnlock> _parser = new MessageParser<ScriptUnlock>(() => new ScriptUnlock());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScriptUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((968084791), (1396935756))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ScriptUnlock.Descriptor;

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
		public ScriptUnlock()
		{
		}

		[DebuggerNonUserCode]
		public ScriptUnlock(ScriptUnlock other)
			: this()
		{
			scriptID_ = other.scriptID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScriptUnlock Clone()
		{
			return new ScriptUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ScriptUnlock)(this)).Equals((ScriptUnlock)(other as ScriptUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScriptUnlock other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 1 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((((ScriptUnlock)(this)).ScriptID == ((ScriptUnlock)(other)).ScriptID) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((ScriptUnlock)(this)).ScriptID.GetHashCode();
					goto IL_007a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ScriptUnlock)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_007a:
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
						goto __obf_state_1312_default;
			__obf_state_1312_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScriptUnlock)(this)).ScriptID));
				goto IL_004e;
			__obf_state_1312_default:
				if (((ScriptUnlock)(this)).ScriptID != 0)
				{
					goto __obf_state_1312_3;
				}
				goto IL_004e;
			__obf_state_1312_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1312_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1312_2;
					}
					return;
				}
			IL_004e:
				goto __obf_state_1312_1;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ScriptUnlock)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ScriptUnlock)(this)).ScriptID))));
					goto IL_00ae;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00ae:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScriptUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1313_default;
			__obf_state_1313_default:
				if (((ScriptUnlock)(other)).ScriptID != 0)
				{
					goto __obf_state_1313_0;
				}
				goto IL_002a;
			__obf_state_1313_0:
				((ScriptUnlock)(this)).ScriptID = (((ScriptUnlock)(other)).ScriptID);
				goto IL_002a;
			__obf_state_1313_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_1313_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					case 0:
						((ScriptUnlock)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
