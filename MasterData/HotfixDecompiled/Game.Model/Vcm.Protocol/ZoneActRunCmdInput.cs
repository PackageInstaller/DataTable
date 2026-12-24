namespace Vcm.Protocol
{
	public sealed class ZoneActRunCmdInput : IMessage<ZoneActRunCmdInput>, IMessage, IEquatable<ZoneActRunCmdInput>, IDeepCloneable<ZoneActRunCmdInput>, IBufferMessage, IMsg
	{
		public enum ValueOneofCase
		{
			None = 0,
			Act1Input = 1,
			Act2Input = 2,
			Act3Input = 3,
			Act4Input = 4,
			Act6Input = 6
		}

		private static readonly MessageParser<ZoneActRunCmdInput> _parser = new MessageParser<ZoneActRunCmdInput>(() => new ZoneActRunCmdInput());

		private UnknownFieldSet _unknownFields;

		public const int Act1InputFieldNumber = 1;

		public const int Act2InputFieldNumber = 2;

		public const int Act3InputFieldNumber = 3;

		public const int Act4InputFieldNumber = 4;

		public const int Act6InputFieldNumber = 6;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActRunCmdInput> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActRunCmdInput.Descriptor;

		[DebuggerNonUserCode]
		public ZoneAct1Input Act1Input
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 1:
						return (ZoneAct1Input)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				ZoneActRunCmdInput zoneActRunCmdInput3 = default;
				ZoneActRunCmdInput zoneActRunCmdInput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdInput zoneActRunCmdInput2;
					int num3;
					switch (num)
					{
					case 2:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 1;
						goto IL_006a;
					case 0:
						{
							zoneActRunCmdInput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActRunCmdInput = zoneActRunCmdInput2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdInput3 = this;
						num = 1;
					}
					else
					{
						zoneActRunCmdInput3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Input Act2Input
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 1:
						return (ZoneAct2Input)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				ZoneActRunCmdInput zoneActRunCmdInput3 = default;
				ZoneActRunCmdInput zoneActRunCmdInput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdInput zoneActRunCmdInput2;
					int num3;
					switch (num)
					{
					case 2:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 2;
						goto IL_005b;
					case 0:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							zoneActRunCmdInput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActRunCmdInput = zoneActRunCmdInput2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdInput3 = this;
						num = 2;
					}
					else
					{
						zoneActRunCmdInput3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Input Act3Input
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 1:
						return (ZoneAct3Input)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				ZoneActRunCmdInput zoneActRunCmdInput3 = default;
				ZoneActRunCmdInput zoneActRunCmdInput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdInput zoneActRunCmdInput2;
					int num3;
					switch (num)
					{
					case 1:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 0;
						goto IL_005b;
					case 3:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 3;
						goto IL_005b;
					case 0:
						{
							zoneActRunCmdInput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActRunCmdInput = zoneActRunCmdInput2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdInput3 = this;
						num = 3;
					}
					else
					{
						zoneActRunCmdInput3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct4Input Act4Input
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 1:
						return (ZoneAct4Input)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				ZoneActRunCmdInput zoneActRunCmdInput3 = default;
				ZoneActRunCmdInput zoneActRunCmdInput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdInput zoneActRunCmdInput2;
					int num3;
					switch (num)
					{
					case 1:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 4;
						goto IL_0061;
					case 3:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							zoneActRunCmdInput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						zoneActRunCmdInput = zoneActRunCmdInput2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdInput3 = this;
						num = 1;
					}
					else
					{
						zoneActRunCmdInput3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Input Act6Input
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 1:
						return (ZoneAct6Input)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				ZoneActRunCmdInput zoneActRunCmdInput3 = default;
				ZoneActRunCmdInput zoneActRunCmdInput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdInput zoneActRunCmdInput2;
					int num3;
					switch (num)
					{
					case 1:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = 6;
						goto IL_0064;
					case 3:
						zoneActRunCmdInput2 = zoneActRunCmdInput3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							zoneActRunCmdInput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						zoneActRunCmdInput = zoneActRunCmdInput2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdInput3 = this;
						num = 1;
					}
					else
					{
						zoneActRunCmdInput3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public ZoneActRunCmdInput()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdInput(ZoneActRunCmdInput other)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((ZoneActRunCmdInput)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 3:
						num = 2;
						goto end_IL_0007;
					case 5:
						num = 4;
						goto end_IL_0007;
					case 2:
						num = 6;
						goto end_IL_0007;
					case 1:
						num = 0;
						goto end_IL_0007;
					case 0:
						num = 5;
						goto end_IL_0007;
					}
					goto IL_0094;
				}
				case 5:
					((ZoneActRunCmdInput)(this)).Act1Input = (ZoneAct1Input)(((ZoneAct1Input)(((ZoneActRunCmdInput)(other)).Act1Input)).Clone());
					goto IL_0094;
				case 4:
					((ZoneActRunCmdInput)(this)).Act6Input = (ZoneAct6Input)(((ZoneAct6Input)(((ZoneActRunCmdInput)(other)).Act6Input)).Clone());
					goto IL_0094;
				case 2:
					((ZoneActRunCmdInput)(this)).Act4Input = (ZoneAct4Input)(((ZoneAct4Input)(((ZoneActRunCmdInput)(other)).Act4Input)).Clone());
					goto IL_0094;
				case 6:
					((ZoneActRunCmdInput)(this)).Act3Input = (ZoneAct3Input)(((ZoneAct3Input)(((ZoneActRunCmdInput)(other)).Act3Input)).Clone());
					goto IL_0094;
				case 0:
					((ZoneActRunCmdInput)(this)).Act2Input = (ZoneAct2Input)(((ZoneAct2Input)(((ZoneActRunCmdInput)(other)).Act2Input)).Clone());
					goto IL_0094;
				case 3:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0094:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdInput Clone()
		{
			return new ZoneActRunCmdInput(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActRunCmdInput)(this)).Equals((ZoneActRunCmdInput)(other as ZoneActRunCmdInput));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActRunCmdInput other)
		{
			int num = ((other != null) ? 7 : 13);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (object.Equals(((ZoneActRunCmdInput)(this)).Act3Input, ((ZoneActRunCmdInput)(other)).Act3Input) ? 1 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 12 : 6);
					break;
				case 1:
					num = (object.Equals(((ZoneActRunCmdInput)(this)).Act4Input, ((ZoneActRunCmdInput)(other)).Act4Input) ? 2 : 14);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneActRunCmdInput)(this)).ValueCase == ((ZoneActRunCmdInput)(other)).ValueCase) ? 11 : 0);
					break;
				case 4:
					num = (object.Equals(((ZoneActRunCmdInput)(this)).Act2Input, ((ZoneActRunCmdInput)(other)).Act2Input) ? 9 : 5);
					break;
				case 10:
					return (byte)(0) != 0;
				case 12:
					num = ((!object.Equals(((ZoneActRunCmdInput)(this)).Act1Input, ((ZoneActRunCmdInput)(other)).Act1Input)) ? 8 : 4);
					break;
				case 14:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneActRunCmdInput)(this)).Act6Input, ((ZoneActRunCmdInput)(other)).Act6Input) ? 15 : 10);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdInput)(this)).Act2Input.GetHashCode()));
					goto IL_0092;
				case 11:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 7;
						continue;
					}
					goto IL_014b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdInput)(this)).Act1Input.GetHashCode()));
					goto IL_006f;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 10;
						continue;
					}
					goto IL_009d;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneActRunCmdInput)(this)).Act3Input.GetHashCode()));
					goto IL_009d;
				case 7:
					num2 ^= ((ZoneActRunCmdInput)(this)).Act4Input.GetHashCode();
					goto IL_014b;
				case 4:
					num2 ^= ((ZoneActRunCmdInput)(this)).Act6Input.GetHashCode();
					goto IL_0049;
				case 9:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 2;
						continue;
					}
					goto IL_0092;
				case 0:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 1;
							continue;
						}
						goto IL_006f;
					}
					IL_006f:
					num = 9;
					continue;
					IL_0092:
					num = 6;
					continue;
					IL_0049:
					num = 5;
					continue;
					IL_014b:
					num = 0;
					continue;
					IL_009d:
					num = 11;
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
						goto __obf_state_352_default;
			__obf_state_352_3:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_352_2;
				}
				goto IL_0132;
			__obf_state_352_8:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_352_6;
				}
				goto IL_016b;
			__obf_state_352_9:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_352_7;
				}
				goto IL_0090;
			__obf_state_352_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdInput)(this)).Act1Input));
				goto IL_0053;
			__obf_state_352_11:
				if (_unknownFields != null)
				{
					goto __obf_state_352_1;
				}
				return;
			__obf_state_352_10:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_352_0;
				}
				goto IL_0226;
			__obf_state_352_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdInput)(this)).Act4Input));
				goto IL_0090;
			__obf_state_352_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdInput)(this)).Act6Input));
				goto IL_016b;
			__obf_state_352_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdInput)(this)).Act3Input));
				goto IL_0132;
			__obf_state_352_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdInput)(this)).Act2Input));
				goto IL_0226;
			__obf_state_352_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_352_default:
				{
					if (valueCase_ == (ValueOneofCase)(1))
					{
						goto __obf_state_352_5;
					}
					goto IL_0053;
				}
			IL_0132:
				goto __obf_state_352_9;
			IL_0226:
				goto __obf_state_352_3;
			IL_016b:
				goto __obf_state_352_11;
			IL_0053:
				goto __obf_state_352_10;
			IL_0090:
				goto __obf_state_352_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 2;
						continue;
					}
					goto IL_00ff;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdInput)(this)).Act4Input))));
					goto IL_00c8;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdInput)(this)).Act6Input));
					goto IL_025a;
				case 3:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 0;
						continue;
					}
					goto IL_00c8;
				case 1:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 7;
						continue;
					}
					goto IL_0212;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdInput)(this)).Act3Input))));
					goto IL_00ff;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdInput)(this)).Act2Input));
					goto IL_0212;
				case 11:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdInput)(this)).Act1Input))))));
					goto IL_00f4;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						continue;
					}
					goto IL_00f4;
				case 5:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 4;
						continue;
					}
					goto IL_025a;
				case 6:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_025a:
					num = 11;
					continue;
					IL_00f4:
					num = 1;
					continue;
					IL_00c8:
					num = 5;
					continue;
					IL_0212:
					num = 9;
					continue;
					IL_00ff:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActRunCmdInput other)
		{
			if (other == null)
			{
				return;
			}
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ZoneActRunCmdInput)(this)).Act2Input = (ZoneAct2Input)(new ZoneAct2Input());
					goto IL_018a;
				case 14:
					((ZoneAct3Input)(((ZoneActRunCmdInput)(this)).Act3Input)).MergeFrom((ZoneAct3Input)(((ZoneActRunCmdInput)(other)).Act3Input));
					goto IL_023a;
				case 10:
					if (((ZoneActRunCmdInput)(this)).Act4Input == null)
					{
						num = 9;
						break;
					}
					goto IL_0207;
				case 5:
					((ZoneActRunCmdInput)(this)).Act6Input = (ZoneAct6Input)(new ZoneAct6Input());
					goto IL_01a0;
				default:
				{
					ValueOneofCase valueOneofCase = ((ZoneActRunCmdInput)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 2:
						num = 1;
						goto end_IL_000c;
					case 5:
						num = 12;
						goto end_IL_000c;
					case 3:
						num = 10;
						goto end_IL_000c;
					case 1:
						num = 13;
						goto end_IL_000c;
					case 0:
						num = 11;
						goto end_IL_000c;
					}
					goto IL_023a;
				}
				case 11:
					if (((ZoneActRunCmdInput)(this)).Act1Input == null)
					{
						num = 7;
						break;
					}
					goto IL_025b;
				case 3:
					((ZoneAct6Input)(((ZoneActRunCmdInput)(this)).Act6Input)).MergeFrom((ZoneAct6Input)(((ZoneActRunCmdInput)(other)).Act6Input));
					goto IL_023a;
				case 4:
					((ZoneActRunCmdInput)(this)).Act3Input = (ZoneAct3Input)(new ZoneAct3Input());
					goto IL_00cc;
				case 0:
					((ZoneAct1Input)(((ZoneActRunCmdInput)(this)).Act1Input)).MergeFrom((ZoneAct1Input)(((ZoneActRunCmdInput)(other)).Act1Input));
					goto IL_023a;
				case 9:
					((ZoneActRunCmdInput)(this)).Act4Input = (ZoneAct4Input)(new ZoneAct4Input());
					goto IL_0207;
				case 12:
					if (((ZoneActRunCmdInput)(this)).Act6Input == null)
					{
						num = 5;
						break;
					}
					goto IL_01a0;
				case 7:
					((ZoneActRunCmdInput)(this)).Act1Input = (ZoneAct1Input)(new ZoneAct1Input());
					goto IL_025b;
				case 13:
					if (((ZoneActRunCmdInput)(this)).Act2Input == null)
					{
						num = 2;
						break;
					}
					goto IL_018a;
				case 15:
					((ZoneAct2Input)(((ZoneActRunCmdInput)(this)).Act2Input)).MergeFrom((ZoneAct2Input)(((ZoneActRunCmdInput)(other)).Act2Input));
					goto IL_023a;
				case 1:
					if (((ZoneActRunCmdInput)(this)).Act3Input == null)
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 8:
					((ZoneAct4Input)(((ZoneActRunCmdInput)(this)).Act4Input)).MergeFrom((ZoneAct4Input)(((ZoneActRunCmdInput)(other)).Act4Input));
					goto IL_023a;
				case 16:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0207:
					num = 8;
					break;
					IL_023a:
					num = 16;
					break;
					IL_00cc:
					num = 14;
					break;
					IL_025b:
					num = 0;
					break;
					IL_01a0:
					num = 3;
					break;
					IL_018a:
					num = 15;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			ZoneAct6Input zoneAct6Input = default;
			ZoneAct1Input zoneAct1Input = default;
			ZoneAct4Input zoneAct4Input = default;
			ZoneAct3Input zoneAct3Input = default;
			uint num2 = default;
			ZoneAct2Input zoneAct2Input = default;
			while (true)
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 19:
						zoneAct6Input = new ZoneAct6Input();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 21;
							continue;
						}
						goto IL_0373;
					case 22:
						zoneAct1Input = new ZoneAct1Input();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 3;
							continue;
						}
						goto IL_012d;
					case 17:
						((ZoneAct4Input)(zoneAct4Input)).MergeFrom((ZoneAct4Input)(((ZoneActRunCmdInput)(this)).Act4Input));
						goto IL_0199;
					case 15:
						zoneAct3Input = new ZoneAct3Input();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 11;
							continue;
						}
						goto IL_01a5;
					case 14:
						if (num2 == (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_0327;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 20;
						continue;
					case 11:
						((ZoneAct3Input)(zoneAct3Input)).MergeFrom((ZoneAct3Input)(((ZoneActRunCmdInput)(this)).Act3Input));
						goto IL_01a5;
					case 0:
						if (num2 != (uint)(50))
						{
							goto IL_0327;
						}
						num = 19;
						continue;
					case 2:
						zoneAct2Input = new ZoneAct2Input();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 10;
							continue;
						}
						goto IL_03d2;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct2Input));
						((ZoneActRunCmdInput)(this)).Act2Input = (ZoneAct2Input)(zoneAct2Input);
						break;
					default:
						num = ((num2 <= (uint)18) ? 18 : 13);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct6Input));
						((ZoneActRunCmdInput)(this)).Act6Input = (ZoneAct6Input)(zoneAct6Input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct4Input));
						((ZoneActRunCmdInput)(this)).Act4Input = (ZoneAct4Input)(zoneAct4Input);
						break;
					case 13:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 15 : 1);
						continue;
					case 3:
						((ZoneAct1Input)(zoneAct1Input)).MergeFrom((ZoneAct1Input)(((ZoneActRunCmdInput)(this)).Act1Input));
						goto IL_012d;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct3Input));
						((ZoneActRunCmdInput)(this)).Act3Input = (ZoneAct3Input)(zoneAct3Input);
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct1Input));
						((ZoneActRunCmdInput)(this)).Act1Input = (ZoneAct1Input)(zoneAct1Input);
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						((ZoneAct6Input)(zoneAct6Input)).MergeFrom((ZoneAct6Input)(((ZoneActRunCmdInput)(this)).Act6Input));
						goto IL_0373;
					case 18:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 22 : 14);
						continue;
					case 10:
						((ZoneAct2Input)(zoneAct2Input)).MergeFrom((ZoneAct2Input)(((ZoneActRunCmdInput)(this)).Act2Input));
						goto IL_03d2;
					case 1:
						num = ((num2 == (uint)34) ? 6 : 0);
						continue;
					case 6:
						{
							zoneAct4Input = new ZoneAct4Input();
							if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
							{
								num = 17;
								continue;
							}
							goto IL_0199;
						}
						IL_0373:
						num = 7;
						continue;
						IL_0327:
						num = 9;
						continue;
						IL_012d:
						num = 16;
						continue;
						IL_01a5:
						num = 12;
						continue;
						IL_0199:
						num = 8;
						continue;
						IL_03d2:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
