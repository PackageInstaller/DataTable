namespace Cfg.Commoncondition
{
	public sealed class ScriptOver : IMessage<ScriptOver>, IMessage, IEquatable<ScriptOver>, IDeepCloneable<ScriptOver>, IBufferMessage
	{
		private static readonly MessageParser<ScriptOver> _parser = new MessageParser<ScriptOver>(() => new ScriptOver());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int WinFieldNumber = 2;

		private int win_;

		public const int FirstFieldNumber = 3;

		private int first_;

		public const int DifficultyFieldNumber = 4;

		private int difficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<ScriptOver> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[85];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ScriptOver.Descriptor;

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
		public int Win
		{
			get
			{
				return win_;
			}
			set
			{
				win_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int First
		{
			get
			{
				return first_;
			}
			set
			{
				first_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScriptOver()
		{
		}

		[DebuggerNonUserCode]
		public ScriptOver(ScriptOver other)
			: this()
		{
			scriptID_ = other.scriptID_;
			win_ = other.win_;
			first_ = other.first_;
			difficulty_ = other.difficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScriptOver Clone()
		{
			return new ScriptOver(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ScriptOver)(this)).Equals((ScriptOver)(other as ScriptOver));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScriptOver other)
		{
			int num = ((other != null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ScriptOver)(this)).Win != ((ScriptOver)(other)).Win) ? 2 : 7);
					break;
				case 1:
					num = ((other != this) ? 5 : 0);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ScriptOver)(this)).ScriptID != ((ScriptOver)(other)).ScriptID) ? 6 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((ScriptOver)(this)).Difficulty == ((ScriptOver)(other)).Difficulty) ? 10 : 11);
					break;
				case 7:
					num = ((((ScriptOver)(this)).First == ((ScriptOver)(other)).First) ? 3 : 9);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ScriptOver)(this)).ScriptID.GetHashCode();
					goto IL_0051;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((ScriptOver)(this)).Win != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0159;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ScriptOver)(this)).Win.GetHashCode()));
					goto IL_0159;
				default:
					num2 = 1;
					if (((ScriptOver)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0051;
				case 2:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 6:
					if (((ScriptOver)(this)).First != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0107;
				case 7:
					num2 ^= ((ScriptOver)(this)).Difficulty.GetHashCode();
					goto IL_0124;
				case 5:
					if (((ScriptOver)(this)).Difficulty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0124;
				case 4:
					{
						num2 ^= ((ScriptOver)(this)).First.GetHashCode();
						goto IL_0107;
					}
					IL_0051:
					num = 3;
					continue;
					IL_0124:
					num = 2;
					continue;
					IL_0159:
					num = 6;
					continue;
					IL_0107:
					num = 5;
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
						goto __obf_state_1314_default;
			__obf_state_1314_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScriptOver)(this)).First));
				goto IL_009c;
			__obf_state_1314_3:
				if (((ScriptOver)(this)).Difficulty != 0)
				{
					goto __obf_state_1314_7;
				}
				goto IL_00a7;
			__obf_state_1314_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScriptOver)(this)).ScriptID));
				goto IL_0177;
			__obf_state_1314_1:
				if (((ScriptOver)(this)).First != 0)
				{
					goto __obf_state_1314_9;
				}
				goto IL_009c;
			__obf_state_1314_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1314_0;
				}
				return;
			__obf_state_1314_6:
				if (((ScriptOver)(this)).Win != 0)
				{
					goto __obf_state_1314_8;
				}
				goto IL_0039;
			__obf_state_1314_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScriptOver)(this)).Win));
				goto IL_0039;
			__obf_state_1314_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1314_default:
				if (((ScriptOver)(this)).ScriptID != 0)
				{
					goto __obf_state_1314_4;
				}
				goto IL_0177;
			__obf_state_1314_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScriptOver)(this)).Difficulty));
					goto IL_00a7;
				}
			IL_009c:
				goto __obf_state_1314_3;
			IL_0039:
				goto __obf_state_1314_1;
			IL_00a7:
				goto __obf_state_1314_2;
			IL_0177:
				goto __obf_state_1314_6;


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
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ScriptOver)(this)).ScriptID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_003e;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ScriptOver)(this)).Win))));
					goto IL_0082;
				case 4:
					if (((ScriptOver)(this)).Win != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0082;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScriptOver)(this)).First));
					goto IL_008d;
				case 1:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					if (((ScriptOver)(this)).First != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScriptOver)(this)).ScriptID));
					goto IL_003e;
				case 0:
					if (((ScriptOver)(this)).Difficulty != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fc;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScriptOver)(this)).Difficulty));
						goto IL_00fc;
					}
					IL_0082:
					num = 3;
					continue;
					IL_00fc:
					num = 1;
					continue;
					IL_008d:
					num = 0;
					continue;
					IL_003e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScriptOver other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1315_default;
			__obf_state_1315_5:
				if (((ScriptOver)(other)).Win != 0)
				{
					goto __obf_state_1315_1;
				}
				goto IL_009b;
			__obf_state_1315_3:
				((ScriptOver)(this)).Difficulty = (((ScriptOver)(other)).Difficulty);
				goto IL_0090;
			__obf_state_1315_8:
				if (((ScriptOver)(other)).First != 0)
				{
					goto __obf_state_1315_6;
				}
				goto IL_0079;
			__obf_state_1315_2:
				if (((ScriptOver)(other)).Difficulty != 0)
				{
					goto __obf_state_1315_3;
				}
				goto IL_0090;
			__obf_state_1315_6:
				((ScriptOver)(this)).First = (((ScriptOver)(other)).First);
				goto IL_0079;
			__obf_state_1315_1:
				((ScriptOver)(this)).Win = (((ScriptOver)(other)).Win);
				goto IL_009b;
			__obf_state_1315_4:
				((ScriptOver)(this)).ScriptID = (((ScriptOver)(other)).ScriptID);
				goto IL_00c5;
			__obf_state_1315_default:
				if (((ScriptOver)(other)).ScriptID != 0)
				{
					goto __obf_state_1315_4;
				}
				goto IL_00c5;
			__obf_state_1315_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_1315_7;
			IL_00c5:
				goto __obf_state_1315_5;
			IL_009b:
				goto __obf_state_1315_8;
			IL_0079:
				goto __obf_state_1315_2;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 9:
						if (num2 != (uint)32)
						{
							goto IL_007d;
						}
						num = 10;
						continue;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_007d;
						}
						num = 3;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((ScriptOver)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ScriptOver)(this)).Win = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ScriptOver)(this)).First = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 6 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 0);
						continue;
					case 7:
						((ScriptOver)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							num = ((num2 == (uint)8) ? 7 : 8);
							continue;
						}
						IL_007d:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
