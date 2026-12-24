namespace Cfg.All
{
	public sealed class Vector4 : IMessage<Vector4>, IMessage, IEquatable<Vector4>, IDeepCloneable<Vector4>, IBufferMessage
	{
		private static readonly MessageParser<Vector4> _parser = new MessageParser<Vector4>(() => new Vector4());

		private UnknownFieldSet _unknownFields;

		public const int XFieldNumber = 1;

		private float x_;

		public const int YFieldNumber = 2;

		private float y_;

		public const int ZFieldNumber = 3;

		private float z_;

		public const int WFieldNumber = 4;

		private float w_;

		[DebuggerNonUserCode]
		public static MessageParser<Vector4> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAllReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.All.Vector4.Descriptor;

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
		public float Z
		{
			get
			{
				return z_;
			}
			set
			{
				z_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float W
		{
			get
			{
				return w_;
			}
			set
			{
				w_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Vector4()
		{
		}

		[DebuggerNonUserCode]
		public Vector4(Vector4 other)
			: this()
		{
			x_ = other.x_;
			y_ = other.y_;
			z_ = other.z_;
			w_ = other.w_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Vector4 Clone()
		{
			return new Vector4(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.All.Vector4)(this)).Equals((Cfg.All.Vector4)(other as Vector4));
		}

		[DebuggerNonUserCode]
		public bool Equals(Vector4 other)
		{
			int num = ((other != null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector4)(this)).W, ((Cfg.All.Vector4)(other)).W) ? 8 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector4)(this)).Z, ((Cfg.All.Vector4)(other)).Z) ? 10 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector4)(this)).Y, ((Cfg.All.Vector4)(other)).Y) ? 4 : 7);
					break;
				case 9:
					num = ((other != this) ? 11 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 11:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector4)(this)).X, ((Cfg.All.Vector4)(other)).X)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector4)(this)).Z)));
					goto IL_00e6;
				case 4:
					if (((Cfg.All.Vector4)(this)).Z != 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_00e6;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector4)(this)).Y)));
					goto IL_0069;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.All.Vector4)(this)).X != 1913848805)
					{
						num = 3;
						continue;
					}
					goto IL_00a8;
				case 9:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					if (((Cfg.All.Vector4)(this)).W != 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_0157;
				case 1:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector4)(this)).W);
					goto IL_0157;
				case 2:
					if (((Cfg.All.Vector4)(this)).Y != 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector4)(this)).X)));
						goto IL_00a8;
					}
					IL_0157:
					num = 9;
					continue;
					IL_00e6:
					num = 6;
					continue;
					IL_00a8:
					num = 2;
					continue;
					IL_0069:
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
						goto __obf_state_1443_default;
			__obf_state_1443_default:
				if (((Cfg.All.Vector4)(this)).X != 1913848805)
				{
					goto __obf_state_1443_5;
				}
				goto IL_00a3;
			__obf_state_1443_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1443_6:
				if (((Cfg.All.Vector4)(this)).Y != 1913848805)
				{
					goto __obf_state_1443_2;
				}
				goto IL_00c6;
			__obf_state_1443_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1443_0;
				}
				return;
			__obf_state_1443_9:
				if (((Cfg.All.Vector4)(this)).Z != 1913848805)
				{
					goto __obf_state_1443_3;
				}
				goto IL_0036;
			__obf_state_1443_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)37)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector4)(this)).W));
				goto IL_0082;
			__obf_state_1443_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)13)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector4)(this)).X));
				goto IL_00a3;
			__obf_state_1443_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(21))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector4)(this)).Y));
				goto IL_00c6;
			__obf_state_1443_4:
				if (((Cfg.All.Vector4)(this)).W != 1913848805)
				{
					goto __obf_state_1443_1;
				}
				goto IL_0082;
			__obf_state_1443_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((886044102), (886044123)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector4)(this)).Z));
					goto IL_0036;
				}
			IL_00c6:
				goto __obf_state_1443_9;
			IL_0082:
				goto __obf_state_1443_8;
			IL_0036:
				goto __obf_state_1443_4;
			IL_00a3:
				goto __obf_state_1443_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 5;
					goto IL_00e0;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (5));
					goto IL_0134;
				case 0:
					num2 += 5;
					goto IL_0093;
				default:
					num2 = 0;
					if (((Cfg.All.Vector4)(this)).X != 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_00e0;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					if (((Cfg.All.Vector4)(this)).Z != 1913848805)
					{
						num = 6;
						continue;
					}
					goto IL_0134;
				case 3:
					if (((Cfg.All.Vector4)(this)).W != 1913848805)
					{
						num = 8;
						continue;
					}
					goto IL_00bf;
				case 4:
					if (((Cfg.All.Vector4)(this)).Y != 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_0093;
				case 8:
					{
						num2 += 5;
						goto IL_00bf;
					}
					IL_0134:
					num = 3;
					continue;
					IL_00bf:
					num = 2;
					continue;
					IL_00e0:
					num = 4;
					continue;
					IL_0093:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Vector4 other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1444_default;
			__obf_state_1444_6:
				if (((Cfg.All.Vector4)(other)).Z != 1913848805)
				{
					goto __obf_state_1444_8;
				}
				goto IL_011a;
			__obf_state_1444_default:
				if (((Cfg.All.Vector4)(other)).X != 1913848805)
				{
					goto __obf_state_1444_5;
				}
				goto IL_0130;
			__obf_state_1444_0:
				((Cfg.All.Vector4)(this)).W = (((Cfg.All.Vector4)(other)).W);
				goto IL_0078;
			__obf_state_1444_3:
				if (((Cfg.All.Vector4)(other)).W != 1913848805)
				{
					goto __obf_state_1444_0;
				}
				goto IL_0078;
			__obf_state_1444_4:
				if (((Cfg.All.Vector4)(other)).Y != 1913848805)
				{
					goto __obf_state_1444_7;
				}
				goto IL_0125;
			__obf_state_1444_5:
				((Cfg.All.Vector4)(this)).X = (((Cfg.All.Vector4)(other)).X);
				goto IL_0130;
			__obf_state_1444_8:
				((Cfg.All.Vector4)(this)).Z = (((Cfg.All.Vector4)(other)).Z);
				goto IL_011a;
			__obf_state_1444_7:
				((Cfg.All.Vector4)(this)).Y = (((Cfg.All.Vector4)(other)).Y);
				goto IL_0125;
			__obf_state_1444_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0130:
				goto __obf_state_1444_4;
			IL_0125:
				goto __obf_state_1444_6;
			IL_0078:
				goto __obf_state_1444_2;
			IL_011a:
				goto __obf_state_1444_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (num2 != (uint)37)
						{
							goto IL_00ce;
						}
						num = 3;
						continue;
					case 3:
						((Cfg.All.Vector4)(this)).W = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 != (uint)(29)) ? 10 : 0);
						continue;
					case 1:
						num = ((num2 != (uint)13) ? 2 : 6);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-225272162), (225272183))) ? 1 : 7);
						continue;
					case 2:
						if (num2 == (uint)(21))
						{
							num = 8;
							continue;
						}
						goto IL_00ce;
					case 6:
						((Cfg.All.Vector4)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 0:
						((Cfg.All.Vector4)(this)).Z = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 8:
						{
							((Cfg.All.Vector4)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
							break;
						}
						IL_00ce:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
