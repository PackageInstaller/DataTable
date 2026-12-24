namespace Cfg.Commoneffect
{
	public sealed class PleasantVirtueModification : IMessage<PleasantVirtueModification>, IMessage, IEquatable<PleasantVirtueModification>, IDeepCloneable<PleasantVirtueModification>, IBufferMessage
	{
		private static readonly MessageParser<PleasantVirtueModification> _parser = new MessageParser<PleasantVirtueModification>(() => new PleasantVirtueModification());

		private UnknownFieldSet _unknownFields;

		public const int VirtueStoryIDFieldNumber = 1;

		private int virtueStoryID_;

		public const int ThanksStoryIDFieldNumber = 2;

		private int thanksStoryID_;

		public const int ReducePressureValueFieldNumber = 3;

		private int reducePressureValue_;

		public const int VirtueStateStatusIDFieldNumber = 4;

		private int virtueStateStatusID_;

		public const int OverPressureStatusIDFieldNumber = 5;

		private int overPressureStatusID_;

		[DebuggerNonUserCode]
		public static MessageParser<PleasantVirtueModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[61];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.PleasantVirtueModification.Descriptor;

		[DebuggerNonUserCode]
		public int VirtueStoryID
		{
			get
			{
				return virtueStoryID_;
			}
			set
			{
				virtueStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ThanksStoryID
		{
			get
			{
				return thanksStoryID_;
			}
			set
			{
				thanksStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReducePressureValue
		{
			get
			{
				return reducePressureValue_;
			}
			set
			{
				reducePressureValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VirtueStateStatusID
		{
			get
			{
				return virtueStateStatusID_;
			}
			set
			{
				virtueStateStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OverPressureStatusID
		{
			get
			{
				return overPressureStatusID_;
			}
			set
			{
				overPressureStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PleasantVirtueModification()
		{
		}

		[DebuggerNonUserCode]
		public PleasantVirtueModification(PleasantVirtueModification other)
			: this()
		{
			virtueStoryID_ = other.virtueStoryID_;
			thanksStoryID_ = other.thanksStoryID_;
			reducePressureValue_ = other.reducePressureValue_;
			virtueStateStatusID_ = other.virtueStateStatusID_;
			overPressureStatusID_ = other.overPressureStatusID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PleasantVirtueModification Clone()
		{
			return new PleasantVirtueModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.PleasantVirtueModification)(this)).Equals((Cfg.Commoneffect.PleasantVirtueModification)(other as PleasantVirtueModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(PleasantVirtueModification other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID == ((Cfg.Commoneffect.PleasantVirtueModification)(other)).ThanksStoryID) ? 8 : 6);
					break;
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 13 : 3);
					break;
				case 11:
					num = ((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID == ((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStateStatusID) ? 4 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue != ((Cfg.Commoneffect.PleasantVirtueModification)(other)).ReducePressureValue) ? 5 : 11);
					break;
				case 4:
					num = ((((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID != ((Cfg.Commoneffect.PleasantVirtueModification)(other)).OverPressureStatusID) ? 0 : 12);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID != ((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStoryID) ? 9 : 10);
					break;
				case 12:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00da;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 ^= ((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID.GetHashCode();
					goto IL_00b4;
				case 5:
					num2 ^= ((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID.GetHashCode();
					goto IL_0054;
				case 1:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00a9;
				case 11:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_018a;
				case 10:
					num2 ^= ((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID.GetHashCode();
					goto IL_00da;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue.GetHashCode()));
					goto IL_018a;
				case 9:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0054;
				case 4:
					num2 ^= ((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID.GetHashCode();
					goto IL_00a9;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00b4;
					}
					IL_00da:
					num = 3;
					continue;
					IL_018a:
					num = 1;
					continue;
					IL_00a9:
					num = 8;
					continue;
					IL_0054:
					num = 11;
					continue;
					IL_00b4:
					num = 9;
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
						goto __obf_state_1139_default;
			__obf_state_1139_4:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue != 0)
				{
					goto __obf_state_1139_8;
				}
				goto IL_00cd;
			__obf_state_1139_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID));
				goto IL_009d;
			__obf_state_1139_11:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID != 0)
				{
					goto __obf_state_1139_5;
				}
				goto IL_00d8;
			__obf_state_1139_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1139_3:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID != 0)
				{
					goto __obf_state_1139_10;
				}
				goto IL_009d;
			__obf_state_1139_default:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID != 0)
				{
					goto __obf_state_1139_7;
				}
				goto IL_018a;
			__obf_state_1139_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID));
				goto IL_00d8;
			__obf_state_1139_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1139_9;
				}
				return;
			__obf_state_1139_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID));
				goto IL_0147;
			__obf_state_1139_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue));
				goto IL_00cd;
			__obf_state_1139_6:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID != 0)
				{
					goto __obf_state_1139_2;
				}
				goto IL_0147;
			__obf_state_1139_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID));
					goto IL_018a;
				}
			IL_00d8:
				goto __obf_state_1139_1;
			IL_0147:
				goto __obf_state_1139_11;
			IL_009d:
				goto __obf_state_1139_4;
			IL_018a:
				goto __obf_state_1139_3;
			IL_00cd:
				goto __obf_state_1139_6;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue));
					goto IL_0190;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID))))));
					goto IL_015d;
				case 6:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0185;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID))));
					goto IL_0041;
				case 3:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ce;
				case 8:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_015d;
				case 11:
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0190;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID))));
					goto IL_00ce;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID));
						goto IL_0185;
					}
					IL_015d:
					num = 11;
					continue;
					IL_0190:
					num = 6;
					continue;
					IL_00ce:
					num = 0;
					continue;
					IL_0041:
					num = 8;
					continue;
					IL_0185:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PleasantVirtueModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1140_default;
			__obf_state_1140_1:
				((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID = (((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStoryID);
				goto IL_0117;
			__obf_state_1140_2:
				((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID = (((Cfg.Commoneffect.PleasantVirtueModification)(other)).OverPressureStatusID);
				goto IL_009e;
			__obf_state_1140_7:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(other)).OverPressureStatusID != 0)
				{
					goto __obf_state_1140_2;
				}
				goto IL_009e;
			__obf_state_1140_4:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStateStatusID != 0)
				{
					goto __obf_state_1140_9;
				}
				goto IL_0063;
			__obf_state_1140_0:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(other)).ReducePressureValue != 0)
				{
					goto __obf_state_1140_3;
				}
				goto IL_0053;
			__obf_state_1140_9:
				((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID = (((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStateStatusID);
				goto IL_0063;
			__obf_state_1140_5:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(other)).ThanksStoryID != 0)
				{
					goto __obf_state_1140_10;
				}
				goto IL_0043;
			__obf_state_1140_default:
				if (((Cfg.Commoneffect.PleasantVirtueModification)(other)).VirtueStoryID != 0)
				{
					goto __obf_state_1140_1;
				}
				goto IL_0117;
			__obf_state_1140_3:
				((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue = (((Cfg.Commoneffect.PleasantVirtueModification)(other)).ReducePressureValue);
				goto IL_0053;
			__obf_state_1140_10:
				((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID = (((Cfg.Commoneffect.PleasantVirtueModification)(other)).ThanksStoryID);
				goto IL_0043;
			__obf_state_1140_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0117:
				goto __obf_state_1140_5;
			IL_0043:
				goto __obf_state_1140_0;
			IL_009e:
				goto __obf_state_1140_8;
			IL_0053:
				goto __obf_state_1140_4;
			IL_0063:
				goto __obf_state_1140_7;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)32) ? 1 : 6);
						continue;
					case 8:
						((Cfg.Commoneffect.PleasantVirtueModification)(this)).ThanksStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)8) ? 3 : 4);
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_00aa;
						}
						num = 8;
						continue;
					case 6:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_00aa;
						}
						num = 2;
						continue;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Commoneffect.PleasantVirtueModification)(this)).OverPressureStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoneffect.PleasantVirtueModification)(this)).VirtueStateStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Commoneffect.PleasantVirtueModification)(this)).ReducePressureValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)(24)) ? 11 : 5);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					default:
						{
							num = ((num2 <= (uint)16) ? 9 : 0);
							continue;
						}
						IL_00aa:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
