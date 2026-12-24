namespace Cfg.IpCharacter
{
	public sealed class CIPCharacterCONST : IMessage<CIPCharacterCONST>, IMessage, IEquatable<CIPCharacterCONST>, IDeepCloneable<CIPCharacterCONST>, IBufferMessage
	{
		private static readonly MessageParser<CIPCharacterCONST> _parser = new MessageParser<CIPCharacterCONST>(() => new CIPCharacterCONST());

		private UnknownFieldSet _unknownFields;

		public const int DormStoryIDFieldNumber = 1;

		private int dormStoryID_;

		public const int CycleUnlockThresholdFieldNumber = 2;

		private int cycleUnlockThreshold_;

		public const int CycleWholeCountFieldNumber = 3;

		private int cycleWholeCount_;

		[DebuggerNonUserCode]
		public static MessageParser<CIPCharacterCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CIPCharacterCONST.Descriptor;

		[DebuggerNonUserCode]
		public int DormStoryID
		{
			get
			{
				return dormStoryID_;
			}
			set
			{
				dormStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CycleUnlockThreshold
		{
			get
			{
				return cycleUnlockThreshold_;
			}
			set
			{
				cycleUnlockThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CycleWholeCount
		{
			get
			{
				return cycleWholeCount_;
			}
			set
			{
				cycleWholeCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CIPCharacterCONST()
		{
		}

		[DebuggerNonUserCode]
		public CIPCharacterCONST(CIPCharacterCONST other)
			: this()
		{
			dormStoryID_ = other.dormStoryID_;
			cycleUnlockThreshold_ = other.cycleUnlockThreshold_;
			cycleWholeCount_ = other.cycleWholeCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CIPCharacterCONST Clone()
		{
			return new CIPCharacterCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CIPCharacterCONST)(this)).Equals((Cfg.IpCharacter.CIPCharacterCONST)(other as CIPCharacterCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(CIPCharacterCONST other)
		{
			int num = ((other != null) ? 6 : 8);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other != this) ? 7 : 5);
					break;
				case 2:
					num = ((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount == ((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleWholeCount) ? 9 : 0);
					break;
				case 7:
					num = ((((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID == ((Cfg.IpCharacter.CIPCharacterCONST)(other)).DormStoryID) ? 4 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold == ((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleUnlockThreshold) ? 2 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e9;
				case 2:
					num2 ^= ((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount.GetHashCode();
					goto IL_0096;
				case 0:
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 3:
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0067;
				case 5:
					num2 ^= ((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold.GetHashCode();
					goto IL_0067;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID.GetHashCode()));
						goto IL_00e9;
					}
					IL_0067:
					num = 0;
					continue;
					IL_00e9:
					num = 3;
					continue;
					IL_0096:
					num = 7;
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
						goto __obf_state_836_default;
			__obf_state_836_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_836_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount));
				goto IL_00f6;
			__obf_state_836_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold));
				goto IL_00e0;
			__obf_state_836_1:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount != 0)
				{
					goto __obf_state_836_5;
				}
				goto IL_00f6;
			__obf_state_836_7:
				if (_unknownFields != null)
				{
					goto __obf_state_836_2;
				}
				return;
			__obf_state_836_default:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID != 0)
				{
					goto __obf_state_836_0;
				}
				goto IL_00eb;
			__obf_state_836_3:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold != 0)
				{
					goto __obf_state_836_6;
				}
				goto IL_00e0;
			__obf_state_836_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID));
					goto IL_00eb;
				}
			IL_00e0:
				goto __obf_state_836_1;
			IL_00eb:
				goto __obf_state_836_3;
			IL_00f6:
				goto __obf_state_836_7;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount));
					goto IL_00a6;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006c;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID));
					goto IL_0031;
				case 1:
					if (((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 4:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold))));
						goto IL_006c;
					}
					IL_00a6:
					num = 6;
					continue;
					IL_0031:
					num = 7;
					continue;
					IL_006c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CIPCharacterCONST other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_837_default;
			__obf_state_837_5:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleUnlockThreshold != 0)
				{
					goto __obf_state_837_6;
				}
				goto IL_0048;
			__obf_state_837_default:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(other)).DormStoryID != 0)
				{
					goto __obf_state_837_0;
				}
				goto IL_003f;
			__obf_state_837_2:
				((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount = (((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleWholeCount);
				goto IL_00e6;
			__obf_state_837_1:
				if (((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleWholeCount != 0)
				{
					goto __obf_state_837_2;
				}
				goto IL_00e6;
			__obf_state_837_0:
				((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID = (((Cfg.IpCharacter.CIPCharacterCONST)(other)).DormStoryID);
				goto IL_003f;
			__obf_state_837_6:
				((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold = (((Cfg.IpCharacter.CIPCharacterCONST)(other)).CycleUnlockThreshold);
				goto IL_0048;
			__obf_state_837_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_837_3;
			IL_0048:
				goto __obf_state_837_1;
			IL_003f:
				goto __obf_state_837_5;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.IpCharacter.CIPCharacterCONST)(this)).DormStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)16) ? 1 : 4);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleWholeCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.IpCharacter.CIPCharacterCONST)(this)).CycleUnlockThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 6);
						continue;
					case 4:
						num = ((num2 != (uint)(24)) ? 2 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}
