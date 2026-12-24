namespace Cfg.Pvparena
{
	public sealed class CRandomCellBox : IMessage<CRandomCellBox>, IMessage, IEquatable<CRandomCellBox>, IDeepCloneable<CRandomCellBox>, IBufferMessage
	{
		private static readonly MessageParser<CRandomCellBox> _parser = new MessageParser<CRandomCellBox>(() => new CRandomCellBox());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int WeightFieldNumber = 2;

		private int weight_;

		public const int CellboxIdFieldNumber = 3;

		private int cellboxId_;

		public const int AwardIdFieldNumber = 4;

		private int awardId_;

		[DebuggerNonUserCode]
		public static MessageParser<CRandomCellBox> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.CRandomCellBox.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Weight
		{
			get
			{
				return weight_;
			}
			set
			{
				weight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CellboxId
		{
			get
			{
				return cellboxId_;
			}
			set
			{
				cellboxId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AwardId
		{
			get
			{
				return awardId_;
			}
			set
			{
				awardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRandomCellBox()
		{
		}

		[DebuggerNonUserCode]
		public CRandomCellBox(CRandomCellBox other)
			: this()
		{
			id_ = other.id_;
			weight_ = other.weight_;
			cellboxId_ = other.cellboxId_;
			awardId_ = other.awardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRandomCellBox Clone()
		{
			return new CRandomCellBox(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Pvparena.CRandomCellBox)(this)).Equals((Cfg.Pvparena.CRandomCellBox)(other as CRandomCellBox));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRandomCellBox other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Pvparena.CRandomCellBox)(this)).Weight == ((Cfg.Pvparena.CRandomCellBox)(other)).Weight) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Pvparena.CRandomCellBox)(this)).Id != ((Cfg.Pvparena.CRandomCellBox)(other)).Id) ? 7 : 1);
					break;
				case 8:
					return (byte)(1) != 0;
				case 11:
					num = ((((Cfg.Pvparena.CRandomCellBox)(this)).AwardId != ((Cfg.Pvparena.CRandomCellBox)(other)).AwardId) ? 10 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 8);
					break;
				case 6:
					num = ((((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId != ((Cfg.Pvparena.CRandomCellBox)(other)).CellboxId) ? 0 : 11);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CRandomCellBox)(this)).Weight.GetHashCode()));
					goto IL_0108;
				case 3:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).AwardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00be;
				case 4:
					num2 ^= ((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId.GetHashCode();
					goto IL_00b3;
				case 0:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b3;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					num2 ^= ((Cfg.Pvparena.CRandomCellBox)(this)).Id.GetHashCode();
					goto IL_013b;
				case 2:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).Weight != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0108;
				default:
					num2 = 1;
					if (((Cfg.Pvparena.CRandomCellBox)(this)).Id != 0)
					{
						num = 8;
						continue;
					}
					goto IL_013b;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CRandomCellBox)(this)).AwardId.GetHashCode()));
						goto IL_00be;
					}
					IL_0108:
					num = 0;
					continue;
					IL_013b:
					num = 2;
					continue;
					IL_00be:
					num = 6;
					continue;
					IL_00b3:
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
						goto __obf_state_600_default;
			__obf_state_600_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_600_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId));
				goto IL_00a3;
			__obf_state_600_0:
				if (((Cfg.Pvparena.CRandomCellBox)(this)).Weight != 0)
				{
					goto __obf_state_600_2;
				}
				goto IL_00d6;
			__obf_state_600_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRandomCellBox)(this)).Weight));
				goto IL_00d6;
			__obf_state_600_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRandomCellBox)(this)).AwardId));
				goto IL_0114;
			__obf_state_600_default:
				if (((Cfg.Pvparena.CRandomCellBox)(this)).Id != 0)
				{
					goto __obf_state_600_3;
				}
				goto IL_00e1;
			__obf_state_600_6:
				if (((Cfg.Pvparena.CRandomCellBox)(this)).AwardId != 0)
				{
					goto __obf_state_600_1;
				}
				goto IL_0114;
			__obf_state_600_4:
				if (_unknownFields != null)
				{
					goto __obf_state_600_7;
				}
				return;
			__obf_state_600_8:
				if (((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId != 0)
				{
					goto __obf_state_600_5;
				}
				goto IL_00a3;
			__obf_state_600_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CRandomCellBox)(this)).Id));
					goto IL_00e1;
				}
			IL_00d6:
				goto __obf_state_600_8;
			IL_00a3:
				goto __obf_state_600_6;
			IL_00e1:
				goto __obf_state_600_0;
			IL_0114:
				goto __obf_state_600_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRandomCellBox)(this)).Id))));
					goto IL_00de;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRandomCellBox)(this)).Weight));
					goto IL_0120;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId));
					goto IL_0145;
				case 9:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).Weight != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0120;
				case 8:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).AwardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 7:
					if (((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0145;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Pvparena.CRandomCellBox)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00de;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CRandomCellBox)(this)).AwardId));
						goto IL_0071;
					}
					IL_0120:
					num = 7;
					continue;
					IL_00de:
					num = 9;
					continue;
					IL_0071:
					num = 6;
					continue;
					IL_0145:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRandomCellBox other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_601_default;
			__obf_state_601_4:
				if (((Cfg.Pvparena.CRandomCellBox)(other)).Weight != 0)
				{
					goto __obf_state_601_6;
				}
				goto IL_0037;
			__obf_state_601_1:
				if (((Cfg.Pvparena.CRandomCellBox)(other)).AwardId != 0)
				{
					goto __obf_state_601_0;
				}
				goto IL_005e;
			__obf_state_601_5:
				((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId = (((Cfg.Pvparena.CRandomCellBox)(other)).CellboxId);
				goto IL_011d;
			__obf_state_601_default:
				if (((Cfg.Pvparena.CRandomCellBox)(other)).Id != 0)
				{
					goto __obf_state_601_8;
				}
				goto IL_0076;
			__obf_state_601_0:
				((Cfg.Pvparena.CRandomCellBox)(this)).AwardId = (((Cfg.Pvparena.CRandomCellBox)(other)).AwardId);
				goto IL_005e;
			__obf_state_601_8:
				((Cfg.Pvparena.CRandomCellBox)(this)).Id = (((Cfg.Pvparena.CRandomCellBox)(other)).Id);
				goto IL_0076;
			__obf_state_601_2:
				if (((Cfg.Pvparena.CRandomCellBox)(other)).CellboxId != 0)
				{
					goto __obf_state_601_5;
				}
				goto IL_011d;
			__obf_state_601_6:
				((Cfg.Pvparena.CRandomCellBox)(this)).Weight = (((Cfg.Pvparena.CRandomCellBox)(other)).Weight);
				goto IL_0037;
			__obf_state_601_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_601_7;
			IL_0076:
				goto __obf_state_601_4;
			IL_011d:
				goto __obf_state_601_1;
			IL_0037:
				goto __obf_state_601_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_0121;
						}
						num = 8;
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_0121;
						}
						num = 4;
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 10 : 0);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 9 : 7);
						continue;
					case 4:
						((Cfg.Pvparena.CRandomCellBox)(this)).AwardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Pvparena.CRandomCellBox)(this)).CellboxId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Pvparena.CRandomCellBox)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 8:
						{
							((Cfg.Pvparena.CRandomCellBox)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0121:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
