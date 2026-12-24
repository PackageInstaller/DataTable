namespace Vcm.Protocol
{
	public sealed class ZoneActClientDetailInfo : IMessage<ZoneActClientDetailInfo>, IMessage, IEquatable<ZoneActClientDetailInfo>, IDeepCloneable<ZoneActClientDetailInfo>, IBufferMessage, IMsg
	{
		public enum ValueOneofCase
		{
			None = 0,
			Act1Detail = 11,
			Act2Detail = 12,
			Act3Detail = 13,
			Act4Detail = 14,
			Act5Detail = 15,
			Act6Detail = 16
		}

		private static readonly MessageParser<ZoneActClientDetailInfo> _parser = new MessageParser<ZoneActClientDetailInfo>(() => new ZoneActClientDetailInfo());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int TaskListFieldNumber = 2;

		private static readonly FieldCodec<ZoneActTaskDataItemMsg> _repeated_taskList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneActTaskDataItemMsg>)(ZoneActTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneActTaskDataItemMsg> taskList_;

		public const int Act1DetailFieldNumber = 11;

		public const int Act2DetailFieldNumber = 12;

		public const int Act3DetailFieldNumber = 13;

		public const int Act4DetailFieldNumber = 14;

		public const int Act5DetailFieldNumber = 15;

		public const int Act6DetailFieldNumber = 16;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActClientDetailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActClientDetailInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneActTaskDataItemMsg> TaskList => taskList_;

		[DebuggerNonUserCode]
		public ZoneAct1Detail Act1Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(11))
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct1Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 3:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_0061;
					case 2:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 11;
						goto IL_0061;
					case 1:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 2;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Detail Act2Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct2Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 0:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_006a;
					case 1:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = ExprUtility.Xor((-2121671537), (-2121671549));
						goto IL_006a;
					case 2:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 1;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Detail Act3Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)13)
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct3Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 0:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_005b;
					case 1:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 13;
						goto IL_005b;
					case 2:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 1;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct4Detail Act4Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(14))
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct4Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 3:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = ExprUtility.Add((1343776737), (-1343776723));
						goto IL_006a;
					case 1:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 3;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct5Detail Act5Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct5Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 2:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_006a;
					case 3:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = ExprUtility.Xor((2145438344), (2145438343));
						goto IL_006a;
					case 0:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 3;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Detail Act6Detail
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)16)
						{
							return null;
						}
						break;
					case 0:
						return (ZoneAct6Detail)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ZoneActClientDetailInfo zoneActClientDetailInfo3 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				int num2 = default;
				while (true)
				{
					ZoneActClientDetailInfo zoneActClientDetailInfo2;
					int num3;
					switch (num)
					{
					case 0:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 16;
						goto IL_005b;
					case 2:
						zoneActClientDetailInfo2 = zoneActClientDetailInfo3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							zoneActClientDetailInfo.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						zoneActClientDetailInfo = zoneActClientDetailInfo2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						zoneActClientDetailInfo3 = this;
						num = 0;
					}
					else
					{
						zoneActClientDetailInfo3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public ZoneActClientDetailInfo()
		{
			taskList_ = new RepeatedField<ZoneActTaskDataItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneActClientDetailInfo(ZoneActClientDetailInfo other)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
					((ZoneActClientDetailInfo)(this)).Act6Detail = (ZoneAct6Detail)(((ZoneAct6Detail)(((ZoneActClientDetailInfo)(other)).Act6Detail)).Clone());
					goto IL_0055;
				case 2:
					((ZoneActClientDetailInfo)(this)).Act5Detail = (ZoneAct5Detail)(((ZoneAct5Detail)(((ZoneActClientDetailInfo)(other)).Act5Detail)).Clone());
					goto IL_0055;
				case 3:
					((ZoneActClientDetailInfo)(this)).Act2Detail = (ZoneAct2Detail)(((ZoneAct2Detail)(((ZoneActClientDetailInfo)(other)).Act2Detail)).Clone());
					goto IL_0055;
				case 6:
					((ZoneActClientDetailInfo)(this)).Act3Detail = (ZoneAct3Detail)(((ZoneAct3Detail)(((ZoneActClientDetailInfo)(other)).Act3Detail)).Clone());
					goto IL_0055;
				case 4:
					((ZoneActClientDetailInfo)(this)).Act4Detail = (ZoneAct4Detail)(((ZoneAct4Detail)(((ZoneActClientDetailInfo)(other)).Act4Detail)).Clone());
					goto IL_0055;
				case 0:
					((ZoneActClientDetailInfo)(this)).Act1Detail = (ZoneAct1Detail)(((ZoneAct1Detail)(((ZoneActClientDetailInfo)(other)).Act1Detail)).Clone());
					goto IL_0055;
				default:
				{
					this..ctor();
					actId_ = other.actId_;
					taskList_ = ((RepeatedField<ZoneActTaskDataItemMsg>)(other.taskList_)).Clone();
					ValueOneofCase valueOneofCase = ((ZoneActClientDetailInfo)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					case (ValueOneofCase)2:
						num = 6;
						goto end_IL_0007;
					case (ValueOneofCase)5:
						num = 7;
						goto end_IL_0007;
					case (ValueOneofCase)1:
						num = 3;
						goto end_IL_0007;
					case (ValueOneofCase)4:
						num = 2;
						goto end_IL_0007;
					case (ValueOneofCase)3:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_0055;
				}
				case 5:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0055:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActClientDetailInfo Clone()
		{
			return new ZoneActClientDetailInfo(this);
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
			return ((ZoneActClientDetailInfo)(this)).Equals((ZoneActClientDetailInfo)(other as ZoneActClientDetailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActClientDetailInfo other)
		{
			int num = ((other != null) ? 13 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (object.Equals(((ZoneActClientDetailInfo)(this)).Act4Detail, ((ZoneActClientDetailInfo)(other)).Act4Detail) ? 4 : 7);
					break;
				case 14:
					num = (object.Equals(((ZoneActClientDetailInfo)(this)).Act2Detail, ((ZoneActClientDetailInfo)(other)).Act2Detail) ? 3 : 16);
					break;
				case 10:
					return (byte)(0) != 0;
				case 21:
					num = ((((ZoneActClientDetailInfo)(this)).ActId == ((ZoneActClientDetailInfo)(other)).ActId) ? 6 : 12);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).Equals((RepeatedField<ZoneActTaskDataItemMsg>)(other.taskList_))) ? 10 : 2);
					break;
				case 15:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 13:
					num = ((other == this) ? 19 : 21);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneActClientDetailInfo)(this)).ValueCase != ((ZoneActClientDetailInfo)(other)).ValueCase) ? 0 : 17);
					break;
				case 2:
					num = (object.Equals(((ZoneActClientDetailInfo)(this)).Act1Detail, ((ZoneActClientDetailInfo)(other)).Act1Detail) ? 14 : 15);
					break;
				case 3:
					num = ((!object.Equals(((ZoneActClientDetailInfo)(this)).Act3Detail, ((ZoneActClientDetailInfo)(other)).Act3Detail)) ? 11 : 9);
					break;
				case 4:
					num = ((!object.Equals(((ZoneActClientDetailInfo)(this)).Act5Detail, ((ZoneActClientDetailInfo)(other)).Act5Detail)) ? 5 : 18);
					break;
				case 18:
					num = ((!object.Equals(((ZoneActClientDetailInfo)(this)).Act6Detail, ((ZoneActClientDetailInfo)(other)).Act6Detail)) ? 20 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 10:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 9;
						continue;
					}
					goto IL_00a7;
				case 11:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 15;
						continue;
					}
					goto IL_0051;
				case 7:
					num2 ^= ((ZoneActClientDetailInfo)(this)).Act1Detail.GetHashCode();
					goto IL_01b1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneActClientDetailInfo)(this)).ActId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01ea;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 8;
						continue;
					}
					goto IL_024f;
				case 14:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 5;
						continue;
					}
					goto IL_00b2;
				case 15:
					num2 ^= ((ZoneActClientDetailInfo)(this)).Act3Detail.GetHashCode();
					goto IL_0051;
				case 0:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneActClientDetailInfo)(this)).Act2Detail.GetHashCode()));
					goto IL_01df;
				case 12:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 3;
						continue;
					}
					goto IL_01df;
				case 1:
					num2 ^= ((ZoneActClientDetailInfo)(this)).ActId.GetHashCode();
					goto IL_01ea;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneActClientDetailInfo)(this)).Act4Detail.GetHashCode()));
					goto IL_00a7;
				case 8:
					num2 ^= ((ZoneActClientDetailInfo)(this)).Act5Detail.GetHashCode();
					goto IL_024f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneActClientDetailInfo)(this)).Act6Detail.GetHashCode()));
					goto IL_00b2;
				case 6:
					{
						num2 ^= taskList_.GetHashCode();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 7;
							continue;
						}
						goto IL_01b1;
					}
					IL_01b1:
					num = 12;
					continue;
					IL_01df:
					num = 11;
					continue;
					IL_00a7:
					num = 4;
					continue;
					IL_0051:
					num = 10;
					continue;
					IL_00b2:
					num = 0;
					continue;
					IL_024f:
					num = 14;
					continue;
					IL_01ea:
					num = 6;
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
						goto __obf_state_351_default;
			__obf_state_351_7:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_351_14;
				}
				goto IL_028d;
			__obf_state_351_10:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_351_12;
				}
				goto IL_02c6;
			__obf_state_351_6:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_351_15;
				}
				goto IL_02d1;
			__obf_state_351_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_351_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act5Detail));
				goto IL_020b;
			__obf_state_351_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act1Detail));
				goto IL_0066;
			__obf_state_351_5:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_351_3;
				}
				goto IL_00b4;
			__obf_state_351_default:
				if (((ZoneActClientDetailInfo)(this)).ActId != 0)
				{
					goto __obf_state_351_8;
				}
				goto IL_0089;
			__obf_state_351_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act4Detail));
				goto IL_02c6;
			__obf_state_351_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act6Detail));
				goto IL_028d;
			__obf_state_351_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act3Detail));
				goto IL_02d1;
			__obf_state_351_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActClientDetailInfo)(this)).ActId));
				goto IL_0089;
			__obf_state_351_11:
				((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).WriteTo(ref output, (FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec));
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_351_9;
				}
				goto IL_0066;
			__obf_state_351_2:
				if (_unknownFields != null)
				{
					goto __obf_state_351_0;
				}
				return;
			__obf_state_351_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActClientDetailInfo)(this)).Act2Detail));
				goto IL_00b4;
			__obf_state_351_13:
				{
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						goto __obf_state_351_1;
					}
					goto IL_020b;
				}
			IL_02d1:
				goto __obf_state_351_10;
			IL_028d:
				goto __obf_state_351_2;
			IL_0089:
				goto __obf_state_351_11;
			IL_02c6:
				goto __obf_state_351_13;
			IL_00b4:
				goto __obf_state_351_6;
			IL_0066:
				goto __obf_state_351_5;
			IL_020b:
				goto __obf_state_351_7;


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
				case 5:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 3;
						continue;
					}
					goto IL_02b4;
				case 11:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 2;
						continue;
					}
					goto IL_02ca;
				default:
					num2 = 0;
					if (((ZoneActClientDetailInfo)(this)).ActId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0143;
				case 12:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).CalculateSize((FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec))));
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 15;
						continue;
					}
					goto IL_026f;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act2Detail));
					goto IL_02b4;
				case 6:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act6Detail))));
					goto IL_009c;
				case 1:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 7;
						continue;
					}
					goto IL_02bf;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act3Detail))));
					goto IL_02bf;
				case 13:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 14;
						continue;
					}
					goto IL_0071;
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act4Detail))))));
					goto IL_0071;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act1Detail));
					goto IL_026f;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActClientDetailInfo)(this)).Act5Detail))));
					goto IL_02ca;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneActClientDetailInfo)(this)).ActId));
					goto IL_0143;
				case 8:
					{
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 6;
							continue;
						}
						goto IL_009c;
					}
					IL_0143:
					num = 12;
					continue;
					IL_0071:
					num = 11;
					continue;
					IL_02b4:
					num = 1;
					continue;
					IL_02bf:
					num = 13;
					continue;
					IL_009c:
					num = 0;
					continue;
					IL_02ca:
					num = 8;
					continue;
					IL_026f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActClientDetailInfo other)
		{
			if (other == null)
			{
				return;
			}
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ZoneActClientDetailInfo)(this)).Act6Detail == null)
					{
						num = 21;
						break;
					}
					goto IL_021c;
				case 7:
					((ZoneAct4Detail)(((ZoneActClientDetailInfo)(this)).Act4Detail)).MergeFrom((ZoneAct4Detail)(((ZoneActClientDetailInfo)(other)).Act4Detail));
					goto IL_029b;
				case 0:
					((ZoneAct5Detail)(((ZoneActClientDetailInfo)(this)).Act5Detail)).MergeFrom((ZoneAct5Detail)(((ZoneActClientDetailInfo)(other)).Act5Detail));
					goto IL_029b;
				case 15:
					((ZoneAct2Detail)(((ZoneActClientDetailInfo)(this)).Act2Detail)).MergeFrom((ZoneAct2Detail)(((ZoneActClientDetailInfo)(other)).Act2Detail));
					goto IL_029b;
				case 20:
					((ZoneActClientDetailInfo)(this)).Act2Detail = (ZoneAct2Detail)(new ZoneAct2Detail());
					goto IL_008b;
				case 17:
					if (((ZoneActClientDetailInfo)(this)).Act3Detail == null)
					{
						num = 10;
						break;
					}
					goto IL_006e;
				case 8:
					((ZoneActClientDetailInfo)(this)).ActId = (((ZoneActClientDetailInfo)(other)).ActId);
					goto IL_0395;
				case 19:
				{
					((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).Add((IEnumerable<ZoneActTaskDataItemMsg>)(other.taskList_));
					ValueOneofCase valueOneofCase = ((ZoneActClientDetailInfo)(other)).ValueCase;
					switch (valueOneofCase - 11)
					{
					case (ValueOneofCase)1:
						num = 14;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 4;
						goto end_IL_000c;
					case (ValueOneofCase)3:
						num = 11;
						goto end_IL_000c;
					case (ValueOneofCase)5:
						num = 3;
						goto end_IL_000c;
					case (ValueOneofCase)4:
						num = 2;
						goto end_IL_000c;
					case (ValueOneofCase)2:
						num = 17;
						goto end_IL_000c;
					}
					goto IL_029b;
				}
				case 16:
					((ZoneActClientDetailInfo)(this)).Act5Detail = (ZoneAct5Detail)(new ZoneAct5Detail());
					goto IL_0290;
				case 21:
					((ZoneActClientDetailInfo)(this)).Act6Detail = (ZoneAct6Detail)(new ZoneAct6Detail());
					goto IL_021c;
				case 11:
					if (((ZoneActClientDetailInfo)(this)).Act4Detail == null)
					{
						num = 1;
						break;
					}
					goto IL_00d1;
				case 13:
					((ZoneAct3Detail)(((ZoneActClientDetailInfo)(this)).Act3Detail)).MergeFrom((ZoneAct3Detail)(((ZoneActClientDetailInfo)(other)).Act3Detail));
					goto IL_029b;
				case 12:
					((ZoneActClientDetailInfo)(this)).Act1Detail = (ZoneAct1Detail)(new ZoneAct1Detail());
					goto IL_016b;
				case 14:
					if (((ZoneActClientDetailInfo)(this)).Act2Detail == null)
					{
						num = 20;
						break;
					}
					goto IL_008b;
				case 18:
					((ZoneAct6Detail)(((ZoneActClientDetailInfo)(this)).Act6Detail)).MergeFrom((ZoneAct6Detail)(((ZoneActClientDetailInfo)(other)).Act6Detail));
					goto IL_029b;
				case 10:
					((ZoneActClientDetailInfo)(this)).Act3Detail = (ZoneAct3Detail)(new ZoneAct3Detail());
					goto IL_006e;
				case 5:
					((ZoneAct1Detail)(((ZoneActClientDetailInfo)(this)).Act1Detail)).MergeFrom((ZoneAct1Detail)(((ZoneActClientDetailInfo)(other)).Act1Detail));
					goto IL_029b;
				case 4:
					if (((ZoneActClientDetailInfo)(this)).Act1Detail == null)
					{
						num = 12;
						break;
					}
					goto IL_016b;
				case 1:
					((ZoneActClientDetailInfo)(this)).Act4Detail = (ZoneAct4Detail)(new ZoneAct4Detail());
					goto IL_00d1;
				case 2:
					if (((ZoneActClientDetailInfo)(this)).Act5Detail == null)
					{
						num = 16;
						break;
					}
					goto IL_0290;
				default:
					if (((ZoneActClientDetailInfo)(other)).ActId != 0)
					{
						num = 8;
						break;
					}
					goto IL_0395;
				case 6:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_029b:
					num = 6;
					break;
					IL_016b:
					num = 5;
					break;
					IL_00d1:
					num = 7;
					break;
					IL_0290:
					num = 0;
					break;
					IL_0395:
					num = 19;
					break;
					IL_021c:
					num = 18;
					break;
					IL_006e:
					num = 13;
					break;
					IL_008b:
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
			uint num2 = default;
			ZoneAct1Detail zoneAct1Detail = default;
			ZoneAct2Detail zoneAct2Detail = default;
			ZoneAct3Detail zoneAct3Detail = default;
			ZoneAct4Detail zoneAct4Detail = default;
			ZoneAct5Detail zoneAct5Detail = default;
			ZoneAct6Detail zoneAct6Detail = default;
			while (true)
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 11:
						num = ((num2 == (uint)ExprUtility.Add((-2075063251), (2075063373))) ? 1 : 8);
						continue;
					case 28:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						num = ((num2 == (uint)8) ? 5 : 9);
						continue;
					case 20:
						((ZoneAct1Detail)(zoneAct1Detail)).MergeFrom((ZoneAct1Detail)(((ZoneActClientDetailInfo)(this)).Act1Detail));
						goto IL_0278;
					case 27:
						((ZoneAct2Detail)(zoneAct2Detail)).MergeFrom((ZoneAct2Detail)(((ZoneActClientDetailInfo)(this)).Act2Detail));
						goto IL_00ed;
					case 12:
						((ZoneAct3Detail)(zoneAct3Detail)).MergeFrom((ZoneAct3Detail)(((ZoneActClientDetailInfo)(this)).Act3Detail));
						goto IL_019f;
					case 17:
						if (num2 != (uint)(114))
						{
							goto IL_0473;
						}
						num = 16;
						continue;
					case 18:
						((ZoneAct4Detail)(zoneAct4Detail)).MergeFrom((ZoneAct4Detail)(((ZoneActClientDetailInfo)(this)).Act4Detail));
						goto IL_04b4;
					case 16:
						zoneAct4Detail = new ZoneAct4Detail();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 18;
							continue;
						}
						goto IL_04b4;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct2Detail));
						((ZoneActClientDetailInfo)(this)).Act2Detail = (ZoneAct2Detail)(zoneAct2Detail);
						break;
					case 1:
						zoneAct5Detail = new ZoneAct5Detail();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
						{
							num = 23;
							continue;
						}
						goto IL_026c;
					case 32:
						((ZoneAct6Detail)(zoneAct6Detail)).MergeFrom((ZoneAct6Detail)(((ZoneActClientDetailInfo)(this)).Act6Detail));
						goto IL_01f6;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 26;
						continue;
					default:
						num = ((num2 > (uint)98) ? 30 : 3);
						continue;
					case 9:
						if (num2 != (uint)18)
						{
							goto IL_0473;
						}
						num = 31;
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct6Detail));
						((ZoneActClientDetailInfo)(this)).Act6Detail = (ZoneAct6Detail)(zoneAct6Detail);
						break;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct4Detail));
						((ZoneActClientDetailInfo)(this)).Act4Detail = (ZoneAct4Detail)(zoneAct4Detail);
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct5Detail));
						((ZoneActClientDetailInfo)(this)).Act5Detail = (ZoneAct5Detail)(zoneAct5Detail);
						break;
					case 3:
						num = ((num2 <= (uint)18) ? 22 : 24);
						continue;
					case 0:
						zoneAct2Detail = new ZoneAct2Detail();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							num = 27;
							continue;
						}
						goto IL_00ed;
					case 29:
						zoneAct1Detail = new ZoneAct1Detail();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 20;
							continue;
						}
						goto IL_0278;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct1Detail));
						((ZoneActClientDetailInfo)(this)).Act1Detail = (ZoneAct1Detail)(zoneAct1Detail);
						break;
					case 8:
						if (num2 != (uint)(130))
						{
							goto IL_0473;
						}
						num = 7;
						continue;
					case 13:
						zoneAct3Detail = new ZoneAct3Detail();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 12;
							continue;
						}
						goto IL_019f;
					case 25:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(zoneAct3Detail));
						((ZoneActClientDetailInfo)(this)).Act3Detail = (ZoneAct3Detail)(zoneAct3Detail);
						break;
					case 19:
						if (num2 != (uint)98)
						{
							goto IL_0473;
						}
						num = 0;
						continue;
					case 15:
						num = ((num2 != (uint)106) ? 17 : 13);
						continue;
					case 7:
						zoneAct6Detail = new ZoneAct6Detail();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 32;
							continue;
						}
						goto IL_01f6;
					case 31:
						((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec));
						break;
					case 30:
						num = ((num2 > (uint)(114)) ? 11 : 15);
						continue;
					case 23:
						((ZoneAct5Detail)(zoneAct5Detail)).MergeFrom((ZoneAct5Detail)(((ZoneActClientDetailInfo)(this)).Act5Detail));
						goto IL_026c;
					case 24:
						num = ((num2 == (uint)90) ? 29 : 19);
						continue;
					case 5:
						{
							((ZoneActClientDetailInfo)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01f6:
						num = 2;
						continue;
						IL_026c:
						num = 6;
						continue;
						IL_04b4:
						num = 21;
						continue;
						IL_0473:
						num = 28;
						continue;
						IL_019f:
						num = 25;
						continue;
						IL_00ed:
						num = 14;
						continue;
						IL_0278:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
