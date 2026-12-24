namespace Cfg
{
	public sealed class PSkillInfo : IMessage<PSkillInfo>, IMessage, IEquatable<PSkillInfo>, IDeepCloneable<PSkillInfo>, IBufferMessage
	{
		private static readonly MessageParser<PSkillInfo> _parser = new MessageParser<PSkillInfo>(() => new PSkillInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LvFieldNumber = 2;

		private int lv_;

		[DebuggerNonUserCode]
		public static MessageParser<PSkillInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.PSkillInfo.Descriptor;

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
		public int Lv
		{
			get
			{
				return lv_;
			}
			set
			{
				lv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PSkillInfo()
		{
		}

		[DebuggerNonUserCode]
		public PSkillInfo(PSkillInfo other)
			: this()
		{
			id_ = other.id_;
			lv_ = other.lv_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PSkillInfo Clone()
		{
			return new PSkillInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.PSkillInfo)(this)).Equals((Cfg.PSkillInfo)(other as PSkillInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PSkillInfo other)
		{
			int num = ((other == null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.PSkillInfo)(this)).Id == ((Cfg.PSkillInfo)(other)).Id) ? 2 : 7);
					break;
				case 2:
					num = ((((Cfg.PSkillInfo)(this)).Lv != ((Cfg.PSkillInfo)(other)).Lv) ? 0 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 1 : 5);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.PSkillInfo)(this)).Id.GetHashCode();
					goto IL_00ef;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.PSkillInfo)(this)).Lv.GetHashCode()));
					goto IL_0029;
				case 5:
					if (((Cfg.PSkillInfo)(this)).Lv != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0029;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.PSkillInfo)(this)).Id != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00ef;
					}
					IL_00ef:
					num = 5;
					continue;
					IL_0029:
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
						goto __obf_state_6_default;
			__obf_state_6_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.PSkillInfo)(this)).Lv));
				goto IL_00e5;
			__obf_state_6_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.PSkillInfo)(this)).Id));
				goto IL_00da;
			__obf_state_6_0:
				if (_unknownFields != null)
				{
					goto __obf_state_6_2;
				}
				return;
			__obf_state_6_5:
				if (((Cfg.PSkillInfo)(this)).Lv != 0)
				{
					goto __obf_state_6_3;
				}
				goto IL_00e5;
			__obf_state_6_default:
				if (((Cfg.PSkillInfo)(this)).Id != 0)
				{
					goto __obf_state_6_1;
				}
				goto IL_00da;
			__obf_state_6_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00da:
				goto __obf_state_6_5;
			IL_00e5:
				goto __obf_state_6_0;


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
				default:
					num2 = 0;
					if (((Cfg.PSkillInfo)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c4;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.PSkillInfo)(this)).Id))));
					goto IL_00c4;
				case 4:
					if (((Cfg.PSkillInfo)(this)).Lv != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00fe;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.PSkillInfo)(this)).Lv))));
						goto IL_00fe;
					}
					IL_00fe:
					num = 5;
					continue;
					IL_00c4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PSkillInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_7_default;
			__obf_state_7_2:
				((Cfg.PSkillInfo)(this)).Lv = (((Cfg.PSkillInfo)(other)).Lv);
				goto IL_003f;
			__obf_state_7_3:
				if (((Cfg.PSkillInfo)(other)).Lv != 0)
				{
					goto __obf_state_7_2;
				}
				goto IL_003f;
			__obf_state_7_default:
				if (((Cfg.PSkillInfo)(other)).Id != 0)
				{
					goto __obf_state_7_1;
				}
				goto IL_007e;
			__obf_state_7_1:
				((Cfg.PSkillInfo)(this)).Id = (((Cfg.PSkillInfo)(other)).Id);
				goto IL_007e;
			__obf_state_7_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007e:
				goto __obf_state_7_3;
			IL_003f:
				goto __obf_state_7_4;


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
					case 3:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					case 2:
						((Cfg.PSkillInfo)(this)).Lv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						((Cfg.PSkillInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
