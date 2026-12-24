namespace Vcm.Protocol
{
	public sealed class ZoneFightPveStartReq : IMessage<ZoneFightPveStartReq>, IMessage, IEquatable<ZoneFightPveStartReq>, IDeepCloneable<ZoneFightPveStartReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveStartReq> _parser = new MessageParser<ZoneFightPveStartReq>(() => new ZoneFightPveStartReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DifficultyFieldNumber = 2;

		private int difficulty_;

		public const int ExtraParamFieldNumber = 3;

		private PveStartReqExtraParam extraParam_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveStartReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveStartReq.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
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
		public PveStartReqExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartReq(ZoneFightPveStartReq other)
		{
			int num = 1;
			ZoneFightPveStartReq zoneFightPveStartReq3 = default;
			ZoneFightPveStartReq zoneFightPveStartReq = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveStartReq zoneFightPveStartReq2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneFightPveStartReq2 = zoneFightPveStartReq3;
					obj2 = null;
					goto IL_0078;
				case 2:
					zoneFightPveStartReq2 = zoneFightPveStartReq3;
					obj2 = ((PveStartReqExtraParam)(other.extraParam_)).Clone();
					goto IL_0078;
				case 3:
					{
						zoneFightPveStartReq.extraParam_ = (PveStartReqExtraParam)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					zoneFightPveStartReq = zoneFightPveStartReq2;
					num = 3;
					continue;
				}
				this..ctor();
				dungeonId_ = other.dungeonId_;
				difficulty_ = other.difficulty_;
				if (other.extraParam_ == null)
				{
					zoneFightPveStartReq3 = this;
					num = 0;
				}
				else
				{
					zoneFightPveStartReq3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartReq Clone()
		{
			return new ZoneFightPveStartReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveStartReq)(this)).Equals((ZoneFightPveStartReq)(other as ZoneFightPveStartReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveStartReq other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneFightPveStartReq)(this)).DungeonId != ((ZoneFightPveStartReq)(other)).DungeonId) ? 8 : 3);
					break;
				case 2:
					num = ((other != this) ? 1 : 6);
					break;
				case 3:
					num = ((((ZoneFightPveStartReq)(this)).Difficulty != ((ZoneFightPveStartReq)(other)).Difficulty) ? 4 : 7);
					break;
				case 7:
					num = (object.Equals(((ZoneFightPveStartReq)(this)).ExtraParam, ((ZoneFightPveStartReq)(other)).ExtraParam) ? 9 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneFightPveStartReq)(this)).DungeonId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0086;
				case 0:
					if (((ZoneFightPveStartReq)(this)).Difficulty != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b3;
				case 4:
					if (extraParam_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00f4;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveStartReq)(this)).DungeonId.GetHashCode()));
					goto IL_0086;
				case 7:
					num2 ^= ((ZoneFightPveStartReq)(this)).ExtraParam.GetHashCode();
					goto IL_00f4;
				case 1:
					{
						num2 ^= ((ZoneFightPveStartReq)(this)).Difficulty.GetHashCode();
						goto IL_00b3;
					}
					IL_00f4:
					num = 3;
					continue;
					IL_0086:
					num = 0;
					continue;
					IL_00b3:
					num = 4;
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
						goto __obf_state_1028_default;
			__obf_state_1028_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveStartReq)(this)).Difficulty));
				goto IL_0078;
			__obf_state_1028_default:
				if (((ZoneFightPveStartReq)(this)).DungeonId != 0)
				{
					goto __obf_state_1028_3;
				}
				goto IL_0128;
			__obf_state_1028_5:
				if (extraParam_ != null)
				{
					goto __obf_state_1028_7;
				}
				goto IL_0133;
			__obf_state_1028_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1028_6;
				}
				return;
			__obf_state_1028_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveStartReq)(this)).DungeonId));
				goto IL_0128;
			__obf_state_1028_2:
				if (((ZoneFightPveStartReq)(this)).Difficulty != 0)
				{
					goto __obf_state_1028_4;
				}
				goto IL_0078;
			__obf_state_1028_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1028_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartReq)(this)).ExtraParam));
					goto IL_0133;
				}
			IL_0078:
				goto __obf_state_1028_5;
			IL_0128:
				goto __obf_state_1028_2;
			IL_0133:
				goto __obf_state_1028_1;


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
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveStartReq)(this)).DungeonId));
					goto IL_00bc;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveStartReq)(this)).Difficulty));
					goto IL_0041;
				case 5:
					if (((ZoneFightPveStartReq)(this)).Difficulty != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 0:
					if (extraParam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00e7;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartReq)(this)).ExtraParam))));
					goto IL_00e7;
				default:
					{
						num2 = 0;
						if (((ZoneFightPveStartReq)(this)).DungeonId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00bc;
					}
					IL_00bc:
					num = 5;
					continue;
					IL_00e7:
					num = 3;
					continue;
					IL_0041:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveStartReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1029_default;
			__obf_state_1029_4:
				if (other.extraParam_ != null)
				{
					goto __obf_state_1029_0;
				}
				goto IL_00d2;
			__obf_state_1029_default:
				if (((ZoneFightPveStartReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1029_1;
				}
				goto IL_00e8;
			__obf_state_1029_3:
				((ZoneFightPveStartReq)(this)).Difficulty = (((ZoneFightPveStartReq)(other)).Difficulty);
				goto IL_00c2;
			__obf_state_1029_0:
				if (extraParam_ == null)
				{
					goto __obf_state_1029_8;
				}
				goto IL_00b7;
			__obf_state_1029_1:
				((ZoneFightPveStartReq)(this)).DungeonId = (((ZoneFightPveStartReq)(other)).DungeonId);
				goto IL_00e8;
			__obf_state_1029_7:
				if (((ZoneFightPveStartReq)(other)).Difficulty != 0)
				{
					goto __obf_state_1029_3;
				}
				goto IL_00c2;
			__obf_state_1029_8:
				((ZoneFightPveStartReq)(this)).ExtraParam = (PveStartReqExtraParam)(new PveStartReqExtraParam());
				goto IL_00b7;
			__obf_state_1029_6:
				((PveStartReqExtraParam)(((ZoneFightPveStartReq)(this)).ExtraParam)).MergeFrom((PveStartReqExtraParam)(((ZoneFightPveStartReq)(other)).ExtraParam));
				goto IL_00d2;
			__obf_state_1029_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e8:
				goto __obf_state_1029_7;
			IL_00b7:
				goto __obf_state_1029_6;
			IL_00c2:
				goto __obf_state_1029_4;
			IL_00d2:
				goto __obf_state_1029_5;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 2 : 7);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartReq)(this)).ExtraParam));
						break;
					case 2:
						num = ((num2 == (uint)16) ? 9 : 3);
						continue;
					case 7:
						((ZoneFightPveStartReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneFightPveStartReq)(this)).ExtraParam = (PveStartReqExtraParam)(new PveStartReqExtraParam());
						goto IL_003b;
					case 6:
						if (extraParam_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_003b;
					case 9:
						((ZoneFightPveStartReq)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							num = ((num2 != (uint)(26)) ? 4 : 6);
							continue;
						}
						IL_003b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
