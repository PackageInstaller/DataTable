namespace Cfg.All
{
	public sealed class Vector2 : IMessage<Vector2>, IMessage, IEquatable<Vector2>, IDeepCloneable<Vector2>, IBufferMessage
	{
		private static readonly MessageParser<Vector2> _parser = new MessageParser<Vector2>(() => new Vector2());

		private UnknownFieldSet _unknownFields;

		public const int XFieldNumber = 1;

		private float x_;

		public const int YFieldNumber = 2;

		private float y_;

		[DebuggerNonUserCode]
		public static MessageParser<Vector2> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAllReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.All.Vector2.Descriptor;

		[DebuggerNonUserCode]
		public float X
		{
			get
			{
				return x_;
			}
			set
			{
				x_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float Y
		{
			get
			{
				return y_;
			}
			set
			{
				y_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Vector2()
		{
		}

		[DebuggerNonUserCode]
		public Vector2(Vector2 other)
			: this()
		{
			x_ = other.x_;
			y_ = other.y_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Vector2 Clone()
		{
			return new Vector2(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.All.Vector2)(this)).Equals((Cfg.All.Vector2)(other as Vector2));
		}

		[DebuggerNonUserCode]
		public bool Equals(Vector2 other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector2)(this)).Y, ((Cfg.All.Vector2)(other)).Y)) ? 1 : 0);
					break;
				case 5:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector2)(this)).X, ((Cfg.All.Vector2)(other)).X) ? 6 : 7);
					break;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector2)(this)).X)));
					goto IL_00e4;
				case 2:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector2)(this)).Y);
					goto IL_0045;
				case 1:
					if (((Cfg.All.Vector2)(this)).Y != 1913848805)
					{
						num = 2;
						continue;
					}
					goto IL_0045;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.All.Vector2)(this)).X != 1913848805)
						{
							num = 5;
							continue;
						}
						goto IL_00e4;
					}
					IL_0045:
					num = 3;
					continue;
					IL_00e4:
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
						goto __obf_state_1439_default;
			__obf_state_1439_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(21))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector2)(this)).Y));
				goto IL_0039;
			__obf_state_1439_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)13)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector2)(this)).X));
				goto IL_0077;
			__obf_state_1439_1:
				if (((Cfg.All.Vector2)(this)).Y != 1913848805)
				{
					goto __obf_state_1439_2;
				}
				goto IL_0039;
			__obf_state_1439_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1439_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1439_5;
				}
				return;
			__obf_state_1439_default:
				{
					if (((Cfg.All.Vector2)(this)).X != 1913848805)
					{
						goto __obf_state_1439_4;
					}
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_1439_1;
			IL_0039:
				goto __obf_state_1439_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.All.Vector2)(this)).Y != 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_003a;
				case 4:
					num2 = ExprUtility.Add((num2), (5));
					goto IL_00cf;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.All.Vector2)(this)).X != 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_00cf;
				case 1:
					num2 = ExprUtility.Add((num2), (5));
					goto IL_003a;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_003a:
					num = 2;
					continue;
					IL_00cf:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Vector2 other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1440_default;
			__obf_state_1440_default:
				if (((Cfg.All.Vector2)(other)).X != 1913848805)
				{
					goto __obf_state_1440_2;
				}
				goto IL_0068;
			__obf_state_1440_3:
				if (((Cfg.All.Vector2)(other)).Y != 1913848805)
				{
					goto __obf_state_1440_4;
				}
				goto IL_0060;
			__obf_state_1440_4:
				((Cfg.All.Vector2)(this)).Y = (((Cfg.All.Vector2)(other)).Y);
				goto IL_0060;
			__obf_state_1440_2:
				((Cfg.All.Vector2)(this)).X = (((Cfg.All.Vector2)(other)).X);
				goto IL_0068;
			__obf_state_1440_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_1440_3;
			IL_0060:
				goto __obf_state_1440_1;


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
					case 0:
						((Cfg.All.Vector2)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					default:
						num = ((num2 == (uint)13) ? 2 : 4);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.All.Vector2)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((-225272162), (225272183))) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
