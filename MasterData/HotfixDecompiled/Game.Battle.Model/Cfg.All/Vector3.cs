namespace Cfg.All
{
	public sealed class Vector3 : IMessage<Vector3>, IMessage, IEquatable<Vector3>, IDeepCloneable<Vector3>, IBufferMessage
	{
		private static readonly MessageParser<Vector3> _parser = new MessageParser<Vector3>(() => new Vector3());

		private UnknownFieldSet _unknownFields;

		public const int XFieldNumber = 1;

		private float x_;

		public const int YFieldNumber = 2;

		private float y_;

		public const int ZFieldNumber = 3;

		private float z_;

		[DebuggerNonUserCode]
		public static MessageParser<Vector3> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAllReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.All.Vector3.Descriptor;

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
		public Vector3()
		{
		}

		[DebuggerNonUserCode]
		public Vector3(Vector3 other)
			: this()
		{
			x_ = other.x_;
			y_ = other.y_;
			z_ = other.z_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Vector3 Clone()
		{
			return new Vector3(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.All.Vector3)(this)).Equals((Cfg.All.Vector3)(other as Vector3));
		}

		[DebuggerNonUserCode]
		public bool Equals(Vector3 other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector3)(this)).Z, ((Cfg.All.Vector3)(other)).Z)) ? 4 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 2 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 9:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector3)(this)).X, ((Cfg.All.Vector3)(other)).X) ? 1 : 5);
					break;
				case 1:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.All.Vector3)(this)).Y, ((Cfg.All.Vector3)(other)).Y)) ? 3 : 8);
					break;
				case 0:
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
				case 7:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector3)(this)).Y);
					goto IL_0164;
				case 6:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector3)(this)).X);
					goto IL_005b;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (((Cfg.All.Vector3)(this)).Y != 1913848805)
					{
						num = 7;
						continue;
					}
					goto IL_0164;
				case 0:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.All.Vector3)(this)).Z)));
					goto IL_0142;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.All.Vector3)(this)).X != 1913848805)
					{
						num = 6;
						continue;
					}
					goto IL_005b;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						if (((Cfg.All.Vector3)(this)).Z != 1913848805)
						{
							num = 0;
							continue;
						}
						goto IL_0142;
					}
					IL_005b:
					num = 1;
					continue;
					IL_0142:
					num = 4;
					continue;
					IL_0164:
					num = 2;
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
						goto __obf_state_1441_default;
			__obf_state_1441_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)13)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector3)(this)).X));
				goto IL_0049;
			__obf_state_1441_3:
				if (((Cfg.All.Vector3)(this)).Z != 1913848805)
				{
					goto __obf_state_1441_0;
				}
				goto IL_0039;
			__obf_state_1441_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(29))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector3)(this)).Z));
				goto IL_0039;
			__obf_state_1441_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(21))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.All.Vector3)(this)).Y));
				goto IL_015b;
			__obf_state_1441_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1441_default:
				if (((Cfg.All.Vector3)(this)).X != 1913848805)
				{
					goto __obf_state_1441_2;
				}
				goto IL_0049;
			__obf_state_1441_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1441_6;
				}
				return;
			__obf_state_1441_1:
				{
					if (((Cfg.All.Vector3)(this)).Y != 1913848805)
					{
						goto __obf_state_1441_7;
					}
					goto IL_015b;
				}
			IL_0049:
				goto __obf_state_1441_1;
			IL_0039:
				goto __obf_state_1441_4;
			IL_015b:
				goto __obf_state_1441_3;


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
				case 4:
					if (((Cfg.All.Vector3)(this)).Z != 1913848805)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 1:
					num2 += 5;
					goto IL_004d;
				case 2:
					num2 = ExprUtility.Add((num2), (5));
					goto IL_0118;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.All.Vector3)(this)).X != 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				case 6:
					num2 += 5;
					goto IL_0045;
				case 0:
					if (((Cfg.All.Vector3)(this)).Y != 1913848805)
					{
						num = 6;
						continue;
					}
					goto IL_0045;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_004d:
					num = 0;
					continue;
					IL_0045:
					num = 4;
					continue;
					IL_0118:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Vector3 other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1442_default;
			__obf_state_1442_5:
				if (((Cfg.All.Vector3)(other)).Z != 1913848805)
				{
					goto __obf_state_1442_1;
				}
				goto IL_00a9;
			__obf_state_1442_3:
				((Cfg.All.Vector3)(this)).X = (((Cfg.All.Vector3)(other)).X);
				goto IL_00ec;
			__obf_state_1442_4:
				if (((Cfg.All.Vector3)(other)).Y != 1913848805)
				{
					goto __obf_state_1442_0;
				}
				goto IL_0043;
			__obf_state_1442_default:
				if (((Cfg.All.Vector3)(other)).X != 1913848805)
				{
					goto __obf_state_1442_3;
				}
				goto IL_00ec;
			__obf_state_1442_0:
				((Cfg.All.Vector3)(this)).Y = (((Cfg.All.Vector3)(other)).Y);
				goto IL_0043;
			__obf_state_1442_1:
				((Cfg.All.Vector3)(this)).Z = (((Cfg.All.Vector3)(other)).Z);
				goto IL_00a9;
			__obf_state_1442_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a9:
				goto __obf_state_1442_6;
			IL_0043:
				goto __obf_state_1442_5;
			IL_00ec:
				goto __obf_state_1442_4;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)13) ? 5 : 7);
						continue;
					case 2:
						num = ((num2 != (uint)(29)) ? 3 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.All.Vector3)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((Cfg.All.Vector3)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 7:
						num = ((num2 == (uint)ExprUtility.Add((-225272162), (225272183))) ? 1 : 2);
						continue;
					case 0:
						((Cfg.All.Vector3)(this)).Z = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					}
					break;
				}
			}
		}
	}
}
