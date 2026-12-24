namespace Cfg
{
	public sealed class CellBuff : IMessage<CellBuff>, IMessage, IEquatable<CellBuff>, IDeepCloneable<CellBuff>, IBufferMessage
	{
		private static readonly MessageParser<CellBuff> _parser = new MessageParser<CellBuff>(() => new CellBuff());

		private UnknownFieldSet _unknownFields;

		public const int PosFieldNumber = 1;

		private Vector2int pos_;

		public const int BuffFieldNumber = 2;

		private int buff_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.CellBuff.Descriptor;

		[DebuggerNonUserCode]
		public Vector2int Pos
		{
			get
			{
				return pos_;
			}
			set
			{
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Buff
		{
			get
			{
				return buff_;
			}
			set
			{
				buff_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBuff()
		{
		}

		[DebuggerNonUserCode]
		public CellBuff(CellBuff other)
		{
			int num = 2;
			CellBuff cellBuff3 = default;
			CellBuff cellBuff = default;
			object obj = default;
			while (true)
			{
				CellBuff cellBuff2;
				object obj2;
				switch (num)
				{
				case 3:
					cellBuff2 = cellBuff3;
					obj2 = null;
					goto IL_0060;
				case 1:
					cellBuff2 = cellBuff3;
					obj2 = ((Vector2int)(other.pos_)).Clone();
					goto IL_0060;
				case 0:
					{
						cellBuff.pos_ = (Vector2int)obj;
						buff_ = other.buff_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					cellBuff = cellBuff2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.pos_ == null)
				{
					cellBuff3 = this;
					num = 3;
				}
				else
				{
					cellBuff3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public CellBuff Clone()
		{
			return new CellBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.CellBuff)(this)).Equals((Cfg.CellBuff)(other as CellBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBuff other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 6 : 2);
					break;
				case 6:
					num = ((!object.Equals(((Cfg.CellBuff)(this)).Pos, ((Cfg.CellBuff)(other)).Pos)) ? 5 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.CellBuff)(this)).Buff == ((Cfg.CellBuff)(other)).Buff) ? 7 : 3);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (pos_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a3;
				case 5:
					if (((Cfg.CellBuff)(this)).Buff != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0088;
				case 3:
					num2 ^= ((Cfg.CellBuff)(this)).Pos.GetHashCode();
					goto IL_00a3;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						num2 ^= ((Cfg.CellBuff)(this)).Buff.GetHashCode();
						goto IL_0088;
					}
					IL_00a3:
					num = 5;
					continue;
					IL_0088:
					num = 1;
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
						goto __obf_state_14_default;
			__obf_state_14_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_14_2:
				if (((Cfg.CellBuff)(this)).Buff != 0)
				{
					goto __obf_state_14_4;
				}
				goto IL_00d4;
			__obf_state_14_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.CellBuff)(this)).Pos));
				goto IL_0047;
			__obf_state_14_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CellBuff)(this)).Buff));
				goto IL_00d4;
			__obf_state_14_default:
				if (pos_ != null)
				{
					goto __obf_state_14_3;
				}
				goto IL_0047;
			__obf_state_14_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_14_0;
					}
					return;
				}
			IL_00d4:
				goto __obf_state_14_1;
			IL_0047:
				goto __obf_state_14_2;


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
				default:
					num2 = 0;
					if (pos_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((Cfg.CellBuff)(this)).Buff != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.CellBuff)(this)).Pos));
					goto IL_0026;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.CellBuff)(this)).Buff))));
						goto IL_0071;
					}
					IL_0071:
					num = 2;
					continue;
					IL_0026:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_15_default;
			__obf_state_15_5:
				if (((Cfg.CellBuff)(other)).Buff != 0)
				{
					goto __obf_state_15_2;
				}
				goto IL_00e6;
			__obf_state_15_0:
				((Vector2int)(((Cfg.CellBuff)(this)).Pos)).MergeFrom((Vector2int)(((Cfg.CellBuff)(other)).Pos));
				goto IL_0087;
			__obf_state_15_default:
				if (other.pos_ != null)
				{
					goto __obf_state_15_3;
				}
				goto IL_0087;
			__obf_state_15_1:
				((Cfg.CellBuff)(this)).Pos = (Vector2int)(new Vector2int());
				goto IL_009e;
			__obf_state_15_3:
				if (pos_ == null)
				{
					goto __obf_state_15_1;
				}
				goto IL_009e;
			__obf_state_15_2:
				((Cfg.CellBuff)(this)).Buff = (((Cfg.CellBuff)(other)).Buff);
				goto IL_00e6;
			__obf_state_15_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009e:
				goto __obf_state_15_0;
			IL_00e6:
				goto __obf_state_15_6;
			IL_0087:
				goto __obf_state_15_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 6);
						continue;
					case 2:
						if (pos_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00b0;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 2);
						continue;
					case 4:
						((Cfg.CellBuff)(this)).Buff = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.CellBuff)(this)).Pos = (Vector2int)(new Vector2int());
						goto IL_00b0;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.CellBuff)(this)).Pos));
						break;
					case 7:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_00b0:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
