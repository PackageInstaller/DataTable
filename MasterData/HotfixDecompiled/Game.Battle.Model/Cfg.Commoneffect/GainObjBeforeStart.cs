namespace Cfg.Commoneffect
{
	public sealed class GainObjBeforeStart : IMessage<GainObjBeforeStart>, IMessage, IEquatable<GainObjBeforeStart>, IDeepCloneable<GainObjBeforeStart>, IBufferMessage
	{
		private static readonly MessageParser<GainObjBeforeStart> _parser = new MessageParser<GainObjBeforeStart>(() => new GainObjBeforeStart());

		private UnknownFieldSet _unknownFields;

		public const int ObjIDFieldNumber = 1;

		private int objID_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<GainObjBeforeStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Add((582985239), (-582985187))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GainObjBeforeStart.Descriptor;

		[DebuggerNonUserCode]
		public int ObjID
		{
			get
			{
				return objID_;
			}
			set
			{
				objID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GainObjBeforeStart()
		{
		}

		[DebuggerNonUserCode]
		public GainObjBeforeStart(GainObjBeforeStart other)
			: this()
		{
			objID_ = other.objID_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GainObjBeforeStart Clone()
		{
			return new GainObjBeforeStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GainObjBeforeStart)(this)).Equals((Cfg.Commoneffect.GainObjBeforeStart)(other as GainObjBeforeStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(GainObjBeforeStart other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count == ((Cfg.Commoneffect.GainObjBeforeStart)(other)).Count) ? 4 : 7);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID == ((Cfg.Commoneffect.GainObjBeforeStart)(other)).ObjID) ? 0 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008c;
				case 2:
					num2 ^= ((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count.GetHashCode();
					goto IL_00c3;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID.GetHashCode()));
					goto IL_008c;
				case 5:
					{
						if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c3;
					}
					IL_00c3:
					num = 3;
					continue;
					IL_008c:
					num = 5;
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
						goto __obf_state_1125_default;
			__obf_state_1125_5:
				if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count != 0)
				{
					goto __obf_state_1125_4;
				}
				goto IL_00c5;
			__obf_state_1125_default:
				if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID != 0)
				{
					goto __obf_state_1125_3;
				}
				goto IL_0052;
			__obf_state_1125_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count));
				goto IL_00c5;
			__obf_state_1125_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1125_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID));
				goto IL_0052;
			__obf_state_1125_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1125_1;
					}
					return;
				}
			IL_00c5:
				goto __obf_state_1125_2;
			IL_0052:
				goto __obf_state_1125_5;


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
					if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0105;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count));
					goto IL_0026;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID))));
						goto IL_0105;
					}
					IL_0026:
					num = 1;
					continue;
					IL_0105:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GainObjBeforeStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1126_default;
			__obf_state_1126_4:
				if (((Cfg.Commoneffect.GainObjBeforeStart)(other)).Count != 0)
				{
					goto __obf_state_1126_0;
				}
				goto IL_0048;
			__obf_state_1126_2:
				((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID = (((Cfg.Commoneffect.GainObjBeforeStart)(other)).ObjID);
				goto IL_0040;
			__obf_state_1126_default:
				if (((Cfg.Commoneffect.GainObjBeforeStart)(other)).ObjID != 0)
				{
					goto __obf_state_1126_2;
				}
				goto IL_0040;
			__obf_state_1126_0:
				((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count = (((Cfg.Commoneffect.GainObjBeforeStart)(other)).Count);
				goto IL_0048;
			__obf_state_1126_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_1126_1;
			IL_0040:
				goto __obf_state_1126_4;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 1);
						continue;
					case 3:
						((Cfg.Commoneffect.GainObjBeforeStart)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Commoneffect.GainObjBeforeStart)(this)).ObjID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
