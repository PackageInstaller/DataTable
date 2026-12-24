namespace Cfg.Cultivation
{
	public sealed class PVPlayerAttribute : IMessage<PVPlayerAttribute>, IMessage, IEquatable<PVPlayerAttribute>, IDeepCloneable<PVPlayerAttribute>, IBufferMessage
	{
		private static readonly MessageParser<PVPlayerAttribute> _parser = new MessageParser<PVPlayerAttribute>(() => new PVPlayerAttribute());

		private UnknownFieldSet _unknownFields;

		public const int PlayerIDFieldNumber = 1;

		private int playerID_;

		public const int WillPowerFieldNumber = 2;

		private int willPower_;

		public const int LogicFieldNumber = 3;

		private int logic_;

		public const int PerceptionFieldNumber = 4;

		private int perception_;

		public const int PressureFieldNumber = 5;

		private int pressure_;

		[DebuggerNonUserCode]
		public static MessageParser<PVPlayerAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PVPlayerAttribute.Descriptor;

		[DebuggerNonUserCode]
		public int PlayerID
		{
			get
			{
				return playerID_;
			}
			set
			{
				playerID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WillPower
		{
			get
			{
				return willPower_;
			}
			set
			{
				willPower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Logic
		{
			get
			{
				return logic_;
			}
			set
			{
				logic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Perception
		{
			get
			{
				return perception_;
			}
			set
			{
				perception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PVPlayerAttribute()
		{
		}

		[DebuggerNonUserCode]
		public PVPlayerAttribute(PVPlayerAttribute other)
			: this()
		{
			playerID_ = other.playerID_;
			willPower_ = other.willPower_;
			logic_ = other.logic_;
			perception_ = other.perception_;
			pressure_ = other.pressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PVPlayerAttribute Clone()
		{
			return new PVPlayerAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PVPlayerAttribute)(this)).Equals((PVPlayerAttribute)(other as PVPlayerAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(PVPlayerAttribute other)
		{
			int num = ((other == null) ? 12 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((PVPlayerAttribute)(this)).PlayerID == ((PVPlayerAttribute)(other)).PlayerID) ? 1 : 6);
					break;
				case 5:
					num = ((((PVPlayerAttribute)(this)).Logic == ((PVPlayerAttribute)(other)).Logic) ? 9 : 8);
					break;
				case 4:
					num = ((((PVPlayerAttribute)(this)).Pressure != ((PVPlayerAttribute)(other)).Pressure) ? 13 : 0);
					break;
				case 3:
					num = ((other != this) ? 10 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((PVPlayerAttribute)(this)).WillPower != ((PVPlayerAttribute)(other)).WillPower) ? 2 : 5);
					break;
				case 9:
					num = ((((PVPlayerAttribute)(this)).Perception == ((PVPlayerAttribute)(other)).Perception) ? 4 : 11);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((PVPlayerAttribute)(this)).Perception != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f5;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((PVPlayerAttribute)(this)).PlayerID.GetHashCode()));
					goto IL_0078;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((PVPlayerAttribute)(this)).PlayerID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 11:
					if (((PVPlayerAttribute)(this)).WillPower != 0)
					{
						num = 7;
						continue;
					}
					goto IL_013c;
				case 7:
					num2 = ExprUtility.Xor((num2), (((PVPlayerAttribute)(this)).WillPower.GetHashCode()));
					goto IL_013c;
				case 4:
					num2 ^= ((PVPlayerAttribute)(this)).Pressure.GetHashCode();
					goto IL_003e;
				case 9:
					if (((PVPlayerAttribute)(this)).Pressure != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 10:
					num2 ^= ((PVPlayerAttribute)(this)).Logic.GetHashCode();
					goto IL_01d6;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PVPlayerAttribute)(this)).Perception.GetHashCode()));
					goto IL_00f5;
				case 8:
					{
						if (((PVPlayerAttribute)(this)).Logic != 0)
						{
							num = 10;
							continue;
						}
						goto IL_01d6;
					}
					IL_0078:
					num = 11;
					continue;
					IL_01d6:
					num = 3;
					continue;
					IL_003e:
					num = 1;
					continue;
					IL_00f5:
					num = 9;
					continue;
					IL_013c:
					num = 8;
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
						goto __obf_state_953_default;
			__obf_state_953_8:
				if (((PVPlayerAttribute)(this)).Logic != 0)
				{
					goto __obf_state_953_0;
				}
				goto IL_021d;
			__obf_state_953_1:
				if (((PVPlayerAttribute)(this)).WillPower != 0)
				{
					goto __obf_state_953_7;
				}
				goto IL_0113;
			__obf_state_953_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PVPlayerAttribute)(this)).Perception));
				goto IL_011e;
			__obf_state_953_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_953_default:
				if (((PVPlayerAttribute)(this)).PlayerID != 0)
				{
					goto __obf_state_953_2;
				}
				goto IL_0053;
			__obf_state_953_10:
				if (((PVPlayerAttribute)(this)).Pressure != 0)
				{
					goto __obf_state_953_6;
				}
				goto IL_00b1;
			__obf_state_953_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PVPlayerAttribute)(this)).PlayerID));
				goto IL_0053;
			__obf_state_953_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PVPlayerAttribute)(this)).WillPower));
				goto IL_0113;
			__obf_state_953_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PVPlayerAttribute)(this)).Logic));
				goto IL_021d;
			__obf_state_953_11:
				if (((PVPlayerAttribute)(this)).Perception != 0)
				{
					goto __obf_state_953_5;
				}
				goto IL_011e;
			__obf_state_953_4:
				if (_unknownFields != null)
				{
					goto __obf_state_953_3;
				}
				return;
			__obf_state_953_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PVPlayerAttribute)(this)).Pressure));
					goto IL_00b1;
				}
			IL_021d:
				goto __obf_state_953_11;
			IL_0113:
				goto __obf_state_953_8;
			IL_00b1:
				goto __obf_state_953_4;
			IL_0053:
				goto __obf_state_953_1;
			IL_011e:
				goto __obf_state_953_10;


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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PVPlayerAttribute)(this)).Perception));
					goto IL_0103;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					if (((PVPlayerAttribute)(this)).WillPower != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0230;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PVPlayerAttribute)(this)).WillPower))));
					goto IL_0230;
				case 6:
					if (((PVPlayerAttribute)(this)).Pressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a7;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PVPlayerAttribute)(this)).Pressure))));
					goto IL_00a7;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PVPlayerAttribute)(this)).Logic));
					goto IL_0210;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PVPlayerAttribute)(this)).PlayerID));
					goto IL_00b2;
				case 8:
					if (((PVPlayerAttribute)(this)).Logic != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0210;
				default:
					num2 = 0;
					if (((PVPlayerAttribute)(this)).PlayerID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b2;
				case 11:
					{
						if (((PVPlayerAttribute)(this)).Perception != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0103;
					}
					IL_0230:
					num = 8;
					continue;
					IL_0103:
					num = 6;
					continue;
					IL_00b2:
					num = 9;
					continue;
					IL_0210:
					num = 11;
					continue;
					IL_00a7:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PVPlayerAttribute other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_954_default;
			__obf_state_954_5:
				((PVPlayerAttribute)(this)).WillPower = (((PVPlayerAttribute)(other)).WillPower);
				goto IL_00ce;
			__obf_state_954_10:
				((PVPlayerAttribute)(this)).PlayerID = (((PVPlayerAttribute)(other)).PlayerID);
				goto IL_0123;
			__obf_state_954_4:
				if (((PVPlayerAttribute)(other)).Pressure != 0)
				{
					goto __obf_state_954_8;
				}
				goto IL_005d;
			__obf_state_954_1:
				if (((PVPlayerAttribute)(other)).WillPower != 0)
				{
					goto __obf_state_954_5;
				}
				goto IL_00ce;
			__obf_state_954_9:
				if (((PVPlayerAttribute)(other)).Logic != 0)
				{
					goto __obf_state_954_3;
				}
				goto IL_0167;
			__obf_state_954_7:
				if (((PVPlayerAttribute)(other)).Perception != 0)
				{
					goto __obf_state_954_0;
				}
				goto IL_0047;
			__obf_state_954_0:
				((PVPlayerAttribute)(this)).Perception = (((PVPlayerAttribute)(other)).Perception);
				goto IL_0047;
			__obf_state_954_default:
				if (((PVPlayerAttribute)(other)).PlayerID != 0)
				{
					goto __obf_state_954_10;
				}
				goto IL_0123;
			__obf_state_954_3:
				((PVPlayerAttribute)(this)).Logic = (((PVPlayerAttribute)(other)).Logic);
				goto IL_0167;
			__obf_state_954_8:
				((PVPlayerAttribute)(this)).Pressure = (((PVPlayerAttribute)(other)).Pressure);
				goto IL_005d;
			__obf_state_954_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005d:
				goto __obf_state_954_6;
			IL_0047:
				goto __obf_state_954_4;
			IL_0123:
				goto __obf_state_954_1;
			IL_0167:
				goto __obf_state_954_7;
			IL_00ce:
				goto __obf_state_954_9;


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
					case 10:
						((PVPlayerAttribute)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 6);
						continue;
					case 11:
						((PVPlayerAttribute)(this)).PlayerID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)8) ? 5 : 11);
						continue;
					case 12:
						((PVPlayerAttribute)(this)).WillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)(40))
						{
							goto IL_01d7;
						}
						num = 10;
						continue;
					case 4:
						((PVPlayerAttribute)(this)).Logic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((PVPlayerAttribute)(this)).Perception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 5:
						if (num2 == (uint)16)
						{
							num = 12;
							continue;
						}
						goto IL_01d7;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						num = ((num2 == (uint)32) ? 3 : 1);
						continue;
					default:
						{
							num = ((num2 > (uint)16) ? 9 : 0);
							continue;
						}
						IL_01d7:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
