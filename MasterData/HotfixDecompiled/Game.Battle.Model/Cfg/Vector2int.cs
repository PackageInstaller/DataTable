namespace Cfg
{
	public sealed class Vector2int : IMessage<Vector2int>, IMessage, IEquatable<Vector2int>, IDeepCloneable<Vector2int>, IBufferMessage
	{
		private static readonly MessageParser<Vector2int> _parser = new MessageParser<Vector2int>(() => new Vector2int());

		private UnknownFieldSet _unknownFields;

		public const int XFieldNumber = 1;

		private int x_;

		public const int YFieldNumber = 2;

		private int y_;

		[DebuggerNonUserCode]
		public static MessageParser<Vector2int> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CellBoxReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Vector2int.Descriptor;

		[DebuggerNonUserCode]
		public int X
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
		public int Y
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
		public Vector2int()
		{
		}

		[DebuggerNonUserCode]
		public Vector2int(Vector2int other)
			: this()
		{
			x_ = other.x_;
			y_ = other.y_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Vector2int Clone()
		{
			return new Vector2int(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Vector2int)(this)).Equals((Vector2int)(other as Vector2int));
		}

		[DebuggerNonUserCode]
		public bool Equals(Vector2int other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Vector2int)(this)).Y == ((Vector2int)(other)).Y) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((((Vector2int)(this)).X != ((Vector2int)(other)).X) ? 6 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Vector2int)(this)).Y != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Vector2int)(this)).X != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00cb;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((Vector2int)(this)).Y.GetHashCode();
					goto IL_009d;
				case 0:
					{
						num2 ^= ((Vector2int)(this)).X.GetHashCode();
						goto IL_00cb;
					}
					IL_009d:
					num = 1;
					continue;
					IL_00cb:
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
						goto __obf_state_0_default;
			__obf_state_0_3:
				if (((Vector2int)(this)).Y != 0)
				{
					goto __obf_state_0_4;
				}
				goto IL_0038;
			__obf_state_0_1:
				if (_unknownFields != null)
				{
					goto __obf_state_0_5;
				}
				return;
			__obf_state_0_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vector2int)(this)).X));
				goto IL_0050;
			__obf_state_0_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Vector2int)(this)).Y));
				goto IL_0038;
			__obf_state_0_default:
				if (((Vector2int)(this)).X != 0)
				{
					goto __obf_state_0_0;
				}
				goto IL_0050;
			__obf_state_0_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0050:
				goto __obf_state_0_3;
			IL_0038:
				goto __obf_state_0_1;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Vector2int)(this)).X))));
					goto IL_008d;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Vector2int)(this)).X != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008d;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Vector2int)(this)).Y))))));
					goto IL_006a;
				case 3:
					if (((Vector2int)(this)).Y != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006a;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_008d:
					num = 3;
					continue;
					IL_006a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Vector2int other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1_default;
			__obf_state_1_1:
				if (((Vector2int)(other)).Y != 0)
				{
					goto __obf_state_1_0;
				}
				goto IL_0034;
			__obf_state_1_0:
				((Vector2int)(this)).Y = (((Vector2int)(other)).Y);
				goto IL_0034;
			__obf_state_1_default:
				if (((Vector2int)(other)).X != 0)
				{
					goto __obf_state_1_3;
				}
				goto IL_002c;
			__obf_state_1_3:
				((Vector2int)(this)).X = (((Vector2int)(other)).X);
				goto IL_002c;
			__obf_state_1_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1_2;
			IL_002c:
				goto __obf_state_1_1;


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
					case 4:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					case 2:
						((Vector2int)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Vector2int)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
