namespace Cfg.Vtuberchallenge
{
	public sealed class Vector2Int : IMessage<Vector2Int>, IMessage, IEquatable<Vector2Int>, IDeepCloneable<Vector2Int>, IBufferMessage
	{
		private static readonly MessageParser<Vector2Int> _parser = new MessageParser<Vector2Int>(() => new Vector2Int());

		private UnknownFieldSet _unknownFields;

		public const int CellIdFieldNumber = 1;

		private int cellId_;

		public const int XFieldNumber = 2;

		private int x_;

		public const int YFieldNumber = 3;

		private int y_;

		[DebuggerNonUserCode]
		public static MessageParser<Vector2Int> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.Vector2Int.Descriptor;

		[DebuggerNonUserCode]
		public int CellId
		{
			get
			{
				return cellId_;
			}
			set
			{
				cellId_ = value;
			}
		}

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
		public Vector2Int()
		{
		}

		[DebuggerNonUserCode]
		public Vector2Int(Vector2Int other)
			: this()
		{
			cellId_ = other.cellId_;
			x_ = other.x_;
			y_ = other.y_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Vector2Int Clone()
		{
			return new Vector2Int(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.Vector2Int)(this)).Equals((Cfg.Vtuberchallenge.Vector2Int)(other as Vector2Int));
		}

		[DebuggerNonUserCode]
		public bool Equals(Vector2Int other)
		{
			int num = ((other != null) ? 5 : 8);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Vtuberchallenge.Vector2Int)(this)).Y == ((Cfg.Vtuberchallenge.Vector2Int)(other)).Y) ? 6 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 0);
					break;
				case 4:
					num = ((((Cfg.Vtuberchallenge.Vector2Int)(this)).X == ((Cfg.Vtuberchallenge.Vector2Int)(other)).X) ? 2 : 9);
					break;
				case 0:
					num = ((((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId != ((Cfg.Vtuberchallenge.Vector2Int)(other)).CellId) ? 3 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((Cfg.Vtuberchallenge.Vector2Int)(this)).X.GetHashCode();
					goto IL_00ff;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0125;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).Y != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId.GetHashCode()));
					goto IL_0125;
				case 0:
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).X != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 1:
					{
						num2 ^= ((Cfg.Vtuberchallenge.Vector2Int)(this)).Y.GetHashCode();
						goto IL_0071;
					}
					IL_00ff:
					num = 5;
					continue;
					IL_0071:
					num = 3;
					continue;
					IL_0125:
					num = 0;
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
						goto __obf_state_28_default;
			__obf_state_28_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_28_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.Vector2Int)(this)).Y));
				goto IL_0039;
			__obf_state_28_6:
				if (((Cfg.Vtuberchallenge.Vector2Int)(this)).Y != 0)
				{
					goto __obf_state_28_1;
				}
				goto IL_0039;
			__obf_state_28_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId));
				goto IL_0143;
			__obf_state_28_5:
				if (_unknownFields != null)
				{
					goto __obf_state_28_7;
				}
				return;
			__obf_state_28_0:
				if (((Cfg.Vtuberchallenge.Vector2Int)(this)).X != 0)
				{
					goto __obf_state_28_3;
				}
				goto IL_00aa;
			__obf_state_28_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.Vector2Int)(this)).X));
				goto IL_00aa;
			__obf_state_28_default:
				{
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId != 0)
					{
						goto __obf_state_28_4;
					}
					goto IL_0143;
				}
			IL_00aa:
				goto __obf_state_28_6;
			IL_0039:
				goto __obf_state_28_5;
			IL_0143:
				goto __obf_state_28_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.Vector2Int)(this)).Y));
					goto IL_011d;
				case 5:
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).X != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0163;
				case 1:
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).Y != 0)
					{
						num = 6;
						continue;
					}
					goto IL_011d;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId))));
					goto IL_007c;
				default:
					num2 = 0;
					if (((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007c;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.Vector2Int)(this)).X));
						goto IL_0163;
					}
					IL_011d:
					num = 4;
					continue;
					IL_007c:
					num = 5;
					continue;
					IL_0163:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Vector2Int other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_29_default;
			__obf_state_29_6:
				((Cfg.Vtuberchallenge.Vector2Int)(this)).X = (((Cfg.Vtuberchallenge.Vector2Int)(other)).X);
				goto IL_00c5;
			__obf_state_29_default:
				if (((Cfg.Vtuberchallenge.Vector2Int)(other)).CellId != 0)
				{
					goto __obf_state_29_4;
				}
				goto IL_004f;
			__obf_state_29_3:
				if (((Cfg.Vtuberchallenge.Vector2Int)(other)).X != 0)
				{
					goto __obf_state_29_6;
				}
				goto IL_00c5;
			__obf_state_29_4:
				((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId = (((Cfg.Vtuberchallenge.Vector2Int)(other)).CellId);
				goto IL_004f;
			__obf_state_29_1:
				((Cfg.Vtuberchallenge.Vector2Int)(this)).Y = (((Cfg.Vtuberchallenge.Vector2Int)(other)).Y);
				goto IL_00d0;
			__obf_state_29_2:
				if (((Cfg.Vtuberchallenge.Vector2Int)(other)).Y != 0)
				{
					goto __obf_state_29_1;
				}
				goto IL_00d0;
			__obf_state_29_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004f:
				goto __obf_state_29_3;
			IL_00d0:
				goto __obf_state_29_5;
			IL_00c5:
				goto __obf_state_29_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 0 : 5);
						continue;
					case 6:
						((Cfg.Vtuberchallenge.Vector2Int)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 6 : 3);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 2 : 7);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 7:
						((Cfg.Vtuberchallenge.Vector2Int)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Vtuberchallenge.Vector2Int)(this)).CellId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
