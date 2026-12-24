namespace Cfg.Story
{
	public sealed class CTbStoryLogic : IMessage<CTbStoryLogic>, IMessage, IEquatable<CTbStoryLogic>, IDeepCloneable<CTbStoryLogic>, IBufferMessage
	{
		private static readonly MessageParser<CTbStoryLogic> _parser = new MessageParser<CTbStoryLogic>(() => new CTbStoryLogic());

		private UnknownFieldSet _unknownFields;

		public const int LogicIDFieldNumber = 1;

		private int logicID_;

		public const int PriorityFieldNumber = 2;

		private int priority_;

		public const int SubStoryLogicParamListFieldNumber = 3;

		private static readonly FieldCodec<CStoryLogicParam> _repeated_subStoryLogicParamList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Story.CStoryLogicParam>)(Cfg.Story.CStoryLogicParam.Parser));

		private readonly RepeatedField<CStoryLogicParam> subStoryLogicParamList_ = new RepeatedField<CStoryLogicParam>();

		[DebuggerNonUserCode]
		public static MessageParser<CTbStoryLogic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.CTbStoryLogic.Descriptor;

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CStoryLogicParam> SubStoryLogicParamList => subStoryLogicParamList_;

		[DebuggerNonUserCode]
		public CTbStoryLogic()
		{
		}

		[DebuggerNonUserCode]
		public CTbStoryLogic(CTbStoryLogic other)
			: this()
		{
			logicID_ = other.logicID_;
			priority_ = other.priority_;
			subStoryLogicParamList_ = ((RepeatedField<Cfg.Story.CStoryLogicParam>)(other.subStoryLogicParamList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CTbStoryLogic Clone()
		{
			return new CTbStoryLogic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.CTbStoryLogic)(this)).Equals((Cfg.Story.CTbStoryLogic)(other as CTbStoryLogic));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTbStoryLogic other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Story.CTbStoryLogic)(this)).LogicID == ((Cfg.Story.CTbStoryLogic)(other)).LogicID) ? 8 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 3 : 9);
					break;
				case 8:
					num = ((((Cfg.Story.CTbStoryLogic)(this)).Priority == ((Cfg.Story.CTbStoryLogic)(other)).Priority) ? 4 : 7);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.Story.CStoryLogicParam>)(subStoryLogicParamList_)).Equals((RepeatedField<Cfg.Story.CStoryLogicParam>)(other.subStoryLogicParamList_))) ? 0 : 6);
					break;
				case 6:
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
				case 1:
					if (((Cfg.Story.CTbStoryLogic)(this)).Priority != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d9;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Story.CTbStoryLogic)(this)).LogicID.GetHashCode();
					goto IL_0048;
				default:
					num2 = 1;
					if (((Cfg.Story.CTbStoryLogic)(this)).LogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0048;
				case 0:
					num2 ^= subStoryLogicParamList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((Cfg.Story.CTbStoryLogic)(this)).Priority.GetHashCode();
						goto IL_00d9;
					}
					IL_00d9:
					num = 0;
					continue;
					IL_0048:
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
						goto __obf_state_438_default;
			__obf_state_438_4:
				if (((Cfg.Story.CTbStoryLogic)(this)).Priority != 0)
				{
					goto __obf_state_438_3;
				}
				goto IL_0063;
			__obf_state_438_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CTbStoryLogic)(this)).Priority));
				goto IL_0063;
			__obf_state_438_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_438_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CTbStoryLogic)(this)).LogicID));
				goto IL_0104;
			__obf_state_438_5:
				((RepeatedField<Cfg.Story.CStoryLogicParam>)(subStoryLogicParamList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.CStoryLogicParam>)(_repeated_subStoryLogicParamList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_438_1;
				}
				return;
			__obf_state_438_default:
				{
					if (((Cfg.Story.CTbStoryLogic)(this)).LogicID != 0)
					{
						goto __obf_state_438_2;
					}
					goto IL_0104;
				}
			IL_0063:
				goto __obf_state_438_5;
			IL_0104:
				goto __obf_state_438_4;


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
				default:
					num2 = 0;
					if (((Cfg.Story.CTbStoryLogic)(this)).LogicID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CTbStoryLogic)(this)).Priority))));
					goto IL_0128;
				case 2:
					num2 += ((RepeatedField<Cfg.Story.CStoryLogicParam>)(subStoryLogicParamList_)).CalculateSize((FieldCodec<Cfg.Story.CStoryLogicParam>)(_repeated_subStoryLogicParamList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Story.CTbStoryLogic)(this)).Priority != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0128;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CTbStoryLogic)(this)).LogicID))));
					goto IL_0026;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0128:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTbStoryLogic other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_439_default;
			__obf_state_439_default:
				if (((Cfg.Story.CTbStoryLogic)(other)).LogicID != 0)
				{
					goto __obf_state_439_2;
				}
				goto IL_0037;
			__obf_state_439_1:
				((Cfg.Story.CTbStoryLogic)(this)).Priority = (((Cfg.Story.CTbStoryLogic)(other)).Priority);
				goto IL_0027;
			__obf_state_439_2:
				((Cfg.Story.CTbStoryLogic)(this)).LogicID = (((Cfg.Story.CTbStoryLogic)(other)).LogicID);
				goto IL_0037;
			__obf_state_439_3:
				if (((Cfg.Story.CTbStoryLogic)(other)).Priority != 0)
				{
					goto __obf_state_439_1;
				}
				goto IL_0027;
			__obf_state_439_4:
				{
					((RepeatedField<Cfg.Story.CStoryLogicParam>)(subStoryLogicParamList_)).Add((IEnumerable<Cfg.Story.CStoryLogicParam>)(other.subStoryLogicParamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_439_3;
			IL_0027:
				goto __obf_state_439_4;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)16) ? 2 : 7);
						continue;
					case 6:
						((Cfg.Story.CTbStoryLogic)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)(26)) ? 3 : 5);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Story.CTbStoryLogic)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((RepeatedField<Cfg.Story.CStoryLogicParam>)(subStoryLogicParamList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.CStoryLogicParam>)(_repeated_subStoryLogicParamList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 6 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
