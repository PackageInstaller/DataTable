namespace Vcm.Protocol
{
	public sealed class ZoneActRunCmdOutput : IMessage<ZoneActRunCmdOutput>, IMessage, IEquatable<ZoneActRunCmdOutput>, IDeepCloneable<ZoneActRunCmdOutput>, IBufferMessage, IMsg
	{
		public enum ValueOneofCase
		{
			None = 0,
			Act1Output = 1,
			Act2Output = 2,
			Act3Output = 3,
			Act4Output = 4,
			Act6Output = 6
		}

		private static readonly MessageParser<ZoneActRunCmdOutput> _parser = new MessageParser<ZoneActRunCmdOutput>(() => new ZoneActRunCmdOutput());

		private UnknownFieldSet _unknownFields;

		public const int Act1OutputFieldNumber = 1;

		public const int Act2OutputFieldNumber = 2;

		public const int Act3OutputFieldNumber = 3;

		public const int Act4OutputFieldNumber = 4;

		public const int Act6OutputFieldNumber = 6;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActRunCmdOutput> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActRunCmdOutput.Descriptor;

		[DebuggerNonUserCode]
		public ZoneAct1Output Act1Output
		{
			get
			{
				int num = 1;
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
					case 0:
						return (ZoneAct1Output)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ZoneActRunCmdOutput zoneActRunCmdOutput3 = default;
				ZoneActRunCmdOutput zoneActRunCmdOutput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdOutput zoneActRunCmdOutput2;
					int num3;
					switch (num)
					{
					case 0:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006a;
					case 1:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							zoneActRunCmdOutput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActRunCmdOutput = zoneActRunCmdOutput2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdOutput3 = this;
						num = 0;
					}
					else
					{
						zoneActRunCmdOutput3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Output Act2Output
		{
			get
			{
				int num = 1;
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
					case 0:
						return (ZoneAct2Output)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActRunCmdOutput zoneActRunCmdOutput3 = default;
				ZoneActRunCmdOutput zoneActRunCmdOutput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdOutput zoneActRunCmdOutput2;
					int num3;
					switch (num)
					{
					case 3:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 2;
						goto IL_005b;
					case 0:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							zoneActRunCmdOutput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActRunCmdOutput = zoneActRunCmdOutput2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdOutput3 = this;
						num = 3;
					}
					else
					{
						zoneActRunCmdOutput3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Output Act3Output
		{
			get
			{
				int num = 1;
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
					case 0:
						return (ZoneAct3Output)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActRunCmdOutput zoneActRunCmdOutput3 = default;
				ZoneActRunCmdOutput zoneActRunCmdOutput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdOutput zoneActRunCmdOutput2;
					int num3;
					switch (num)
					{
					case 0:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 3;
						goto IL_0064;
					case 2:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							zoneActRunCmdOutput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						zoneActRunCmdOutput = zoneActRunCmdOutput2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdOutput3 = this;
						num = 0;
					}
					else
					{
						zoneActRunCmdOutput3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct4Output Act4Output
		{
			get
			{
				int num = 1;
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
					case 0:
						return (ZoneAct4Output)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActRunCmdOutput zoneActRunCmdOutput3 = default;
				ZoneActRunCmdOutput zoneActRunCmdOutput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdOutput zoneActRunCmdOutput2;
					int num3;
					switch (num)
					{
					case 2:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 0;
						goto IL_006a;
					case 3:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 0:
						{
							zoneActRunCmdOutput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActRunCmdOutput = zoneActRunCmdOutput2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdOutput3 = this;
						num = 3;
					}
					else
					{
						zoneActRunCmdOutput3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Output Act6Output
		{
			get
			{
				int num = 1;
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
					case 0:
						return (ZoneAct6Output)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActRunCmdOutput zoneActRunCmdOutput3 = default;
				ZoneActRunCmdOutput zoneActRunCmdOutput = default;
				int num2 = default;
				while (true)
				{
					ZoneActRunCmdOutput zoneActRunCmdOutput2;
					int num3;
					switch (num)
					{
					case 3:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 6;
						goto IL_005b;
					case 0:
						zoneActRunCmdOutput2 = zoneActRunCmdOutput3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							zoneActRunCmdOutput.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActRunCmdOutput = zoneActRunCmdOutput2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActRunCmdOutput3 = this;
						num = 3;
					}
					else
					{
						zoneActRunCmdOutput3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public ZoneActRunCmdOutput()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdOutput(ZoneActRunCmdOutput other)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ZoneActRunCmdOutput)(this)).Act3Output = (ZoneAct3Output)(((ZoneAct3Output)(((ZoneActRunCmdOutput)(other)).Act3Output)).Clone());
					goto IL_002d;
				case 3:
					((ZoneActRunCmdOutput)(this)).Act4Output = (ZoneAct4Output)(((ZoneAct4Output)(((ZoneActRunCmdOutput)(other)).Act4Output)).Clone());
					goto IL_002d;
				case 4:
					((ZoneActRunCmdOutput)(this)).Act2Output = (ZoneAct2Output)(((ZoneAct2Output)(((ZoneActRunCmdOutput)(other)).Act2Output)).Clone());
					goto IL_002d;
				case 0:
					((ZoneActRunCmdOutput)(this)).Act6Output = (ZoneAct6Output)(((ZoneAct6Output)(((ZoneActRunCmdOutput)(other)).Act6Output)).Clone());
					goto IL_002d;
				case 2:
					((ZoneActRunCmdOutput)(this)).Act1Output = (ZoneAct1Output)(((ZoneAct1Output)(((ZoneActRunCmdOutput)(other)).Act1Output)).Clone());
					goto IL_002d;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((ZoneActRunCmdOutput)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 2;
						goto end_IL_0007;
					case 2:
						num = 1;
						goto end_IL_0007;
					case 1:
						num = 4;
						goto end_IL_0007;
					case 5:
						num = 0;
						goto end_IL_0007;
					case 3:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_002d;
				}
				case 5:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_002d:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdOutput Clone()
		{
			return new ZoneActRunCmdOutput(this);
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
			return ((ZoneActRunCmdOutput)(this)).Equals((ZoneActRunCmdOutput)(other as ZoneActRunCmdOutput));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActRunCmdOutput other)
		{
			int num = ((other == null) ? 10 : 6);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((ZoneActRunCmdOutput)(this)).Act4Output, ((ZoneActRunCmdOutput)(other)).Act4Output) ? 13 : 7);
					break;
				case 4:
					num = ((!object.Equals(((ZoneActRunCmdOutput)(this)).Act1Output, ((ZoneActRunCmdOutput)(other)).Act1Output)) ? 15 : 11);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 4 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((!object.Equals(((ZoneActRunCmdOutput)(this)).Act6Output, ((ZoneActRunCmdOutput)(other)).Act6Output)) ? 9 : 0);
					break;
				case 2:
					num = ((!object.Equals(((ZoneActRunCmdOutput)(this)).Act3Output, ((ZoneActRunCmdOutput)(other)).Act3Output)) ? 5 : 8);
					break;
				case 1:
					return (byte)(1) != 0;
				case 12:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((!object.Equals(((ZoneActRunCmdOutput)(this)).Act2Output, ((ZoneActRunCmdOutput)(other)).Act2Output)) ? 14 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((ZoneActRunCmdOutput)(this)).ValueCase == ((ZoneActRunCmdOutput)(other)).ValueCase) ? 3 : 12);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 11;
						continue;
					}
					goto IL_00cf;
				case 10:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 ^= ((ZoneActRunCmdOutput)(this)).Act4Output.GetHashCode();
					goto IL_00ef;
				case 3:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 1;
						continue;
					}
					goto IL_00ef;
				case 2:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 9;
						continue;
					}
					goto IL_0112;
				case 0:
					num2 ^= ((ZoneActRunCmdOutput)(this)).Act3Output.GetHashCode();
					goto IL_003e;
				case 9:
					num2 ^= ((ZoneActRunCmdOutput)(this)).Act6Output.GetHashCode();
					goto IL_0112;
				case 11:
					num2 ^= ((ZoneActRunCmdOutput)(this)).Act1Output.GetHashCode();
					goto IL_00cf;
				case 6:
					num2 ^= ((ZoneActRunCmdOutput)(this)).Act2Output.GetHashCode();
					goto IL_01b5;
				case 8:
					{
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 6;
							continue;
						}
						goto IL_01b5;
					}
					IL_01b5:
					num = 10;
					continue;
					IL_0112:
					num = 5;
					continue;
					IL_00cf:
					num = 8;
					continue;
					IL_00ef:
					num = 2;
					continue;
					IL_003e:
					num = 3;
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
						goto __obf_state_353_default;
			__obf_state_353_0:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_353_9;
				}
				goto IL_0118;
			__obf_state_353_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdOutput)(this)).Act2Output));
				goto IL_01c0;
			__obf_state_353_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdOutput)(this)).Act4Output));
				goto IL_0123;
			__obf_state_353_3:
				if (_unknownFields != null)
				{
					goto __obf_state_353_6;
				}
				return;
			__obf_state_353_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_353_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_353_11;
				}
				goto IL_0051;
			__obf_state_353_1:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_353_10;
				}
				goto IL_01c0;
			__obf_state_353_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdOutput)(this)).Act3Output));
				goto IL_0118;
			__obf_state_353_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdOutput)(this)).Act1Output));
				goto IL_0051;
			__obf_state_353_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdOutput)(this)).Act6Output));
				goto IL_00a4;
			__obf_state_353_2:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_353_8;
				}
				goto IL_00a4;
			__obf_state_353_4:
				{
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto __obf_state_353_5;
					}
					goto IL_0123;
				}
			IL_0123:
				goto __obf_state_353_2;
			IL_00a4:
				goto __obf_state_353_3;
			IL_01c0:
				goto __obf_state_353_0;
			IL_0051:
				goto __obf_state_353_1;
			IL_0118:
				goto __obf_state_353_4;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdOutput)(this)).Act3Output))));
					goto IL_01ae;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdOutput)(this)).Act4Output));
					goto IL_00c4;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 11;
						continue;
					}
					goto IL_0138;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdOutput)(this)).Act1Output));
					goto IL_0191;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 10:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 9;
						continue;
					}
					goto IL_01ae;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdOutput)(this)).Act2Output));
					goto IL_00cf;
				case 1:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_00cf;
				case 4:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 0;
						continue;
					}
					goto IL_00c4;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdOutput)(this)).Act6Output));
					goto IL_0138;
				default:
					{
						num2 = 0;
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 8;
							continue;
						}
						goto IL_0191;
					}
					IL_0138:
					num = 7;
					continue;
					IL_00cf:
					num = 10;
					continue;
					IL_00c4:
					num = 6;
					continue;
					IL_0191:
					num = 1;
					continue;
					IL_01ae:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActRunCmdOutput other)
		{
			if (other == null)
			{
				return;
			}
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ZoneAct3Output)(((ZoneActRunCmdOutput)(this)).Act3Output)).MergeFrom((ZoneAct3Output)(((ZoneActRunCmdOutput)(other)).Act3Output));
					goto IL_0084;
				case 9:
					((ZoneActRunCmdOutput)(this)).Act1Output = (ZoneAct1Output)(new ZoneAct1Output());
					goto IL_007c;
				case 0:
					((ZoneAct6Output)(((ZoneActRunCmdOutput)(this)).Act6Output)).MergeFrom((ZoneAct6Output)(((ZoneActRunCmdOutput)(other)).Act6Output));
					goto IL_0084;
				case 3:
					if (((ZoneActRunCmdOutput)(this)).Act1Output == null)
					{
						num = 9;
						break;
					}
					goto IL_007c;
				case 16:
					((ZoneAct1Output)(((ZoneActRunCmdOutput)(this)).Act1Output)).MergeFrom((ZoneAct1Output)(((ZoneActRunCmdOutput)(other)).Act1Output));
					goto IL_0084;
				default:
				{
					ValueOneofCase valueOneofCase = ((ZoneActRunCmdOutput)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 2:
						num = 14;
						goto end_IL_000c;
					case 0:
						num = 3;
						goto end_IL_000c;
					case 5:
						num = 12;
						goto end_IL_000c;
					case 3:
						num = 2;
						goto end_IL_000c;
					case 1:
						num = 11;
						goto end_IL_000c;
					}
					goto IL_0084;
				}
				case 13:
					((ZoneActRunCmdOutput)(this)).Act4Output = (ZoneAct4Output)(new ZoneAct4Output());
					goto IL_01d1;
				case 1:
					((ZoneActRunCmdOutput)(this)).Act2Output = (ZoneAct2Output)(new ZoneAct2Output());
					goto IL_0231;
				case 11:
					if (((ZoneActRunCmdOutput)(this)).Act2Output == null)
					{
						num = 1;
						break;
					}
					goto IL_0231;
				case 7:
					((ZoneActRunCmdOutput)(this)).Act6Output = (ZoneAct6Output)(new ZoneAct6Output());
					goto IL_021b;
				case 14:
					if (((ZoneActRunCmdOutput)(this)).Act3Output == null)
					{
						num = 10;
						break;
					}
					goto IL_01bb;
				case 2:
					if (((ZoneActRunCmdOutput)(this)).Act4Output == null)
					{
						num = 13;
						break;
					}
					goto IL_01d1;
				case 6:
					((ZoneAct4Output)(((ZoneActRunCmdOutput)(this)).Act4Output)).MergeFrom((ZoneAct4Output)(((ZoneActRunCmdOutput)(other)).Act4Output));
					goto IL_0084;
				case 12:
					if (((ZoneActRunCmdOutput)(this)).Act6Output == null)
					{
						num = 7;
						break;
					}
					goto IL_021b;
				case 10:
					((ZoneActRunCmdOutput)(this)).Act3Output = (ZoneAct3Output)(new ZoneAct3Output());
					goto IL_01bb;
				case 8:
					((ZoneAct2Output)(((ZoneActRunCmdOutput)(this)).Act2Output)).MergeFrom((ZoneAct2Output)(((ZoneActRunCmdOutput)(other)).Act2Output));
					goto IL_0084;
				case 15:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_007c:
					num = 16;
					break;
					IL_01bb:
					num = 5;
					break;
					IL_021b:
					num = 0;
					break;
					IL_0231:
					num = 8;
					break;
					IL_01d1:
					num = 6;
					break;
					IL_0084:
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
			ZoneAct4Output zoneAct4Output = default;
			uint num2 = default;
			ZoneAct2Output zoneAct2Output = default;
			ZoneAct3Output zoneAct3Output = default;
			ZoneAct6Output zoneAct6Output = default;
			ZoneAct1Output zoneAct1Output = default;
			while (true)
			{
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 15:
						zoneAct4Output = new ZoneAct4Output();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 16;
							continue;
						}
						goto IL_0304;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct4Output));
						((ZoneActRunCmdOutput)(this)).Act4Output = (ZoneAct4Output)(zoneAct4Output);
						break;
					default:
						num = ((num2 > (uint)18) ? 21 : 5);
						continue;
					case 1:
						((ZoneAct2Output)(zoneAct2Output)).MergeFrom((ZoneAct2Output)(((ZoneActRunCmdOutput)(this)).Act2Output));
						goto IL_03b2;
					case 2:
						zoneAct2Output = new ZoneAct2Output();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 1;
							continue;
						}
						goto IL_03b2;
					case 8:
						zoneAct3Output = new ZoneAct3Output();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 7;
							continue;
						}
						goto IL_0287;
					case 10:
						zoneAct6Output = new ZoneAct6Output();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 18;
							continue;
						}
						goto IL_0293;
					case 0:
						if (num2 != (uint)18)
						{
							goto IL_02ec;
						}
						num = 2;
						continue;
					case 18:
						((ZoneAct6Output)(zoneAct6Output)).MergeFrom((ZoneAct6Output)(((ZoneActRunCmdOutput)(this)).Act6Output));
						goto IL_0293;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						num = ((num2 == (uint)(26)) ? 8 : 3);
						continue;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct1Output));
						((ZoneActRunCmdOutput)(this)).Act1Output = (ZoneAct1Output)(zoneAct1Output);
						break;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct3Output));
						((ZoneActRunCmdOutput)(this)).Act3Output = (ZoneAct3Output)(zoneAct3Output);
						break;
					case 20:
						if (num2 != (uint)(50))
						{
							goto IL_02ec;
						}
						num = 10;
						continue;
					case 7:
						((ZoneAct3Output)(zoneAct3Output)).MergeFrom((ZoneAct3Output)(((ZoneActRunCmdOutput)(this)).Act3Output));
						goto IL_0287;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct6Output));
						((ZoneActRunCmdOutput)(this)).Act6Output = (ZoneAct6Output)(zoneAct6Output);
						break;
					case 17:
						((ZoneAct1Output)(zoneAct1Output)).MergeFrom((ZoneAct1Output)(((ZoneActRunCmdOutput)(this)).Act1Output));
						goto IL_02e0;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct2Output));
						((ZoneActRunCmdOutput)(this)).Act2Output = (ZoneAct2Output)(zoneAct2Output);
						break;
					case 5:
						num = ((num2 != (uint)(10)) ? 0 : 6);
						continue;
					case 6:
						zoneAct1Output = new ZoneAct1Output();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 17;
							continue;
						}
						goto IL_02e0;
					case 3:
						num = ((num2 == (uint)34) ? 15 : 20);
						continue;
					case 16:
						((ZoneAct4Output)(zoneAct4Output)).MergeFrom((ZoneAct4Output)(((ZoneActRunCmdOutput)(this)).Act4Output));
						goto IL_0304;
					case 14:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 12;
								continue;
							}
							return;
						}
						IL_0293:
						num = 11;
						continue;
						IL_0304:
						num = 22;
						continue;
						IL_0287:
						num = 4;
						continue;
						IL_02e0:
						num = 9;
						continue;
						IL_03b2:
						num = 13;
						continue;
						IL_02ec:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
